using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Core.ViewModelCollection.Tutorial;
using TaleWorlds.Library;

namespace SeparatistCrisis.Map.ViewModels;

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

	[DataSourceProperty]
	public MapInfoVM MapInfo
	{
		get
		{
			return _mapInfo;
		}
		set
		{
			if (value != _mapInfo)
			{
				_mapInfo = value;
				OnPropertyChangedWithValue(value, "MapInfo");
			}
		}
	}

	[DataSourceProperty]
	public MapTimeControlVM MapTimeControl
	{
		get
		{
			return _mapTimeControl;
		}
		set
		{
			if (value != _mapTimeControl)
			{
				_mapTimeControl = value;
				OnPropertyChangedWithValue(value, "MapTimeControl");
			}
		}
	}

	[DataSourceProperty]
	public MapNavigationVM MapNavigation
	{
		get
		{
			return _mapNavigation;
		}
		set
		{
			if (value != _mapNavigation)
			{
				_mapNavigation = value;
				OnPropertyChangedWithValue(value, "MapNavigation");
			}
		}
	}

	[DataSourceProperty]
	public SCSecondaryMapNavigationVM SecondaryMapNavigation
	{
		get
		{
			return _secondaryMapNavigation;
		}
		set
		{
			if (value != _secondaryMapNavigation)
			{
				_secondaryMapNavigation = value;
				OnPropertyChangedWithValue(value, "SecondaryMapNavigation");
			}
		}
	}

	[DataSourceProperty]
	public bool IsGatherArmyVisible
	{
		get
		{
			return _isGatherArmyVisible;
		}
		set
		{
			if (value != _isGatherArmyVisible)
			{
				_isGatherArmyVisible = value;
				OnPropertyChangedWithValue(value, "IsGatherArmyVisible");
			}
		}
	}

	[DataSourceProperty]
	public bool IsInInfoMode
	{
		get
		{
			return _isInInfoMode;
		}
		set
		{
			if (value != _isInInfoMode)
			{
				_isInInfoMode = value;
				OnPropertyChangedWithValue(value, "IsInInfoMode");
			}
		}
	}

	[DataSourceProperty]
	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (value != _isEnabled)
			{
				_isEnabled = value;
				OnPropertyChangedWithValue(value, "IsEnabled");
			}
		}
	}

	[DataSourceProperty]
	public bool CanGatherArmy
	{
		get
		{
			return _canGatherArmy;
		}
		set
		{
			if (value != _canGatherArmy)
			{
				_canGatherArmy = value;
				OnPropertyChangedWithValue(value, "CanGatherArmy");
			}
		}
	}

	[DataSourceProperty]
	public HintViewModel GatherArmyHint
	{
		get
		{
			return _gatherArmyHint;
		}
		set
		{
			if (value != _gatherArmyHint)
			{
				_gatherArmyHint = value;
				OnPropertyChangedWithValue(value, "GatherArmyHint");
			}
		}
	}

	[DataSourceProperty]
	public bool IsCameraCentered
	{
		get
		{
			return _isCameraCentered;
		}
		set
		{
			if (value != _isCameraCentered)
			{
				_isCameraCentered = value;
				OnPropertyChangedWithValue(value, "IsCameraCentered");
			}
		}
	}

	[DataSourceProperty]
	public string CurrentScreen
	{
		get
		{
			return _currentScreen;
		}
		set
		{
			if (_currentScreen != value)
			{
				_currentScreen = value;
				OnPropertyChangedWithValue(value, "CurrentScreen");
			}
		}
	}

	[DataSourceProperty]
	public ElementNotificationVM TutorialNotification
	{
		get
		{
			return _tutorialNotification;
		}
		set
		{
			if (value != _tutorialNotification)
			{
				_tutorialNotification = value;
				OnPropertyChangedWithValue(value, "TutorialNotification");
			}
		}
	}

	protected virtual MapInfoVM CreateInfoVM()
	{
		return new MapInfoVM();
	}

	public void Initialize(INavigationHandler navigationHandler, INavigationHandler secondaryNavHandler, IMapStateHandler mapStateHandler, Func<MapBarShortcuts> getMapBarShortcuts, Action openArmyManagement)
	{
		_navigationHandler = navigationHandler;
		_secondaryNavHandler = secondaryNavHandler;
		_refreshTimeSpan = ((Campaign.Current.GetSimplifiedTimeControlMode() == CampaignTimeControlMode.UnstoppableFastForward) ? 0.1f : 2f);
		_openArmyManagement = openArmyManagement;
		_mapStateHandler = mapStateHandler;
		TutorialNotification = new ElementNotificationVM();
		MapInfo = CreateInfoVM();
		MapTimeControl = new MapTimeControlVM(getMapBarShortcuts, OnTimeControlChange, () =>
		{
			mapStateHandler.ResetCamera(resetDistance: false, teleportToMainParty: false);
		});
		MapNavigation = new MapNavigationVM(navigationHandler, getMapBarShortcuts);
		SecondaryMapNavigation = new SCSecondaryMapNavigationVM((SCSecondaryMapNavigationHandler)secondaryNavHandler, getMapBarShortcuts);
		GatherArmyHint = new HintViewModel();
		OnRefresh();
		IsEnabled = true;
		Game.Current.EventManager.RegisterEvent<TutorialNotificationElementChangeEvent>(OnTutorialNotificationElementIDChange);
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		MapInfo.RefreshValues();
		MapTimeControl.RefreshValues();
		MapNavigation.RefreshValues();
		SecondaryMapNavigation.RefreshValues();
	}

	public void OnRefresh()
	{
		MapInfo.Refresh();
		MapTimeControl.Refresh();
		MapNavigation.Refresh();
		SecondaryMapNavigation.Refresh();
	}

	public void Tick(float dt)
	{
		int simplifiedTimeControlMode = (int)Campaign.Current.GetSimplifiedTimeControlMode();
		_refreshTimeSpan -= dt;
		if ((double)_refreshTimeSpan < 0.0)
		{
			OnRefresh();
			_refreshTimeSpan = ((simplifiedTimeControlMode == 2) ? 0.1f : 0.2f);
		}
		MapInfo.Tick();
		MapTimeControl.Tick();
		MapNavigation.Tick();
		SecondaryMapNavigation.Tick();
		if (_mapStateHandler != null)
		{
			IsCameraCentered = _mapStateHandler.IsCameraLockedToPlayerParty();
		}
		IsGatherArmyVisible = GetIsGatherArmyVisible();
		if (IsGatherArmyVisible)
		{
			UpdateCanGatherArmyAndReason();
		}
	}

	private void UpdateCanGatherArmyAndReason()
	{
		CanGatherArmy = Campaign.Current.Models.ArmyManagementCalculationModel.CanPlayerCreateArmy(out var disabledReason);
		GatherArmyHint.HintText = disabledReason;
	}

	private bool GetIsGatherArmyVisible()
	{
		if (MapTimeControl.IsInMap && MobileParty.MainParty?.Army == null && !Hero.MainHero.IsPrisoner && Hero.MainHero.PartyBelongedTo != null && MobileParty.MainParty.MapEvent == null)
		{
			return MapTimeControl.IsCenterPanelEnabled;
		}
		return false;
	}

	private void OnTimeControlChange()
	{
		_refreshTimeSpan = ((Campaign.Current.GetSimplifiedTimeControlMode() == CampaignTimeControlMode.UnstoppableFastForward) ? 0.1f : 2f);
	}

	private void ExecuteResetCamera()
	{
		_mapStateHandler?.FastMoveCameraToMainParty();
	}

	public void ExecuteArmyManagement()
	{
		_openArmyManagement();
	}

	private void OnTutorialNotificationElementIDChange(TutorialNotificationElementChangeEvent obj)
	{
		if (!(obj.NewNotificationElementID != _latestTutorialElementID))
		{
			return;
		}
		if (_latestTutorialElementID != null)
		{
			TutorialNotification.ElementID = string.Empty;
		}
		_latestTutorialElementID = obj.NewNotificationElementID;
		if (_latestTutorialElementID != null)
		{
			TutorialNotification.ElementID = _latestTutorialElementID;
			if (_latestTutorialElementID == "PartySpeedLabel" && !MapInfo.IsInfoBarExtended)
			{
				MapInfo.IsInfoBarExtended = true;
			}
		}
	}

	public override void OnFinalize()
	{
		base.OnFinalize();
		_mapStateHandler = null;
		_mapNavigation?.OnFinalize();
		_secondaryMapNavigation?.OnFinalize();
		_mapTimeControl?.OnFinalize();
		_mapInfo = null;
		_mapNavigation = null;
		_secondaryMapNavigation = null;
		_mapTimeControl = null;
		Game.Current?.EventManager?.UnregisterEvent<TutorialNotificationElementChangeEvent>(OnTutorialNotificationElementIDChange);
	}
}
