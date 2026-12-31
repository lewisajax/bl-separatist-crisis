using HarmonyLib;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.BountyScore
{
	[HarmonyPatch(typeof(MobileParty), "SetMoveEngageParty")]
	internal static class EngageGuard
	{
		private static bool Prefix(MobileParty __instance, MobileParty __0)
		{
			if (ScoreBehavior.IsHunter(__instance))
			{
				return __0 == MobileParty.MainParty;
			}
			if (ScoreBehavior.IsHunter(__0))
			{
				return __instance == MobileParty.MainParty;
			}
			return true;
		}
	}
}
