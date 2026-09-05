using Helpers;
using SandBox.View.Map;
using SeparatistCrisis.ShipMenu.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.Categories;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.ShipMenu.Views
{
    [GameStateScreen(typeof(ShipMenuState))]
    public class GauntletShipMenuScreen: ScreenBase, IShipMenuStateHandler, IGameStateListener
    {
        protected GauntletLayer _gauntletLayer;
        protected SpriteCategory _clanCategory;
        protected readonly ShipMenuState _shipMenuState;

        public ShipManagementVM _dataSource { get; private set; }

        public GauntletShipMenuScreen(ShipMenuState shipMenuState) => this._shipMenuState = shipMenuState;

        protected virtual ShipManagementVM CreateDataSource()
        {
            return new ShipManagementVM(
                new Action(this.CloseShipScreen), 
                new Action<Hero>(this.ShowPlanetOnMap));
        }

        protected override void OnInitialize()
        {
            base.OnInitialize();
            InformationManager.HideAllMessages();
        }

        protected override void OnFrameTick(float dt)
        {
            base.OnFrameTick(dt);
            LoadingWindow.DisableGlobalLoadingWindow();
            ShipManagementVM dataSource1 = this._dataSource;
            dataSource1.CanSwitchTabs = true;
            ShipManagementVM dataSource2 = this._dataSource;
            
            if (this._gauntletLayer.Input.IsHotKeyReleased("Exit"))
            {
                this.CloseShipScreen();
            }
            else if (this._gauntletLayer.Input.IsGameKeyPressed(41) || this._gauntletLayer.Input.IsHotKeyReleased("Confirm"))
            {
                this.CloseShipScreen();
            }
            else
            {
                if (!this._dataSource.CanSwitchTabs)
                    return;
                if (this._gauntletLayer.Input.IsHotKeyReleased("SwitchToPreviousTab"))
                {
                    UISoundsHelper.PlayUISound("event:/ui/tab");
                    this._dataSource.SelectPreviousCategory();
                }
                else
                {
                    if (!this._gauntletLayer.Input.IsHotKeyReleased("SwitchToNextTab"))
                        return;
                    UISoundsHelper.PlayUISound("event:/ui/tab");
                    this._dataSource.SelectNextCategory();
                }
            }
        }

        void IGameStateListener.OnActivate()
        {
            base.OnActivate();
            this._clanCategory = UIResourceManager.LoadSpriteCategory("ui_clan");
            this._gauntletLayer = new GauntletLayer("ShipScreen", 1, true);
            this._gauntletLayer.InputRestrictions.SetInputRestrictions();
            this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
            this._gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericCampaignPanelsGameKeyCategory"));
            this._gauntletLayer.IsFocusLayer = true;
            ScreenManager.TrySetFocus((ScreenLayer)this._gauntletLayer);
            this.AddLayer((ScreenLayer)this._gauntletLayer);
            this._dataSource = this.CreateDataSource();
            this._dataSource.SetPreviousTabInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("SwitchToPreviousTab"));
            this._dataSource.SetNextTabInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("SwitchToNextTab"));
           
            this._gauntletLayer.LoadMovie("ShipScreen", (ViewModel)this._dataSource);
            UISoundsHelper.PlayUISound("event:/ui/panels/panel_clan_open");
            this._gauntletLayer.GamepadNavigationContext.GainNavigationAfterFrames(2, (Func<bool>)null);
        }

        protected void ShowPlanetOnMap(Hero hero)
        {
            this.CloseShipScreen();
            MapScreen.Instance.FastMoveCameraToPosition(hero.GetCampaignPosition());
        }

        void IGameStateListener.OnDeactivate()
        {
            this.OnDeactivate();
            this.RemoveLayer((ScreenLayer)this._gauntletLayer);
            this._gauntletLayer.IsFocusLayer = false;
            ScreenManager.TryLoseFocus((ScreenLayer)this._gauntletLayer);
            Game.Current.EventManager.TriggerEvent<TutorialContextChangedEvent>(new TutorialContextChangedEvent(TutorialContexts.None));
        }

        void IGameStateListener.OnInitialize()
        {
        }

        void IGameStateListener.OnFinalize()
        {
            this._clanCategory.Unload();
            this._dataSource.OnFinalize();
            this._dataSource = (ShipManagementVM)null;
            this._gauntletLayer = (GauntletLayer)null;
        }

        protected override void OnActivate()
        {
            base.OnActivate();
            this._dataSource?.RefreshCategoryValues();
        }

        protected void CloseShipScreen()
        {
            Game.Current.GameStateManager.PopState();
            UISoundsHelper.PlayUISound("event:/ui/default");
        }
    }
}
