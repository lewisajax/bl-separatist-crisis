using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Models;

public class SCInventoryCapacityModel : InventoryCapacityModel
{
	private InventoryCapacityModel _prevModel;

	public SCInventoryCapacityModel(InventoryCapacityModel prevModel)
	{
		_prevModel = prevModel;
	}

	static SCInventoryCapacityModel()
	{
	}

	public override ExplainedNumber CalculateInventoryCapacity(MobileParty mobileParty, bool isCurrentlyAtSea, bool includeDescriptions = false, int additionalManOnFoot = 0, int additionalSpareMounts = 0, int additionalPackAnimals = 0, bool includeFollowers = false)
	{
		ExplainedNumber result = _prevModel.CalculateInventoryCapacity(mobileParty, isCurrentlyAtSea, includeDescriptions, additionalManOnFoot, additionalSpareMounts, additionalPackAnimals, includeFollowers);
		CharacterObject characterObject = mobileParty.Owner?.CharacterObject;
		SpaceShip spaceShip = ((characterObject != null) ? AssignedSpaceShip.GetShip(characterObject) : null);
		if (spaceShip != null)
		{
			result.Add(spaceShip.BaseCargoLoad);
		}
		return result;
	}

	public override int GetItemAverageWeight()
	{
		return _prevModel.GetItemAverageWeight();
	}

	public override float GetItemEffectiveWeight(EquipmentElement equipmentElement, MobileParty mobileParty, bool isCurrentlyAtSea, out TextObject description)
	{
		return _prevModel.GetItemEffectiveWeight(equipmentElement, mobileParty, isCurrentlyAtSea, out description);
	}

	public override ExplainedNumber CalculateTotalWeightCarried(MobileParty mobileParty, bool isCurrentlyAtSea, bool includeDescriptions = false)
	{
		return _prevModel.CalculateTotalWeightCarried(mobileParty, isCurrentlyAtSea, includeDescriptions);
	}
}
