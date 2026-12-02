using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Election;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.Categories;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Clans;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.ShipMenu.ViewModels
{
    public class DockedShipsVM : ViewModel
    {
        private readonly Action _onRefresh;
        private bool _isSelected;
        private string _nameText;
        private string _locationText;
        private string _typeText;
        private MobileParty _party;
        private Settlement? _settlement;
        private DockedShipExchangeSortControllerVM _shipSortController;
        private MBBindingList<DockedShipsItemVM> _playerShips;
        private MBBindingList<DockedShipsItemVM> _settlementShips;
        private DockedShipsItemVM _currentSelectedShip;
        private bool _isAcceptableItemSelected;
        private string _noItemSelectedText;
        private string _forSaleCollapserText;
        private string _ownedCollapserText;
        private bool _inTown;

        public DockedShipsVM(Action onRefresh, MobileParty party)
        {
            this._onRefresh = onRefresh;
            this._inTown = false;
            this._party = party;
            this.GeneratePlayerShips(party);
            this.IsAcceptableItemSelected = false;
            this.ShipSortController = new DockedShipExchangeSortControllerVM(this._playerShips);

            if (this._playerShips.Count > 0)
                this.SetCurrentSelectedShip(this._playerShips[0]);

            this.RefreshValues();
        }

        public DockedShipsVM(Action onRefresh, MobileParty party, Settlement settlement)
        {
            this._onRefresh = onRefresh;
            this._inTown = true;
            this._party = party;
            this._settlement = settlement;
            this.GeneratePlayerShips(party, settlement);
            this.GenerateSettlementShips(settlement);
            this.IsAcceptableItemSelected = false;
            this.ShipSortController = new DockedShipExchangeSortControllerVM(this._playerShips);

            if (this._settlementShips?.Count > 0)
            {
                this.SetCurrentSelectedShip(this._settlementShips[0]);
            } else if (this._playerShips.Count > 0)
            {
                this.SetCurrentSelectedShip(this._playerShips[0]);
            } // Land on a 'Select ship' prompt if no ship is available

            this.RefreshValues();
        }

        private void GeneratePlayerShips(MobileParty party, Settlement? settlement = null)
        {
            MBBindingList<DockedShipsItemVM> items = new MBBindingList<DockedShipsItemVM>();

            Hero owner = party.LeaderHero;
            Dictionary<Hero, MBList<SpaceShip>> heroShips = SCCampaign.Current.CampaignObjectManager.HeroShips;
            if (heroShips.TryGetValue(owner, out MBList<SpaceShip> playerShips))
            {
                for (int i = 0; i < playerShips.Count; i++)
                {
                    items.Add(new DockedShipsItemVM(playerShips[i], new Action<DockedShipsItemVM>(this.OnShipSelection), new Action<DockedShipsItemVM>(this.OnRefreshLists), settlement));
                }

            } else
            {
                Debug.FailedAssert("Hero was not found in the dictionary", "DockedShipsVM");
                return;
            }

            this.PlayerShips = items;
        }

        private void GenerateSettlementShips(Settlement settlement)
        {
            MBBindingList<DockedShipsItemVM> items = new MBBindingList<DockedShipsItemVM>();

            if (!settlement.IsTown)
            {
                Debug.FailedAssert("The settlement is not a town.", "DockedShipsVM");
                return;
            }

            Dictionary<Settlement, MBList<SpaceShip>> allSettShips = SCCampaign.Current.CampaignObjectManager.SettlementShips;
            if (allSettShips.TryGetValue(settlement, out MBList<SpaceShip> townShips))
            {
                for (int i = 0; i < townShips.Count; i++)
                {
                    items.Add(new DockedShipsItemVM(townShips[i], new Action<DockedShipsItemVM>(this.OnShipSelection), new Action<DockedShipsItemVM>(this.OnRefreshLists), settlement));
                }
            }
            else
            {
                Debug.FailedAssert("Settlement was not found in the dictionary", "DockedShipsVM");
                return;
            }

            this.SettlementShips = items;
        }

        private void OnRefreshLists(DockedShipsItemVM shipItem)
        {
            SpaceShip ship = shipItem.Ship;
            this.GeneratePlayerShips(this._party, this._settlement);
            this.GenerateSettlementShips(this._settlement);

            DockedShipsItemVM? itemVM = null;
            if (this._playerShips == null)
                return;

            itemVM = this._playerShips.ToList().Find((e) => e.Ship == ship); // They don't have .find for an MBBindingList
            if (itemVM == null && this._settlementShips != null)
                itemVM = this._settlementShips.ToList().Find((e) => e.Ship == ship);

            if (itemVM != null)
                this.SetCurrentSelectedShip(itemVM);
        }

        public override void RefreshValues()
        {
            base.RefreshValues();
            //this.NameText = GameTexts.FindText("str_sort_by_name_label").ToString();
            this.NameText = "Name";
            this.TypeText = "Type";
            this.LocationText = "Location";
            this.NoItemSelectedText = "Select a Ship";
            this.OwnedCollapserText = "Owned";
            this.ForSaleCollapserText = "For Sale";
        }

        private void OnShipSelection(DockedShipsItemVM ship)
        {
            if (this._currentSelectedShip != ship)
            {
                this.SetCurrentSelectedShip(ship);
            }
            this._onRefresh();
        }

        private void SetCurrentSelectedShip(DockedShipsItemVM ship)
        {
            if (ship != this.CurrentSelectedShip)
            {
                if (this.CurrentSelectedShip != null)
                {
                    this.CurrentSelectedShip.IsSelected = false;
                }
                this.CurrentSelectedShip = ship;
                this.CurrentSelectedShip.IsSelected = true;
                this.IsAcceptableItemSelected = true;
            }
            this._onRefresh();
        }

        private void ExecuteLink(string link) => Campaign.Current.EncyclopediaManager.GoToLink(link);

        private void ExecuteRepairCurrentShip()
        {
            return;
        }

        private void ExecuteSellCurrentShip()
        {
            return;
        }

        public override void OnFinalize()
        {
            base.OnFinalize();
        }

        [DataSourceProperty]
        public DockedShipsItemVM CurrentSelectedShip
        {
            get
            {
                return this._currentSelectedShip;
            }
            set
            {
                if (value != this._currentSelectedShip)
                {
                    this._currentSelectedShip = value;
                    base.OnPropertyChangedWithValue<DockedShipsItemVM>(value, "CurrentSelectedShip");
                }
            }
        }

        [DataSourceProperty]
        public MBBindingList<DockedShipsItemVM> PlayerShips
        {
            get
            {
                return this._playerShips;
            }
            set
            {
                if (value != this._playerShips)
                {
                    this._playerShips = value;
                    base.OnPropertyChangedWithValue<MBBindingList<DockedShipsItemVM>>(value, "PlayerShips");
                }
            }
        }

        [DataSourceProperty]
        public MBBindingList<DockedShipsItemVM> SettlementShips
        {
            get
            {
                return this._settlementShips;
            }
            set
            {
                if (value != this._settlementShips)
                {
                    this._settlementShips = value;
                    base.OnPropertyChangedWithValue<MBBindingList<DockedShipsItemVM>>(value, "SettlementShips");
                }
            }
        }

        [DataSourceProperty]
        public bool IsAcceptableItemSelected
        {
            get
            {
                return this._isAcceptableItemSelected;
            }
            set
            {
                if (value != this._isAcceptableItemSelected)
                {
                    this._isAcceptableItemSelected = value;
                    base.OnPropertyChangedWithValue(value, "IsAcceptableItemSelected");
                }
            }
        }

        [DataSourceProperty]
        public bool IsSelected
        {
            get => this._isSelected;
            set
            {
                if (value == this._isSelected)
                    return;
                this._isSelected = value;
                this.OnPropertyChangedWithValue(value, nameof(IsSelected));
            }
        }

        [DataSourceProperty]
        public string NameText
        {
            get => this._nameText;
            set
            {
                if (!(value != this._nameText))
                    return;
                this._nameText = value;
                this.OnPropertyChangedWithValue<string>(value, nameof(NameText));
            }
        }

        [DataSourceProperty]
        public string LocationText
        {
            get => this._locationText;
            set
            {
                if (!(value != this._locationText))
                    return;
                this._locationText = value;
                this.OnPropertyChangedWithValue<string>(value, nameof(LocationText));
            }
        }

        [DataSourceProperty]
        public string TypeText
        {
            get => this._typeText;
            set
            {
                if (!(value != this._typeText))
                    return;
                this._typeText = value;
                this.OnPropertyChangedWithValue<string>(value, nameof(TypeText));
            }
        }

        [DataSourceProperty]
        public DockedShipExchangeSortControllerVM ShipSortController
        {
            get
            {
                return this._shipSortController;
            }
            set
            {
                if (value != this._shipSortController)
                {
                    this._shipSortController = value;
                    base.OnPropertyChangedWithValue<DockedShipExchangeSortControllerVM>(value, "ShipSortController");
                }
            }
        }

        [DataSourceProperty]
        public string NoItemSelectedText
        {
            get
            {
                return this._noItemSelectedText;
            }
            set
            {
                if (value != this._noItemSelectedText)
                {
                    this._noItemSelectedText = value;
                    base.OnPropertyChangedWithValue<string>(value, "NoItemSelectedText");
                }
            }
        }

        [DataSourceProperty]
        public string ForSaleCollapserText
        {
            get
            {
                return this._forSaleCollapserText;
            }
            set
            {
                if (value != this._forSaleCollapserText)
                {
                    this._forSaleCollapserText = value;
                    base.OnPropertyChangedWithValue<string>(value, "ForSaleCollapserText");
                }
            }
        }

        [DataSourceProperty]
        public string OwnedCollapserText
        {
            get
            {
                return this._ownedCollapserText;
            }
            set
            {
                if (value != this._ownedCollapserText)
                {
                    this._ownedCollapserText = value;
                    base.OnPropertyChangedWithValue<string>(value, "OwnedCollapserText");
                }
            }
        }
    }
}
