using System;
using System.Collections.Generic;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem.CampaignBehaviors.AiBehaviors;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.BountyHunting.Patches;

public sealed class AiPatrollingBehaviorSafetyPatch : PatchClass<AiPatrollingBehaviorSafetyPatch, AiPatrollingBehavior>
{
	protected override IEnumerable<Patch> Prepare()
	{
		yield return new PatchClass<AiPatrollingBehaviorSafetyPatch, AiPatrollingBehavior>.Finalizer("AiHourlyTickFinalizer", "AiHourlyTick");
	}

	private static Exception AiHourlyTickFinalizer(Exception __exception, MobileParty mobileParty)
	{
		if (__exception != null)
		{
			BountyLogger.Log($"[Harmony/AiPatrollingBehaviorSafetyPatch] Suppressed exception from AiPatrollingBehavior.AiHourlyTick for party '{mobileParty?.StringId}': {__exception}");
		}
		return null;
	}
}
