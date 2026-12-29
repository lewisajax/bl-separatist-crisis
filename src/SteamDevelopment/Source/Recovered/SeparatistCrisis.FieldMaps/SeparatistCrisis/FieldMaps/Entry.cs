using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.FieldMaps;

public sealed class Entry : MBSubModuleBase
{
	private static readonly string[] pool = new string[6] { "Alderaan_battlemap_04", "Alderaan_battlemap_06", "geonosis_battlemap_01a", "geonosis_battlemap_11a", "Scarif_battlemap_02", "Scarif_battlemap_03" };

	private static readonly Random rng = new Random();

	private static int left;

	private static object? last;

	private static string? chosen;

	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		try
		{
			Install();
		}
		catch (Exception ex)
		{
			Debug.Print("[SC FieldMaps] Vanilla fallback " + ex.Message);
		}
	}

	public static void Install()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		new Harmony("sc.fieldmaps.village").Patch((MethodBase)AccessTools.Method(typeof(CampaignMission), "OpenBattleMission", new Type[3]
		{
			typeof(string),
			typeof(bool),
			typeof(string)
		}, (Type[])null), new HarmonyMethod(typeof(Entry), "Raid", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		new Harmony("sc.fieldmaps.rotation").Patch((MethodBase)AccessTools.Method(typeof(DefaultSceneModel), "GetBattleSceneForMapPatch", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "After", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
	}

	private static void Raid(ref string __0, string __2)
	{
		if (!(__2 != "land_raid"))
		{
			if (__0 == "sc_village_desert_01")
			{
				__0 = "sc_battle_desert_village_01";
			}
			else if (__0 == "sc_village_swamp_01")
			{
				__0 = "sc_battle_swamp_village_01";
			}
		}
	}

	public static string Pick(object battle)
	{
		if (last == battle && chosen != null)
		{
			return chosen;
		}
		if (left == 0)
		{
			left = pool.Length;
			for (int num = left - 1; num > 0; num--)
			{
				int num2 = rng.Next(num + 1);
				string text = pool[num2];
				pool[num2] = pool[num];
				pool[num] = text;
			}
			if (pool[left - 1] == chosen)
			{
				pool[left - 1] = pool[0];
				pool[0] = chosen;
			}
		}
		last = battle;
		return chosen = pool[--left];
	}

	private static void After(bool __1, ref string __result)
	{
		if (__1 || string.IsNullOrEmpty(__result) || !__result.StartsWith("battle_terrain_", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		try
		{
			MapEvent playerMapEvent = MapEvent.PlayerMapEvent;
			if (playerMapEvent != null && playerMapEvent.IsFieldBattle)
			{
				__result = Pick(playerMapEvent);
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC FieldMaps] Fallback " + ex.Message);
		}
	}
}
