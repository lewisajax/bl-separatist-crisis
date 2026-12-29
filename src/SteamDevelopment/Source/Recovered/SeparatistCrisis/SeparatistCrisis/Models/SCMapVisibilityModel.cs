using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Models;

internal sealed class SCMapVisibilityModel : DefaultMapVisibilityModel
{
	public override ExplainedNumber GetPartySpottingRange(MobileParty party, bool includeDescriptions = false)
	{
		ExplainedNumber partySpottingRange = base.GetPartySpottingRange(party, includeDescriptions);
		if (party != MobileParty.MainParty)
		{
			return partySpottingRange;
		}
		return ScalePlayerRange(partySpottingRange, includeDescriptions);
	}

	internal static ExplainedNumber ScalePlayerRange(ExplainedNumber native, bool includeDescriptions)
	{
		ExplainedNumber result = new ExplainedNumber(native.ResultNumber, includeDescriptions, new TextObject("Scouting and environment"));
		result.AddFactor(2f, new TextObject("Galactic sensor range"));
		return result;
	}

	public override float GetHideoutSpottingDistance()
	{
		return base.GetHideoutSpottingDistance() * 3f;
	}
}
