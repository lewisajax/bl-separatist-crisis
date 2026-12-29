using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.Models;

public class SCPartySpeedModel : PartySpeedModel
{
	private PartySpeedModel _prevModel;

	public override float BaseSpeed => _prevModel.BaseSpeed;

	public override float MinimumSpeed => _prevModel.MinimumSpeed;

	public SCPartySpeedModel(PartySpeedModel prevModel)
	{
		_prevModel = prevModel;
	}

	static SCPartySpeedModel()
	{
	}

	public override ExplainedNumber CalculateBaseSpeed(MobileParty party, bool includeDescriptions = false, int additionalTroopOnFootCount = 0, int additionalTroopOnHorseCount = 0)
	{
		ExplainedNumber result = _prevModel.CalculateBaseSpeed(party, includeDescriptions, additionalTroopOnFootCount, additionalTroopOnHorseCount);
		CharacterObject characterObject = party.Owner?.CharacterObject;
		SpaceShip spaceShip = ((characterObject != null) ? AssignedSpaceShip.GetShip(characterObject) : null);
		if (spaceShip != null)
		{
			result.Add(spaceShip.BaseSpeed);
		}
		return result;
	}

	public override ExplainedNumber CalculateFinalSpeed(MobileParty mobileParty, ExplainedNumber finalSpeed)
	{
		ExplainedNumber result = _prevModel.CalculateFinalSpeed(mobileParty, finalSpeed);
		CharacterObject characterObject = mobileParty.Owner?.CharacterObject;
		SpaceShip spaceShip = ((characterObject != null) ? AssignedSpaceShip.GetShip(characterObject) : null);
		if (spaceShip != null)
		{
			result.Add(spaceShip.BaseSpeed);
		}
		return result;
	}

	public override int GetSkeletalCrewCount(MobileParty party)
	{
		return _prevModel.GetSkeletalCrewCount(party);
	}
}
