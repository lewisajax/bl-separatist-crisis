using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Core.ViewModelCollection.Tutorial;
using TaleWorlds.Library;
using TaleWorlds.Library.EventSystem;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Map.ViewModels
{
    public class SCMapBarVM : ViewModel
    {
        protected INavigationHandler _navigationHandler;
        protected INavigationHandler _secondaryNavHandler;
        private IMapStateHandler _mapStateHandler;
        private Action _openArmyManagement;
        private float _refreshTimeSpan;
        private string _latestTutorialElementID;
        private bool _isGatherArmyVisible;
        private MapInfoVM _mapInfo;
        private MapTimeControlVM _mapTimeControl;
        private MapNavigationVM _mapNavigation;
        private SCSecondaryMapNavigationVM _secondaryMapNavigation;
        private bool _isEnabled;
        private bool _isCameraCentered;
        private bool _canGatherArmy;
        private bool _isInInfoMode;
        private string _currentScreen;
        private HintViewModel _gatherArmyHint;
        private ElementNotificationVM _tutorialNotification;

        protected virtual MapInfoVM CreateInfoVM() => new MapInfoVM();

        public void Initialize(
          INavigationHandler navigationHandler,
          INavigationHandler secondaryNavHandler,
          IMapStateHandler mapStateHandler,
          Func<MapBarShortcuts> getMapBarShortcuts,
          Action openArmyManagement)
        {
            this._navigationHandler = navigationHandler;
            this._secondaryNavHandler = secondaryNavHandler;
            this._refreshTimeSpan = Campaign.Current.GetSimplifiedTimeControlMode() == CampaignTimeControlMode.UnstoppableFastForward ? 0.1f : 2f;
            this._openArmyManagement = openArmyManagement;
            this._mapStateHandler = mapStateHandler;
            this.TutorialNotification = new ElementNotificationVM();
            this.MapInfo = this.CreateInfoVM();
            this.MapTimeControl = new MapTimeControlVM(getMapBarShortcuts, new Action(this.OnTimeControlChange), (Action)(() => mapStateHandler.ResetCamera(false, false)));
            this.MapNavigation = new MapNavigationVM(navigationHandler, getMapBarShortcuts);
            this.SecondaryMapNavigation = new SCSecondaryMapNavigationVM((SCSecondaryMapNavigationHandler)secondaryNavHandler, getMapBarShortcuts);
            this.GatherArmyHint = new HintViewModel();
            this.OnRefresh();
            this.IsEnabled = true;
            Game.Current.EventManager.RegisterEvent<TutorialNotificationElementChangeEvent>(new Action<TutorialNotificationElementChangeEvent>(this.OnTutorialNotificationElementIDChange));
        }

        public override void RefreshValues()
        {
            base.RefreshValues();
            this.MapInfo.RefreshValues();
            this.MapTimeControl.RefreshValues();
            this.MapNavigation.RefreshValues();
            this.SecondaryMapNavigation.RefreshValues();
        }

        public void OnRefresh()
        {
            this.MapInfo.Refresh();
            this.MapTimeControl.Refresh();
            this.MapNavigation.Refresh();
            this.SecondaryMapNavigation.Refresh();
        }

        public void Tick(float dt)
        {
            int simplifiedTimeControlMode = (int)Campaign.Current.GetSimplifiedTimeControlMode();
            this._refreshTimeSpan -= dt;
            if ((double)this._refreshTimeSpan < 0.0)
            {
                this.OnRefresh();
                this._refreshTimeSpan = simplifiedTimeControlMode == 2 ? 0.1f : 0.2f;
            }
            this.MapInfo.Tick();
            this.MapTimeControl.Tick();
            this.MapNavigation.Tick();
            this.SecondaryMapNavigation.Tick();
            if (this._mapStateHandler != null)
                this.IsCameraCentered = this._mapStateHandler.IsCameraLockedToPlayerParty();
            this.IsGatherArmyVisible = this.GetIsGatherArmyVisible();
            if (!this.IsGatherArmyVisible)
                return;
            this.UpdateCanGatherArmyAndReason();
        }

        private void UpdateCanGatherArmyAndReason()
        {
            TextObject disabledReason;
            this.CanGatherArmy = Campaign.Current.Models.ArmyManagementCalculationModel.CanPlayerCreateArmy(out disabledReason);
            this.GatherArmyHint.HintText = disabledReason;
        }

        private bool GetIsGatherArmyVisible()
        {
            return this.MapTimeControl.IsInMap && MobileParty.MainParty?.Army == null && !Hero.MainHero.IsPrisoner && Hero.MainHero.PartyBelongedTo != null && MobileParty.MainParty.MapEvent == null && this.MapTimeControl.IsCenterPanelEnabled;
        }

        private void OnTimeControlChange()
        {
            this._refreshTimeSpan = Campaign.Current.GetSimplifiedTimeControlMode() == CampaignTimeControlMode.UnstoppableFastForward ? 0.1f : 2f;
        }

        private void ExecuteResetCamera() => this._mapStateHandler?.FastMoveCameraToMainParty();

        public void ExecuteArmyManagement() => this._openArmyManagement();

        private void OnTutorialNotificationElementIDChange(TutorialNotificationElementChangeEvent obj)
        {
            if (!(obj.NewNotificationElementID != this._latestTutorialElementID))
                return;
            if (this._latestTutorialElementID != null)
                this.TutorialNotification.ElementID = string.Empty;
            this._latestTutorialElementID = obj.NewNotificationElementID;
            if (this._latestTutorialElementID == null)
                return;
            this.TutorialNotification.ElementID = this._latestTutorialElementID;
            if (!(this._latestTutorialElementID == "PartySpeedLabel") || this.MapInfo.IsInfoBarExtended)
                return;
            this.MapInfo.IsInfoBarExtended = true;
        }

        public override void OnFinalize()
        {
            base.OnFinalize();
            this._mapStateHandler = (IMapStateHandler)null;
            this._mapNavigation?.OnFinalize();
            this._secondaryMapNavigation?.OnFinalize();
            this._mapTimeControl?.OnFinalize();
            this._mapInfo = (MapInfoVM)null;
            this._mapNavigation = (MapNavigationVM)null;
            this._secondaryMapNavigation = (SCSecondaryMapNavigationVM)null;
            this._mapTimeControl = (MapTimeControlVM)null;
            Game.Current?.EventManager?.UnregisterEvent<TutorialNotificationElementChangeEvent>(new Action<TutorialNotificationElementChangeEvent>(this.OnTutorialNotificationElementIDChange));
        }

        [DataSourceProperty]
        public MapInfoVM MapInfo
        {
            get => this._mapInfo;
            set
            {
                if (value == this._mapInfo)
                    return;
                this._mapInfo = value;
                this.OnPropertyChangedWithValue<MapInfoVM>(value, nameof(MapInfo));
            }
        }

        [DataSourceProperty]
        public MapTimeControlVM MapTimeControl
        {
            get => this._mapTimeControl;
            set
            {
                if (value == this._mapTimeControl)
                    return;
                this._mapTimeControl = value;
                this.OnPropertyChangedWithValue<MapTimeControlVM>(value, nameof(MapTimeControl));
            }
        }

        [DataSourceProperty]
        public MapNavigationVM MapNavigation
        {
            get => this._mapNavigation;
            set
            {
                if (value == this._mapNavigation)
                    return;
                this._mapNavigation = value;
                this.OnPropertyChangedWithValue<MapNavigationVM>(value, nameof(MapNavigation));
            }
        }

        [DataSourceProperty]
        public SCSecondaryMapNavigationVM SecondaryMapNavigation
        {
            get => this._secondaryMapNavigation;
            set
            {
                if (value == this._secondaryMapNavigation)
                    return;
                this._secondaryMapNavigation = value;
                this.OnPropertyChangedWithValue<SCSecondaryMapNavigationVM>(value, nameof(SecondaryMapNavigation));
            }
        }

        [DataSourceProperty]
        public bool IsGatherArmyVisible
        {
            get => this._isGatherArmyVisible;
            set
            {
                if (value == this._isGatherArmyVisible)
                    return;
                this._isGatherArmyVisible = value;
                this.OnPropertyChangedWithValue(value, nameof(IsGatherArmyVisible));
            }
        }

        [DataSourceProperty]
        public bool IsInInfoMode
        {
            get => this._isInInfoMode;
            set
            {
                if (value == this._isInInfoMode)
                    return;
                this._isInInfoMode = value;
                this.OnPropertyChangedWithValue(value, nameof(IsInInfoMode));
            }
        }

        [DataSourceProperty]
        public bool IsEnabled
        {
            get => this._isEnabled;
            set
            {
                if (value == this._isEnabled)
                    return;
                this._isEnabled = value;
                this.OnPropertyChangedWithValue(value, nameof(IsEnabled));
            }
        }

        [DataSourceProperty]
        public bool CanGatherArmy
        {
            get => this._canGatherArmy;
            set
            {
                if (value == this._canGatherArmy)
                    return;
                this._canGatherArmy = value;
                this.OnPropertyChangedWithValue(value, nameof(CanGatherArmy));
            }
        }

        [DataSourceProperty]
        public HintViewModel GatherArmyHint
        {
            get => this._gatherArmyHint;
            set
            {
                if (value == this._gatherArmyHint)
                    return;
                this._gatherArmyHint = value;
                this.OnPropertyChangedWithValue<HintViewModel>(value, nameof(GatherArmyHint));
            }
        }

        [DataSourceProperty]
        public bool IsCameraCentered
        {
            get => this._isCameraCentered;
            set
            {
                if (value == this._isCameraCentered)
                    return;
                this._isCameraCentered = value;
                this.OnPropertyChangedWithValue(value, nameof(IsCameraCentered));
            }
        }

        [DataSourceProperty]
        public string CurrentScreen
        {
            get => this._currentScreen;
            set
            {
                if (!(this._currentScreen != value))
                    return;
                this._currentScreen = value;
                this.OnPropertyChangedWithValue<string>(value, nameof(CurrentScreen));
            }
        }

        [DataSourceProperty]
        public ElementNotificationVM TutorialNotification
        {
            get => this._tutorialNotification;
            set
            {
                if (value == this._tutorialNotification)
                    return;
                this._tutorialNotification = value;
                this.OnPropertyChangedWithValue<ElementNotificationVM>(value, nameof(TutorialNotification));
            }
        }
    }
}
