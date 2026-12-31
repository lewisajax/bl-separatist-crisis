using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.BountyScore
{
	[HarmonyPatch(typeof(EncounterManager), "StartPartyEncounter")]
	internal static class EncounterGuard
	{
		private static bool Prefix(PartyBase __0, PartyBase __1)
		{
			return ScoreBehavior.PairAllowed(__0, __1);
		}
	}
}
