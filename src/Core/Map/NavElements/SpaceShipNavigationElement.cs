using Helpers;
using SandBox;
using SandBox.View;
using SandBox.View.Map;
using SandBox.View.Map.Navigation;
using SeparatistCrisis.ShipMenu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.Map.NavElements
{
    public class SpaceShipNavigationElement : MapNavigationElementBase
    {
        public SpaceShipNavigationElement(MapNavigationHandler handler) : base(handler) { }

        public override string StringId => "kingdom";

        // Should check for ship menu state
        public override bool IsActive
        {
            get
            {
                if (!(this._game.GameStateManager.ActiveState is MapState))
                    return false;
                MapScreen instance = MapScreen.Instance;
                //return instance != null && instance.IsEscapeMenuOpened;
                return false;
            }
        }

        public override bool IsLockingNavigation
        {
            get
            {
                return GameStateManager.Current?.ActiveState is ShipMenuState activeState;
            }
        }

        public override bool HasAlert => false;

        // Need to check for ShipMenuState instead. Look at one of the other NavElements, this was for the EscapeMenu
        protected override NavigationPermissionItem GetPermission()
        {
            if (!MapNavigationHelper.IsNavigationBarEnabled(this._handler))
                return new NavigationPermissionItem(false, (TextObject)null);
            return this.IsActive ? new NavigationPermissionItem(false, (TextObject)null) : new NavigationPermissionItem(this._game.GameStateManager.ActiveState is MapState, (TextObject)null);
        }

        protected override TextObject GetTooltip()
        {
            if (Input.IsGamepadActive || !this.Permission.IsAuthorized && !this.IsActive)
                return GameTexts.FindText("str_escape_menu");
            string variable = Game.Current.GameTextManager.GetHotKeyGameText("GenericPanelGameKeyCategory", "ToggleEscapeMenu").ToString();
            TextObject text = GameTexts.FindText("str_hotkey_with_hint");
            text.SetTextVariable("TEXT", GameTexts.FindText("str_escape_menu").ToString());
            text.SetTextVariable("HOTKEY", variable);
            return text;
        }

        protected override TextObject GetAlertTooltip() => TextObject.GetEmpty();

        public override void OpenView()
        {
            if (!this.Permission.IsAuthorized)
                return;

            MobileParty mainParty = MobileParty.MainParty;

            if (ScreenManager.TopScreen is IChangeableScreen topScreen && topScreen.AnyUnsavedChanges())
                InformationManager.ShowInquiry(topScreen.CanChangesBeApplied() ? MapNavigationHelper.GetUnsavedChangedInquiry((Action)(() => ShipMenuHelper.OpenScreenAsShipMenuOfPlayer(mainParty, null))) : MapNavigationHelper.GetUnapplicableChangedInquiry());
            else
                MapNavigationHelper.SwitchToANewScreen((Action)(() => ShipMenuHelper.OpenScreenAsShipMenuOfPlayer(mainParty, null)));
        }

        public override void OpenView(params object[] parameters)
        {
            Debug.FailedAssert("Space ship menu shouldn't be opened with parameters from navigation", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.View\\Map\\Navigation\\NavigationElements\\EscapeMenuNavigationElement.cs", nameof(OpenView), 70);
            this.OpenView();
        }

        public override void GoToLink()
        {
        }
    }
}
