using System.Collections.Generic;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;

namespace SeparatistCrisis.Models;

public class SCPartySizeLimitModel : PartySizeLimitModel
{
	private PartySizeLimitModel _prevModel;

	private SCCampaignObjectManager _objectManager;

	public override int MinimumNumberOfVillagersAtVillagerParty => _prevModel.MinimumNumberOfVillagersAtVillagerParty;

	public SCPartySizeLimitModel(PartySizeLimitModel prevModel)
	{
		_prevModel = prevModel;
		_objectManager = SCCampaign.Current.CampaignObjectManager;
	}

	static SCPartySizeLimitModel()
	{
	}

	public override ExplainedNumber CalculateGarrisonPartySizeLimit(Settlement settlement, bool includeDescriptions = false)
	{
		return _prevModel.CalculateGarrisonPartySizeLimit(settlement, includeDescriptions);
	}

	public override TroopRoster FindAppropriateInitialRosterForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
	{
		return _prevModel.FindAppropriateInitialRosterForMobileParty(party, partyTemplate);
	}

	public override List<Ship> FindAppropriateInitialShipsForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
	{
		return _prevModel.FindAppropriateInitialShipsForMobileParty(party, partyTemplate);
	}

	public override int GetAssumedPartySizeForLordParty(Hero leaderHero, IFaction partyMapFaction, Clan actualClan)
	{
		return _prevModel.GetAssumedPartySizeForLordParty(leaderHero, partyMapFaction, actualClan);
	}

	public override int GetClanTierPartySizeEffectForHero(Hero hero)
	{
		return _prevModel.GetClanTierPartySizeEffectForHero(hero);
	}

	public override int GetIdealVillagerPartySize(Village village)
	{
		return _prevModel.GetIdealVillagerPartySize(village);
	}

	public override int GetNextClanTierPartySizeEffectChangeForHero(Hero hero)
	{
		return _prevModel.GetNextClanTierPartySizeEffectChangeForHero(hero);
	}

	public override ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool isCurrentlyAtSea, bool includeDescriptions = false)
	{
		ExplainedNumber partyMemberSizeLimit = _prevModel.GetPartyMemberSizeLimit(party, isCurrentlyAtSea, includeDescriptions);
		CharacterObject characterObject = party.Owner?.CharacterObject;
		SpaceShip spaceShip = ((characterObject != null) ? AssignedSpaceShip.GetShip(characterObject) : null);
		if (spaceShip != null)
		{
			partyMemberSizeLimit.Add(spaceShip.BaseTroopCapacity);
		}
		return partyMemberSizeLimit;
	}

	public override ExplainedNumber GetPartyPrisonerSizeLimit(PartyBase party, bool includeDescriptions = false)
	{
		ExplainedNumber partyPrisonerSizeLimit = _prevModel.GetPartyPrisonerSizeLimit(party, includeDescriptions);
		CharacterObject characterObject = party.Owner?.CharacterObject;
		SpaceShip spaceShip = ((characterObject != null) ? AssignedSpaceShip.GetShip(characterObject) : null);
		if (spaceShip != null)
		{
			partyPrisonerSizeLimit.Add(spaceShip.BasePrisonerCapacity);
		}
		return partyPrisonerSizeLimit;
	}
}
