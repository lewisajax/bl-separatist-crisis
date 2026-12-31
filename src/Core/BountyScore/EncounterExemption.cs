using HarmonyLib;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.BountyScore
{
	[HarmonyPatch(typeof(DefaultEncounterModel), "IsEncounterExemptFromHostileActions")]
	internal static class EncounterExemption
	{
		private static void Postfix(PartyBase side1, PartyBase side2, ref bool __result)
		{
			if (ScoreBehavior.IsHunter(side1) || ScoreBehavior.IsHunter(side2))
			{
				__result = !ScoreBehavior.PairAllowed(side1, side2);
			}
		}
	}
}
