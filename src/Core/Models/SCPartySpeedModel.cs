using SeparatistCrisis.ObjectTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.Models
{
    public class SCPartySpeedModel : PartySpeedModel
    {
        private PartySpeedModel _prevModel;

        public override float BaseSpeed => this._prevModel.BaseSpeed;

        public override float MinimumSpeed => this._prevModel.MinimumSpeed;

        public SCPartySpeedModel(PartySpeedModel prevModel)
        {
            this._prevModel = prevModel;
        }

        static SCPartySpeedModel()
        {
        }

        public override ExplainedNumber CalculateBaseSpeed(MobileParty party, bool includeDescriptions = false, int additionalTroopOnFootCount = 0, int additionalTroopOnHorseCount = 0)
        {
            ExplainedNumber baseSpeed = this._prevModel.CalculateBaseSpeed(party, includeDescriptions, additionalTroopOnFootCount, additionalTroopOnHorseCount);

            SpaceShip? activeShip = party.Owner?.CharacterObject is CharacterObject owner
                ? AssignedSpaceShip.GetShip(owner) : null;
            if (activeShip != null) 
                baseSpeed.Add(activeShip.BaseSpeed);

            return baseSpeed;
        }

        public override ExplainedNumber CalculateFinalSpeed(MobileParty mobileParty, ExplainedNumber finalSpeed)
        {
            ExplainedNumber explainedSpeed = this._prevModel.CalculateFinalSpeed(mobileParty, finalSpeed);

            SpaceShip? activeShip = mobileParty.Owner?.CharacterObject is CharacterObject owner
                ? AssignedSpaceShip.GetShip(owner) : null;
            if (activeShip != null)
                explainedSpeed.Add(activeShip.BaseSpeed);

            return explainedSpeed;
        }

        public override int GetSkeletalCrewCount(MobileParty party)
        {
            int count = this._prevModel.GetSkeletalCrewCount(party);
            return count;
        }
    }
}
