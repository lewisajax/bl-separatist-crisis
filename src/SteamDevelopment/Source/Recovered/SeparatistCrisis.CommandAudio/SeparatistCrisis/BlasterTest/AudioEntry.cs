using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BlasterTest;

public sealed class AudioEntry : MBSubModuleBase
{
	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		base.OnMissionBehaviorInitialize(mission);
		if (mission.GetMissionBehavior<BlasterSoundLogic>() == null)
		{
			mission.AddMissionBehavior(new BlasterSoundLogic());
		}
	}
}
