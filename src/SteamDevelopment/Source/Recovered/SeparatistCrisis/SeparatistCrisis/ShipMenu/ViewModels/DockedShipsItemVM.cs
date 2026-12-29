using System;
using SeparatistCrisis.Behaviors;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.ShipMenu.ViewModels;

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

	public SpaceShip Ship => _shipEntity;

	[DataSourceProperty]
	public string NameText
	{
		get
		{
			return _nameText;
		}
		set
		{
			if (value != _nameText)
			{
				_nameText = value;
				OnPropertyChangedWithValue(value, "NameText");
			}
		}
	}

	[DataSourceProperty]
	public string TypeText
	{
		get
		{
			return _typeText;
		}
		set
		{
			if (value != _typeText)
			{
				_typeText = value;
				OnPropertyChangedWithValue(value, "TypeText");
			}
		}
	}

	[DataSourceProperty]
	public string LocationText
	{
		get
		{
			return _locationText;
		}
		set
		{
			if (value != _locationText)
			{
				_locationText = value;
				OnPropertyChangedWithValue(value, "LocationText");
			}
		}
	}

	[DataSourceProperty]
	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (value != _isSelected)
			{
				_isSelected = value;
				OnPropertyChangedWithValue(value, "IsSelected");
			}
		}
	}

	[DataSourceProperty]
	public ShipImageIdentifierVM Visual
	{
		get
		{
			return _visual;
		}
		set
		{
			if (value != _visual)
			{
				_visual = value;
				OnPropertyChangedWithValue(value, "Visual");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<SelectableShipItemPropertyVM> ItemProperties
	{
		get
		{
			return _itemProperties;
		}
		set
		{
			if (value != _itemProperties)
			{
				_itemProperties = value;
				OnPropertyChangedWithValue(value, "ItemProperties");
			}
		}
	}

	[DataSourceProperty]
	public HintViewModel BuyShipHint
	{
		get
		{
			return _buyShipHint;
		}
		set
		{
			if (value != _buyShipHint)
			{
				_buyShipHint = value;
				OnPropertyChangedWithValue(value, "BuyShipHint");
			}
		}
	}

	[DataSourceProperty]
	public HintViewModel SellShipHint
	{
		get
		{
			return _sellShipHint;
		}
		set
		{
			if (value != _sellShipHint)
			{
				_sellShipHint = value;
				OnPropertyChangedWithValue(value, "SellShipHint");
			}
		}
	}

	[DataSourceProperty]
	public HintViewModel MakeActiveShipHint
	{
		get
		{
			return _makeActiveShipHint;
		}
		set
		{
			if (value != _makeActiveShipHint)
			{
				_makeActiveShipHint = value;
				OnPropertyChangedWithValue(value, "MakeActiveShipHint");
			}
		}
	}

	[DataSourceProperty]
	public int SellShipCost
	{
		get
		{
			return _sellShipCost;
		}
		set
		{
			if (value != _sellShipCost)
			{
				_sellShipCost = value;
				OnPropertyChangedWithValue(value, "SellShipCost");
			}
		}
	}

	[DataSourceProperty]
	public int BuyShipCost
	{
		get
		{
			return _buyShipCost;
		}
		set
		{
			if (value != _buyShipCost)
			{
				_buyShipCost = value;
				OnPropertyChangedWithValue(value, "BuyShipCost");
			}
		}
	}

	[DataSourceProperty]
	public int RepairShipCost
	{
		get
		{
			return _repairShipCost;
		}
		set
		{
			if (value != _repairShipCost)
			{
				_repairShipCost = value;
				OnPropertyChangedWithValue(value, "RepairShipCost");
			}
		}
	}

	[DataSourceProperty]
	public bool CanSellCurrentShip
	{
		get
		{
			return _canSellCurrentShip;
		}
		set
		{
			if (value != _canSellCurrentShip)
			{
				_canSellCurrentShip = value;
				OnPropertyChangedWithValue(value, "CanSellCurrentShip");
			}
		}
	}

	[DataSourceProperty]
	public bool CanBuyCurrentShip
	{
		get
		{
			return _canBuyCurrentShip;
		}
		set
		{
			if (value != _canBuyCurrentShip)
			{
				_canBuyCurrentShip = value;
				OnPropertyChangedWithValue(value, "CanBuyCurrentShip");
			}
		}
	}

	[DataSourceProperty]
	public bool CanMakeActiveCurrentShip
	{
		get
		{
			return _canMakeActiveCurrentShip;
		}
		set
		{
			if (value != _canMakeActiveCurrentShip)
			{
				_canMakeActiveCurrentShip = value;
				OnPropertyChangedWithValue(value, "CanMakeActiveCurrentShip");
			}
		}
	}

	[DataSourceProperty]
	public string SellShipActionText
	{
		get
		{
			return _sellShipActionText;
		}
		set
		{
			if (value != _sellShipActionText)
			{
				_sellShipActionText = value;
				OnPropertyChangedWithValue(value, "SellShipActionText");
			}
		}
	}

	[DataSourceProperty]
	public string BuyShipActionText
	{
		get
		{
			return _buyShipActionText;
		}
		set
		{
			if (value != _buyShipActionText)
			{
				_buyShipActionText = value;
				OnPropertyChangedWithValue(value, "BuyShipActionText");
			}
		}
	}

	[DataSourceProperty]
	public string MakeActiveShipActionText
	{
		get
		{
			return _makeActiveShipActionText;
		}
		set
		{
			if (value != _makeActiveShipActionText)
			{
				_makeActiveShipActionText = value;
				OnPropertyChangedWithValue(value, "MakeActiveShipActionText");
			}
		}
	}

	[DataSourceProperty]
	public string MakeActiveShipActionExplanationText
	{
		get
		{
			return _makeActiveShipActionExplanationText;
		}
		set
		{
			if (value != _makeActiveShipActionExplanationText)
			{
				_makeActiveShipActionExplanationText = value;
				OnPropertyChangedWithValue(value, "MakeActiveShipActionExplanationText");
			}
		}
	}

	[DataSourceProperty]
	public string SellShipActionExplanationText
	{
		get
		{
			return _sellShipActionExplanationText;
		}
		set
		{
			if (value != _sellShipActionExplanationText)
			{
				_sellShipActionExplanationText = value;
				OnPropertyChangedWithValue(value, "SellShipActionExplanationText");
			}
		}
	}

	[DataSourceProperty]
	public string BuyShipActionExplanationText
	{
		get
		{
			return _buyShipActionExplanationText;
		}
		set
		{
			if (value != _buyShipActionExplanationText)
			{
				_buyShipActionExplanationText = value;
				OnPropertyChangedWithValue(value, "BuyShipActionExplanationText");
			}
		}
	}

	[DataSourceProperty]
	public bool IsOwned
	{
		get
		{
			return _isOwned;
		}
		set
		{
			if (value != _isOwned)
			{
				_isOwned = value;
				OnPropertyChangedWithValue(value, "IsOwned");
			}
		}
	}

	[DataSourceProperty]
	public bool IsTradeable
	{
		get
		{
			return _isTradeable;
		}
		set
		{
			if (value != _isTradeable)
			{
				_isTradeable = value;
				OnPropertyChangedWithValue(value, "IsTradeable");
			}
		}
	}

	[DataSourceProperty]
	public bool IsActive
	{
		get
		{
			return _isActive;
		}
		set
		{
			if (value != _isActive)
			{
				_isActive = value;
				OnPropertyChangedWithValue(value, "IsActive");
			}
		}
	}

	public DockedShipsItemVM(SpaceShip shipEntity, Action<DockedShipsItemVM> onSelect, Action<DockedShipsItemVM> refreshLists, Settlement? town = null)
	{
		_shipEntity = shipEntity;
		_onSelect = onSelect;
		_refreshLists = refreshLists;
		_inTown = town != null;
		_town = town;
		_shipCampaignBehavior = Campaign.Current.GetCampaignBehavior<SpaceShipCampaignBehavior>();
		ItemProperties = new MBBindingList<SelectableShipItemPropertyVM>();
		Visual = new ShipImageIdentifierVM(Ship.Mesh);
		SellShipHint = new HintViewModel(new TextObject("Sell Ship"));
		BuyShipHint = new HintViewModel(new TextObject("Buy Ship"));
		MakeActiveShipHint = new HintViewModel(new TextObject("Make Active"));
		RefreshValues();
		Refresh();
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		NameText = _shipEntity.Name.ToString();
		TypeText = _shipEntity.ShipType.ToString();
		LocationText = _shipEntity.Location?.Name.ToString() ?? "";
		SellShipCost = _shipCampaignBehavior.CalcShipSellCost(Ship, Hero.MainHero, _town);
		BuyShipCost = _shipCampaignBehavior.CalcShipBuyCost(Ship, Hero.MainHero, _town);
		IsActive = _shipEntity.IsActive;
		IsTradeable = _inTown;
		IsOwned = _shipEntity.IsActive || _shipEntity.IsDocked;
		CanSellCurrentShip = IsTradeable && _shipEntity.IsDocked;
		CanBuyCurrentShip = IsTradeable && !IsOwned;
		bool flag = _inTown && _town != null && _town == Ship.Location;
		CanMakeActiveCurrentShip = _shipEntity.IsDocked & flag;
		SellShipActionText = "Sell Ship";
		BuyShipActionText = "Buy Ship";
		MakeActiveShipActionText = "Make Active";
		SellShipActionExplanationText = "Sell Ship to Shipyard";
		BuyShipActionExplanationText = "Buy Ship from Shipyard";
		MakeActiveShipActionExplanationText = "Set as Active Ship";
		UpdateProperties();
	}

	public void Refresh()
	{
	}

	protected void OnSelect()
	{
		_onSelect(this);
	}

	protected virtual void UpdateProperties()
	{
		ItemProperties.Clear();
		BasicTooltipViewModel hint = new BasicTooltipViewModel(() => "Troop Capacity");
		ItemProperties.Add(new SelectableShipItemPropertyVM("Troop Capacity", Ship.BaseTroopCapacity.ToString(), 0, SelectableShipItemPropertyVM.PropertyType.Troops, hint));
		BasicTooltipViewModel hint2 = new BasicTooltipViewModel(() => "Prisoner Capacity");
		ItemProperties.Add(new SelectableShipItemPropertyVM("Prisoner Capacity", Ship.BasePrisonerCapacity.ToString(), 0, SelectableShipItemPropertyVM.PropertyType.Prisoners, hint2));
		BasicTooltipViewModel hint3 = new BasicTooltipViewModel(() => "Prisoner escape chance per day");
		ItemProperties.Add(new SelectableShipItemPropertyVM("Prisoner Escape Chance", Ship.BasePrisonerEscapeChance.ToString(), 0, SelectableShipItemPropertyVM.PropertyType.Escape, hint3));
		BasicTooltipViewModel hint4 = new BasicTooltipViewModel(() => "Ship Speed");
		ItemProperties.Add(new SelectableShipItemPropertyVM("Speed", Ship.BaseSpeed.ToString(), 0, SelectableShipItemPropertyVM.PropertyType.Speed, hint4));
		BasicTooltipViewModel hint5 = new BasicTooltipViewModel(() => "Cargo Load");
		ItemProperties.Add(new SelectableShipItemPropertyVM("Cargo Load", Ship.BaseCargoLoad.ToString(), 0, SelectableShipItemPropertyVM.PropertyType.Cargo, hint5));
		BasicTooltipViewModel hint6 = new BasicTooltipViewModel(() => "Storage fee per day");
		ItemProperties.Add(new SelectableShipItemPropertyVM("Storage Fee", Ship.StorageFee.ToString(), 0, SelectableShipItemPropertyVM.PropertyType.Fee, hint6));
	}

	private void ExecuteBuyCurrentShip()
	{
		SpaceShipCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<SpaceShipCampaignBehavior>();
		if (campaignBehavior != null && Ship.Location != null)
		{
			Settlement location = Ship.Location;
			Hero mainHero = Hero.MainHero;
			campaignBehavior.BuyShipFromSettlement(location, mainHero, Ship);
			_refreshLists(this);
		}
	}

	private void OnWantsToSellShip()
	{
		int num = _shipCampaignBehavior.CalcShipSellCost(Ship, Hero.MainHero, _town);
		if (_town != null && _town.SettlementComponent.Gold < num)
		{
			InformationManager.ShowInquiry(new InquiryData("Insufficient Funds", $"The shipyard has only got {_town.SettlementComponent.Gold} gold. Do you want to sell your {Ship.Name} for this amount?", isAffirmativeOptionShown: true, isNegativeOptionShown: true, "Yes", "No", ExecuteSellCurrentShip, null), pauseGameActiveState: true);
		}
		else
		{
			InformationManager.ShowInquiry(new InquiryData("Sell Ship", $"Are you sure that you want to sell your {Ship.Name} for {num} gold?", isAffirmativeOptionShown: true, isNegativeOptionShown: true, "Yes", "No", ExecuteSellCurrentShip, null), pauseGameActiveState: true);
		}
	}

	private void ExecuteSellCurrentShip()
	{
		SpaceShipCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<SpaceShipCampaignBehavior>();
		if (campaignBehavior != null && Ship.Location != null)
		{
			Settlement location = Ship.Location;
			Hero mainHero = Hero.MainHero;
			campaignBehavior.SellShipToSettlement(mainHero, location, Ship);
			_refreshLists(this);
		}
	}

	private void ExecuteMakeActiveShip()
	{
		SpaceShipCampaignBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<SpaceShipCampaignBehavior>();
		if (campaignBehavior != null && _town != null)
		{
			Settlement town = _town;
			Hero mainHero = Hero.MainHero;
			SpaceShip ship = Ship;
			campaignBehavior.MakeActiveShip(mainHero, ship, town);
			_refreshLists(this);
		}
	}
}
