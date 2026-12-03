using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.Core;

namespace SeparatistCrisis.ShipMenu
{
    public class ShipMenuState: GameState
    {
        public override bool IsMenuState => true;

        public ShipMenuLogic MenuLogic { get; set; }

        public ShipMenuHelper.MenuMode MenuMode { get; set; }

        public Action DoneLogicExtrasDelegate { get; set; }

        public IShipMenuStateHandler Handler { get; set; }
    }
}
