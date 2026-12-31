using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.CloneTiming
{
	public sealed class Entry : MBSubModuleBase
	{
		public override void OnMissionBehaviorInitialize(Mission mission)
		{
			base.OnMissionBehaviorInitialize(mission);
			ReloadUI.Install();
			mission.AddMissionBehavior(new Timing());
			mission.AddMissionBehavior(new BoltVisual());
		}
	}
}
