using TaleWorlds.MountAndBlade;
using System.IO;
namespace SWTC.Sound {
 public sealed class FlightEntry : MBSubModuleBase {
  protected override void OnSubModuleLoad(){base.OnSubModuleLoad();try{Packs.Init();}catch(System.Exception e){Packs.Error(e);}GauntletThumbnail.Init(); try { var h=new HarmonyLib.Harmony("sc.v16.jetpack.aviation"); h.Patch(HarmonyLib.AccessTools.Method(typeof(AgentDrivenProperties),"UpdateDrivenProperties"),postfix:new HarmonyLib.HarmonyMethod(typeof(FlightEntry),nameof(AirAim))); }catch(System.Exception error){Packs.Error(error);}}
  public static void AirAim(AgentDrivenProperties __instance, Agent agent){JetpackBehavior.ApplyAirAim(agent,__instance);} protected override void OnGameStart(TaleWorlds.Core.Game game,TaleWorlds.Core.IGameStarter starter){
   base.OnGameStart(game,starter);
   Packs.Save=null;
   if(starter is TaleWorlds.CampaignSystem.CampaignGameStarter cs){Packs.Save=new AccessoryCampaign();cs.AddBehavior(Packs.Save);}
  }
  public override void OnMissionBehaviorInitialize(Mission mission) {
   if (mission == null || Swtc.InEditor() || mission.GetMissionBehavior<JetpackBehavior>() != null) return;
   var feature = new Feature("Flight", Path.Combine(Swtc.ModuleDir,"sc_flight.log"));
   try {
    var settings = Swtc.ReadSettings("sw_jetpack.txt");
    if (settings != null && settings.B("enabled",false))
     mission.AddMissionBehavior(new JetpackBehavior(feature,settings));
   } catch(System.Exception error) { feature.Fail("Flight registration",error); }
  }
 }
}

