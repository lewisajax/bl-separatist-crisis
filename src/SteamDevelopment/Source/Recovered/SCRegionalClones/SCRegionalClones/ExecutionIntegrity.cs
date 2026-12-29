using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace SCRegionalClones;

internal static class ExecutionIntegrity
{
	internal static void Install()
	{
		Harmony harmony = new Harmony("sc.execution.feud.integrity");
		harmony.Patch(AccessTools.Method(typeof(ExecutionCampaignBehavior), "OnPlayerExecutedHero", new Type[1] { typeof(Hero) }), new HarmonyMethod(typeof(ExecutionIntegrity), "AllowPoliticalFeud"));
		harmony.Patch(AccessTools.Method(typeof(ChangeRelationAction), "ApplyInternalBySet"), new HarmonyMethod(typeof(ExecutionIntegrity), "ValidSetRelation"));
	}

	public static bool AllowPoliticalFeud(Hero __0)
	{
		Clan clan = __0?.Clan;
		if (clan != null && !clan.IsBanditFaction && !clan.IsEliminated && clan.Leader != null)
		{
			return Clan.PlayerClan?.Leader != null;
		}
		return false;
	}

	public static bool ValidSetRelation(Hero __0, Hero __1)
	{
		if (__0 == null || __1 == null)
		{
			return false;
		}
		DiplomacyModel diplomacyModel = Campaign.Current?.Models?.DiplomacyModel;
		if (diplomacyModel == null)
		{
			return false;
		}
		diplomacyModel.GetHeroesForEffectiveRelation(__0, __1, out var effectiveHero, out var effectiveHero2);
		if (effectiveHero != null)
		{
			return effectiveHero2 != null;
		}
		return false;
	}

	internal static void CloseDeadBounties(Hero victim = null)
	{
		BountyHunterBehavior bountyHunterBehavior = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
		if (bountyHunterBehavior == null)
		{
			return;
		}
		MethodInfo methodInfo = AccessTools.Method(typeof(BountyHunterBehavior), "FailLostCapturedBounty", new Type[1] { typeof(BountyTarget) });
		foreach (BountyTarget item in bountyHunterBehavior.GetCapturedAwaitingTurnIn().ToList())
		{
			if (item.TargetHero != null && ((victim != null) ? (item.TargetHero == victim) : item.TargetHero.IsDead))
			{
				methodInfo.Invoke(bountyHunterBehavior, new object[1] { item });
			}
		}
		foreach (BountyTarget item2 in bountyHunterBehavior.GetActiveBounties().ToList())
		{
			if (item2 != null && !item2.IsPlayerBounty && item2.TargetHero != null && item2.TargetHero != Hero.MainHero && !((victim != null) ? (item2.TargetHero != victim) : (!item2.TargetHero.IsDead)))
			{
				bountyHunterBehavior.MarkKilled(item2);
				item2.AssociatedQuest?.CompleteBountyQuest(success: false);
			}
		}
	}
}
