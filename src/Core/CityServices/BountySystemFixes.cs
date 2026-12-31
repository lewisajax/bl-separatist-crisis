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

namespace SeparatistCrisis.CityServices
{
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
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Expected Obj, but got Unknown
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Expected Obj, but got Unknown
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Expected Obj, but got Unknown
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Expected Obj, but got Unknown
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Expected Obj, but got Unknown
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Expected Obj, but got Unknown
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Expected Obj, but got Unknown
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Expected Obj, but got Unknown
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Expected Obj, but got Unknown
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
				mRefreshMarkers = AccessTools.Method(typeFromHandle, "RefreshTrackedMarkers", (Type[])null, (Type[])null);
				mGenerateBounty = AccessTools.Method(typeFromHandle, "GenerateBounty", (Type[])null, (Type[])null);
				mFindParty = AccessTools.Method(typeFromHandle, "FindMobilePartyByStringId", (Type[])null, (Type[])null);
				Harmony val = new Harmony("sc.bounty.system.fixes");
				MethodInfo methodInfo = AccessTools.Method(typeFromHandle, "OnTick", (Type[])null, (Type[])null);
				if (methodInfo != null)
				{
					val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(BountySystemFixes), "CleanOnTick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				if (mGenerateBounty != null)
				{
					val.Patch((MethodBase)mGenerateBounty, new HarmonyMethod(typeof(BountySystemFixes), "AllowRepeatableBounties", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo2 = AccessTools.Method(typeFromHandle, "EnsureGangPartySpawnedNow", (Type[])null, (Type[])null);
				if (methodInfo2 != null)
				{
					val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(BountySystemFixes), "FixGangPartyTroops", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo3 = AccessTools.Method(typeFromHandle, "TurnInBounty", (Type[])null, (Type[])null);
				if (methodInfo3 != null)
				{
					val.Patch((MethodBase)methodInfo3, (HarmonyMethod)null, new HarmonyMethod(typeof(BountySystemFixes), "AfterTurnInRewards", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo4 = AccessTools.Method(typeof(BountyItemVM), "RefreshValues", (Type[])null, (Type[])null);
				if (methodInfo4 != null)
				{
					val.Patch((MethodBase)methodInfo4, (HarmonyMethod)null, new HarmonyMethod(typeof(BountySystemFixes), "FormatItemCredits", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo5 = AccessTools.Method(typeof(BountyOnPlayerItemVM), "RefreshValues", (Type[])null, (Type[])null);
				if (methodInfo5 != null)
				{
					val.Patch((MethodBase)methodInfo5, (HarmonyMethod)null, new HarmonyMethod(typeof(BountySystemFixes), "FormatPlayerItemCredits", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo6 = AccessTools.PropertyGetter(typeof(BountyNavigationElement), "HasAlert");
				if (methodInfo6 != null)
				{
					val.Patch((MethodBase)methodInfo6, (HarmonyMethod)null, new HarmonyMethod(typeof(BountySystemFixes), "PlayerWantedAlert", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo7 = AccessTools.Method(typeof(BountyQuest), "NotifyBountyCaptured", (Type[])null, (Type[])null);
				if (methodInfo7 != null)
				{
					val.Patch((MethodBase)methodInfo7, (HarmonyMethod)null, new HarmonyMethod(typeof(BountySystemFixes), "AfterBountyCaptured", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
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
}
