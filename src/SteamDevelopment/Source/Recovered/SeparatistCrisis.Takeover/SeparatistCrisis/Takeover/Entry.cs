using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Takeover;

public sealed class Entry : MBSubModuleBase
{
	public override void OnMissionBehaviorInitialize(Mission m)
	{
		base.OnMissionBehaviorInitialize(m);
		m.AddMissionBehavior(new Enable());
	}
}
