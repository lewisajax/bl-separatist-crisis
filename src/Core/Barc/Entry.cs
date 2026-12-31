using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Barc
{
	public class Entry : MBSubModuleBase
	{
		public override void OnMissionBehaviorInitialize(Mission mission)
		{
			base.OnMissionBehaviorInitialize(mission);
			mission.AddMissionBehavior(new BarcFormationAndGrip());
		}
	}
}
