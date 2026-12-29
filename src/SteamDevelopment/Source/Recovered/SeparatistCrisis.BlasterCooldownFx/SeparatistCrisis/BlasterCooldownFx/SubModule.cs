using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BlasterCooldownFx;

public sealed class SubModule : MBSubModuleBase
{
	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		base.OnMissionBehaviorInitialize(mission);
		mission?.AddMissionBehavior(new BlasterCooldownSoundOnly());
		BlasterScorch.Attach(mission);
	}
}
