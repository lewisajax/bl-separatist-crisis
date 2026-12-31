using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using SeparatistCrisis.BlasterAudio;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.CombatFix
{
	public class Reload : MissionLogic
	{
		private bool was;

		private bool failed;

		private float last = -10f;

		public override void OnMissionTick(float dt)
		{
			Entry.InstallOrderHookInMission();
			if (failed)
			{
				return;
			}
			try
			{
				Agent mainAgent = Mission.MainAgent;
				if (mainAgent == null || !mainAgent.IsActive())
				{
					was = false;
					return;
				}
				bool flag = mainAgent.GetCurrentActionType(1) == Agent.ActionCodeType.Reload || mainAgent.GetCurrentActionType(0) == Agent.ActionCodeType.Reload;
				bool num = flag && !was;
				was = flag;
				if (!num || Mission.CurrentTime - last < 0.7f)
				{
					return;
				}
				ItemObject item = mainAgent.WieldedWeapon.Item;
				if (item == null || DonorAudio.Family(item.StringId) == null)
				{
					return;
				}
				last = Mission.CurrentTime;
				object value = AccessTools.Field(typeof(DirectAudio), "current").GetValue(null);
				DirectWave directWave = ((value == null) ? null : (AccessTools.Field(typeof(DirectAudio), "output").GetValue(value) as DirectWave));
				if (directWave != null && directWave.Ready)
				{
					Dictionary<string, List<float[]>> dictionary = (Dictionary<string, List<float[]>>)AccessTools.Field(typeof(DirectWave), "samples").GetValue(directWave);
					if (!dictionary.ContainsKey("sc_reload"))
					{
						string fullName = Directory.GetParent(System.IO.Path.GetDirectoryName(typeof(Entry).Assembly.Location)).Parent.FullName;
						dictionary.Add("sc_reload", new List<float[]> { DirectWave.ReadPcm(System.IO.Path.Combine(fullName, "ModuleSounds\\hemp_private\\blaster\\sw_dc15a_kit_reload_1.wav")) });
					}
					if (DirectAudio.Route(Mission, "sc_reload", mainAgent.Position, local: true))
					{
						return;
					}
				}
				int eventIdFromString = SoundEvent.GetEventIdFromString("swsc/hemp/blaster_reload");
				if (eventIdFromString >= 0)
				{
					Mission.MakeSound(eventIdFromString, mainAgent.Position, soundCanBePredicted: false, isReliable: true, -1, -1);
				}
			}
			catch (Exception ex)
			{
				failed = true;
				Entry.Log("reload " + ex.Message);
			}
		}
	}
}
