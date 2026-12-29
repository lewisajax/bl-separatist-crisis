using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Helpers;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SCBountyPatrol;

public class Entry : MBSubModuleBase
{
	private class Leg
	{
		public CampaignVec2 point;

		public int ticks;
	}

	private static readonly ConditionalWeakTable<MobileParty, Leg> legs = new ConditionalWeakTable<MobileParty, Leg>();

	private static FieldInfo activeBountiesField;

	protected override void OnSubModuleLoad()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		base.OnSubModuleLoad();
		if (typeof(Entry).Assembly.Location.IndexOf("wEditor", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return;
		}
		try
		{
			Harmony val = new Harmony("sc.bounty.patrol");
			activeBountiesField = AccessTools.Field(typeof(BountyHunterBehavior), "_activeBounties");
			MethodInfo methodInfo = AccessTools.Method(typeof(BountyHunterBehavior), "EnsurePatrolPartyFed", new Type[2]
			{
				typeof(MobileParty),
				typeof(BountyTarget)
			}, (Type[])null);
			if (methodInfo != null)
			{
				val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "Route", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo2 = AccessTools.Method(typeof(BountyHunterBehavior), "UpdateMarkerPosition", new Type[1] { typeof(BountyTarget) }, (Type[])null);
			if (methodInfo2 != null)
			{
				val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(Entry), "SyncMarkerAndAnchor", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo3 = AccessTools.Method(typeof(BountyHunterBehavior), "OnHourlyTick", (Type[])null, (Type[])null);
			if (methodInfo3 != null)
			{
				val.Patch((MethodBase)methodInfo3, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "AfterHourlyTick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			Log("ready (patrol routing + settlement anchor & marker sync)");
		}
		catch (Exception ex)
		{
			Log(ex.Message);
		}
	}

	private static void Log(string s)
	{
		Debug.Print("[SC Patrol] " + s);
	}

	private static float Dist(CampaignVec2 a, CampaignVec2 b)
	{
		return a.ToVec2().Distance(b.ToVec2());
	}

	private static Settlement FindSettlement(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		return Settlement.All.FirstOrDefault((Settlement s) => s != null && s.StringId == id);
	}

	private static void KeepAnchoredHeroInTarget(BountyTarget bounty)
	{
		if (bounty == null || !bounty.IsSettlementAnchored || bounty.IsPatrolBounty || bounty.Status != BountyStatus.Active)
		{
			return;
		}
		Hero targetHero = bounty.TargetHero;
		if (targetHero != null && targetHero.IsAlive && !targetHero.IsPrisoner && targetHero.PartyBelongedTo == null)
		{
			Settlement settlement = FindSettlement(bounty.TargetSettlementId);
			if (settlement != null && !settlement.IsUnderSiege && targetHero.CurrentSettlement != settlement)
			{
				string arg = ((targetHero.CurrentSettlement != null) ? targetHero.CurrentSettlement.Name.ToString() : "none");
				TeleportHeroAction.ApplyImmediateTeleportToSettlement(targetHero, settlement);
				Log($"Returned anchored bounty '{targetHero.Name}' from '{arg}' to '{settlement.Name}'");
			}
		}
	}

	private static void AfterHourlyTick(BountyHunterBehavior __instance)
	{
		try
		{
			if (!(activeBountiesField?.GetValue(__instance) is List<BountyTarget> list))
			{
				return;
			}
			foreach (BountyTarget item in list)
			{
				KeepAnchoredHeroInTarget(item);
			}
		}
		catch (Exception ex)
		{
			Log("hourly anchor sync: " + ex.Message);
		}
	}

	private static bool SyncMarkerAndAnchor(BountyTarget __0)
	{
		try
		{
			if (__0 == null || !__0.IsSettlementAnchored || __0.IsPatrolBounty)
			{
				return true;
			}
			KeepAnchoredHeroInTarget(__0);
			Hero targetHero = __0.TargetHero;
			if (targetHero == null || !targetHero.IsAlive)
			{
				return true;
			}
			if (targetHero.PartyBelongedTo != null && targetHero.PartyBelongedTo.IsActive)
			{
				Campaign.Current.MapTrackerManager.RemoveAllMapMarkersByQuestId(__0.TrackerId);
				TextObject name = new TextObject("{=BountyMarker}Bounty: {HERO_NAME}").SetTextVariable("HERO_NAME", targetHero.Name);
				Campaign.Current.MapTrackerManager.CreateMapMarker(targetHero.PartyBelongedTo.Banner, name, targetHero.PartyBelongedTo.GetPositionAsVec3(), isVisibleOnMap: true, __0.TrackerId);
				return false;
			}
			Settlement settlement = targetHero.CurrentSettlement ?? FindSettlement(__0.TargetSettlementId);
			if (settlement != null)
			{
				Campaign.Current.MapTrackerManager.RemoveAllMapMarkersByQuestId(__0.TrackerId);
				TextObject name2 = new TextObject("{=BountyMarkerSettlement}Bounty: {HERO_NAME} (near {SETTLEMENT_NAME})").SetTextVariable("HERO_NAME", targetHero.Name).SetTextVariable("SETTLEMENT_NAME", settlement.Name);
				Campaign.Current.MapTrackerManager.CreateMapMarker(settlement.Party.Banner, name2, settlement.GatePosition.AsVec3(), isVisibleOnMap: true, __0.TrackerId);
				return false;
			}
		}
		catch (Exception ex)
		{
			Log("marker sync: " + ex.Message);
		}
		return true;
	}

	private static void Route(MobileParty __0, BountyTarget __1)
	{
		try
		{
			if (__1 == null || !__1.IsPatrolBounty || __1.Status != BountyStatus.Active || __0 == null || __0.IsMainParty || !__0.IsActive || __0.StringId != __1.GangPartyId || __0.MapEvent != null || __0.Army != null || __0.IsDisbanding || __0.SiegeEvent != null || __0.IsCurrentlyAtSea)
			{
				return;
			}
			Settlement settlement = FindSettlement(__1.TargetSettlementId);
			if (settlement == null || settlement.IsUnderSiege)
			{
				return;
			}
			if (__0.CurrentSettlement != null)
			{
				if (__0.CurrentSettlement.IsUnderSiege)
				{
					return;
				}
				LeaveSettlementAction.ApplyForParty(__0);
			}
			CampaignVec2 gatePosition = settlement.GatePosition;
			float num = Math.Max(12f, (__1.PatrolRadius > 0f) ? __1.PatrolRadius : 15f);
			Leg value = legs.GetValue(__0, (MobileParty k) => new Leg());
			if (value.ticks <= 0 || Dist(__0.Position, value.point) < 2f)
			{
				value.ticks = 0;
				for (int num2 = 0; num2 < 6; num2++)
				{
					CampaignVec2 toPoint = NavigationHelper.FindReachablePointAroundPosition(gatePosition, MobileParty.NavigationType.Default, num, num * 0.65f);
					if (!(Dist(gatePosition, toPoint) < num * 0.55f) && !(Dist(__0.Position, toPoint) < num * 0.45f) && Campaign.Current.Models.MapDistanceModel.PathExistBetweenPoints(__0.Position, in toPoint, MobileParty.NavigationType.Default))
					{
						value.point = toPoint;
						value.ticks = 5;
						break;
					}
				}
				if (value.ticks == 0)
				{
					return;
				}
				Log(__0.StringId + " leaving gate area near " + settlement.Name);
			}
			if (__0.CurrentSettlement == null)
			{
				__0.SetMoveGoToPoint(value.point, MobileParty.NavigationType.Default);
			}
			value.ticks--;
		}
		catch (Exception ex)
		{
			Log(ex.Message);
		}
	}
}
