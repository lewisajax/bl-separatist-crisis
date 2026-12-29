using TaleWorlds.MountAndBlade;
namespace SeparatistCrisis.Takeover {
 public sealed class Entry:MBSubModuleBase {
  public override void OnMissionBehaviorInitialize(Mission m){
   base.OnMissionBehaviorInitialize(m);
   m.AddMissionBehavior(new Enable());
  }
 }
 public sealed class Enable:MissionLogic {
  public override void AfterStart(){
   base.AfterStart();
   var state=MissionState.Current;
   if(state!=null && state.CurrentMission==Mission && ((state.MissionName=="Battle" && Mission.IsFieldBattle) || state.MissionName=="SCBattle" || state.MissionName=="SCCustomBattle"))
    Mission.SetPlayerCanTakeControlOfAnotherAgentWhenDead();
  }
 }
}

