using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Takeover;

public sealed class Enable : MissionLogic
{
	public override void AfterStart()
	{
		base.AfterStart();
		MissionState current = MissionState.Current;
		if (current != null && current.CurrentMission == Mission && ((current.MissionName == "Battle" && Mission.IsFieldBattle) || current.MissionName == "SCBattle" || current.MissionName == "SCCustomBattle"))
		{
			Mission.SetPlayerCanTakeControlOfAnotherAgentWhenDead();
		}
	}
}
