using HarmonyLib;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.BountyScore
{
	[HarmonyPatch(typeof(MapEvent), "CanPartyJoinBattle")]
	internal static class JoinGuard
	{
		private static bool Prefix(MapEvent __instance, PartyBase __0, ref bool __result)
		{
			bool flag = (__instance.AttackerSide != null && ScoreBehavior.IsHunter(__instance.AttackerSide.LeaderParty)) || (__instance.DefenderSide != null && ScoreBehavior.IsHunter(__instance.DefenderSide.LeaderParty));
			if (flag && __0 != null && __0.MobileParty == MobileParty.MainParty)
			{
				return true;
			}
			if (flag && ScoreBehavior.IsHunter(__0))
			{
				if ((__instance.AttackerSide != null && __instance.AttackerSide.LeaderParty == __0) || (__instance.DefenderSide != null && __instance.DefenderSide.LeaderParty == __0))
				{
					return true;
				}
				__result = false;
				return false;
			}
			if (flag || ScoreBehavior.IsHunter(__0))
			{
				__result = false;
				return false;
			}
			return true;
		}
	}
}
