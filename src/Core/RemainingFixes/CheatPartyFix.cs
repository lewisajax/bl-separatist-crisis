using System;
using System.Reflection;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;

namespace SeparatistCrisis.RemainingFixes
{
	internal static class CheatPartyFix
	{
		internal static void Install(Harmony harmony)
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected Obj, but got Unknown
			MethodInfo methodInfo = AccessTools.Method(typeof(PartyScreenHelper), "GetRosterWithAllGameTroops", Type.EmptyTypes, (Type[])null);
			if (methodInfo == null || methodInfo.ReturnType != typeof(TroopRoster))
			{
				Debug.Print("[SC Cheat Party] Expected cheat roster helper not found; patch skipped.");
				return;
			}
			try
			{
				harmony.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(CheatPartyFix), "FilterCheatRoster", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				Debug.Print("[SC Cheat Party] Installed incomplete troop portrait data filter.");
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Cheat Party] Patch failed: " + ex);
			}
		}

		private static bool HasPortraitData(CharacterObject c)
		{
			if (c != null && !string.IsNullOrEmpty(c.StringId))
			{
				if (!c.IsHero)
				{
					return c.BodyPropertyRange != null;
				}
				return c.HeroObject != null;
			}
			return false;
		}

		public static void FilterCheatRoster(TroopRoster __result)
		{
			if (__result == null)
			{
				return;
			}
			int num = 0;
			for (int num2 = __result.Count - 1; num2 >= 0; num2--)
			{
				TroopRosterElement elementCopyAtIndex = __result.GetElementCopyAtIndex(num2);
				CharacterObject character = elementCopyAtIndex.Character;
				bool flag = HasPortraitData(character);
				if (flag && character.UpgradeTargets != null)
				{
					CharacterObject[] upgradeTargets = character.UpgradeTargets;
					for (int i = 0; i < upgradeTargets.Length; i++)
					{
						if (!HasPortraitData(upgradeTargets[i]))
						{
							flag = false;
							break;
						}
					}
				}
				if (!flag)
				{
					Debug.Print("[SC Cheat Party] Excluded incomplete portrait record: " + (character?.StringId ?? "<null>"));
					__result.AddToCountsAtIndex(num2, -elementCopyAtIndex.Number, -elementCopyAtIndex.WoundedNumber, -elementCopyAtIndex.Xp);
					num++;
				}
			}
			if (num > 0)
			{
				Debug.Print("[SC Cheat Party] Excluded " + num + " invalid cheat catalog entries.");
			}
		}
	}
}
