using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.List;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.CustomBattle;

namespace SeparatistCrisis.CustomBattle;

public class SCTroopSelectionItemListVM : ViewModel
{
	private MBBindingList<EncyclopediaFilterGroupVM> _filterGroupVMs;

	private MBBindingList<SCTroopSelectionListItemVM> _itemVMs;

	private SCTroopSelectionListSortControllerVM _sortControllerVM;

	private bool _isInitializationOver;

	private bool _isFilterHighlightEnabled;

	private string _emptyListText = "";

	private string _lastSelectedItemId = "";

	private List<EncyclopediaFilterGroup> _filters;

	private IEnumerable<EncyclopediaListItem> _listItems;

	public static TextObject FilterTypeSoldier { get; } = new TextObject("Soldier");

	public static TextObject FilterTypeBandit { get; } = new TextObject("Bandit");

	public static TextObject FilterTypeCivilian { get; } = new TextObject("Civilian");

	public static TextObject FilterTypeHero { get; } = new TextObject("Hero");

	public static TextObject FilterClassInfantry { get; } = new TextObject("Infantry");

	public static TextObject FilterClassRanged { get; } = new TextObject("Ranged");

	public static TextObject FilterClassCavalary { get; } = new TextObject("Cavalry");

	public static TextObject FilterClassMountedArcher { get; } = new TextObject("Mounted Archer");

	public MBBindingList<CustomBattleTroopTypeVM> MeleeTroopTypes { get; set; }

	public MBBindingList<CustomBattleTroopTypeVM> RangedTroopTypes { get; set; }

	public MBBindingList<CustomBattleTroopTypeVM> CavalryTroopTypes { get; set; }

	public MBBindingList<CustomBattleTroopTypeVM> MountedArcherTroopTypes { get; set; }

	public bool HasSearchFilter { get; set; }

	public List<EncyclopediaFilterGroup> Filters => _filters;

	public List<SCTroopSelectionListItemVM> SelectedItems { get; } = new List<SCTroopSelectionListItemVM>();

	[DataSourceProperty]
	public string EmptyListText
	{
		get
		{
			return _emptyListText;
		}
		set
		{
			if (value != _emptyListText)
			{
				_emptyListText = value;
				OnPropertyChangedWithValue(value, "EmptyListText");
			}
		}
	}

	[DataSourceProperty]
	public string LastSelectedItemId
	{
		get
		{
			return _lastSelectedItemId;
		}
		set
		{
			if (value != _lastSelectedItemId)
			{
				_lastSelectedItemId = value;
				OnPropertyChangedWithValue(value, "LastSelectedItemId");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<SCTroopSelectionListItemVM> Items
	{
		get
		{
			return _itemVMs;
		}
		set
		{
			if (value != _itemVMs)
			{
				_itemVMs = value;
				OnPropertyChangedWithValue(value, "Items");
			}
		}
	}

	[DataSourceProperty]
	public SCTroopSelectionListSortControllerVM SortController
	{
		get
		{
			return _sortControllerVM;
		}
		set
		{
			if (value != _sortControllerVM)
			{
				_sortControllerVM = value;
				OnPropertyChangedWithValue(value, "SortController");
			}
		}
	}

	[DataSourceProperty]
	public bool IsInitializationOver
	{
		get
		{
			return _isInitializationOver;
		}
		set
		{
			if (value != _isInitializationOver)
			{
				_isInitializationOver = value;
				OnPropertyChangedWithValue(value, "IsInitializationOver");
			}
		}
	}

	[DataSourceProperty]
	public bool IsFilterHighlightEnabled
	{
		get
		{
			return _isFilterHighlightEnabled;
		}
		set
		{
			if (value != _isFilterHighlightEnabled)
			{
				_isFilterHighlightEnabled = value;
				OnPropertyChangedWithValue(value, "IsFilterHighlightEnabled");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<EncyclopediaFilterGroupVM> FilterGroups
	{
		get
		{
			return _filterGroupVMs;
		}
		set
		{
			if (value != _filterGroupVMs)
			{
				_filterGroupVMs = value;
				OnPropertyChangedWithValue(value, "FilterGroups");
			}
		}
	}

	public SCTroopSelectionItemListVM()
	{
		_itemVMs = new MBBindingList<SCTroopSelectionListItemVM>();
		_filterGroupVMs = new MBBindingList<EncyclopediaFilterGroupVM>();
		_sortControllerVM = new SCTroopSelectionListSortControllerVM(Items);
		IsInitializationOver = true;
		_filters = InitializeFilterItems();
		_listItems = InitializeListItems();
		foreach (EncyclopediaFilterGroup filter in _filters)
		{
			_filterGroupVMs.Add(new EncyclopediaFilterGroupVM(filter, UpdateFilters));
		}
		HasSearchFilter = false;
		IsInitializationOver = false;
		_itemVMs.Clear();
		foreach (EncyclopediaListItem listItem in _listItems)
		{
			SCTroopSelectionListItemVM sCTroopSelectionListItemVM = new SCTroopSelectionListItemVM(listItem, OnSelected);
			sCTroopSelectionListItemVM.IsFiltered = IsFiltered(sCTroopSelectionListItemVM.Object, _filters);
			_itemVMs.Add(sCTroopSelectionListItemVM);
		}
		RefreshValues();
		IsInitializationOver = true;
	}

	public void OnSelected(SCTroopSelectionListItemVM item, bool isBookmarked)
	{
		if (isBookmarked)
		{
			SelectedItems.Add(item);
		}
		else
		{
			SelectedItems.Remove(item);
		}
	}

	public bool IsFiltered(object o, IEnumerable<EncyclopediaFilterGroup> filterGroups)
	{
		if (filterGroups != null)
		{
			foreach (EncyclopediaFilterGroup filterGroup in filterGroups)
			{
				if (!filterGroup.Predicate(o))
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<EncyclopediaFilterGroup> InitializeFilterItems()
	{
		List<EncyclopediaFilterGroup> list = new List<EncyclopediaFilterGroup>();
		List<EncyclopediaFilterItem> list2 = new List<EncyclopediaFilterItem>();
		list2.Add(new EncyclopediaFilterItem(FilterTypeSoldier, (object f) => ((BasicCharacterObject)f).IsSoldier));
		list2.Add(new EncyclopediaFilterItem(FilterTypeBandit, (object f) => ((BasicCharacterObject)f).Culture.IsBandit));
		list2.Add(new EncyclopediaFilterItem(FilterTypeCivilian, (object f) => ((BasicCharacterObject)f).IsInfantry));
		list2.Add(new EncyclopediaFilterItem(FilterTypeHero, (object f) => ((BasicCharacterObject)f).IsHero));
		list.Add(new EncyclopediaFilterGroup(list2, new TextObject("Types")));
		List<EncyclopediaFilterItem> list3 = new List<EncyclopediaFilterItem>();
		list3.Add(new EncyclopediaFilterItem(FilterClassInfantry, (object f) => !((BasicCharacterObject)f).IsRanged && !((BasicCharacterObject)f).IsMounted));
		list3.Add(new EncyclopediaFilterItem(FilterClassRanged, (object f) => ((BasicCharacterObject)f).IsRanged && !((BasicCharacterObject)f).IsMounted));
		list3.Add(new EncyclopediaFilterItem(FilterClassCavalary, (object f) => !((BasicCharacterObject)f).IsRanged && ((BasicCharacterObject)f).IsMounted));
		list3.Add(new EncyclopediaFilterItem(FilterClassMountedArcher, (object f) => ((BasicCharacterObject)f).IsRanged && ((BasicCharacterObject)f).IsMounted));
		list.Add(new EncyclopediaFilterGroup(list3, new TextObject("Classes")));
		List<EncyclopediaFilterItem> list4 = new List<EncyclopediaFilterItem>();
		foreach (BasicCultureObject culture in (from x in Game.Current.ObjectManager.GetObjectTypeList<BasicCultureObject>()
			orderby !x.IsMainCulture descending
			select x).ThenBy((BasicCultureObject f) => f.Name.ToString()).ToList())
		{
			if (culture.StringId != "neutral_culture")
			{
				list4.Add(new EncyclopediaFilterItem(culture.Name, (object c) => ((BasicCharacterObject)c).Culture == culture));
			}
		}
		list.Add(new EncyclopediaFilterGroup(list4, GameTexts.FindText("str_culture")));
		return list;
	}

	public IEnumerable<EncyclopediaListItem> InitializeListItems()
	{
		foreach (BasicCharacterObject character in Game.Current.ObjectManager.GetObjectTypeList<BasicCharacterObject>())
		{
			if (IsValidEncyclopediaItem(character))
			{
				yield return new EncyclopediaListItem(character, character.Name.ToString(), "", character.StringId, "", playerCanSeeValues: true, () =>
				{
					InformationManager.ShowTooltip(typeof(BasicCharacterObject), character);
				});
			}
		}
	}

	public bool IsValidEncyclopediaItem(BasicCharacterObject? characterObject)
	{
		return characterObject != null;
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		SortController.RefreshValues();
		EmptyListText = GameTexts.FindText("str_encyclopedia_empty_list_error").ToString();
		Items.ApplyActionOnAllItems((SCTroopSelectionListItemVM x) =>
		{
			x.RefreshValues();
		});
		FilterGroups.ApplyActionOnAllItems((EncyclopediaFilterGroupVM x) =>
		{
			x.RefreshValues();
		});
	}

	private void ExecuteResetFilters()
	{
		foreach (EncyclopediaFilterGroupVM filterGroup in FilterGroups)
		{
			foreach (EncyclopediaListFilterVM filter in filterGroup.Filters)
			{
				filter.IsSelected = false;
			}
		}
	}

	public void CopyFiltersFrom(Dictionary<EncyclopediaFilterItem, bool> filters)
	{
		FilterGroups.ApplyActionOnAllItems((EncyclopediaFilterGroupVM x) =>
		{
			x.CopyFiltersFrom(filters);
		});
	}

	public void Refresh()
	{
	}

	public void ReCheckFilters(IEnumerable<TextObject> filterNames)
	{
		foreach (EncyclopediaFilterGroupVM filterGroup in FilterGroups)
		{
			if (filterGroup.FilterGroup.Name.Value == "Other")
			{
				continue;
			}
			foreach (EncyclopediaListFilterVM filter in filterGroup.Filters)
			{
				filter.IsSelected = filterNames.Contains(filter.Filter.Name);
			}
		}
	}

	public void UpdateFilters(EncyclopediaListFilterVM filterVM = null)
	{
		IsInitializationOver = false;
		foreach (SCTroopSelectionListItemVM item in Items)
		{
			item.IsFiltered = IsFiltered(item.Object, _filters);
		}
		IsInitializationOver = true;
	}
}
