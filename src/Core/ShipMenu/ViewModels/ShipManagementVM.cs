using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.Categories;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Core.ViewModelCollection.Tutorial;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Library.Information;
using TaleWorlds.Localization;

namespace SeparatistCrisis.ShipMenu.ViewModels
{
    public class ShipManagementVM: ViewModel
    {
        private readonly Action _onClose;
        private readonly ShipMenuState _shipMenuState;
        private readonly Settlement? _settlement;
        private readonly int _categoryCount;
        private int _currentCategory;
        private InputKeyItemVM _doneInputKey;
        private InputKeyItemVM _previousTabInputKey;
        private InputKeyItemVM _nextTabInputKey;
        private bool _canSwitchTabs;
        private string _activeText;
        private string _dockedText;
        private bool _isActiveSelected;
        private bool _isDockedSelected;
        private ActiveShipVM _activeShip;
        private DockedShipsVM _dockedShips;
        private int _townGold;
        private bool _inTown;
        private string _screenHeader;

        public InputKeyItemVM DoneInputKey
        {
            get => this._doneInputKey;
            set
            {
                if (value == this._doneInputKey)
                    return;
                this._doneInputKey = value;
                this.OnPropertyChangedWithValue<InputKeyItemVM>(value, nameof(DoneInputKey));
            }
        }

        public InputKeyItemVM PreviousTabInputKey
        {
            get => this._previousTabInputKey;
            set
            {
                if (value == this._previousTabInputKey)
                    return;
                this._previousTabInputKey = value;
                this.OnPropertyChangedWithValue<InputKeyItemVM>(value, nameof(PreviousTabInputKey));
            }
        }

        public InputKeyItemVM NextTabInputKey
        {
            get => this._nextTabInputKey;
            set
            {
                if (value == this._nextTabInputKey)
                    return;
                this._nextTabInputKey = value;
                this.OnPropertyChangedWithValue<InputKeyItemVM>(value, nameof(NextTabInputKey));
            }
        }

        public ShipManagementVM(
          Action onClose,
          Action<Hero> showHeroOnMap,
          ShipMenuState shipMenuState)
        {
            this._onClose = onClose;
            this._shipMenuState = shipMenuState;
            this._settlement = shipMenuState?.MenuLogic.Settlement;
            this._townGold = this._settlement != null ? this._settlement.SettlementComponent.Gold : 0;
            this._inTown = this._settlement != null;
            this._screenHeader = this._inTown ? "Shipyard" : "Fleet";
            this._categoryCount = 2;
            this.ActiveShip = new ActiveShipVM(new Action(this.RefreshCategoryValues));

            MobileParty party = shipMenuState.MenuLogic.Party;
            if (shipMenuState.MenuMode == ShipMenuHelper.MenuMode.Settlement)
            {
                Settlement settlement = shipMenuState.MenuLogic.Settlement;
                this.DockedShips = new DockedShipsVM(new Action(this.RefreshCategoryValues), party, settlement);
                this.SetSelectedCategory(1);
            } else
            {
                this.DockedShips = new DockedShipsVM(new Action(this.RefreshCategoryValues), party);
                this.SetSelectedCategory(0);
            }

            this.RefreshCategoryValues();
        }

        [DataSourceProperty]
        public bool CanSwitchTabs
        {
            get => this._canSwitchTabs;
            set
            {
                if (value == this._canSwitchTabs)
                    return;
                this._canSwitchTabs = value;
                this.OnPropertyChangedWithValue(value, nameof(CanSwitchTabs));
            }
        }

        [DataSourceProperty]
        public ActiveShipVM ActiveShip
        {
            get
            {
                return this._activeShip;
            }
            set
            {
                if (value != this._activeShip)
                {
                    this._activeShip = value;
                    base.OnPropertyChangedWithValue<ActiveShipVM>(value, "ActiveShip");
                }
            }
        }

        [DataSourceProperty]
        public DockedShipsVM DockedShips
        {
            get
            {
                return this._dockedShips;
            }
            set
            {
                if (value != this._dockedShips)
                {
                    this._dockedShips = value;
                    base.OnPropertyChangedWithValue<DockedShipsVM>(value, "DockedShips");
                }
            }
        }

        [DataSourceProperty]
        public bool IsActiveSelected
        {
            get => this._isActiveSelected;
            set
            {
                if (value == this._isActiveSelected)
                    return;
                this._isActiveSelected = value;
                this.OnPropertyChangedWithValue(value, nameof(IsActiveSelected));
            }
        }

        [DataSourceProperty]
        public bool IsDockedSelected
        {
            get => this._isDockedSelected;
            set
            {
                if (value == this._isDockedSelected)
                    return;
                this._isDockedSelected = value;
                this.OnPropertyChangedWithValue(value, nameof(IsDockedSelected));
            }
        }

        [DataSourceProperty]
        public string ActiveText
        {
            get => this._activeText;
            set
            {
                if (!(value != this._activeText))
                    return;
                this._activeText = value;
                this.OnPropertyChangedWithValue<string>(value, nameof(ActiveText));
            }
        }

        [DataSourceProperty]
        public string DockedText
        {
            get => this._dockedText;
            set
            {
                if (!(value != this._dockedText))
                    return;
                this._dockedText = value;
                this.OnPropertyChangedWithValue<string>(value, nameof(DockedText));
            }
        }

        [DataSourceProperty]
        public string ScreenHeader
        {
            get => this._screenHeader;
            set
            {
                if (!(value != this._screenHeader))
                    return;
                this._screenHeader = value;
                this.OnPropertyChangedWithValue<string>(value, nameof(ScreenHeader));
            }
        }

        [DataSourceProperty]
        public bool InTown
        {
            get => this._inTown;
            set
            {
                if (value == this._inTown)
                    return;
                this._inTown = value;
                this.OnPropertyChangedWithValue(value, nameof(InTown));
            }
        }

        [DataSourceProperty]
        public int TownGold
        {
            get => this._townGold;
            set
            {
                if (!(value != this._townGold))
                    return;
                this._townGold = value;
                this.OnPropertyChangedWithValue(value, nameof(TownGold));
            }
        }

        public override void RefreshValues()
        {
            base.RefreshValues();
            // this.MembersText = GameTexts.FindText("str_members").ToString();
            this.ActiveText = "Under Construction";
            this.DockedText = "Docked";
            if (this._settlement != null)
                this.TownGold = this._settlement.SettlementComponent.Gold;
        }

        public void SelectPreviousCategory()
        {
            this.SetSelectedCategory(this._currentCategory == 0 ? this._categoryCount - 1 : this._currentCategory - 1);
        }

        public void SelectNextCategory()
        {
            this.SetSelectedCategory((this._currentCategory + 1) % this._categoryCount);
        }

        public void SetSelectedCategory(int index)
        {
            this.ActiveShip.IsSelected = false;
            this.DockedShips.IsSelected = false;
            this._currentCategory = index;
            switch (index)
            {
                case 1:
                    this.DockedShips.IsSelected = true;
                    break;
                default:
                    this._currentCategory = 0;
                    this.ActiveShip.IsSelected = true;
                    break;
            }
            this.IsActiveSelected = this.ActiveShip.IsSelected;
            this.IsDockedSelected = this.DockedShips.IsSelected;
        }

        public void RefreshCategoryValues()
        {
            //this.ClanFiefs.RefreshAllLists();
            //this.ClanMembers.RefreshMembersList();
            //this.ClanParties.RefreshPartiesList();
            //this.ClanIncome.RefreshList();
            this.RefreshValues();
        }

        public void ExecuteClose() => this._onClose();

        public override void OnFinalize()
        {
            base.OnFinalize();
        }

        public void SetDoneInputKey(HotKey hotkey)
        {
            this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
        }

        public void SetPreviousTabInputKey(HotKey hotkey)
        {
            this.PreviousTabInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
        }

        public void SetNextTabInputKey(HotKey hotkey)
        {
            this.NextTabInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
        }
    }
}
