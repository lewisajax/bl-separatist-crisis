using Helpers;
using JetBrains.Annotations;
using SeparatistCrisis.Behaviors;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.ShipMenu;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.KingdomManagement.Clans;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.ShipMenu.ViewModels
{
    public class DockedShipsItemVM : ViewModel
    {
        private string _nameText;
        private string _typeText;
        private string _locationText;
        private bool _isSelected;
        private SpaceShipCampaignBehavior _shipCampaignBehavior;
        private SpaceShip _shipEntity;
        private readonly Action<DockedShipsItemVM> _onSelect;
        private readonly Action<DockedShipsItemVM> _refreshLists;
        private MBBindingList<SelectableShipItemPropertyVM> _itemProperties;
        private ShipImageIdentifierVM _visual;
        private bool _inTown;
        private Settlement? _town;

        private HintViewModel _makeActiveShipHint;
        private int _repairShipCost;
        private string _makeActiveShipActionText;
        private string _makeActiveShipActionExplanationText;
        private bool _canMakeActiveCurrentShip;

        private HintViewModel _sellShipHint;
        private string _sellShipActionText;
        private int _sellShipCost;
        private string _sellShipActionExplanationText;
        private bool _canSellCurrentShip;

        private HintViewModel _buyShipHint;
        private string _buyShipActionText;
        private int _buyShipCost;
        private string _buyShipActionExplanationText;
        private bool _canBuyCurrentShip;

        private bool _isOwned;
        private bool _isTradeable;
        private bool _isActive;

        public SpaceShip Ship => this._shipEntity;

        public DockedShipsItemVM(SpaceShip shipEntity, Action<DockedShipsItemVM> onSelect, Action<DockedShipsItemVM> refreshLists, Settlement? town = null) 
        {
            this._shipEntity = shipEntity;
            this._onSelect = onSelect;
            this._refreshLists = refreshLists;
            this._inTown = town != null;
            this._town = town;
            this._shipCampaignBehavior = Campaign.Current.GetCampaignBehavior<SpaceShipCampaignBehavior>();
            this.ItemProperties = new MBBindingList<SelectableShipItemPropertyVM>();
            this.Visual = new ShipImageIdentifierVM(this.Ship.Mesh);
            this.SellShipHint = new HintViewModel(new TextObject("Sell Ship"));
            this.BuyShipHint = new HintViewModel(new TextObject("Buy Ship"));
            this.MakeActiveShipHint = new HintViewModel(new TextObject("Make Active"));
            this.RefreshValues();
            this.Refresh();
        }

        public override void RefreshValues()
        {
            base.RefreshValues();
            this.NameText = this._shipEntity.Name.ToString();
            this.TypeText = this._shipEntity.ShipType.ToString();
            this.LocationText = this._shipEntity.Location?.Name.ToString() ?? "";
            this.SellShipCost = this._shipCampaignBehavior.CalcShipSellCost(this.Ship, Hero.MainHero, this._town);
            this.BuyShipCost = this._shipCampaignBehavior.CalcShipBuyCost(this.Ship, Hero.MainHero, this._town);

            this.IsActive = this._shipEntity.IsActive;
            this.IsTradeable = this._inTown; // Maybe we'll want ships that can't be traded later on
            this.IsOwned = this._shipEntity.IsActive || this._shipEntity.IsDocked;
            this.CanSellCurrentShip = this.IsTradeable && this._shipEntity.IsDocked;
            this.CanBuyCurrentShip = this.IsTradeable && !this.IsOwned;

            bool isInSameTownAsDockedShip = this._inTown && this._town != null && this._town == this.Ship.Location;
            this.CanMakeActiveCurrentShip = this._shipEntity.IsDocked && isInSameTownAsDockedShip;

            this.SellShipActionText = "Sell Ship";
            this.BuyShipActionText = "Buy Ship";
            this.MakeActiveShipActionText = "Make Active";
            this.SellShipActionExplanationText = "Sell Ship to Shipyard";
            this.BuyShipActionExplanationText = "Buy Ship from Shipyard";
            this.MakeActiveShipActionExplanationText = "Set as Active Ship";

            this.UpdateProperties();
        }

        public void Refresh()
        {
        }

        protected void OnSelect()
        {
            this._onSelect(this);
        }

        protected virtual void UpdateProperties()
        {
            this.ItemProperties.Clear();

            //BasicTooltipViewModel hint = new BasicTooltipViewModel(() => CampaignUIHelper.GetTownWallsTooltip(this.Settlement.Town));
            //BasicTooltipViewModel hint1 = new BasicTooltipViewModel(() => "Ship Health");
            //this.ItemProperties.Add(new SelectableShipItemPropertyVM(
            //    "Ship Health", "99%", 0,
            //    SelectableShipItemPropertyVM.PropertyType.Health,
            //    hint1, false
            //));

            BasicTooltipViewModel hint2 = new BasicTooltipViewModel(() => "Troop Capacity");
            this.ItemProperties.Add(new SelectableShipItemPropertyVM(
                "Troop Capacity", this.Ship.BaseTroopCapacity.ToString(), 0,
                SelectableShipItemPropertyVM.PropertyType.Troops,
                hint2, false
            ));

            BasicTooltipViewModel hint3 = new BasicTooltipViewModel(() => "Prisoner Capacity");
            this.ItemProperties.Add(new SelectableShipItemPropertyVM(
                "Prisoner Capacity", this.Ship.BasePrisonerCapacity.ToString(), 0,
                SelectableShipItemPropertyVM.PropertyType.Prisoners,
                hint3, false
            ));

            BasicTooltipViewModel hint4 = new BasicTooltipViewModel(() => "Prisoner escape chance per day");
            this.ItemProperties.Add(new SelectableShipItemPropertyVM(
                "Prisoner Escape Chance", this.Ship.BasePrisonerEscapeChance.ToString(), 0,
                SelectableShipItemPropertyVM.PropertyType.Escape,
                hint4, false
            ));

            BasicTooltipViewModel hint5 = new BasicTooltipViewModel(() => "Ship Speed");
            this.ItemProperties.Add(new SelectableShipItemPropertyVM(
                "Speed", this.Ship.BaseSpeed.ToString(), 0,
                SelectableShipItemPropertyVM.PropertyType.Speed,
                hint5, false
            ));

            BasicTooltipViewModel hint6 = new BasicTooltipViewModel(() => "Cargo Load");
            this.ItemProperties.Add(new SelectableShipItemPropertyVM(
                "Cargo Load", this.Ship.BaseCargoLoad.ToString(), 0,
                SelectableShipItemPropertyVM.PropertyType.Cargo,
                hint6, false
            ));

            BasicTooltipViewModel hint7 = new BasicTooltipViewModel(() => "Storage fee per day");
            this.ItemProperties.Add(new SelectableShipItemPropertyVM(
                "Storage Fee", this.Ship.StorageFee.ToString(), 0,
                SelectableShipItemPropertyVM.PropertyType.Fee,
                hint7, false
            ));

        }

        private void ExecuteBuyCurrentShip()
        {

            SpaceShipCampaignBehavior? shipBehavior = Campaign.Current.GetCampaignBehavior<SpaceShipCampaignBehavior>();
            if (shipBehavior != null && this.Ship.Location != null)
            {
                // Can get the actual values for these in the parent VM
                Settlement town = this.Ship.Location; // All purchasable ships will already have their location set to the current town
                Hero hero = Hero.MainHero; // This might affect coop if we try to support that
                shipBehavior.BuyShipFromSettlement(town, hero, this.Ship);
                this._refreshLists(this);
            }
        }

        private void OnWantsToSellShip()
        {
            int sellCost = this._shipCampaignBehavior.CalcShipSellCost(this.Ship, Hero.MainHero, this._town);

            if (this._town != null && this._town.SettlementComponent.Gold < sellCost)
            {
                InformationManager.ShowInquiry(new InquiryData(
                    "Insufficient Funds",
                    $"The shipyard has only got {this._town.SettlementComponent.Gold} gold. Do you want to sell your {this.Ship.Name} for this amount?",
                    true, true,
                    "Yes", "No",
                    new Action(this.ExecuteSellCurrentShip), null), true);
            }
            else
            {
                InformationManager.ShowInquiry(new InquiryData(
                    "Sell Ship",
                    $"Are you sure that you want to sell your {this.Ship.Name} for {sellCost} gold?",
                    true, true,
                    "Yes", "No",
                    new Action(this.ExecuteSellCurrentShip), null), true);
            }
        }

        private void ExecuteSellCurrentShip()
        {
            SpaceShipCampaignBehavior? shipBehavior = Campaign.Current.GetCampaignBehavior<SpaceShipCampaignBehavior>();
            if (shipBehavior != null && this.Ship.Location != null)
            {
                // Can get the actual values for these in the parent VM
                Settlement town = this.Ship.Location; // We sell the ship to the planet they're located. Doesn't have to be the 1 we're at currently
                Hero hero = Hero.MainHero;
                shipBehavior.SellShipToSettlement(hero, town, this.Ship);
                this._refreshLists(this);
            }
        }

        private void ExecuteMakeActiveShip()
        {
            SpaceShipCampaignBehavior? shipBehavior = Campaign.Current.GetCampaignBehavior<SpaceShipCampaignBehavior>();
            if (shipBehavior != null && this._town != null)
            {
                Settlement town = this._town;
                Hero hero = Hero.MainHero;
                SpaceShip newActiveShip = this.Ship;
                shipBehavior.MakeActiveShip(hero, newActiveShip, town);
                this._refreshLists(this);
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
        public bool IsSelected
        {
            get
            {
                return this._isSelected;
            }
            set
            {
                if (value != this._isSelected)
                {
                    this._isSelected = value;
                    base.OnPropertyChangedWithValue(value, "IsSelected");
                }
            }
        }

        [DataSourceProperty]
        public ShipImageIdentifierVM Visual
        {
            get
            {
                return this._visual;
            }
            set
            {
                if (value != this._visual)
                {
                    this._visual = value;
                    base.OnPropertyChangedWithValue<ShipImageIdentifierVM>(value, "Visual");
                }
            }
        }

        [DataSourceProperty]
        public MBBindingList<SelectableShipItemPropertyVM> ItemProperties
        {
            get
            {
                return this._itemProperties;
            }
            set
            {
                if (value != this._itemProperties)
                {
                    this._itemProperties = value;
                    base.OnPropertyChangedWithValue<MBBindingList<SelectableShipItemPropertyVM>>(value, "ItemProperties");
                }
            }
        }

        [DataSourceProperty]
        public HintViewModel BuyShipHint
        {
            get
            {
                return this._buyShipHint;
            }
            set
            {
                if (value != this._buyShipHint)
                {
                    this._buyShipHint = value;
                    base.OnPropertyChangedWithValue<HintViewModel>(value, "BuyShipHint");
                }
            }
        }

        [DataSourceProperty]
        public HintViewModel SellShipHint
        {
            get
            {
                return this._sellShipHint;
            }
            set
            {
                if (value != this._sellShipHint)
                {
                    this._sellShipHint = value;
                    base.OnPropertyChangedWithValue<HintViewModel>(value, "SellShipHint");
                }
            }
        }

        [DataSourceProperty]
        public HintViewModel MakeActiveShipHint
        {
            get
            {
                return this._makeActiveShipHint;
            }
            set
            {
                if (value != this._makeActiveShipHint)
                {
                    this._makeActiveShipHint = value;
                    base.OnPropertyChangedWithValue<HintViewModel>(value, "MakeActiveShipHint");
                }
            }
        }

        [DataSourceProperty]
        public int SellShipCost
        {
            get
            {
                return this._sellShipCost;
            }
            set
            {
                if (value != this._sellShipCost)
                {
                    this._sellShipCost = value;
                    base.OnPropertyChangedWithValue(value, "SellShipCost");
                }
            }
        }

        [DataSourceProperty]
        public int BuyShipCost
        {
            get
            {
                return this._buyShipCost;
            }
            set
            {
                if (value != this._buyShipCost)
                {
                    this._buyShipCost = value;
                    base.OnPropertyChangedWithValue(value, "BuyShipCost");
                }
            }
        }

        [DataSourceProperty]
        public int RepairShipCost
        {
            get
            {
                return this._repairShipCost;
            }
            set
            {
                if (value != this._repairShipCost)
                {
                    this._repairShipCost = value;
                    base.OnPropertyChangedWithValue(value, "RepairShipCost");
                }
            }
        }

        [DataSourceProperty]
        public bool CanSellCurrentShip
        {
            get
            {
                return this._canSellCurrentShip;
            }
            set
            {
                if (value != this._canSellCurrentShip)
                {
                    this._canSellCurrentShip = value;
                    base.OnPropertyChangedWithValue(value, "CanSellCurrentShip");
                }
            }
        }

        [DataSourceProperty]
        public bool CanBuyCurrentShip
        {
            get
            {
                return this._canBuyCurrentShip;
            }
            set
            {
                if (value != this._canBuyCurrentShip)
                {
                    this._canBuyCurrentShip = value;
                    base.OnPropertyChangedWithValue(value, "CanBuyCurrentShip");
                }
            }
        }

        [DataSourceProperty]
        public bool CanMakeActiveCurrentShip
        {
            get
            {
                return this._canMakeActiveCurrentShip;
            }
            set
            {
                if (value != this._canMakeActiveCurrentShip)
                {
                    this._canMakeActiveCurrentShip = value;
                    base.OnPropertyChangedWithValue(value, "CanMakeActiveCurrentShip");
                }
            }
        }

        [DataSourceProperty]
        public string SellShipActionText
        {
            get
            {
                return this._sellShipActionText;
            }
            set
            {
                if (value != this._sellShipActionText)
                {
                    this._sellShipActionText = value;
                    base.OnPropertyChangedWithValue<string>(value, "SellShipActionText");
                }
            }
        }

        [DataSourceProperty]
        public string BuyShipActionText
        {
            get
            {
                return this._buyShipActionText;
            }
            set
            {
                if (value != this._buyShipActionText)
                {
                    this._buyShipActionText = value;
                    base.OnPropertyChangedWithValue<string>(value, "BuyShipActionText");
                }
            }
        }

        [DataSourceProperty]
        public string MakeActiveShipActionText
        {
            get
            {
                return this._makeActiveShipActionText;
            }
            set
            {
                if (value != this._makeActiveShipActionText)
                {
                    this._makeActiveShipActionText = value;
                    base.OnPropertyChangedWithValue<string>(value, "MakeActiveShipActionText");
                }
            }
        }

        [DataSourceProperty]
        public string MakeActiveShipActionExplanationText
        {
            get
            {
                return this._makeActiveShipActionExplanationText;
            }
            set
            {
                if (value != this._makeActiveShipActionExplanationText)
                {
                    this._makeActiveShipActionExplanationText = value;
                    base.OnPropertyChangedWithValue<string>(value, "MakeActiveShipActionExplanationText");
                }
            }
        }

        [DataSourceProperty]
        public string SellShipActionExplanationText
        {
            get
            {
                return this._sellShipActionExplanationText;
            }
            set
            {
                if (value != this._sellShipActionExplanationText)
                {
                    this._sellShipActionExplanationText = value;
                    base.OnPropertyChangedWithValue<string>(value, "SellShipActionExplanationText");
                }
            }
        }

        [DataSourceProperty]
        public string BuyShipActionExplanationText
        {
            get
            {
                return this._buyShipActionExplanationText;
            }
            set
            {
                if (value != this._buyShipActionExplanationText)
                {
                    this._buyShipActionExplanationText = value;
                    base.OnPropertyChangedWithValue<string>(value, "BuyShipActionExplanationText");
                }
            }
        }

        [DataSourceProperty]
        public bool IsOwned
        {
            get
            {
                return this._isOwned;
            }
            set
            {
                if (value != this._isOwned)
                {
                    this._isOwned = value;
                    base.OnPropertyChangedWithValue(value, "IsOwned");
                }
            }
        }

        [DataSourceProperty]
        public bool IsTradeable
        {
            get
            {
                return this._isTradeable;
            }
            set
            {
                if (value != this._isTradeable)
                {
                    this._isTradeable = value;
                    base.OnPropertyChangedWithValue(value, "IsTradeable");
                }
            }
        }

        [DataSourceProperty]
        public bool IsActive
        {
            get
            {
                return this._isActive;
            }
            set
            {
                if (value != this._isActive)
                {
                    this._isActive = value;
                    base.OnPropertyChangedWithValue(value, "IsActive");
                }
            }
        }
    }
}
