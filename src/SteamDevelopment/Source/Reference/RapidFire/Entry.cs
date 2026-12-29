using System;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;

namespace SCRapidFire {
    public sealed class Entry : MBSubModuleBase {
        private static bool installed;
        private static bool audioMapped;
        protected override void OnSubModuleLoad() {
            base.OnSubModuleLoad(); try{Hud.Install();}catch(Exception ex){Debug.Print("[SC HUD] "+ex.Message);}
        }
        public override void OnMissionBehaviorInitialize(Mission mission) {
            base.OnMissionBehaviorInitialize(mission);
            FireControl.Reset(mission); if(!GameNetwork.IsMultiplayer)mission.AddMissionBehavior(new CloseRangeRapidAI());
            if (!audioMapped) {
                try {
                    var audio = AccessTools.TypeByName("SWScopedReticle.DonorAudio");
                    if (audio != null) {
                        var field = AccessTools.Field(audio, "families");
                        var families = field?.GetValue(null) as System.Collections.Generic.Dictionary<string,string>;
                        if (families != null) {
                            foreach (string id in new[] {"mandalorian_heavy_pistol", "mandalorian_pistol", "model_73_pistol", "rg_4d_pistol"}) {
                                if (!families.ContainsKey(id)) families.Add(id, "bf2_dl44");
                            }
                            audioMapped = true;
                            Debug.Print("[SC Audio] added shared pistol sound family mappings.");
                        }
                    }
                } catch (Exception ex) { Debug.Print("[SC Audio] pistol mapping: " + ex.Message); }
            }
            if (installed) return;
            try {
                var type = AccessTools.TypeByName("TaleWorlds.MountAndBlade.View.MissionViews.MissionMainAgentController");
                if (type == null) type = Type.GetType("TaleWorlds.MountAndBlade.View.MissionViews.MissionMainAgentController, TaleWorlds.MountAndBlade.View");
                var target = type == null ? null : AccessTools.Method(type, "ControlTick");
                if (target == null) throw new InvalidOperationException("ControlTick unavailable");
                new Harmony("separatistcrisis.rapidfire.v1").Patch(target, postfix: new HarmonyMethod(typeof(FireControl), nameof(FireControl.AfterControlTick)));
                installed = true;
            } catch (Exception ex) { Debug.Print("[SC Rapid Fire] " + ex.Message); }
        }
    }
    public static class FireControl {
        private static Mission current;
        private static bool enabled,failed;
        internal static readonly Agent.MovementControlFlag Attack=(Agent.MovementControlFlag)960;
        private static readonly Cadence player=new Cadence();
        private static readonly string[] blocked={"pistol","sniper","launcher","rocket","missile","bowcaster","droideka","dka_","laat","worn_galactic_blaster","sidearm"};
        public static void Reset(Mission mission) { current=mission; enabled=false; failed=false; player.Reset(); }
        internal static int WeaponKind(ItemObject item, WeaponComponentData usage) {
            if(item==null||usage==null||usage.WeaponClass!=WeaponClass.Crossbow||usage.AmmoClass!=WeaponClass.Bolt)return 0;
            string id=item.StringId.ToLowerInvariant(), kind=(usage.ItemUsage??"").ToLowerInvariant();
            if(!kind.StartsWith("swsc_")&&!id.StartsWith("swsc_"))return 0;
            string all=id+" "+item.Name.ToString().ToLowerInvariant()+" "+kind;
            foreach(string s in blocked)if(all.Contains(s))return 0;
            if(all.Contains("z_6")||all.Contains("z6")||all.Contains("gatling")||all.Contains("gattling")||all.Contains("rotary"))return 2;
            return all.Contains("blaster")||all.Contains("rifle")||all.Contains("carbine")||all.Contains("repeater")||all.Contains("shotgun")?1:0;
        }
        internal static int Kind(Agent a) {var held=a.WieldedWeapon; return held.IsEmpty?0:WeaponKind(held.Item,held.CurrentUsageItem);}
        internal sealed class Cadence {
            private ItemObject item;
            private int kind;
            private float heldSince=-1,lastRelease=-1,releaseAt=-1;
            private bool issued,readyPreviously;
            public void Reset(){item=null;kind=0;Stop();}
            public void Stop(){heldSince=-1;lastRelease=-1;releaseAt=-1;issued=false;readyPreviously=false;}
            public bool Release(Agent a,float now,bool holding,bool canRelease=true) {
                var held=a.WieldedWeapon;
                if(held.IsEmpty||held.Item==null){Reset();return false;}
                if(item!=held.Item){Reset();item=held.Item;kind=WeaponKind(item,held.CurrentUsageItem);}
                if(!holding||kind==0){Stop();return false;}
                if(heldSince<0)heldSince=now;
                bool ready=a.GetCurrentActionType(1)==Agent.ActionCodeType.ReadyRanged&&a.GetCurrentActionStage(1)==Agent.ActionStage.AttackReady;
                if(!ready){issued=false;readyPreviously=false;return false;}
                if(!readyPreviously){
                    readyPreviously=true;
                    if(kind==2){
                        // The native-ready release is progressively faster for 2.5s.
                        float progress=Math.Max(0f,Math.Min(1f,(now-heldSince)/2.5f));
                        releaseAt=now+0.65f*(1f-progress);
                    }else{
                        // Wait one additional measured native cycle to halve sustained cadence.
                        float additional=lastRelease<0?0f:Math.Max(0f,now-lastRelease);
                        releaseAt=now+Math.Min(4f,additional);
                    }
                }
                if(issued)return canRelease;
                if(!canRelease||now<releaseAt)return false;
                issued=true;lastRelease=now;return true;
            }
        }
        public static void AfterControlTick() {
            if(failed)return;
            try {
                var mission=Mission.Current;
                if(mission==null||GameNetwork.IsMultiplayer)return;
                if(mission!=current)Reset(mission);
                var a=mission.MainAgent;
                if(a==null||!a.IsActive()||a.IsAIControlled||!a.CombatActionsEnabled||mission.IsOrderMenuOpen){player.Reset();return;}
                if(mission.InputManager.IsKeyReleased(InputKey.V)){
                    if(Kind(a)==0){InformationManager.DisplayMessage(new InformationMessage("Rapid fire is available on eligible blasters."));return;}
                    enabled=!enabled;player.Reset();
                    InformationManager.DisplayMessage(new InformationMessage(enabled?"Rapid fire: ON":"Rapid fire: OFF"));
                }
                if(!enabled||!mission.InputManager.IsGameKeyDown(9)){player.Stop();return;}
                bool attack=(a.MovementFlags&Attack)!=0;
                
                if(player.Release(a,mission.CurrentTime,true,attack))a.MovementFlags&=~Attack;
            }catch(Exception ex){enabled=false;failed=true;Debug.Print("[SC Rapid Fire] disabled for mission: "+ex.Message);}
        }
    }
    public sealed class CloseRangeRapidAI:MissionLogic {
        public override void OnAgentBuild(Agent a,Banner b) {
            base.OnAgentBuild(a,b);
            if(GameNetwork.IsMultiplayer||a==null||!a.IsHuman||!a.IsAIControlled||MBRandom.RandomFloat>=0.25f)return;
            try{
                bool has=false;
                for(int i=0;i<4;i++){var w=a.Equipment[(EquipmentIndex)i];if(!w.IsEmpty&&FireControl.WeaponKind(w.Item,w.CurrentUsageItem)>0){has=true;break;}}
                if(!has)return;
                a.AddComponent(new RapidAIComponent(a));
                a.SetHasOnAiInputSetCallback(true);
            }catch(Exception ex){Debug.Print("[SC Rapid AI] attachment skipped: "+ex.Message);}
        }
    }
    internal sealed class RapidAIComponent:AgentComponent {
        readonly FireControl.Cadence cadence=new FireControl.Cadence();
        bool failed;
        internal RapidAIComponent(Agent a):base(a){}
        public override void OnAIInputSet(ref Agent.EventControlFlag eventFlag,ref Agent.MovementControlFlag movementFlag,ref Vec2 inputVector) {
            if(failed)return;
            try{
                var m=Mission.Current;
                if(m==null||m.Mode!=MissionMode.Battle||!Agent.IsAIControlled||!Agent.IsActive()||!Agent.CombatActionsEnabled){cadence.Stop();return;}
                var target=Agent.GetTargetAgent();
                if(target==null||!target.IsActive()||(target.Position-Agent.Position).LengthSquared>900f){cadence.Stop();return;}
                bool held=(movementFlag&FireControl.Attack)!=0;
                if(!held){cadence.Stop();return;}
                if(cadence.Release(Agent,m.CurrentTime,true))movementFlag&=~FireControl.Attack;
            }catch(Exception){failed=true;}
        }
    }
}