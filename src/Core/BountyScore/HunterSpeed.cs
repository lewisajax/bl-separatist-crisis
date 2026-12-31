using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.BountyScore
{
	[HarmonyPatch(typeof(DefaultPartySpeedCalculatingModel), "CalculateFinalSpeed")]
	internal static class HunterSpeed
	{
		private static void Postfix(MobileParty mobileParty, ref ExplainedNumber __result)
		{
			if (ScoreBehavior.Instance != null && ScoreBehavior.IsHunter(mobileParty))
			{
				__result.LimitMin((ScoreBehavior.Instance.waveTarget == 3) ? 9.5f : 5.6f);
			}
		}
	}
}
