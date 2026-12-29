using System.Collections.Generic;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace SeparatistCrisis.Patches;

public class OnNewGameCreatedPartialFollowUpPatch : PatchClass<OnNewGameCreatedPartialFollowUpPatch, InitialChildGenerationCampaignBehavior>
{
	protected override IEnumerable<Patch> Prepare()
	{
		return new Patch[1]
		{
			new PatchClass<OnNewGameCreatedPartialFollowUpPatch, InitialChildGenerationCampaignBehavior>.Prefix("OnNewGameCreatedPartialFollowUpPrefix", "OnNewGameCreatedPartialFollowUp")
		};
	}

	private static bool OnNewGameCreatedPartialFollowUpPrefix(CampaignGameStarter starter, int index)
	{
		return false;
	}
}
