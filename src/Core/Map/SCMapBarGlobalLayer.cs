using SandBox.View.Map;
using SeparatistCrisis.Map.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.ViewModelCollection.ArmyManagement;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Engine.Screens;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.Map
{
    public class SCMapBarGlobalLayer: GlobalLayer
    {
        public bool IsInArmyManagement
        {
            get
            {
                return this._armyManagementLayer != null && this._armyManagementVM != null;
            }
        }

        public SCMapBarGlobalLayer(MapScreen mapScreen, INavigationHandler navigationHandler, INavigationHandler secondaryNavHandler, float contextAlphaModifider)
        {
            this._mapScreen = mapScreen;
            this._mapNavigationHandler = navigationHandler;
            this._secondaryMapNavigationHandler = secondaryNavHandler;
            this._contextAlphaModifider = contextAlphaModifider;
            this._mapScreen.NavigationHandler = navigationHandler;
        }

        public void Initialize(SCMapBarVM dataSource)
        {
            this._dataSource = dataSource;
            this._dataSource.Initialize(this._mapNavigationHandler, this._secondaryMapNavigationHandler, this._mapScreen, new Func<MapBarShortcuts>(this.GetMapBarShortcuts), new Action(this.OpenArmyManagement));
            this._gauntletLayer = new GauntletLayer("MapBar", 202, false);
            base.Layer = this._gauntletLayer;
            this._mapBarCategory = UIResourceManager.LoadSpriteCategory("ui_mapbar");
            this._movie = this._gauntletLayer.LoadMovie("MapBar", this._dataSource);
            this._encyclopediaManager = this._mapScreen.EncyclopediaScreenManager;
        }

        public void OnFinalize()
        {
            if (this._gauntletLayer != null)
            {
                if (this._gauntletArmyManagementMovie != null)
                {
                    this._gauntletLayer.ReleaseMovie(this._gauntletArmyManagementMovie);
                }
                if (this._movie != null)
                {
                    this._gauntletLayer.ReleaseMovie(this._movie);
                }
            }
            ArmyManagementVM armyManagementVM = this._armyManagementVM;
            if (armyManagementVM != null)
            {
                armyManagementVM.OnFinalize();
            }
            this._dataSource.OnFinalize();
            this._mapBarCategory.Unload();
            this._armyManagementVM = null;
            this._gauntletLayer = null;
            this._dataSource = null;
            this._encyclopediaManager = null;
            this._mapScreen = null;
        }

        public void OnMapConversationStarted()
        {
            if (this._gauntletLayer != null)
            {
                ScreenManager.SetSuspendLayer(this._gauntletLayer, true);
            }
        }

        public void OnMapConversationOver()
        {
            if (this._gauntletLayer != null)
            {
                ScreenManager.SetSuspendLayer(this._gauntletLayer, false);
            }
        }

        public void Refresh()
        {
            SCMapBarVM dataSource = this._dataSource;
            if (dataSource == null)
            {
                return;
            }
            dataSource.OnRefresh();
        }

        private MapBarShortcuts GetMapBarShortcuts()
        {
            return new MapBarShortcuts
            {
                FastForwardHotkey = Game.Current.GameTextManager.GetHotKeyGameText("MapHotKeyCategory", 62).ToString(),
                PauseHotkey = Game.Current.GameTextManager.GetHotKeyGameText("MapHotKeyCategory", 60).ToString(),
                PlayHotkey = Game.Current.GameTextManager.GetHotKeyGameText("MapHotKeyCategory", 61).ToString()
            };
        }

        protected override void OnTick(float dt)
        {
            base.OnTick(dt);
            this._gauntletLayer.UIContext.ContextAlpha = TaleWorlds.Library.MathF.Lerp(this._gauntletLayer.UIContext.ContextAlpha, this._contextAlphaTarget, dt * this._contextAlphaModifider, 1E-05f);
            Game game = Game.Current;
            GameState gameState = (game != null) ? game.GameStateManager.ActiveState : null;
            ScreenBase topScreen = ScreenManager.TopScreen;
            INavigationHandler mapNavigationHandler = this._mapNavigationHandler;
            bool flag = mapNavigationHandler != null && mapNavigationHandler.IsAnyElementActive();
            if (topScreen is MapScreen || flag)
            {
                this._dataSource.IsEnabled = true;
                this._dataSource.CurrentScreen = topScreen.GetType().Name;
                bool flag2 = ScreenManager.TopScreen is MapScreen;
                this._dataSource.MapTimeControl.IsInMap = flag2;
                base.Layer.InputRestrictions.SetInputRestrictions(false, InputUsageMask.All);
                if (!(gameState is MapState))
                {
                    this._dataSource.MapTimeControl.IsCenterPanelEnabled = false;
                    if (flag)
                    {
                        this.HandlePanelSwitching();
                    }
                    this._contextAlphaTarget = 1f;
                }
                else
                {
                    MapState mapState = (MapState)gameState;
                    if (flag2)
                    {
                        MapScreen mapScreen = ScreenManager.TopScreen as MapScreen;
                        mapScreen.SetIsBarExtended(this._dataSource.MapInfo.IsInfoBarExtended);
                        this._dataSource.MapTimeControl.IsInRecruitment = mapScreen.IsInRecruitment;
                        this._dataSource.MapTimeControl.IsInBattleSimulation = mapScreen.IsInBattleSimulation;
                        MapTimeControlVM mapTimeControl = this._dataSource.MapTimeControl;
                        MapEncyclopediaView encyclopediaManager = this._encyclopediaManager;
                        mapTimeControl.IsEncyclopediaOpen = (encyclopediaManager != null && encyclopediaManager.IsEncyclopediaOpen);
                        this._dataSource.MapTimeControl.IsInArmyManagement = mapScreen.IsInArmyManagement;
                        this._dataSource.MapTimeControl.IsInTownManagement = mapScreen.IsInTownManagement;
                        this._dataSource.MapTimeControl.IsInHideoutTroopManage = mapScreen.IsInHideoutTroopManage;
                        this._dataSource.MapTimeControl.IsInCampaignOptions = mapScreen.IsInCampaignOptions;
                        this._dataSource.MapTimeControl.IsEscapeMenuOpened = mapScreen.IsEscapeMenuOpened;
                        this._dataSource.MapTimeControl.IsMarriageOfferPopupActive = mapScreen.IsMarriageOfferPopupActive;
                        this._dataSource.MapTimeControl.IsHeirSelectionPopupActive = mapScreen.IsHeirSelectionPopupActive;
                        this._dataSource.MapTimeControl.IsMapCheatsActive = mapScreen.IsMapCheatsActive;
                        this._dataSource.MapTimeControl.IsMapIncidentActive = mapScreen.IsMapIncidentActive;
                        this._dataSource.MapTimeControl.IsOverlayContextMenuEnabled = mapScreen.IsOverlayContextMenuEnabled;
                        MapConversationView mapView = mapScreen.GetMapView<MapConversationView>();
                        if (((mapView != null) ? mapView.ConversationMission : null) != null)
                        {
                            this._contextAlphaTarget = 0f;
                        }
                        else
                        {
                            this._contextAlphaTarget = 1f;
                        }
                        if (this._armyManagementVM != null)
                        {
                            this.HandleArmyManagementInput();
                        }
                    }
                    else
                    {
                        this._dataSource.MapTimeControl.IsCenterPanelEnabled = false;
                    }
                }
                this._dataSource.Tick(dt);
                return;
            }
            this._dataSource.IsEnabled = false;
            base.Layer.InputRestrictions.ResetInputRestrictions();
        }

        private void HandleArmyManagementInput()
        {
            if (this._armyManagementLayer.Input.IsHotKeyReleased("Exit"))
            {
                UISoundsHelper.PlayUISound("event:/ui/default");
                this._armyManagementVM.ExecuteCancel();
                return;
            }
            if (this._armyManagementLayer.Input.IsHotKeyReleased("Confirm"))
            {
                UISoundsHelper.PlayUISound("event:/ui/default");
                this._armyManagementVM.ExecuteDone();
                return;
            }
            if (this._armyManagementLayer.Input.IsHotKeyReleased("Reset"))
            {
                UISoundsHelper.PlayUISound("event:/ui/default");
                this._armyManagementVM.ExecuteReset();
                return;
            }
            if (this._armyManagementLayer.Input.IsHotKeyReleased("RemoveParty") && this._armyManagementVM.FocusedItem != null)
            {
                UISoundsHelper.PlayUISound("event:/ui/default");
                this._armyManagementVM.FocusedItem.ExecuteAction();
            }
        }

        private void HandlePanelSwitching()
        {
            GauntletLayer gauntletLayer = ScreenManager.TopScreen.FindLayer<GauntletLayer>();
            SceneLayer sceneLayer = ScreenManager.TopScreen.FindLayer<SceneLayer>();
            if (((gauntletLayer != null) ? gauntletLayer.Input : null) != null && !gauntletLayer.IsFocusedOnInput() && ScreenManager.FocusedLayer == gauntletLayer)
            {
                this.HandlePanelSwitchingInput(gauntletLayer.Input);
                return;
            }
            if (((sceneLayer != null) ? sceneLayer.Input : null) != null && ScreenManager.FocusedLayer == sceneLayer)
            {
                this.HandlePanelSwitchingInput(sceneLayer.Input);
            }
        }

        protected virtual bool HandlePanelSwitchingInput(InputContext inputContext)
        {
            if (inputContext.IsGameKeyReleased(37) && !this._mapNavigationHandler.IsActive(MapNavigationItemType.CharacterDeveloper))
            {
                INavigationHandler mapNavigationHandler = this._mapNavigationHandler;
                if (mapNavigationHandler != null)
                {
                    mapNavigationHandler.OpenCharacterDeveloper();
                }
                return true;
            }
            if (inputContext.IsGameKeyReleased(43) && !this._mapNavigationHandler.IsActive(MapNavigationItemType.Party))
            {
                INavigationHandler mapNavigationHandler2 = this._mapNavigationHandler;
                if (mapNavigationHandler2 != null)
                {
                    mapNavigationHandler2.OpenParty();
                }
                return true;
            }
            if (inputContext.IsGameKeyReleased(42) && !this._mapNavigationHandler.IsActive(MapNavigationItemType.Quest))
            {
                INavigationHandler mapNavigationHandler3 = this._mapNavigationHandler;
                if (mapNavigationHandler3 != null)
                {
                    mapNavigationHandler3.OpenQuests();
                }
                return true;
            }
            if (inputContext.IsGameKeyReleased(38) && !this._mapNavigationHandler.IsActive(MapNavigationItemType.Inventory))
            {
                INavigationHandler mapNavigationHandler4 = this._mapNavigationHandler;
                if (mapNavigationHandler4 != null)
                {
                    mapNavigationHandler4.OpenInventory();
                }
                return true;
            }
            if (inputContext.IsGameKeyReleased(41) && !this._mapNavigationHandler.IsActive(MapNavigationItemType.Clan))
            {
                INavigationHandler mapNavigationHandler5 = this._mapNavigationHandler;
                if (mapNavigationHandler5 != null)
                {
                    mapNavigationHandler5.OpenClan();
                }
                return true;
            }
            if (inputContext.IsGameKeyReleased(40) && !this._mapNavigationHandler.IsActive(MapNavigationItemType.Kingdom))
            {
                INavigationHandler mapNavigationHandler6 = this._mapNavigationHandler;
                if (mapNavigationHandler6 != null)
                {
                    mapNavigationHandler6.OpenKingdom();
                }
                return true;
            }
            return false;
        }

        private void OpenArmyManagement()
        {
            if (this._gauntletLayer != null)
            {
                this._armyManagementLayer = new GauntletLayer("MapBar_ArmyManagement", 300, false);
                this._armyManagementCategory = UIResourceManager.LoadSpriteCategory("ui_armymanagement");
                this._armyManagementVM = new ArmyManagementVM(new Action(this.CloseArmyManagement));
                this._gauntletArmyManagementMovie = this._armyManagementLayer.LoadMovie("ArmyManagement", this._armyManagementVM);
                this._armyManagementLayer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
                this._armyManagementLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("Generic"));
                this._armyManagementLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
                this._armyManagementLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericCampaignPanelsGameKeyCategory"));
                this._armyManagementLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("ArmyManagementHotkeyCategory"));
                this._armyManagementLayer.IsFocusLayer = true;
                ScreenManager.TrySetFocus(this._armyManagementLayer);
                this._mapScreen.AddLayer(this._armyManagementLayer);
                this._armyManagementVM.SetCancelInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Exit"));
                this._armyManagementVM.SetDoneInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Confirm"));
                this._armyManagementVM.SetResetInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Reset"));
                this._armyManagementVM.SetRemoveInputKey(HotKeyManager.GetCategory("ArmyManagementHotkeyCategory").GetHotKey("RemoveParty"));
                this._timeControlModeBeforeArmyManagementOpened = Campaign.Current.TimeControlMode;
                Campaign.Current.TimeControlMode = CampaignTimeControlMode.Stop;
                Campaign.Current.SetTimeControlModeLock(true);
                MapScreen mapScreen;
                if ((mapScreen = (ScreenManager.TopScreen as MapScreen)) != null)
                {
                    mapScreen.SetIsInArmyManagement(true);
                }
            }
        }

        private void CloseArmyManagement()
        {
            this._armyManagementVM.OnFinalize();
            this._armyManagementLayer.ReleaseMovie(this._gauntletArmyManagementMovie);
            this._mapScreen.RemoveLayer(this._armyManagementLayer);
            this._armyManagementCategory.Unload();
            Game.Current.EventManager.TriggerEvent<TutorialContextChangedEvent>(new TutorialContextChangedEvent(TutorialContexts.MapWindow));
            this._gauntletArmyManagementMovie = null;
            this._armyManagementVM = null;
            this._armyManagementLayer = null;
            Campaign.Current.SetTimeControlModeLock(false);
            Campaign.Current.TimeControlMode = this._timeControlModeBeforeArmyManagementOpened;
            MapScreen mapScreen;
            if ((mapScreen = (ScreenManager.TopScreen as MapScreen)) != null)
            {
                mapScreen.SetIsInArmyManagement(false);
            }
        }

        public bool IsEscaped()
        {
            if (this._armyManagementVM != null)
            {
                this._armyManagementVM.ExecuteCancel();
                return true;
            }
            return false;
        }

        protected SCMapBarVM _dataSource;

        protected GauntletLayer _gauntletLayer;

        protected GauntletMovieIdentifier _movie;

        protected SpriteCategory _mapBarCategory;

        protected MapScreen _mapScreen;

        protected INavigationHandler _mapNavigationHandler;

        protected INavigationHandler _secondaryMapNavigationHandler;

        protected MapEncyclopediaView _encyclopediaManager;

        protected float _contextAlphaTarget = 1f;

        protected float _contextAlphaModifider;

        private GauntletLayer _armyManagementLayer;

        private SpriteCategory _armyManagementCategory;

        private ArmyManagementVM _armyManagementVM;

        private GauntletMovieIdentifier _gauntletArmyManagementMovie;

        private CampaignTimeControlMode _timeControlModeBeforeArmyManagementOpened;
    }
}
