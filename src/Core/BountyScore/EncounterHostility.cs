using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.BountyScore
{
	[HarmonyPatch(typeof(FactionManager), "IsAtWarAgainstFaction")]
	internal static class EncounterHostility
	{
		private static void Postfix(IFaction __0, IFaction __1, ref bool __result)
		{
			if (Campaign.Current == null || ScoreBehavior.Instance == null || MobileParty.MainParty == null)
			{
				return;
			}
			PartyBase partyBase = ((PlayerEncounter.Current == null) ? null : PlayerEncounter.EncounteredParty);
			if (!ScoreBehavior.StartingEncounter && !ScoreBehavior.IsHunter(partyBase))
			{
				return;
			}
			MobileParty mobileParty = ScoreBehavior.EncounterHunter ?? partyBase?.MobileParty;
			if (mobileParty != null && mobileParty.MapFaction != null && MobileParty.MainParty.MapFaction != null)
			{
				IFaction mapFaction = mobileParty.MapFaction;
				IFaction mapFaction2 = MobileParty.MainParty.MapFaction;
				if (mapFaction != mapFaction2 && ((__0 == mapFaction && __1 == mapFaction2) || (__0 == mapFaction2 && __1 == mapFaction)))
				{
					__result = true;
				}
			}
		}
	}
}
