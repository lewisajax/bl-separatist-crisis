using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace SeparatistCrisis.Models
{
    public class SCPartySizeLimitModel : PartySizeLimitModel
    {
        private PartySizeLimitModel _prevModel;

        private SCCampaignObjectManager _objectManager;

        public override int MinimumNumberOfVillagersAtVillagerParty => this._prevModel.MinimumNumberOfVillagersAtVillagerParty;

        public SCPartySizeLimitModel(PartySizeLimitModel prevModel)
        {
            this._prevModel = prevModel;
            this._objectManager = SCCampaign.Current.CampaignObjectManager;
        }

        static SCPartySizeLimitModel()
        {
        }

        public override ExplainedNumber CalculateGarrisonPartySizeLimit(Settlement settlement, bool includeDescriptions = false)
        {
            ExplainedNumber num = this._prevModel.CalculateGarrisonPartySizeLimit(settlement, includeDescriptions); 
            return num;
        }

        public override TroopRoster FindAppropriateInitialRosterForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
        {
            TroopRoster roster = this._prevModel.FindAppropriateInitialRosterForMobileParty(party, partyTemplate);
            return roster;
        }

        public override List<Ship> FindAppropriateInitialShipsForMobileParty(MobileParty party, PartyTemplateObject partyTemplate)
        {
            List<Ship> ships = this._prevModel.FindAppropriateInitialShipsForMobileParty(party, partyTemplate);
            return ships;
        }

        public override int GetAssumedPartySizeForLordParty(Hero leaderHero, IFaction partyMapFaction, Clan actualClan)
        {
            int size = this._prevModel.GetAssumedPartySizeForLordParty(leaderHero, partyMapFaction, actualClan);
            return size;
        }

        public override int GetClanTierPartySizeEffectForHero(Hero hero)
        {
            int size = this._prevModel.GetClanTierPartySizeEffectForHero(hero);
            return size;
        }

        public override int GetIdealVillagerPartySize(Village village)
        {
            int size = this._prevModel.GetIdealVillagerPartySize(village);
            return size;
        }

        public override int GetNextClanTierPartySizeEffectChangeForHero(Hero hero)
        {
            int size = this._prevModel.GetNextClanTierPartySizeEffectChangeForHero(hero);
            return size;
        }

        public override ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool isCurrentlyAtSea, bool includeDescriptions = false)
        {
            ExplainedNumber limit = this._prevModel.GetPartyMemberSizeLimit(party, isCurrentlyAtSea, includeDescriptions);

            SpaceShip? activeShip = party.Owner?.CharacterObject is CharacterObject owner
                ? AssignedSpaceShip.GetShip(owner) : null;
            if (activeShip != null)
                limit.Add(activeShip.BaseTroopCapacity);

            return limit;
        }

        public override ExplainedNumber GetPartyPrisonerSizeLimit(PartyBase party, bool includeDescriptions = false)
        {
            ExplainedNumber limit = this._prevModel.GetPartyPrisonerSizeLimit(party, includeDescriptions);

            SpaceShip? activeShip = party.Owner?.CharacterObject is CharacterObject owner
                ? AssignedSpaceShip.GetShip(owner) : null;
            if (activeShip != null)
                limit.Add(activeShip.BasePrisonerCapacity);

            return limit;
        }
    }
}
