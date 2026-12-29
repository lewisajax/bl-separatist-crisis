using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using SeparatistCrisis.BountyHunting.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SCCity;

public static class BountySystemFixes
{
	private static bool installed;

	private static FieldInfo fActiveBounties;

	private static FieldInfo fUsedDefIds;

	private static FieldInfo fPendingHideoutIds;

	private static FieldInfo fMarkerTimer;

	private static MethodInfo mRefreshMarkers;

	private static MethodInfo mGenerateBounty;

	private static MethodInfo mFindParty;

	public static void Install()
	{
		if (installed)
		{
			return;
		}
		installed = true;
		try
		{
			Type typeFromHandle = typeof(BountyHunterBehavior);
			fActiveBounties = AccessTools.Field(typeFromHandle, "_activeBounties");
			fUsedDefIds = AccessTools.Field(typeFromHandle, "_usedDefinitionIds");
			fPendingHideoutIds = AccessTools.Field(typeFromHandle, "_pendingHideoutDefinitionIds");
			fMarkerTimer = AccessTools.Field(typeFromHandle, "_markerRefreshTimer");
			mRefreshMarkers = AccessTools.Method(typeFromHandle, "RefreshTrackedMarkers");
			mGenerateBounty = AccessTools.Method(typeFromHandle, "GenerateBounty");
			mFindParty = AccessTools.Method(typeFromHandle, "FindMobilePartyByStringId");
			Harmony harmony = new Harmony("sc.bounty.system.fixes");
			MethodInfo methodInfo = AccessTools.Method(typeFromHandle, "OnTick");
			if (methodInfo != null)
			{
				harmony.Patch(methodInfo, new HarmonyMethod(typeof(BountySystemFixes), "CleanOnTick"));
			}
			if (mGenerateBounty != null)
			{
				harmony.Patch(mGenerateBounty, new HarmonyMethod(typeof(BountySystemFixes), "AllowRepeatableBounties"));
			}
			MethodInfo methodInfo2 = AccessTools.Method(typeFromHandle, "EnsureGangPartySpawnedNow");
			if (methodInfo2 != null)
			{
				harmony.Patch(methodInfo2, null, new HarmonyMethod(typeof(BountySystemFixes), "FixGangPartyTroops"));
			}
			MethodInfo methodInfo3 = AccessTools.Method(typeFromHandle, "TurnInBounty");
			if (methodInfo3 != null)
			{
				harmony.Patch(methodInfo3, null, new HarmonyMethod(typeof(BountySystemFixes), "AfterTurnInRewards"));
			}
			MethodInfo methodInfo4 = AccessTools.Method(typeof(BountyItemVM), "RefreshValues");
			if (methodInfo4 != null)
			{
				harmony.Patch(methodInfo4, null, new HarmonyMethod(typeof(BountySystemFixes), "FormatItemCredits"));
			}
			MethodInfo methodInfo5 = AccessTools.Method(typeof(BountyOnPlayerItemVM), "RefreshValues");
			if (methodInfo5 != null)
			{
				harmony.Patch(methodInfo5, null, new HarmonyMethod(typeof(BountySystemFixes), "FormatPlayerItemCredits"));
			}
			MethodInfo methodInfo6 = AccessTools.PropertyGetter(typeof(BountyNavigationElement), "HasAlert");
			if (methodInfo6 != null)
			{
				harmony.Patch(methodInfo6, null, new HarmonyMethod(typeof(BountySystemFixes), "PlayerWantedAlert"));
			}
			MethodInfo methodInfo7 = AccessTools.Method(typeof(BountyQuest), "NotifyBountyCaptured");
			if (methodInfo7 != null)
			{
				harmony.Patch(methodInfo7, null, new HarmonyMethod(typeof(BountySystemFixes), "AfterBountyCaptured"));
			}
			Debug.Print("[SC BountyFixes] Repeatable contracts, Star Wars troops, credits UI, relation rewards, and alert patches installed.");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC BountyFixes] Install error: " + ex.Message);
		}
	}

	public static bool CleanOnTick(BountyHunterBehavior __instance, float dt)
	{
		if (fMarkerTimer == null || mRefreshMarkers == null)
		{
			return true;
		}
		try
		{
			float num = (float)fMarkerTimer.GetValue(__instance) + dt;
			if (num >= 10f)
			{
				num = 0f;
				mRefreshMarkers.Invoke(__instance, null);
			}
			fMarkerTimer.SetValue(__instance, num);
			return false;
		}
		catch
		{
			return true;
		}
	}

	public static void AllowRepeatableBounties(BountyHunterBehavior __instance)
	{
		try
		{
			List<string> list = fUsedDefIds?.GetValue(__instance) as List<string>;
			IReadOnlyList<BountyDefinition> definitions = BountyDefinitionRegistry.Definitions;
			if (list == null || definitions == null || definitions.Count == 0 || list.Count < definitions.Count)
			{
				return;
			}
			List<string> list2 = fPendingHideoutIds?.GetValue(__instance) as List<string>;
			list.Clear();
			if (list2 != null)
			{
				foreach (string item in list2)
				{
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			Debug.Print("[SC BountyFixes] Recycled bounty definition pool for repeatable contracts.");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC BountyFixes] Recycle error: " + ex.Message);
		}
	}

	public static void FixGangPartyTroops(BountyTarget bounty, Settlement settlement)
	{
		try
		{
			if (bounty == null || string.IsNullOrEmpty(bounty.GangPartyId) || mFindParty == null || !(mFindParty.Invoke(null, new object[1] { bounty.GangPartyId }) is MobileParty { IsActive: not false } mobileParty))
			{
				return;
			}
			CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>("looter");
			int num = ((characterObject != null) ? mobileParty.MemberRoster.GetTroopCount(characterObject) : 0);
			if (num > 0)
			{
				mobileParty.MemberRoster.AddToCounts(characterObject, -num);
			}
			int num2 = ((bounty.GuardPartySize > 0) ? bounty.GuardPartySize : 12);
			int totalRegulars = mobileParty.MemberRoster.TotalRegulars;
			int num3 = Math.Max(0, num2 - totalRegulars);
			if (num3 > 0)
			{
				string objectName = ResolveStarWarsGangTroop(bounty.TargetFactionId ?? bounty.FactionId);
				CharacterObject characterObject2 = MBObjectManager.Instance.GetObject<CharacterObject>(objectName) ?? MBObjectManager.Instance.GetObject<CharacterObject>("weequay_pirates_raider");
				if (characterObject2 != null)
				{
					mobileParty.MemberRoster.AddToCounts(characterObject2, num3);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC BountyFixes] Gang troop fix error: " + ex.Message);
		}
	}

	internal static string ResolveStarWarsGangTroop(string factionId)
	{
		string text = (factionId ?? "").ToLowerInvariant();
		if (text.Contains("separatist") || text.Contains("trade_federation") || text.Contains("techno_union") || text.Contains("jabiim"))
		{
			return "separatist_b1_battle_droid";
		}
		if (text.Contains("republic") || text.Contains("corellia") || text.Contains("mon_cala"))
		{
			return "republic_clone_trooper";
		}
		if (text.Contains("death_watch") || text.Contains("mandalor"))
		{
			return "sc_guard_mandalorian";
		}
		if (text.Contains("hutt") || text.Contains("pyke") || text.Contains("black_sun"))
		{
			return "sc_guard_hutt";
		}
		return "weequay_pirates_raider";
	}

	public static void AfterTurnInRewards(BountyTarget bounty)
	{
		if (bounty == null || !bounty.TurnInRewardPending)
		{
			return;
		}
		bounty.TurnInRewardPending = false;
		BountyTarget bounty2 = bounty;
		try
		{
			if (bounty2 == null || bounty2.IsPlayerBounty)
			{
				return;
			}
			Hero hero = null;
			if (!string.IsNullOrEmpty(bounty2.FactionId))
			{
				hero = Kingdom.All.FirstOrDefault((Kingdom x) => x.StringId == bounty2.FactionId)?.RulingClan?.Leader;
			}
			if (hero == null && Settlement.CurrentSettlement?.OwnerClan?.Leader != null)
			{
				hero = Settlement.CurrentSettlement.OwnerClan.Leader;
			}
			if (hero != null && hero != Hero.MainHero)
			{
				int relation = ((bounty2.BountyValue >= 3500) ? 8 : 5);
				ChangeRelationAction.ApplyPlayerRelation(hero, relation);
			}
			if (Clan.PlayerClan != null)
			{
				Clan.PlayerClan.AddRenown(3f);
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC BountyFixes] TurnIn reward error: " + ex.Message);
		}
	}

	public static void FormatItemCredits(BountyItemVM __instance)
	{
		if (__instance?.Bounty != null)
		{
			__instance.BountyValueText = __instance.Bounty.BountyValue + " credits";
		}
	}

	public static void FormatPlayerItemCredits(BountyOnPlayerItemVM __instance)
	{
		if (__instance != null && __instance.RewardText != null && __instance.RewardText.EndsWith(" gold"))
		{
			__instance.RewardText = __instance.RewardText.Substring(0, __instance.RewardText.Length - 5) + " credits";
		}
	}

	public static void PlayerWantedAlert(ref bool __result)
	{
		if (!__result)
		{
			BountyHunterBehavior bountyHunterBehavior = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
			if (bountyHunterBehavior != null && bountyHunterBehavior.GetActiveBountiesOnPlayer().Count > 0)
			{
				__result = true;
			}
		}
	}

	public static void AfterBountyCaptured(BountyQuest __instance)
	{
		InformationManager.DisplayMessage(new InformationMessage("Bounty target captured! Deliver them to an allied town's Bounty Board to collect your credits.", Colors.Green));
	}

	internal static List<BountyTarget> GetRawActiveList(BountyHunterBehavior bh)
	{
		if (bh != null)
		{
			return fActiveBounties?.GetValue(bh) as List<BountyTarget>;
		}
		return null;
	}

	internal static void ForceGenerateOne(BountyHunterBehavior bh)
	{
		if (bh == null || mGenerateBounty == null)
		{
			return;
		}
		try
		{
			mGenerateBounty.Invoke(bh, new object[1] { true });
		}
		catch
		{
		}
	}
}
