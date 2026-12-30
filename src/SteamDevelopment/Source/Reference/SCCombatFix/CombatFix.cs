using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using SWScopedReticle;
namespace SCCombatFix {
 public class Entry:MBSubModuleBase {
  static readonly Harmony h=new Harmony("sc.combat.v13.corrections");
  internal static void Log(string s){TaleWorlds.Library.Debug.Print("[SC CombatFix] "+s);}
  static void Hook(Type t,string method,string prefix,string postfix){
    try{h.Patch(AccessTools.Method(t,method),prefix==null?null:new HarmonyMethod(typeof(Entry),prefix),postfix==null?null:new HarmonyMethod(typeof(Entry),postfix)); Log(method+" ready");}
    catch(Exception e){Log(method+" "+e.Message);}
  }
  protected override void OnSubModuleLoad(){
   base.OnSubModuleLoad();
   if(typeof(Entry).Assembly.Location.IndexOf("wEditor",StringComparison.OrdinalIgnoreCase)>=0)return;
   Install();
  }
  [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
  static void Install(){
   Hook(typeof(DefaultCharacterStatsModel),"get_MaxCharacterTier",null,"MaxTierPostfix");
   Hook(typeof(DefaultPartyTroopUpgradeModel),"GetXpCostForUpgrade",null,"Price");
   Hook(typeof(OrderController),"SetOrder","Capture","Charge");
   Hook(typeof(DirectWave),"Enqueue","Boost",null);
   try{
    var families=(Dictionary<string,string>)AccessTools.Field(typeof(DonorAudio),"families").GetValue(null);
    families["swsc_b2_wrist_blaster"]="e5";
    families["ee_3_carbine"]="ee3";
    families["swsc_sci_fi_blaster_rifle"]="ee3";
    foreach(string id in new[]{"swsc_b2_wrist_blaster","ee_3_carbine"}){
      ((HashSet<string>)AccessTools.Field(typeof(Blasters),"ids").GetValue(null)).Add(id);
      var field=AccessTools.Field(AccessTools.TypeByName("SCNotableNames.MuzzlePatch"),"Blasters");
      if(field!=null)((HashSet<string>)field.GetValue(null)).Add(id);
    }
    Log("B2 and E-10 registered");
   }catch(Exception e){Log(e.Message);}
  }
  public override void OnMissionBehaviorInitialize(Mission m){
   base.OnMissionBehaviorInitialize(m);
   if(typeof(Entry).Assembly.Location.IndexOf("wEditor",StringComparison.OrdinalIgnoreCase)<0 && !GameNetwork.IsMultiplayer && m.GetMissionBehavior<Reload>()==null)m.AddMissionBehavior(new Reload());
  }
  static void MaxTierPostfix(ref int __result){ __result=8; }
  static void Price(CharacterObject __1,CharacterObject __2,ref int __result){
   if(__result!=0||__1==null||__2==null)return;
   if(__1.StringId=="separatist_b1_heavy_battle_droid" && __2.StringId=="swsc_b2_damaged")__result=900;
   if(__1.StringId=="swsc_b2_damaged" && __2.StringId=="swsc_b2_standard")__result=1300;
  }
  static void Boost(string __0,ref float __1,bool __2){
   if(!__2 && __0!="droideka")__1=Math.Min(0.94f,__1*1.50f);
  }
  static void Capture(OrderController __instance, OrderType __0, out Formation[] __state){
   __state=null;
   var m=Mission.Current;
   if(__0!=OrderType.Charge||m==null||GameNetwork.IsMultiplayer||m.Mode!=MissionMode.Battle||m.IsSiegeBattle||m.PlayerTeam==null||m.PlayerTeam.PlayerOrderController!=__instance||__instance.SelectedFormations.Count<2)return;
   __state=__instance.SelectedFormations.Where(f=>f.CountOfUnits>0 && f.Team==m.PlayerTeam && __instance.IsFormationSelectable(f)).ToArray();
  }
  static void Charge(OrderController __instance, Formation[] __state){
   if(__state==null)return;
   int fixedCount=0;
   foreach(var f in __state){
    if(f.CountOfUnits==0||!__instance.IsFormationSelectable(f))continue;
    if(f.IsAIControlled && f.PlayerOwner==Mission.Current.MainAgent)f.SetControlledByAI(false);
    if(f.GetReadonlyMovementOrderReference().OrderType!=OrderType.Charge){
      f.SetMovementOrder(MovementOrder.MovementOrderCharge);fixedCount++;
    }
   }
   Log("group charge selected="+__state.Length+" restored="+fixedCount);
  }
 }
 public class Reload:MissionLogic{
  bool was,failed; float last=-10;
  public override void OnMissionTick(float dt){
   if(failed)return;
   try{
    Agent a=Mission.MainAgent;
    if(a==null||!a.IsActive()){was=false;return;}
    bool now=a.GetCurrentActionType(1)==Agent.ActionCodeType.Reload || a.GetCurrentActionType(0)==Agent.ActionCodeType.Reload;
    bool start=now&&!was;was=now;
    if(!start||Mission.CurrentTime-last<0.7f)return;
    var item=a.WieldedWeapon.Item;
    if(item==null||DonorAudio.Family(item.StringId)==null)return;
    last=Mission.CurrentTime;
    var current=AccessTools.Field(typeof(DirectAudio),"current").GetValue(null);
    var wave=current==null?null:AccessTools.Field(typeof(DirectAudio),"output").GetValue(current) as DirectWave;
    if(wave!=null && wave.Ready){
     var bank=(Dictionary<string,List<float[]>>)AccessTools.Field(typeof(DirectWave),"samples").GetValue(wave);
     if(!bank.ContainsKey("sc_reload")){
      string root=Directory.GetParent(System.IO.Path.GetDirectoryName(typeof(Entry).Assembly.Location)).Parent.FullName;
      bank.Add("sc_reload",new List<float[]>{DirectWave.ReadPcm(System.IO.Path.Combine(root,@"ModuleSounds\hemp_private\blaster\sw_dc15a_kit_reload_1.wav"))});
     }
     if(DirectAudio.Route(Mission,"sc_reload",a.Position,true))return;
    }
    int id=SoundEvent.GetEventIdFromString("swsc/hemp/blaster_reload");
    if(id>=0)Mission.MakeSound(id,a.Position,false,true,-1,-1);
   }catch(Exception e){failed=true;Entry.Log("reload "+e.Message);}
  }
 }
}