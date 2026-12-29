using System.Collections.Generic;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.Patches;

public class CampaignSetLoadingParamsPatch : PatchClass<CampaignSetLoadingParamsPatch, Campaign>
{
	protected override IEnumerable<Patch> Prepare()
	{
		return new Patch[1]
		{
			new PatchClass<CampaignSetLoadingParamsPatch, Campaign>.Postfix("SetLoadingParamsPostfix", "SetLoadingParameters")
		};
	}

	private static void SetLoadingParamsPostfix(Campaign.GameLoadingType gameLoadingType)
	{
	}
}
