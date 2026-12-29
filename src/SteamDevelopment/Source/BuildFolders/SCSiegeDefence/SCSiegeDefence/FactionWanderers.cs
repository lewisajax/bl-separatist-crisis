using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SCSiegeDefence;

internal static class FactionWanderers
{
	private static Settlement? destination;

	private static string Family(CultureObject? c)
	{
		string text = c?.StringId ?? "";
		if (!(text == "jedi") && !text.EndsWith("_battalion", StringComparison.Ordinal))
		{
			return text;
		}
		return "republic";
	}

	private static bool Match(CharacterObject t, Settlement s)
	{
		return Family(t.Culture) == Family(s.Culture);
	}

	internal static void Install()
	{
		Harmony harmony = new Harmony("sc.v18.faction.wanderers");
		try
		{
			Type typeFromHandle = typeof(CompanionsCampaignBehavior);
			harmony.Patch(AccessTools.PropertyGetter(typeFromHandle, "_desiredTotalCompanionCount"), null, new HarmonyMethod(typeof(FactionWanderers), "Target"));
			harmony.Patch(AccessTools.Method(typeFromHandle, "CreateCompanionAndAddToSettlement"), new HarmonyMethod(typeof(FactionWanderers), "Begin"), null, null, new HarmonyMethod(typeof(FactionWanderers), "End"));
			harmony.Patch(AccessTools.Method(typeFromHandle, "GetCompanionTemplateToSpawn"), new HarmonyMethod(typeof(FactionWanderers), "Choose"));
			harmony.Patch(AccessTools.Method(typeFromHandle, "SwapCompanions"), new HarmonyMethod(typeof(FactionWanderers), "NoRandomSwap"));
			Hooks.Log("Faction wanderer density and placement installed");
		}
		catch (Exception ex)
		{
			harmony.UnpatchAll(harmony.Id);
			Hooks.Log("Faction wanderer hooks reverted: " + ex);
		}
	}

	public static void Target(ref float __result)
	{
		__result = Town.AllTowns.Count;
	}

	public static void Begin(Settlement settlement)
	{
		destination = settlement;
	}

	public static Exception? End(Exception? __exception)
	{
		destination = null;
		return __exception;
	}

	public static bool NoRandomSwap()
	{
		return false;
	}

	public static bool Choose(ref CharacterObject __result)
	{
		if (destination == null)
		{
			return true;
		}
		HashSet<CharacterObject> used = new HashSet<CharacterObject>(from h in Hero.AllAliveHeroes
			where h.Template != null
			select h.Template);
		foreach (Hero deadOrDisabledHero in Hero.DeadOrDisabledHeroes)
		{
			if (deadOrDisabledHero.Template != null)
			{
				used.Add(deadOrDisabledHero.Template);
			}
		}
		List<CharacterObject> list = (from t in MBObjectManager.Instance.GetObjectTypeList<CharacterObject>()
			where t.IsTemplate && t.Occupation == Occupation.Wanderer && Match(t, destination) && !used.Contains(t)
			select t).ToList();
		List<CharacterObject> list2 = list.Where((CharacterObject t) => t.StringId.StartsWith("sc_companion_", StringComparison.Ordinal)).ToList();
		if (list2.Count > 0)
		{
			list = list2;
		}
		__result = ((list.Count > 0) ? list[MBRandom.RandomInt(list.Count)] : null);
		return false;
	}

	internal static void CorrectExisting()
	{
		foreach (Hero hero in Hero.AllAliveHeroes.Where((Hero h) => h.IsWanderer && h.CompanionOf == null && h.PartyBelongedTo == null && h.CurrentSettlement != null).ToList())
		{
			if (hero.CurrentSettlement == Hero.MainHero.CurrentSettlement || hero.CurrentSettlement.SiegeEvent != null)
			{
				continue;
			}
			if (hero.Template != null && hero.Template.StringId.StartsWith("sc_local_spc_wanderer_", StringComparison.Ordinal) && hero.Name.ToString().Contains("Independent Specialist"))
			{
				TextObject textObject = new TextObject(hero.Template.Name.ToString());
				hero.SetName(textObject, textObject);
			}
			if (Family(hero.Culture) == Family(hero.CurrentSettlement.Culture))
			{
				continue;
			}
			Town town = (from t in Town.AllTowns
				where Family(t.Culture) == Family(hero.Culture) && t.Settlement.SiegeEvent == null && t.Settlement != Hero.MainHero.CurrentSettlement
				orderby Enumerable.Count(t.Settlement.HeroesWithoutParty, (Hero h) => h.IsWanderer && h.CompanionOf == null)
				select t).FirstOrDefault();
			if (town != null)
			{
				LeaveSettlementAction.ApplyForCharacterOnly(hero);
				EnterSettlementAction.ApplyForCharacterOnly(hero, town.Settlement);
			}
		}
	}
}
