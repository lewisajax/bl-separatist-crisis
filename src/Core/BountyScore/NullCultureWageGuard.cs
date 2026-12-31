using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.BountyScore
{
	[HarmonyPatch(typeof(DefaultPartyWageModel), "GetTotalWage")]
	internal static class NullCultureWageGuard
	{
		private static readonly PropertyInfo CultureProp = AccessTools.Property(typeof(BasicCharacterObject), "Culture");

		private static readonly FieldInfo CultureField = AccessTools.Field(typeof(BasicCharacterObject), "_culture") ?? AccessTools.Field(typeof(BasicCharacterObject), "<Culture>k__BackingField");

		private static void Prefix(MobileParty mobileParty, TroopRoster troopRoster)
		{
			try
			{
				if (troopRoster == null || troopRoster.Count <= 0)
				{
					return;
				}
				CultureObject cultureObject = mobileParty?.ActualClan?.Culture ?? mobileParty?.MapFaction?.Culture ?? mobileParty?.HomeSettlement?.Culture ?? MBObjectManager.Instance?.GetObject<CultureObject>("republic") ?? MBObjectManager.Instance?.GetObject<CultureObject>("separatist");
				if (cultureObject == null)
				{
					return;
				}
				for (int i = 0; i < troopRoster.Count; i++)
				{
					CharacterObject characterAtIndex = troopRoster.GetCharacterAtIndex(i);
					if (characterAtIndex != null && characterAtIndex.Culture == null)
					{
						if (CultureProp != null && CultureProp.CanWrite)
						{
							CultureProp.SetValue(characterAtIndex, cultureObject, null);
						}
						else if (CultureField != null)
						{
							CultureField.SetValue(characterAtIndex, cultureObject);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
