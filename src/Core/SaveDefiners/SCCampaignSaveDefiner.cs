using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.Components;
using SeparatistCrisis.ObjectTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.SaveDefiners
{
    public class SCCampaignSaveDefiner: SaveableTypeDefiner
    {
        public SCCampaignSaveDefiner() : base(SubModule.SAVE_ID)
        {
        }

        protected override void DefineClassTypes()
        {
            // base.AddRootClassDefinition(typeof(SCCampaign), 1); // Went with a campaignbehavior and it's syncdata method instead
            base.AddClassDefinition(typeof(SCCampaign), 1);
            base.AddClassDefinition(typeof(SCCampaignObjectManager), 2);
            base.AddClassDefinition(typeof(SettlementGroupComponent), 3);
            base.AddClassDefinition(typeof(SpaceShip), 4);
            base.AddClassDefinition(typeof(AssignedSpaceShip), 5);
        }

        protected override void DefineContainerDefinitions()
        {
            base.ConstructContainerDefinition(typeof(MBList<SpaceShip>));
            base.ConstructContainerDefinition(typeof(Dictionary<Settlement, MBList<SpaceShip>>));
            base.ConstructContainerDefinition(typeof(Dictionary<Hero, MBList<SpaceShip>>));

        }
    }
}
