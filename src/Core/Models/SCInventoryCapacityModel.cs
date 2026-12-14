using SeparatistCrisis.ObjectTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Models
{
    public class SCInventoryCapacityModel: InventoryCapacityModel
    {
        private InventoryCapacityModel _prevModel;

        public SCInventoryCapacityModel(InventoryCapacityModel prevModel)
        {
            this._prevModel = prevModel;
        }

        static SCInventoryCapacityModel()
        {
        }

        public override ExplainedNumber CalculateInventoryCapacity(MobileParty mobileParty, bool isCurrentlyAtSea, bool includeDescriptions = false, int additionalManOnFoot = 0, int additionalSpareMounts = 0, int additionalPackAnimals = 0, bool includeFollowers = false)
        {
            ExplainedNumber explainedNumber =  this._prevModel.CalculateInventoryCapacity(mobileParty, isCurrentlyAtSea, includeDescriptions, additionalManOnFoot, additionalSpareMounts, additionalPackAnimals, includeFollowers);

            SpaceShip? activeShip = mobileParty.Owner?.CharacterObject is CharacterObject owner
                ? AssignedSpaceShip.GetShip(owner) : null;
            if (activeShip != null)
                explainedNumber.Add(activeShip.BaseCargoLoad);

            return explainedNumber;
        }

        public override int GetItemAverageWeight()
        {
            int avgWeight = this._prevModel.GetItemAverageWeight();
            return avgWeight;
        }

        public override float GetItemEffectiveWeight(EquipmentElement equipmentElement, MobileParty mobileParty, bool isCurrentlyAtSea, out TextObject description)
        {
            float effectiveWeight = this._prevModel.GetItemEffectiveWeight(equipmentElement, mobileParty, isCurrentlyAtSea, out description);
            return effectiveWeight;
        }

        public override ExplainedNumber CalculateTotalWeightCarried(MobileParty mobileParty, bool isCurrentlyAtSea, bool includeDescriptions = false)
        {
            ExplainedNumber explainedNumber = this._prevModel.CalculateTotalWeightCarried(mobileParty, isCurrentlyAtSea, includeDescriptions);
            return explainedNumber;
        }
    }
}
