using System;
using System.Reflection;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SCNativeGuard;

public static class PlanetPerimeter
{
	public static void Install()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		Harmony val = new Harmony("sc.campaign.planet.perimeter");
		val.Patch((MethodBase)AccessTools.Method(typeof(PartyBase), "GetEncounterTargetPoint", (Type[])null, (Type[])null), (HarmonyMethod)null, Hook("EncounterPoint"), (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(PartyBase), "TaleWorlds.CampaignSystem.Map.IInteractablePoint.GetInteractionPosition", (Type[])null, (Type[])null), (HarmonyMethod)null, Hook("InteractionPosition"), (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(NavigationHelper), "GetInteractionDataForMainParty", (Type[])null, (Type[])null), (HarmonyMethod)null, Hook("MainInteraction"), (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(MobileParty), "SetMoveGoToSettlement", (Type[])null, (Type[])null), (HarmonyMethod)null, Hook("MoveToSettlement"), (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(MobilePartyAi), "GetBehaviors", (Type[])null, (Type[])null), (HarmonyMethod)null, Hook("AiTarget"), (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.Method(typeof(LeaveSettlementAction), "ApplyForParty", (Type[])null, (Type[])null), Hook("BeforeLeave"), Hook("AfterLeave"), (HarmonyMethod)null, (HarmonyMethod)null);
	}

	private static HarmonyMethod Hook(string n)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		return new HarmonyMethod(typeof(PlanetPerimeter), n, (Type[])null);
	}

	public static void Register(IGameStarter starter)
	{
		if (starter is CampaignGameStarter)
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(typeof(PlanetPerimeter), Recover);
		}
	}

	private static float Radius(Settlement s)
	{
		if (s == null)
		{
			return 0f;
		}
		if (s.IsTown)
		{
			return s.StringId switch
			{
				"town_GR4" => 9.384375f, 
				"town_NS1" => 2.5025f, 
				"town_HC1" => 3.128125f, 
				"town_HC2" => 1.25125f, 
				_ => 3.75375f, 
			};
		}
		if (s.IsCastle)
		{
			if (!(s.StringId == "castle_DW1"))
			{
				return 2.1175f;
			}
			return 0.529375f;
		}
		if (s.IsVillage)
		{
			return 0.9625f;
		}
		return 0f;
	}

	private static bool Available(MobileParty p, Settlement s)
	{
		if (p != null && s != null && Radius(s) > 0f && !p.IsCurrentlyAtSea && !p.IsTargetingPort && !p.IsTransitionInProgress && Campaign.Current != null)
		{
			return Campaign.Current.MapSceneWrapper != null;
		}
		return false;
	}

	private static bool FindPoint(MobileParty p, Settlement s, float radius, bool requireIsland, out CampaignVec2 point)
	{
		point = CampaignVec2.Invalid;
		if (Campaign.Current == null || Campaign.Current.MapSceneWrapper == null)
		{
			return false;
		}
		float num = p.Position.X - s.Position.X;
		float num2 = p.Position.Y - s.Position.Y;
		if (num * num + num2 * num2 < 0.001f)
		{
			num = s.GatePosition.X - s.Position.X;
			num2 = s.GatePosition.Y - s.Position.Y;
		}
		double num3 = Math.Atan2(num2, num);
		PathFaceRecord currentNavigationFace = p.CurrentNavigationFace;
		for (int i = 0; i < 24; i++)
		{
			int num4 = (i + 1) / 2;
			if ((i & 1) == 0)
			{
				num4 = -num4;
			}
			double num5 = num3 + (double)num4 * Math.PI / 12.0;
			CampaignVec2 campaignVec = new CampaignVec2(new Vec2(s.Position.X + radius * (float)Math.Cos(num5), s.Position.Y + radius * (float)Math.Sin(num5)), isOnLand: true);
			if (NavigationHelper.IsPositionValidForNavigationType(campaignVec, MobileParty.NavigationType.Default) && (!requireIsland || !currentNavigationFace.IsValid() || campaignVec.Face.FaceIslandIndex == currentNavigationFace.FaceIslandIndex))
			{
				point = campaignVec;
				return true;
			}
		}
		return false;
	}

	private static bool Approach(MobileParty p, Settlement s, out CampaignVec2 point)
	{
		point = CampaignVec2.Invalid;
		if (Available(p, s))
		{
			return FindPoint(p, s, Math.Max(0.15f, Radius(s) - 0.08f), requireIsland: true, out point);
		}
		return false;
	}

	private static bool Normal(AiBehavior b)
	{
		if (b != AiBehavior.GoToSettlement)
		{
			return b == AiBehavior.FleeToGate;
		}
		return true;
	}

	public static void EncounterPoint(MobileParty mobileParty, ref CampaignVec2 targetPoint, ref float neededMaximumDistanceForEncountering)
	{
		Settlement shortTermTargetSettlement = mobileParty.ShortTermTargetSettlement;
		if (Normal(mobileParty.ShortTermBehavior) && Available(mobileParty, shortTermTargetSettlement))
		{
			targetPoint = shortTermTargetSettlement.Position;
			neededMaximumDistanceForEncountering = Radius(shortTermTargetSettlement) + 0.12f;
		}
	}

	public static void InteractionPosition(PartyBase __instance, MobileParty interactingParty, ref CampaignVec2 __result)
	{
		if (__instance.IsSettlement && Approach(interactingParty, __instance.Settlement, out var point))
		{
			__result = point;
		}
	}

	public static void MainInteraction(Settlement settlement, ref bool canNavigate, ref MobileParty.NavigationType bestNavigationType, ref bool isTargetingPort)
	{
		if (!isTargetingPort && Approach(MobileParty.MainParty, settlement, out var point) && NavigationHelper.CanPlayerNavigateToPosition(point, out var navigationType))
		{
			canNavigate = true;
			bestNavigationType = navigationType;
			isTargetingPort = false;
		}
	}

	public static void MoveToSettlement(MobileParty __instance, Settlement settlement, bool isTargetingThePort)
	{
		if (!isTargetingThePort && Approach(__instance, settlement, out var point))
		{
			AccessTools.PropertySetter(typeof(MobileParty), "TargetPosition").Invoke(__instance, new object[1] { point });
			__instance.MoveTargetPoint = point;
		}
	}

	public static void AiTarget(MobileParty ____mobileParty, ref AiBehavior bestAiBehavior, ref IInteractablePoint behaviorObject, ref CampaignVec2 bestTargetPoint)
	{
		if (Normal(bestAiBehavior) && behaviorObject is PartyBase { IsSettlement: not false } partyBase && Approach(____mobileParty, partyBase.Settlement, out var point))
		{
			bestTargetPoint = point;
		}
	}

	public static void BeforeLeave(MobileParty mobileParty, out Settlement __state)
	{
		__state = mobileParty.CurrentSettlement;
	}

	public static void AfterLeave(MobileParty mobileParty, Settlement __state)
	{
		if (__state != null && mobileParty.CurrentSettlement == null && !mobileParty.IsCurrentlyAtSea && !mobileParty.IsTransitionInProgress && mobileParty.AttachedTo == null && mobileParty.MapEvent == null)
		{
			MoveOutside(mobileParty, __state);
		}
	}

	private static void MoveOutside(MobileParty p, Settlement s)
	{
		float num = Radius(s);
		if (num <= 0f || p.Position.Distance(s.Position) > num + 0.1f || (!FindPoint(p, s, num + 0.35f, requireIsland: false, out var point) && !FindPoint(p, s, num + 0.8f, requireIsland: false, out point) && !FindPoint(p, s, num + 1.5f, requireIsland: false, out point)))
		{
			return;
		}
		p.Position = point;
		p.ForceAiNoPathMode = false;
		foreach (MobileParty attachedParty in p.AttachedParties)
		{
			if (attachedParty.CurrentSettlement == null)
			{
				attachedParty.Position = point;
			}
		}
	}

	public static void Recover(CampaignGameStarter starter)
	{
		if (Campaign.Current == null || Campaign.Current.MapSceneWrapper == null)
		{
			return;
		}
		foreach (MobileParty item in MobileParty.All)
		{
			if (!item.IsActive || item.CurrentSettlement != null || item.AttachedTo != null || item.MapEvent != null || item.BesiegedSettlement != null || item.IsCurrentlyAtSea || item.IsTransitionInProgress)
			{
				continue;
			}
			foreach (Settlement item2 in Settlement.All)
			{
				float num = Radius(item2);
				if (!(num <= 0f) && item2.IsFortification)
				{
					float num2 = item.Position.X - item2.Position.X;
					float num3 = item.Position.Y - item2.Position.Y;
					if (num2 * num2 + num3 * num3 < (num - 0.15f) * (num - 0.15f))
					{
						MoveOutside(item, item2);
						break;
					}
				}
			}
		}
	}
}
