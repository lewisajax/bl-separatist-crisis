using TaleWorlds.MountAndBlade;

namespace SCJediGuard;

public sealed class Entry : MBSubModuleBase
{
	public override void OnMissionBehaviorInitialize(Mission m)
	{
		base.OnMissionBehaviorInitialize(m);
		if (!GameNetwork.IsMultiplayer)
		{
			m.AddMissionBehavior(new Guard());
		}
	}
}
