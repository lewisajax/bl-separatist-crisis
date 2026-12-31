using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BlasterAudio
{
	public sealed class Entry : MBSubModuleBase
	{
		public override void OnMissionBehaviorInitialize(Mission m)
		{
			base.OnMissionBehaviorInitialize(m);
			m.AddMissionBehavior(new Reticle());
			m.AddMissionBehavior(new EngineAudio());
			m.AddMissionBehavior(new DirectAudio());
		}
	}
}
