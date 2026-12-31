using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace SeparatistCrisis.RegionalClones
{
	internal static class ExecutionIntegrity
	{
		internal static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Expected Obj, but got Unknown
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.execution.feud.integrity");
			val.Patch((MethodBase)AccessTools.Method(typeof(ExecutionCampaignBehavior), "OnPlayerExecutedHero", new Type[1] { typeof(Hero) }, (Type[])null), new HarmonyMethod(typeof(ExecutionIntegrity), "AllowPoliticalFeud", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(typeof(ChangeRelationAction), "ApplyInternalBySet", (Type[])null, (Type[])null), new HarmonyMethod(typeof(ExecutionIntegrity), "ValidSetRelation", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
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
			MethodInfo methodInfo = AccessTools.Method(typeof(BountyHunterBehavior), "FailLostCapturedBounty", new Type[1] { typeof(BountyTarget) }, (Type[])null);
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
}
