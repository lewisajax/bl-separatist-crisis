using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Map.ViewModels;

public class SCSecondaryMapNavigationVM : ViewModel
{
	protected SCSecondaryMapNavigationHandler _navigationHandler;

	protected Func<MapBarShortcuts> _getMapBarShortcuts;

	protected MapBarShortcuts _shortcuts;

	protected readonly IViewDataTracker _viewDataTracker;

	private MBBindingList<MapNavigationItemVM> _navigationItems;

	private HintViewModel _shipsHint;

	[DataSourceProperty]
	public MBBindingList<MapNavigationItemVM> NavigationItems
	{
		get
		{
			return _navigationItems;
		}
		set
		{
			if (value != _navigationItems)
			{
				_navigationItems = value;
				OnPropertyChangedWithValue(value, "NavigationItems");
			}
		}
	}

	[DataSourceProperty]
	public HintViewModel ShipsHint
	{
		get
		{
			return _shipsHint;
		}
		set
		{
			if (value != _shipsHint)
			{
				_shipsHint = value;
				OnPropertyChangedWithValue(value, "_shipsHint");
			}
		}
	}

	public SCSecondaryMapNavigationVM(SCSecondaryMapNavigationHandler navigationHandler, Func<MapBarShortcuts> getMapBarShortcuts)
	{
		_navigationHandler = navigationHandler;
		_getMapBarShortcuts = getMapBarShortcuts;
		_viewDataTracker = Campaign.Current.GetCampaignBehavior<IViewDataTracker>();
		NavigationItems = new MBBindingList<MapNavigationItemVM>();
		INavigationElement[] elements = navigationHandler.GetElements();
		foreach (INavigationElement navigationElement in elements)
		{
			NavigationItems.Add(new MapNavigationItemVM(navigationElement));
		}
		RefreshValues();
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		_shortcuts = _getMapBarShortcuts();
		ShipsHint = new HintViewModel(new TextObject("Opens the ship tab"));
		Refresh();
		NavigationItems.ApplyActionOnAllItems((MapNavigationItemVM n) =>
		{
			n.RefreshValues();
		});
	}

	public override void OnFinalize()
	{
		base.OnFinalize();
		_navigationHandler = null;
		_getMapBarShortcuts = null;
		NavigationItems.ApplyActionOnAllItems((MapNavigationItemVM n) =>
		{
			n.OnFinalize();
		});
	}

	public virtual void Refresh()
	{
		RefreshStates();
		_viewDataTracker.UpdatePartyNotification();
	}

	public void Tick()
	{
		RefreshStates();
	}

	protected void RefreshStates()
	{
		NavigationItems.ApplyActionOnAllItems((MapNavigationItemVM n) =>
		{
			n.RefreshStates();
		});
	}

	public void ExecuteOpenShips()
	{
		_navigationHandler.OpenShips();
	}
}
