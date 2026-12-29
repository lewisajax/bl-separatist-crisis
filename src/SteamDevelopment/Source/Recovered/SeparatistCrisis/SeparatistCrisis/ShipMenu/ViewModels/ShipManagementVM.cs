using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection.Input;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace SeparatistCrisis.ShipMenu.ViewModels;

public class ShipManagementVM : ViewModel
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
		get
		{
			return _doneInputKey;
		}
		set
		{
			if (value != _doneInputKey)
			{
				_doneInputKey = value;
				OnPropertyChangedWithValue(value, "DoneInputKey");
			}
		}
	}

	public InputKeyItemVM PreviousTabInputKey
	{
		get
		{
			return _previousTabInputKey;
		}
		set
		{
			if (value != _previousTabInputKey)
			{
				_previousTabInputKey = value;
				OnPropertyChangedWithValue(value, "PreviousTabInputKey");
			}
		}
	}

	public InputKeyItemVM NextTabInputKey
	{
		get
		{
			return _nextTabInputKey;
		}
		set
		{
			if (value != _nextTabInputKey)
			{
				_nextTabInputKey = value;
				OnPropertyChangedWithValue(value, "NextTabInputKey");
			}
		}
	}

	[DataSourceProperty]
	public bool CanSwitchTabs
	{
		get
		{
			return _canSwitchTabs;
		}
		set
		{
			if (value != _canSwitchTabs)
			{
				_canSwitchTabs = value;
				OnPropertyChangedWithValue(value, "CanSwitchTabs");
			}
		}
	}

	[DataSourceProperty]
	public ActiveShipVM ActiveShip
	{
		get
		{
			return _activeShip;
		}
		set
		{
			if (value != _activeShip)
			{
				_activeShip = value;
				OnPropertyChangedWithValue(value, "ActiveShip");
			}
		}
	}

	[DataSourceProperty]
	public DockedShipsVM DockedShips
	{
		get
		{
			return _dockedShips;
		}
		set
		{
			if (value != _dockedShips)
			{
				_dockedShips = value;
				OnPropertyChangedWithValue(value, "DockedShips");
			}
		}
	}

	[DataSourceProperty]
	public bool IsActiveSelected
	{
		get
		{
			return _isActiveSelected;
		}
		set
		{
			if (value != _isActiveSelected)
			{
				_isActiveSelected = value;
				OnPropertyChangedWithValue(value, "IsActiveSelected");
			}
		}
	}

	[DataSourceProperty]
	public bool IsDockedSelected
	{
		get
		{
			return _isDockedSelected;
		}
		set
		{
			if (value != _isDockedSelected)
			{
				_isDockedSelected = value;
				OnPropertyChangedWithValue(value, "IsDockedSelected");
			}
		}
	}

	[DataSourceProperty]
	public string ActiveText
	{
		get
		{
			return _activeText;
		}
		set
		{
			if (value != _activeText)
			{
				_activeText = value;
				OnPropertyChangedWithValue(value, "ActiveText");
			}
		}
	}

	[DataSourceProperty]
	public string DockedText
	{
		get
		{
			return _dockedText;
		}
		set
		{
			if (value != _dockedText)
			{
				_dockedText = value;
				OnPropertyChangedWithValue(value, "DockedText");
			}
		}
	}

	[DataSourceProperty]
	public string ScreenHeader
	{
		get
		{
			return _screenHeader;
		}
		set
		{
			if (value != _screenHeader)
			{
				_screenHeader = value;
				OnPropertyChangedWithValue(value, "ScreenHeader");
			}
		}
	}

	[DataSourceProperty]
	public bool InTown
	{
		get
		{
			return _inTown;
		}
		set
		{
			if (value != _inTown)
			{
				_inTown = value;
				OnPropertyChangedWithValue(value, "InTown");
			}
		}
	}

	[DataSourceProperty]
	public int TownGold
	{
		get
		{
			return _townGold;
		}
		set
		{
			if (value != _townGold)
			{
				_townGold = value;
				OnPropertyChangedWithValue(value, "TownGold");
			}
		}
	}

	public ShipManagementVM(Action onClose, Action<Hero> showHeroOnMap, ShipMenuState shipMenuState)
	{
		_onClose = onClose;
		_shipMenuState = shipMenuState;
		_settlement = shipMenuState?.MenuLogic.Settlement;
		_townGold = ((_settlement != null) ? _settlement.SettlementComponent.Gold : 0);
		_inTown = _settlement != null;
		_screenHeader = (_inTown ? "Shipyard" : "Fleet");
		_categoryCount = 2;
		ActiveShip = new ActiveShipVM(RefreshCategoryValues);
		MobileParty party = shipMenuState.MenuLogic.Party;
		if (shipMenuState.MenuMode == ShipMenuHelper.MenuMode.Settlement)
		{
			Settlement settlement = shipMenuState.MenuLogic.Settlement;
			DockedShips = new DockedShipsVM(RefreshCategoryValues, party, settlement);
			SetSelectedCategory(1);
		}
		else
		{
			DockedShips = new DockedShipsVM(RefreshCategoryValues, party);
			SetSelectedCategory(0);
		}
		RefreshCategoryValues();
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		ActiveText = "Under Construction";
		DockedText = "Docked";
		if (_settlement != null)
		{
			TownGold = _settlement.SettlementComponent.Gold;
		}
	}

	public void SelectPreviousCategory()
	{
		SetSelectedCategory((_currentCategory == 0) ? (_categoryCount - 1) : (_currentCategory - 1));
	}

	public void SelectNextCategory()
	{
		SetSelectedCategory((_currentCategory + 1) % _categoryCount);
	}

	public void SetSelectedCategory(int index)
	{
		ActiveShip.IsSelected = false;
		DockedShips.IsSelected = false;
		_currentCategory = index;
		if (index == 1)
		{
			DockedShips.IsSelected = true;
		}
		else
		{
			_currentCategory = 0;
			ActiveShip.IsSelected = true;
		}
		IsActiveSelected = ActiveShip.IsSelected;
		IsDockedSelected = DockedShips.IsSelected;
	}

	public void RefreshCategoryValues()
	{
		RefreshValues();
	}

	public void ExecuteClose()
	{
		_onClose();
	}

	public override void OnFinalize()
	{
		base.OnFinalize();
	}

	public void SetDoneInputKey(HotKey hotkey)
	{
		DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, isConsoleOnly: true);
	}

	public void SetPreviousTabInputKey(HotKey hotkey)
	{
		PreviousTabInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, isConsoleOnly: true);
	}

	public void SetNextTabInputKey(HotKey hotkey)
	{
		NextTabInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, isConsoleOnly: true);
	}
}
