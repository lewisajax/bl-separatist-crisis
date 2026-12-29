using System.Collections.Generic;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace SeparatistCrisis.Patches;

public class OnNewGameCreatedPatch : PatchClass<OnNewGameCreatedPatch, BackstoryCampaignBehavior>
{
	protected override IEnumerable<Patch> Prepare()
	{
		return new Patch[1]
		{
			new PatchClass<OnNewGameCreatedPatch, BackstoryCampaignBehavior>.Prefix("OnNewGameCreatedPrefix", "OnNewGameCreated")
		};
	}

	private static bool OnNewGameCreatedPrefix(CampaignGameStarter campaignGameStarter)
	{
		return false;
	}
}
