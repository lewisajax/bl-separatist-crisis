using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace SeparatistCrisis.ShipMenu
{
    public class ShipMenuLogic
    {
        public MobileParty Party { get; private set; }

        public Settlement Settlement { get; private set; }

        public void Initialize(ShipMenuHelper.MenuMode menuMode, MobileParty party)
        {
            this.Party = party;
        }

        public void Initialize(ShipMenuHelper.MenuMode menuMode, MobileParty party, Settlement settlement)
        {
            this.Party = party;
            this.Settlement = settlement;
        }
    }
}
