using System;
using System.Linq;
using System.IO;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Engine;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.MountAndBlade;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using SandBox.ViewModelCollection.MapSiege;
using SeparatistCrisis.Map.ViewModels;
using SeparatistCrisis.PartyVisuals;

namespace SCRegionalClones {
 internal static class SiegeRepair {
  static void Log(string message) {try {var dir=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SeparatistCrisis");Directory.CreateDirectory(dir);File.AppendAllText(System.IO.Path.Combine(dir,"siege-repair.log"),DateTime.UtcNow.ToString("O")+" "+message+Environment.NewLine);}catch{}}
  static void Patch(Harmony h, System.Reflection.MethodBase m,string name,bool prefix=false) {
   if(m==null){Log("Missing hook "+name);return;}
   try {var method=new HarmonyMethod(typeof(SiegeRepair),name);if(prefix)h.Patch(m,prefix:method);else h.Patch(m,postfix:method);Log("Installed "+name);}catch(Exception e){Log(name+": "+e);}
  }
  static bool uiPatched,layoutPatched; static int ticks; static Harmony owner;
  internal static void EnsureUIHooks() {
   if(owner==null||(uiPatched&&layoutPatched)||++ticks%90!=1)return;
   if(!uiPatched){var t=AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.Siege.MapSiegePOIBrushWidget");if(t!=null){Patch(owner,AccessTools.Method(t,"OnUpdate"),nameof(EnableSlot));uiPatched=true;}}
   if(!layoutPatched){var t=AccessTools.TypeByName("SCSiegeDefence.OrbitMarkers");if(t!=null){Patch(owner,AccessTools.Method(t,"Layout"),nameof(OutsidePlanet));layoutPatched=true;}}
  }
  internal static void Install(Harmony h) { owner=h;
   Patch(h,AccessTools.Method(typeof(BattleObserverMissionLogic),"OnAgentRemoved"),nameof(ObserveRemoval),true);
   Patch(h,AccessTools.Constructor(typeof(SCMapSiegeVM),new[]{typeof(Camera),typeof(MatrixFrame[]),typeof(MatrixFrame[]),typeof(MatrixFrame[]),typeof(MatrixFrame[]),typeof(MatrixFrame[])}),nameof(AddMeleeSlots));
   EnsureUIHooks();
   Patch(h,AccessTools.Method(typeof(DefaultTeamDeploymentPlan),"MakeDeploymentPlan"),nameof(InspectDeployment),true);
   Patch(h,AccessTools.Method(typeof(SCMobilePartyVisual),"AddTentEntityForParty"),nameof(MoveTent));

  }
  static Mission auditedMission;
  public static void InspectDeployment() {
   try {
    var m=Mission.Current;if(m==null||!m.IsSiegeBattle||auditedMission==m)return;auditedMission=m;
    var scene=m.Scene;
    Log("Deployment audit: navmesh faces="+scene.GetNavMeshFaceCount());
    foreach(var side in new[]{"attacker","defender"}) {
     foreach(var kind in new[]{"infantry","archer","cavalry","horsearcher"}) {
      var tag=side+"_"+kind;var e=scene.FindEntityWithTag(tag);
      if(e==null){Log("Missing spawn tag "+tag);continue;}
      var pos=e.GlobalPosition;var wp=new WorldPosition(scene,pos);
      Log("Spawn "+tag+" position="+pos+" nav="+wp.GetNavMesh()+" nearest="+wp.GetNearestNavMesh());
     }
    }
    foreach(var side in new[]{BattleSideEnum.Attacker,BattleSideEnum.Defender}) {
     var bounds=MBSceneUtilities.GetDeploymentBoundaries(side);
     Log("Deployment "+side+" boundary count="+bounds.Count+" vertices="+string.Join(",",bounds.Select(b=>b.boundaryPoints.Count)));
    }
   } catch(Exception e){Log("Deployment audit error "+e);}
  }
  static bool Valid(Agent a) {return a!=null&&a.Team!=null&&a.Team!=Team.Invalid&&(a.Team.Side==BattleSideEnum.Attacker||a.Team.Side==BattleSideEnum.Defender)&&a.Origin!=null&&a.Origin.BattleCombatant!=null&&a.Character!=null;}
  public static bool ObserveRemoval(BattleObserverMissionLogic __instance,Agent affectedAgent,ref Agent affectorAgent,AgentState agentState) {

   if(affectedAgent==null){Log("Skipped null victim callback");return false;}
   if(!affectedAgent.IsHuman||affectedAgent.Team==Team.Invalid)return true;
   if(__instance.BattleObserver==null||!Valid(affectedAgent)){Log("Battle unrecordable casualty: observer="+(__instance.BattleObserver!=null)+" team="+(affectedAgent.Team!=null)+" origin="+(affectedAgent.Origin!=null));return false;}
   if(affectorAgent!=null&&affectorAgent.IsHuman&&!Valid(affectorAgent)){Log("Battle casualty: invalid killer cleared, victim retained");affectorAgent=null;}
   return true;
  }
  public static void AddMeleeSlots(SCMapSiegeVM __instance,Camera mapCamera,MatrixFrame[] batteringRamFrames,MatrixFrame[] towerSiegeEngineFrames) {
   try {
    var siege=PlayerSiege.PlayerSiegeEvent;if(siege==null)return;
    var available=siege.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedMeleeSiegeEngines;
    var select=(Action<MapSiegePOIVM>)Delegate.CreateDelegate(typeof(Action<MapSiegePOIVM>),__instance,AccessTools.Method(typeof(SCMapSiegeVM),"OnPOISelection"));
    int ramCount=batteringRamFrames?.Length??0, towerCount=towerSiegeEngineFrames?.Length??0;
    for(int i=0;i<ramCount&&i<available.Length;i++)if(!__instance.PointsOfInterest.Any(x=>x.Type==MapSiegePOIVM.POIType.AttackerRamSiegeMachine&&x.MachineIndex==i))__instance.PointsOfInterest.Add(new MapSiegePOIVM(MapSiegePOIVM.POIType.AttackerRamSiegeMachine,batteringRamFrames[i],mapCamera,i,select));
    for(int i=0;i<towerCount&&ramCount+i<available.Length;i++)if(!__instance.PointsOfInterest.Any(x=>x.Type==MapSiegePOIVM.POIType.AttackerTowerSiegeMachine&&x.MachineIndex==ramCount+i))__instance.PointsOfInterest.Add(new MapSiegePOIVM(MapSiegePOIVM.POIType.AttackerTowerSiegeMachine,towerSiegeEngineFrames[i],mapCamera,ramCount+i,select));
    __instance.RefreshValues();Log("Melee slots restored: ramFrames="+ramCount+" towerFrames="+towerCount+" capacity="+available.Length);
   }catch(Exception e){Log("Melee slots: "+e);}
  }
  public static void EnableSlot(Widget __instance) {
   var t=__instance.GetType();var p=AccessTools.Property(t,"IsPlayerSidePOI");var v=AccessTools.Property(t,"IsInVisibleRange");
   var siege=PlayerSiege.PlayerSiegeEvent;
   if(siege!=null&&p!=null&&v!=null&&(bool)p.GetValue(__instance)&&(bool)v.GetValue(__instance)&&(PlayerSiege.PlayerSide==BattleSideEnum.Defender||siege.BesiegerCamp.IsPreparationComplete))__instance.IsEnabled=true;
  }
  public static void OutsidePlanet(Vec2 center,float rx,float ry,Vec2 fleet,float width,float height,int walls,int defenders,int attackers,ref Vec2[] __result) {
   if(__result==null||attackers<=0||rx<=0||ry<=0)return;
   float scale=Math.Max(.5f,Math.Min(width/1920f,height/1080f));
   Vec2 delta=fleet-center;if(delta.LengthSquared<16f)delta=new Vec2(0,1);delta.Normalize();
   bool horizontal=Math.Abs(delta.x)>=Math.Abs(delta.y);
   float margin=65f*scale;
   // Native ordering: ram, tower, ranged. Keep two separate short formations rather than a seven-icon stack.
   int melee=Math.Max(0,Math.Min(attackers,PlayerSiege.PlayerSiegeEvent?.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedMeleeSiegeEngines.Length??0));
   if(attackers<=4)melee=0;
   int ranged=attackers-melee;
   for(int i=0;i<attackers;i++){
    bool isMelee=i<melee;int index=isMelee?i:i-melee;int count=isMelee?melee:ranged;
    int row=isMelee||melee==0?0:1;
    if(horizontal){
     float sign=delta.x>=0?1:-1;
     float x=center.x+sign*(rx+margin+row*150f*scale);
     if(sign<0)x-=80f*scale;
     float gap=76f*scale;
     float y=Math.Max(60f*scale,Math.Min(height-100f*scale-(count-1)*gap,center.y-(count-1)*gap*.5f))+index*gap;
     __result[walls+defenders+i]=new Vec2(x,y);
    }else{
     float sign=delta.y>=0?1:-1;
     float y=center.y+sign*(ry+margin+row*85f*scale);
     if(sign<0)y-=35f*scale;
     float gap=140f*scale;
     float x=Math.Max(55f*scale,Math.Min(width-130f*scale-(count-1)*gap,center.x-(count-1)*gap*.5f))+index*gap;
     __result[walls+defenders+i]=new Vec2(x,y);
    }
   }
  }
  public static void MoveTent(GameEntity strategicEntity,PartyBase party) {
   try{
    var siege=PlayerSiege.PlayerSiegeEvent;if(siege==null||party==null||party.MobileParty!=MobileParty.MainParty||PlayerSiege.PlayerSide!=BattleSideEnum.Attacker)return;
    var tent=strategicEntity.GetChildren().LastOrDefault();if(tent==null)return;
    var pos=party.MobileParty.Position.ToVec2();var planet=siege.BesiegedSettlement.Position.ToVec2();
    var d=pos-planet;if(d.LengthSquared<.001f)return;d.Normalize();
    var frame=tent.GetGlobalFrame();frame.origin+=new Vec3(d.x,d.y,0)*1.8f;tent.SetGlobalFrame(in frame,false);
   }catch(Exception e){Log("Tent offset: "+e);}
  }
 }
}