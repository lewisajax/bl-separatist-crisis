using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD;

namespace SeparatistCrisis.CloneTiming
{
	internal static class ReloadUI
	{
		private static bool installed;

		private static bool forced;

		private static int errors;

		private static int shows;

		private static void Log(string s)
		{
			try
			{
				File.AppendAllText(Path.Combine(Path.GetTempPath(), "SW_Pose6.log"), string.Concat(DateTime.UtcNow, " ", s, Environment.NewLine));
			}
			catch
			{
			}
		}

		internal static void Install()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected Obj, but got Unknown
			if (installed)
			{
				return;
			}
			try
			{
				Type type = AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Mission.MissionGauntletCrosshair");
				MethodInfo methodInfo = AccessTools.Method(type, "OnMissionScreenTick", (Type[])null, (Type[])null);
				new Harmony("swsc.pose6.reload").Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(ReloadUI), "After", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				installed = true;
				Log("native reload HUD connected");
			}
			catch (Exception ex)
			{
				Log(ex.ToString());
			}
		}

		private static void After(CrosshairVM ____dataSource)
		{
			if (____dataSource == null || errors >= 3)
			{
				return;
			}
			try
			{
				Agent agent = ((Mission.Current == null) ? null : Mission.Current.MainAgent);
				float num = -1f;
				if (agent != null && agent.IsActive() && agent.WieldedWeapon.Item != null && agent.WieldedWeapon.Item.StringId.StartsWith("swsc_", StringComparison.Ordinal))
				{
					for (int num2 = 1; num2 >= 0; num2--)
					{
						ActionIndexCache currentAction = agent.GetCurrentAction(num2);
						if (currentAction.Index >= 0)
						{
							string text = currentAction.GetName() ?? "";
							if ((text.StartsWith("act_swsc_") && (text.EndsWith("_reload") || text.EndsWith("_reload_continue"))) || text.StartsWith("act_reload_blaster"))
							{
								num = Math.Max(0f, Math.Min(1f, agent.GetCurrentActionProgress(num2)));
								num = ((!text.Contains("continue")) ? (num * 0.95f) : (0.95f + 0.05f * num));
								break;
							}
						}
					}
				}
				if (num < 0f)
				{
					if (forced)
					{
						____dataSource.IsReloadPhasesVisible = false;
						forced = false;
					}
					return;
				}
				if (____dataSource.ReloadPhases.Count != 1)
				{
					____dataSource.ReloadPhases.Clear();
					____dataSource.ReloadPhases.Add(new ReloadPhaseItemVM(num, 1f));
				}
				else
				{
					____dataSource.ReloadPhases[0].Update(num, 1f);
				}
				if (!forced && shows++ < 5)
				{
					Log("reload indicator shown");
				}
				____dataSource.IsVisible = true;
				____dataSource.IsReloadPhasesVisible = true;
				forced = true;
			}
			catch (Exception ex)
			{
				errors++;
				Log(ex.ToString());
			}
		}
	}
}
