using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.SiegeDefence
{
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
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected Obj, but got Unknown
			//IL_007f: Expected Obj, but got Unknown
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Expected Obj, but got Unknown
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.v18.faction.wanderers");
			try
			{
				Type typeFromHandle = typeof(CompanionsCampaignBehavior);
				val.Patch((MethodBase)AccessTools.PropertyGetter(typeFromHandle, "_desiredTotalCompanionCount"), (HarmonyMethod)null, new HarmonyMethod(typeof(FactionWanderers), "Target", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)AccessTools.Method(typeFromHandle, "CreateCompanionAndAddToSettlement", (Type[])null, (Type[])null), new HarmonyMethod(typeof(FactionWanderers), "Begin", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(FactionWanderers), "End", (Type[])null));
				val.Patch((MethodBase)AccessTools.Method(typeFromHandle, "GetCompanionTemplateToSpawn", (Type[])null, (Type[])null), new HarmonyMethod(typeof(FactionWanderers), "Choose", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)AccessTools.Method(typeFromHandle, "SwapCompanions", (Type[])null, (Type[])null), new HarmonyMethod(typeof(FactionWanderers), "NoRandomSwap", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				Hooks.Log("Faction wanderer density and placement installed");
			}
			catch (Exception ex)
			{
				val.UnpatchAll(val.Id);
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
}
