using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.ShipMenu
{
    public static class ShipMenuHelper
    {
        public static ShipMenuState GetActiveShipMenuState()
        {
            if (GameStateManager.Current?.ActiveState is ShipMenuState activeState)
                return activeState;
            Debug.FailedAssert("GetActiveShipMenuState requested but the active state is not ShipMenuState!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Helpers.cs", nameof(GetActiveShipMenuState), 8667);
            return (ShipMenuState)null;
        }

        public static void OpenScreenAsShipMenuOfPlayer(MobileParty party, Action doneLogicExtrasDelegate = null)
        {
            ShipMenuState menuState = Game.Current.GameStateManager.CreateState<ShipMenuState>();
            ShipMenuLogic menuLogic = new ShipMenuLogic();
            menuState.MenuMode = MenuMode.Default;
            menuState.MenuLogic = menuLogic;
            menuState.DoneLogicExtrasDelegate = doneLogicExtrasDelegate;
            menuLogic.Initialize(menuState.MenuMode, party);
            Game.Current.GameStateManager.PushState(menuState, 0);
        }

        public static void OpenScreenAsShipMenuOfSettlement(MobileParty party, Settlement settlement, Action doneLogicExtrasDelegate = null)
        {
            ShipMenuState menuState = Game.Current.GameStateManager.CreateState<ShipMenuState>();
            ShipMenuLogic menuLogic = new ShipMenuLogic();
            menuState.MenuMode = MenuMode.Settlement;
            menuState.MenuLogic = menuLogic;
            menuState.DoneLogicExtrasDelegate = doneLogicExtrasDelegate;
            menuLogic.Initialize(menuState.MenuMode, party, settlement);
            Game.Current.GameStateManager.PushState(menuState, 0);
        }

        public enum MenuMode
        {
            Default,
            Settlement
        }
    }
}
