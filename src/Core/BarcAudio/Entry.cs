using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BarcAudio
{
	public sealed class Entry : MBSubModuleBase
	{
		public override void OnMissionBehaviorInitialize(Mission m)
		{
			base.OnMissionBehaviorInitialize(m);
			MissionBehavior missionBehavior = null;
			foreach (MissionBehavior missionBehavior2 in m.MissionBehaviors)
			{
				if (missionBehavior2.GetType().FullName == "SeparatistCrisis.BlasterAudio.EngineAudio")
				{
					missionBehavior = missionBehavior2;
				}
			}
			if (missionBehavior != null)
			{
				m.RemoveMissionBehavior(missionBehavior);
				m.AddMissionBehavior(new Engines());
				Debug.Print("[SC BARC] Event tracking enabled");
			}
		}
	}
}
