using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCRapidFire;

public sealed class Entry : MBSubModuleBase
{
	private static bool installed;

	private static bool audioMapped;

	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		try
		{
			Hud.Install();
		}
		catch (Exception ex)
		{
			Debug.Print("[SC HUD] " + ex.Message);
		}
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected Obj, but got Unknown
		base.OnMissionBehaviorInitialize(mission);
		FireControl.Reset(mission);
		if (!GameNetwork.IsMultiplayer)
		{
			mission.AddMissionBehavior(new CloseRangeRapidAI());
		}
		if (!audioMapped)
		{
			try
			{
				Type type = AccessTools.TypeByName("SWScopedReticle.DonorAudio");
				if (type != null && AccessTools.Field(type, "families")?.GetValue(null) is Dictionary<string, string> dictionary)
				{
					foreach (KeyValuePair<string, string> item in new Dictionary<string, string>
					{
						{ "mandalorian_heavy_pistol", "bf2_dl44" },
						{ "mandalorian_pistol", "bf2_dl44" },
						{ "model_73_pistol", "bf2_dl44" },
						{ "rg_4d_pistol", "bf2_dl44" },
						{ "swsc_gingy_dc_15a_rifle", "dc15" },
						{ "swsc_gingy_e_5_rifle", "e5" },
						{ "swsc_gingy_ee3_carbine", "ee3" },
						{ "swsc_gingy_bowcaster", "dc15le" }
					})
					{
						if (!dictionary.ContainsKey(item.Key))
						{
							dictionary.Add(item.Key, item.Value);
						}
					}
					audioMapped = true;
					Debug.Print("[SC Audio] added shared pistol and compat blaster sound family mappings.");
				}
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Audio] pistol mapping: " + ex.Message);
			}
		}
		if (installed)
		{
			return;
		}
		try
		{
			Type type2 = AccessTools.TypeByName("TaleWorlds.MountAndBlade.View.MissionViews.MissionMainAgentController") ?? Type.GetType("TaleWorlds.MountAndBlade.View.MissionViews.MissionMainAgentController, TaleWorlds.MountAndBlade.View");
			MethodInfo methodInfo = ((type2 == null) ? null : AccessTools.Method(type2, "ControlTick", (Type[])null, (Type[])null));
			if (methodInfo == null)
			{
				throw new InvalidOperationException("ControlTick unavailable");
			}
			new Harmony("separatistcrisis.rapidfire.v1").Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(FireControl), "AfterControlTick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			installed = true;
		}
		catch (Exception ex2)
		{
			Debug.Print("[SC Rapid Fire] " + ex2.Message);
		}
	}
}
