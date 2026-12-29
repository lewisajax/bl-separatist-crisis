using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SCRemainingFixes;

public sealed class Entry : MBSubModuleBase
{
	private static readonly HashSet<string> HiddenHuttAliases = new HashSet<string>(new string[80]
	{
		"armed_trader_aserai", "armed_trader_khuzait", "aserai_archer", "aserai_faris", "aserai_footman", "aserai_infantry", "aserai_mameluke_axeman", "aserai_mameluke_cavalry", "aserai_mameluke_guard", "aserai_mameluke_heavy_cavalry",
		"aserai_mameluke_regular", "aserai_mameluke_soldier", "aserai_master_archer", "aserai_militia_archer", "aserai_militia_spearman", "aserai_militia_veteran_archer", "aserai_militia_veteran_spearman", "aserai_recruit", "aserai_skirmisher", "aserai_tribal_horseman",
		"aserai_tribesman", "aserai_vanguard_faris", "aserai_veteran_faris", "aserai_veteran_infantry", "aserai_youth", "beni_zilal_tier_1", "beni_zilal_tier_2", "beni_zilal_tier_3", "caravan_guard_aserai", "caravan_guard_khuzait",
		"caravan_master_aserai", "caravan_master_khuzait", "confident_contender", "confident_contender_easy", "confident_contender_hard", "confident_contender_normal", "confident_contender_very_hard", "conspiracy_guardian", "conspiracy_guardsman", "conspiracy_horse_archer",
		"conspiracy_mounted_master_archer", "conspiracy_trained_bowman", "ghilman_tier_1", "ghilman_tier_2", "ghilman_tier_3", "guard_aserai", "guard_khuzait", "jawwal_tier_1", "jawwal_tier_2", "jawwal_tier_3",
		"karakhuzaits_tier_1", "karakhuzaits_tier_2", "karakhuzaits_tier_3", "khuzait_archer", "khuzait_darkhan", "khuzait_footman", "khuzait_heavy_horse_archer", "khuzait_heavy_lancer", "khuzait_horse_archer", "khuzait_horseman",
		"khuzait_hunter", "khuzait_khans_guard", "khuzait_kheshig", "khuzait_lancer", "khuzait_marksman", "khuzait_militia_archer", "khuzait_militia_spearman", "khuzait_militia_veteran_archer", "khuzait_militia_veteran_spearman", "khuzait_noble_son",
		"khuzait_nomad", "khuzait_qanqli", "khuzait_raider", "khuzait_spear_infantry", "khuzait_spearman", "khuzait_torguud", "khuzait_tribal_warrior", "mamluke_palace_guard", "veteran_caravan_guard_aserai", "veteran_caravan_guard_khuzait"
	}, StringComparer.Ordinal);

	private static readonly string[] RewardIds = LoadRewardIds();

	private static readonly HashSet<string> Allowed = new HashSet<string>(RewardIds, StringComparer.Ordinal);

	protected override void OnSubModuleLoad()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		base.OnSubModuleLoad();
		Harmony val = new Harmony("sc.remainingfixes.20261219");
		Type type = AccessTools.TypeByName("SeparatistCrisis.CustomBattle.SCTroopSelectionItemListVM");
		if (type != null)
		{
			Install(val, AccessTools.Method(type, "IsValidEncyclopediaItem", (Type[])null, (Type[])null), "FilterTroop");
		}
		if (type != null)
		{
			Install(val, AccessTools.Method(type, "InitializeFilterItems", (Type[])null, (Type[])null), "FilterCultures");
		}
		try
		{
			val.Patch((MethodBase)AccessTools.Method(typeof(SkillObject), "Initialize", new Type[3]
			{
				typeof(TextObject),
				typeof(TextObject),
				typeof(CharacterAttribute[])
			}, (Type[])null), new HarmonyMethod(typeof(Entry), "FixRiding", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Riding] Patch failed: " + ex);
		}
		Install(val, AccessTools.Method(typeof(DefaultTournamentModel), "GetRegularRewardItems", (Type[])null, (Type[])null), "RegularPool");
		Install(val, AccessTools.Method(typeof(DefaultTournamentModel), "GetEliteRewardItems", (Type[])null, (Type[])null), "ElitePool");
		Install(val, AccessTools.Method(typeof(FightTournamentGame), "GetTournamentPrize", (Type[])null, (Type[])null), "FixPrize");
		Type type2 = AccessTools.TypeByName("SeparatistCrisis.BountyHunting.BountyHunterBehavior");
		if (type2 != null)
		{
			Install(val, AccessTools.Method(type2, "OnCanHeroDie", (Type[])null, (Type[])null), "RestrictForcedCapture");
		}
		ShipMapFix.Install(val);
		CheatPartyFix.Install(val);
		GunshipPlacementFix.Install(val);
		Debug.Print("[SC Remaining Fixes] patch setup finished; see individual target results.");
	}

	public static void RestrictForcedCapture(object __instance, Hero hero, KillCharacterAction.KillCharacterActionDetail detail)
	{
		if (hero != null && AccessTools.Field(__instance.GetType(), "_pendingForcedCaptures")?.GetValue(__instance) is HashSet<Hero> hashSet && hashSet.Contains(hero))
		{
			bool num = detail == KillCharacterAction.KillCharacterActionDetail.DiedInBattle || detail == KillCharacterAction.KillCharacterActionDetail.WoundedInBattle;
			MapEvent mapEvent = hero.PartyBelongedTo?.MapEvent;
			MapEvent mapEvent2 = MobileParty.MainParty?.MapEvent;
			if (!num || mapEvent == null || mapEvent2 == null || mapEvent != mapEvent2)
			{
				hashSet.Remove(hero);
			}
		}
	}

	private static void Install(Harmony h, MethodBase original, string method)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		if (original == null)
		{
			Debug.Print("[SC Remaining Fixes] Missing patch target: " + method);
			return;
		}
		try
		{
			h.Patch(original, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), method, (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			Debug.Print("[SC Remaining Fixes] Installed " + method);
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Remaining Fixes] Patch failed: " + method + " " + ex);
		}
	}

	public static void FilterTroop(BasicCharacterObject characterObject, ref bool __result)
	{
		if (__result && characterObject != null)
		{
			string stringId = characterObject.StringId;
			if (HiddenHuttAliases.Contains(stringId))
			{
				__result = false;
			}
		}
	}

	public static void FilterCultures(ref List<EncyclopediaFilterGroup> __result)
	{
		if (__result == null || __result.Count < 3)
		{
			return;
		}
		EncyclopediaFilterGroup encyclopediaFilterGroup = __result[2];
		List<EncyclopediaFilterItem> filters = encyclopediaFilterGroup.Filters.GroupBy((EncyclopediaFilterItem f) => f.Name.ToString(), StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, EncyclopediaFilterItem> g) =>
		{
			EncyclopediaFilterItem[] originals = g.ToArray();
			return (originals.Length != 1) ? new EncyclopediaFilterItem(originals[0].Name, (object obj) => originals.Any((EncyclopediaFilterItem f) => f.Predicate(obj))) : originals[0];
		}).ToList();
		__result[2] = new EncyclopediaFilterGroup(filters, encyclopediaFilterGroup.Name);
	}

	public static void FixRiding(SkillObject __instance, ref TextObject description)
	{
		if (__instance != null && __instance.StringId == "Riding")
		{
			description = new TextObject("{=sc_riding_description}Skill in controlling speeders and other rideable vehicles, maintaining balance and maneuvering during combat.");
		}
	}

	private static string[] LoadRewardIds()
	{
		try
		{
			string fullPath = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(Entry).Assembly.Location), "..", "..", "ModuleData", "sc_tournament_rewards.xml"));
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(fullPath);
			string[] array = (from XmlElement e in xmlDocument.SelectNodes("/TournamentRewards/Item")
				select e.GetAttribute("id") into id
				where !string.IsNullOrWhiteSpace(id)
				select id).Distinct(StringComparer.Ordinal).ToArray();
			if (array.Length >= 4)
			{
				return array;
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Tournament] Cannot load reward data: " + ex.Message);
		}
		return Array.Empty<string>();
	}

	private static ItemObject[] GetRewardPool()
	{
		MBObjectManager manager = MBObjectManager.Instance;
		if (manager == null)
		{
			return Array.Empty<ItemObject>();
		}
		return (from id in RewardIds
			select manager.GetObject<ItemObject>(id) into i
			where i != null && i.Value > 0 && i.WeaponComponent != null && !i.IsCraftedByPlayer
			orderby i.Value
			select i).ToArray();
	}

	public static void RegularPool(int regularRewardMinValue, int regularRewardMaxValue, ref MBList<ItemObject> __result)
	{
		ItemObject[] rewardPool = GetRewardPool();
		if (rewardPool.Length < 4)
		{
			return;
		}
		List<ItemObject> pool = rewardPool.Where((ItemObject i) => i.Value >= regularRewardMinValue && i.Value <= regularRewardMaxValue).ToList();
		if (pool.Count < 4)
		{
			pool.AddRange((from i in rewardPool
				where !pool.Contains(i)
				orderby (i.Value >= regularRewardMinValue) ? Math.Max(0, i.Value - regularRewardMaxValue) : (regularRewardMinValue - i.Value)
				select i).Take(4 - pool.Count));
		}
		__result = new MBList<ItemObject>();
		__result.AddRange(pool);
	}

	public static void ElitePool(int regularRewardMinValue, int regularRewardMaxValue, ref MBList<ItemObject> __result)
	{
		ItemObject[] rewardPool = GetRewardPool();
		if (rewardPool.Length < 4)
		{
			return;
		}
		List<ItemObject> pool = rewardPool.Where((ItemObject i) => i.Value >= regularRewardMaxValue).ToList();
		if (pool.Count < 4)
		{
			pool.AddRange((from i in Enumerable.Reverse(rewardPool)
				where !pool.Contains(i)
				select i).Take(4 - pool.Count));
		}
		__result = new MBList<ItemObject>();
		__result.AddRange(pool);
	}

	public static void FixPrize(ref ItemObject __result)
	{
		if ((__result == null || !Allowed.Contains(__result.StringId)) && MBObjectManager.Instance != null)
		{
			int value = ((__result != null) ? Math.Max(1, __result.Value) : 2500);
			ItemObject[] array = (from i in GetRewardPool()
				orderby Math.Abs(Math.Log((double)i.Value / (double)value))
				select i).Take(4).ToArray();
			if (array.Length == 0)
			{
				Debug.Print("[SC Remaining Fixes] No valid tournament reward was registered; preserving original.");
			}
			else
			{
				__result = array[MBRandom.RandomInt(array.Length)];
			}
		}
	}
}
