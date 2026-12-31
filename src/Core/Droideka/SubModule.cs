using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Droideka
{
	public class SubModule : MBSubModuleBase
	{
		public override void OnMissionBehaviorInitialize(Mission mission)
		{
			base.OnMissionBehaviorInitialize(mission);
			DroidekaFeature.AddTo(mission);
		}
	}
}
