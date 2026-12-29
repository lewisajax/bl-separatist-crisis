using System.Collections.Generic;
using SandBox.Missions.MissionLogics;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace SeparatistCrisis.BountyHunting.Patches;

public sealed class AlleyFightEndPatch : PatchClass<AlleyFightEndPatch, MissionAlleyHandler>
{
	protected override IEnumerable<Patch> Prepare()
	{
		yield return new PatchClass<AlleyFightEndPatch, MissionAlleyHandler>.Prefix("OnAlleyFightEndPrefix", "OnAlleyFightEnd");
	}

	private static bool OnAlleyFightEndPrefix(bool isPlayerSideWon)
	{
		if (!isPlayerSideWon)
		{
			return true;
		}
		Alley alley = CampaignMission.Current?.LastVisitedAlley;
		if (alley == null)
		{
			BountyLogger.Log("[Harmony/AlleyFightEndPatch] Player won an alley fight, but CampaignMission.Current.LastVisitedAlley was null — cannot check for a bounty, letting vanilla handle it.");
			return true;
		}
		BountyHunterBehavior bountyHunterBehavior = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
		BountyTarget bountyTarget = bountyHunterBehavior?.FindActiveAlleyBountyForAlley(alley);
		if (bountyTarget == null)
		{
			return true;
		}
		BountyLogger.Log($"[Harmony/AlleyFightEndPatch] Player won alley fight against bounty target '{bountyTarget.TargetHero?.Name}' in alley '{alley.Tag}' at '{alley.Settlement?.Name}' — capturing instead of showing vanilla take-over prompt.");
		bountyHunterBehavior.HandleAlleyBountyCaptured(bountyTarget, alley);
		return false;
	}
}
