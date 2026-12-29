using System;
using System.Collections.Generic;
using System.Linq;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace SeparatistCrisis.ShipMenu.ViewModels;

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

	[DataSourceProperty]
	public DockedShipsItemVM CurrentSelectedShip
	{
		get
		{
			return _currentSelectedShip;
		}
		set
		{
			if (value != _currentSelectedShip)
			{
				_currentSelectedShip = value;
				OnPropertyChangedWithValue(value, "CurrentSelectedShip");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<DockedShipsItemVM> PlayerShips
	{
		get
		{
			return _playerShips;
		}
		set
		{
			if (value != _playerShips)
			{
				_playerShips = value;
				OnPropertyChangedWithValue(value, "PlayerShips");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<DockedShipsItemVM> SettlementShips
	{
		get
		{
			return _settlementShips;
		}
		set
		{
			if (value != _settlementShips)
			{
				_settlementShips = value;
				OnPropertyChangedWithValue(value, "SettlementShips");
			}
		}
	}

	[DataSourceProperty]
	public bool IsAcceptableItemSelected
	{
		get
		{
			return _isAcceptableItemSelected;
		}
		set
		{
			if (value != _isAcceptableItemSelected)
			{
				_isAcceptableItemSelected = value;
				OnPropertyChangedWithValue(value, "IsAcceptableItemSelected");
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
	public DockedShipExchangeSortControllerVM ShipSortController
	{
		get
		{
			return _shipSortController;
		}
		set
		{
			if (value != _shipSortController)
			{
				_shipSortController = value;
				OnPropertyChangedWithValue(value, "ShipSortController");
			}
		}
	}

	[DataSourceProperty]
	public string NoItemSelectedText
	{
		get
		{
			return _noItemSelectedText;
		}
		set
		{
			if (value != _noItemSelectedText)
			{
				_noItemSelectedText = value;
				OnPropertyChangedWithValue(value, "NoItemSelectedText");
			}
		}
	}

	[DataSourceProperty]
	public string ForSaleCollapserText
	{
		get
		{
			return _forSaleCollapserText;
		}
		set
		{
			if (value != _forSaleCollapserText)
			{
				_forSaleCollapserText = value;
				OnPropertyChangedWithValue(value, "ForSaleCollapserText");
			}
		}
	}

	[DataSourceProperty]
	public string OwnedCollapserText
	{
		get
		{
			return _ownedCollapserText;
		}
		set
		{
			if (value != _ownedCollapserText)
			{
				_ownedCollapserText = value;
				OnPropertyChangedWithValue(value, "OwnedCollapserText");
			}
		}
	}

	public DockedShipsVM(Action onRefresh, MobileParty party)
	{
		_onRefresh = onRefresh;
		_inTown = false;
		_party = party;
		GeneratePlayerShips(party);
		IsAcceptableItemSelected = false;
		ShipSortController = new DockedShipExchangeSortControllerVM(_playerShips);
		if (_playerShips.Count > 0)
		{
			SetCurrentSelectedShip(_playerShips[0]);
		}
		RefreshValues();
	}

	public DockedShipsVM(Action onRefresh, MobileParty party, Settlement settlement)
	{
		_onRefresh = onRefresh;
		_inTown = true;
		_party = party;
		_settlement = settlement;
		GeneratePlayerShips(party, settlement);
		GenerateSettlementShips(settlement);
		IsAcceptableItemSelected = false;
		ShipSortController = new DockedShipExchangeSortControllerVM(_playerShips);
		MBBindingList<DockedShipsItemVM> settlementShips = _settlementShips;
		if (settlementShips != null && settlementShips.Count > 0)
		{
			SetCurrentSelectedShip(_settlementShips[0]);
		}
		else if (_playerShips.Count > 0)
		{
			SetCurrentSelectedShip(_playerShips[0]);
		}
		RefreshValues();
	}

	private void GeneratePlayerShips(MobileParty party, Settlement? settlement = null)
	{
		MBBindingList<DockedShipsItemVM> mBBindingList = new MBBindingList<DockedShipsItemVM>();
		Hero leaderHero = party.LeaderHero;
		Dictionary<Hero, MBList<SpaceShip>> heroShips = SCCampaign.Current.CampaignObjectManager.HeroShips;
		if (heroShips.TryGetValue(leaderHero, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				mBBindingList.Add(new DockedShipsItemVM(value[i], OnShipSelection, OnRefreshLists, settlement));
			}
			PlayerShips = mBBindingList;
		}
		else
		{
			Debug.FailedAssert("Hero was not found in the dictionary", "DockedShipsVM", "GeneratePlayerShips", 102);
		}
	}

	private void GenerateSettlementShips(Settlement settlement)
	{
		MBBindingList<DockedShipsItemVM> mBBindingList = new MBBindingList<DockedShipsItemVM>();
		if (!settlement.IsTown)
		{
			Debug.FailedAssert("The settlement is not a town.", "DockedShipsVM", "GenerateSettlementShips", 115);
			return;
		}
		Dictionary<Settlement, MBList<SpaceShip>> settlementShips = SCCampaign.Current.CampaignObjectManager.SettlementShips;
		if (settlementShips.TryGetValue(settlement, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				mBBindingList.Add(new DockedShipsItemVM(value[i], OnShipSelection, OnRefreshLists, settlement));
			}
			SettlementShips = mBBindingList;
		}
		else
		{
			Debug.FailedAssert("Settlement was not found in the dictionary", "DockedShipsVM", "GenerateSettlementShips", 129);
		}
	}

	private void OnRefreshLists(DockedShipsItemVM shipItem)
	{
		SpaceShip ship = shipItem.Ship;
		GeneratePlayerShips(_party, _settlement);
		GenerateSettlementShips(_settlement);
		DockedShipsItemVM dockedShipsItemVM = null;
		if (_playerShips == null)
		{
			return;
		}
		dockedShipsItemVM = _playerShips.ToList().Find((DockedShipsItemVM e) => e.Ship == ship);
		if (dockedShipsItemVM == null && _settlementShips != null)
		{
			dockedShipsItemVM = _settlementShips.ToList().Find((DockedShipsItemVM e) => e.Ship == ship);
		}
		if (dockedShipsItemVM != null)
		{
			SetCurrentSelectedShip(dockedShipsItemVM);
		}
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		NameText = "Name";
		TypeText = "Type";
		LocationText = "Location";
		NoItemSelectedText = "Select a Ship";
		OwnedCollapserText = "Owned";
		ForSaleCollapserText = "For Sale";
	}

	private void OnShipSelection(DockedShipsItemVM ship)
	{
		if (_currentSelectedShip != ship)
		{
			SetCurrentSelectedShip(ship);
		}
		_onRefresh();
	}

	private void SetCurrentSelectedShip(DockedShipsItemVM ship)
	{
		if (ship != CurrentSelectedShip)
		{
			if (CurrentSelectedShip != null)
			{
				CurrentSelectedShip.IsSelected = false;
			}
			CurrentSelectedShip = ship;
			CurrentSelectedShip.IsSelected = true;
			IsAcceptableItemSelected = true;
		}
		_onRefresh();
	}

	private void ExecuteLink(string link)
	{
		Campaign.Current.EncyclopediaManager.GoToLink(link);
	}

	private void ExecuteRepairCurrentShip()
	{
	}

	private void ExecuteSellCurrentShip()
	{
	}

	public override void OnFinalize()
	{
		base.OnFinalize();
	}
}
