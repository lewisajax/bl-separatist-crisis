using TaleWorlds.MountAndBlade;

namespace SWDroideka;

public class SubModule : MBSubModuleBase
{
	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		base.OnMissionBehaviorInitialize(mission);
		DroidekaFeature.AddTo(mission);
	}
}
