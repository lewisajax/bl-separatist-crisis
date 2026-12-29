using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TaleWorlds.MountAndBlade;

namespace SCCloneTiming;

public sealed class Timing : MissionLogic
{
	private static readonly HashSet<string> names = new HashSet<string>(new string[133]
	{
		"act_swsc_blaster_test_idle", "act_swsc_dh447_blaster_test_idle", "act_swsc_dh447_test_lower", "act_swsc_dh447_test_ready", "act_swsc_dh447_test_ready_continue", "act_swsc_dh447_test_release", "act_swsc_dh447_test_reload", "act_swsc_dh447_test_reload_continue", "act_swsc_dh447_test_run_idle", "act_swsc_dh447_test_walk_idle",
		"act_swsc_ee3_blaster_test_idle", "act_swsc_ee3_test_lower", "act_swsc_ee3_test_ready", "act_swsc_ee3_test_ready_continue", "act_swsc_ee3_test_release", "act_swsc_ee3_test_reload", "act_swsc_ee3_test_reload_continue", "act_swsc_ee3_test_run_idle", "act_swsc_ee3_test_walk_idle", "act_swsc_ee4_blaster_test_idle",
		"act_swsc_ee4_test_lower", "act_swsc_ee4_test_ready", "act_swsc_ee4_test_ready_continue", "act_swsc_ee4_test_release", "act_swsc_ee4_test_reload", "act_swsc_ee4_test_reload_continue", "act_swsc_ee4_test_run_idle", "act_swsc_ee4_test_walk_idle", "act_swsc_il25x_blaster_test_idle", "act_swsc_il25x_test_lower",
		"act_swsc_il25x_test_ready", "act_swsc_il25x_test_ready_continue", "act_swsc_il25x_test_release", "act_swsc_il25x_test_reload", "act_swsc_il25x_test_reload_continue", "act_swsc_il25x_test_run_idle", "act_swsc_il25x_test_walk_idle", "act_swsc_paladin_blaster_test_idle", "act_swsc_paladin_test_lower", "act_swsc_paladin_test_ready",
		"act_swsc_paladin_test_ready_continue", "act_swsc_paladin_test_release", "act_swsc_paladin_test_reload", "act_swsc_paladin_test_reload_continue", "act_swsc_paladin_test_run_idle", "act_swsc_paladin_test_walk_idle", "act_swsc_shadow_blaster_test_idle", "act_swsc_shadow_test_lower", "act_swsc_shadow_test_ready", "act_swsc_shadow_test_ready_continue",
		"act_swsc_shadow_test_release", "act_swsc_shadow_test_reload", "act_swsc_shadow_test_reload_continue", "act_swsc_shadow_test_run_idle", "act_swsc_shadow_test_walk_idle", "act_swsc_shared_rifle_blaster_test_idle", "act_swsc_shared_rifle_test_lower", "act_swsc_shared_rifle_test_ready", "act_swsc_shared_rifle_test_ready_continue", "act_swsc_shared_rifle_test_release",
		"act_swsc_shared_rifle_test_reload", "act_swsc_shared_rifle_test_reload_continue", "act_swsc_shared_rifle_test_run_idle", "act_swsc_shared_rifle_test_walk_idle", "act_swsc_stun_blaster_test_idle", "act_swsc_stun_test_lower", "act_swsc_stun_test_ready", "act_swsc_stun_test_ready_continue", "act_swsc_stun_test_release", "act_swsc_stun_test_reload",
		"act_swsc_stun_test_reload_continue", "act_swsc_stun_test_run_idle", "act_swsc_stun_test_walk_idle", "act_swsc_test_lower", "act_swsc_test_ready", "act_swsc_test_ready_continue", "act_swsc_test_release", "act_swsc_test_reload", "act_swsc_test_reload_continue", "act_swsc_test_run_idle",
		"act_swsc_test_walk_idle", "act_swsc_tripo_dl18_pistol_idle", "act_swsc_tripo_dl18_pistol_ready", "act_swsc_tripo_dl18_pistol_ready_continue", "act_swsc_tripo_dl18_pistol_release_native_650", "act_swsc_tripo_dl18_pistol_reload", "act_swsc_tripo_dl18_pistol_reload_continue", "act_swsc_tripo_geonosian_sonic_idle", "act_swsc_tripo_geonosian_sonic_ready", "act_swsc_tripo_geonosian_sonic_ready_continue",
		"act_swsc_tripo_geonosian_sonic_reload", "act_swsc_tripo_lj50_concussion_rifle_idle", "act_swsc_tripo_lj50_concussion_rifle_ready", "act_swsc_tripo_lj50_concussion_rifle_ready_continue", "act_swsc_tripo_lj50_concussion_rifle_release_native_650", "act_swsc_tripo_lj50_concussion_rifle_reload", "act_swsc_tripo_lj50_concussion_rifle_reload_continue", "act_swsc_tripo_mon_calamari_spear_a_idle", "act_swsc_tripo_mon_calamari_spear_a_ready", "act_swsc_tripo_mon_calamari_spear_a_ready_continue",
		"act_swsc_tripo_mon_calamari_spear_a_release_native_650", "act_swsc_tripo_mon_calamari_spear_a_reload", "act_swsc_tripo_mon_calamari_spear_a_reload_continue", "act_swsc_tripo_q2_pistol_idle", "act_swsc_tripo_q2_pistol_ready", "act_swsc_tripo_q2_pistol_ready_continue", "act_swsc_tripo_q2_pistol_release_native_650", "act_swsc_tripo_q2_pistol_reload", "act_swsc_tripo_q2_pistol_reload_continue", "act_swsc_tripo_quarren_spear_a_idle",
		"act_swsc_tripo_quarren_spear_a_ready", "act_swsc_tripo_quarren_spear_a_ready_continue", "act_swsc_tripo_quarren_spear_a_release_native_650", "act_swsc_tripo_quarren_spear_a_reload", "act_swsc_tripo_quarren_spear_a_reload_continue", "act_swsc_tripo_relby_k23_pistol_idle", "act_swsc_tripo_relby_k23_pistol_ready", "act_swsc_tripo_relby_k23_pistol_ready_continue", "act_swsc_tripo_relby_k23_pistol_release_native_650", "act_swsc_tripo_relby_k23_pistol_reload",
		"act_swsc_tripo_relby_k23_pistol_reload_continue", "act_swsc_tripo_sci_fi_rifle_idle", "act_swsc_tripo_sci_fi_rifle_ready", "act_swsc_tripo_sci_fi_rifle_ready_continue", "act_swsc_tripo_sci_fi_rifle_release_native_650", "act_swsc_tripo_sci_fi_rifle_reload", "act_swsc_tripo_sci_fi_rifle_reload_continue", "act_swsc_tripo_worn_galactic_pistol_idle", "act_swsc_tripo_worn_galactic_pistol_ready", "act_swsc_tripo_worn_galactic_pistol_ready_continue",
		"act_swsc_tripo_worn_galactic_pistol_release_native_650", "act_swsc_tripo_worn_galactic_pistol_reload", "act_swsc_tripo_worn_galactic_pistol_reload_continue"
	});

	private readonly Dictionary<int, string> cache = new Dictionary<int, string>();

	private readonly Dictionary<int, string> previous = new Dictionary<int, string>();

	private readonly List<string> lines = new List<string>();

	private float clock;

	private float flush;

	private int count;

	private bool started;

	private readonly string path = Path.Combine(Path.GetTempPath(), "SW_CloneTiming.log");

	public override void OnMissionTick(float dt)
	{
		if (dt <= 0f)
		{
			return;
		}
		if (!started)
		{
			started = true;
			lines.Add(DateTime.UtcNow.ToString("o") + " mission start, rate=0.5");
		}
		clock += dt;
		try
		{
			foreach (Agent agent in Mission.Agents)
			{
				if (!agent.IsActive() || !agent.IsHuman || agent.Character == null || (agent.Character.StringId ?? "").IndexOf("droideka", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					continue;
				}
				for (int i = 0; i < 2; i++)
				{
					ActionIndexCache currentAction = agent.GetCurrentAction(i);
					int index = currentAction.Index;
					if (index < 0)
					{
						continue;
					}
					if (!cache.TryGetValue(index, out var value))
					{
						value = currentAction.GetName();
						cache[index] = value;
					}
					if (!names.Contains(value))
					{
						continue;
					}
					agent.SetCurrentActionSpeed(i, 0.5f);
					if (count < 4000)
					{
						float currentActionProgress = agent.GetCurrentActionProgress(i);
						int key = agent.Index * 2 + i;
						string text = index + "/" + (int)(currentActionProgress * 4f);
						if (!previous.TryGetValue(key, out var value2) || !(value2 == text))
						{
							previous[key] = text;
							lines.Add(string.Format(CultureInfo.InvariantCulture, "{0:F3} {1} {2} ch{3} {4} {5:F3}", clock, agent.Index, agent.Character.StringId, i, value, currentActionProgress));
							count++;
						}
					}
				}
			}
			if (clock >= flush && lines.Count > 0)
			{
				try
				{
					File.AppendAllLines(path, lines);
				}
				catch (Exception)
				{
				}
				lines.Clear();
				flush = clock + 2f;
			}
		}
		catch (Exception ex2)
		{
			if (count++ > 4000)
			{
				return;
			}
			try
			{
				File.AppendAllText(path, ex2.ToString() + Environment.NewLine);
			}
			catch
			{
			}
		}
	}
}
