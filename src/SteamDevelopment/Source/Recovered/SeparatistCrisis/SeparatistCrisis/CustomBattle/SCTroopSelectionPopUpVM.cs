using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.CustomBattle;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace SeparatistCrisis.CustomBattle;

public class SCTroopSelectionPopUpVM : ViewModel
{
	private int _selectedItemCount;

	private InputKeyItemVM _doneInputKey;

	private InputKeyItemVM _cancelInputKey;

	private InputKeyItemVM _resetInputKey;

	private MBBindingList<CustomBattleTroopTypeVM> _items;

	private string _title;

	private string _doneLbl;

	private string _cancelLbl;

	private string _selectAllLbl;

	private string _backToDefaultLbl;

	private bool _isOpen;

	private string _searchText = "";

	private int _minCharAmountToShowResults = 3;

	public Action? OnPopUpClosed { get; set; }

	public Action? OnDone { get; set; }

	public SCTroopSelectionItemListVM? _itemListVM { get; set; }

	[DataSourceProperty]
	public string SearchText
	{
		get
		{
			return _searchText;
		}
		set
		{
			if (value != null && value != _searchText)
			{
				bool flag = value.ToLower().Contains(_searchText);
				bool flag2 = string.IsNullOrEmpty(_searchText) && !string.IsNullOrEmpty(value);
				_searchText = value.ToLower();
				Debug.Print("isAppending: " + flag + " isPasted: " + flag2);
				ItemList?.UpdateFilters();
				OnPropertyChangedWithValue(value, "SearchText");
			}
		}
	}

	[DataSourceProperty]
	public int MinCharAmountToShowResults
	{
		get
		{
			return _minCharAmountToShowResults;
		}
		set
		{
			if (value != _minCharAmountToShowResults)
			{
				_minCharAmountToShowResults = value;
				OnPropertyChangedWithValue(value, "MinCharAmountToShowResults");
			}
		}
	}

	[DataSourceProperty]
	public SCTroopSelectionItemListVM? ItemList
	{
		get
		{
			return _itemListVM;
		}
		set
		{
			if (value != _itemListVM)
			{
				_itemListVM = value;
				OnPropertyChangedWithValue(value, "ItemList");
			}
		}
	}

	[DataSourceProperty]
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

	[DataSourceProperty]
	public InputKeyItemVM CancelInputKey
	{
		get
		{
			return _cancelInputKey;
		}
		set
		{
			if (value != _cancelInputKey)
			{
				_cancelInputKey = value;
				OnPropertyChangedWithValue(value, "CancelInputKey");
			}
		}
	}

	[DataSourceProperty]
	public InputKeyItemVM ResetInputKey
	{
		get
		{
			return _resetInputKey;
		}
		set
		{
			if (value != _resetInputKey)
			{
				_resetInputKey = value;
				OnPropertyChangedWithValue(value, "ResetInputKey");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CustomBattleTroopTypeVM> Items
	{
		get
		{
			return _items;
		}
		set
		{
			if (value != _items)
			{
				_items = value;
				OnPropertyChangedWithValue(value, "Items");
			}
		}
	}

	[DataSourceProperty]
	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			if (value != _title)
			{
				_title = value;
				OnPropertyChangedWithValue(value, "Title");
			}
		}
	}

	[DataSourceProperty]
	public string DoneLbl
	{
		get
		{
			return _doneLbl;
		}
		set
		{
			if (value != _doneLbl)
			{
				_doneLbl = value;
				OnPropertyChangedWithValue(value, "DoneLbl");
			}
		}
	}

	[DataSourceProperty]
	public string CancelLbl
	{
		get
		{
			return _cancelLbl;
		}
		set
		{
			if (value != _cancelLbl)
			{
				_cancelLbl = value;
				OnPropertyChangedWithValue(value, "CancelLbl");
			}
		}
	}

	[DataSourceProperty]
	public string SelectAllLbl
	{
		get
		{
			return _selectAllLbl;
		}
		set
		{
			if (value != _selectAllLbl)
			{
				_selectAllLbl = value;
				OnPropertyChangedWithValue(value, "SelectAllLbl");
			}
		}
	}

	[DataSourceProperty]
	public string BackToDefaultLbl
	{
		get
		{
			return _backToDefaultLbl;
		}
		set
		{
			if (value != _backToDefaultLbl)
			{
				_backToDefaultLbl = value;
				OnPropertyChangedWithValue(value, "BackToDefaultLbl");
			}
		}
	}

	[DataSourceProperty]
	public bool IsOpen
	{
		get
		{
			return _isOpen;
		}
		set
		{
			if (value != _isOpen)
			{
				_isOpen = value;
				OnPropertyChangedWithValue(value, "IsOpen");
			}
		}
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		DoneLbl = GameTexts.FindText("str_done").ToString();
		CancelLbl = GameTexts.FindText("str_cancel").ToString();
		SelectAllLbl = GameTexts.FindText("str_custom_battle_select_all").ToString();
		BackToDefaultLbl = GameTexts.FindText("str_custom_battle_back_to_default").ToString();
		ItemList?.RefreshValues();
	}

	public override void OnFinalize()
	{
		base.OnFinalize();
		DoneInputKey.OnFinalize();
		CancelInputKey.OnFinalize();
		ResetInputKey.OnFinalize();
	}

	public void OpenPopUp(string title)
	{
		ExecuteReset();
		if (ItemList != null && !ItemList.HasSearchFilter)
		{
			EncyclopediaFilterGroup encyclopediaFilterGroup = new EncyclopediaFilterGroup(new List<EncyclopediaFilterItem>
			{
				new EncyclopediaFilterItem(new TextObject("Search"), (object f) => ((BasicCharacterObject)f).Name.Value.ToLower().Contains(SearchText.ToLower()) || ((BasicCharacterObject)f).StringId.ToLower().Contains(SearchText.ToLower()))
			}, new TextObject("Other"));
			bool flag = encyclopediaFilterGroup.Filters.All((EncyclopediaFilterItem x) => x.IsActive = true);
			ItemList.Filters.Add(encyclopediaFilterGroup);
			ItemList.HasSearchFilter = true;
		}
		IsOpen = true;
		RefreshValues();
	}

	public void OnItemSelectionToggled(CustomBattleTroopTypeVM item)
	{
		if (item != null && (_selectedItemCount > 1 || !item.IsSelected))
		{
			item.IsSelected = !item.IsSelected;
			_selectedItemCount += (item.IsSelected ? 1 : (-1));
		}
	}

	public void ExecuteSelectAll()
	{
		Items.ApplyActionOnAllItems((CustomBattleTroopTypeVM x) =>
		{
			x.IsSelected = true;
		});
		_selectedItemCount = Items.Count;
	}

	public void ExecuteReset()
	{
		if (ItemList == null)
		{
			return;
		}
		BasicCharacterObject[] initialTroops = new MBBindingList<CustomBattleTroopTypeVM>[4] { ItemList.MeleeTroopTypes, ItemList.RangedTroopTypes, ItemList.CavalryTroopTypes, ItemList.MountedArcherTroopTypes }.SelectMany((MBBindingList<CustomBattleTroopTypeVM> x) => x.Aggregate(new List<BasicCharacterObject>(), (List<BasicCharacterObject> prev, CustomBattleTroopTypeVM curr) =>
		{
			if (curr.IsSelected)
			{
				prev.Add(curr.Character);
			}
			return prev;
		})).ToArray();
		SetInitialTroops(initialTroops);
		RefreshValues();
	}

	public void SetInitialTroops(BasicCharacterObject[] troops)
	{
		if (ItemList == null)
		{
			return;
		}
		foreach (SCTroopSelectionListItemVM item in ItemList.Items)
		{
			if (troops.Contains((BasicCharacterObject)item.Object))
			{
				item.IsBookmarked = true;
			}
			else
			{
				item.IsBookmarked = false;
			}
		}
	}

	public void ExecuteCancel()
	{
		OnPopUpClosed?.Invoke();
		IsOpen = false;
	}

	public void ExecuteDone()
	{
		SCTroopSelectionItemListVM? itemList = ItemList;
		if (itemList != null && itemList.SelectedItems.Count <= 0)
		{
			return;
		}
		IsOpen = false;
		if (ItemList == null)
		{
			return;
		}
		ItemList.MeleeTroopTypes.Clear();
		ItemList.RangedTroopTypes.Clear();
		ItemList.CavalryTroopTypes.Clear();
		ItemList.MountedArcherTroopTypes.Clear();
		MBReadOnlyList<SkillObject> objectTypeList = Game.Current.ObjectManager.GetObjectTypeList<SkillObject>();
		foreach (SCTroopSelectionListItemVM selectedItem in ItemList.SelectedItems)
		{
			if (selectedItem.Object is BasicCharacterObject basicCharacterObject)
			{
				switch (basicCharacterObject.GetFormationClass())
				{
				default:
					return;
				case FormationClass.HorseArcher:
				{
					CustomBattleTroopTypeVM customBattleTroopTypeVM4 = new CustomBattleTroopTypeVM(basicCharacterObject, OnItemSelectionToggled, SCArmyCompositionItemVM.GetTroopTypeIconData(SCArmyCompositionItemVM.CompositionType.RangedCavalry), objectTypeList, isDefault: false);
					customBattleTroopTypeVM4.IsSelected = true;
					ItemList.MountedArcherTroopTypes.Add(customBattleTroopTypeVM4);
					break;
				}
				case FormationClass.Cavalry:
				{
					CustomBattleTroopTypeVM customBattleTroopTypeVM3 = new CustomBattleTroopTypeVM(basicCharacterObject, OnItemSelectionToggled, SCArmyCompositionItemVM.GetTroopTypeIconData(SCArmyCompositionItemVM.CompositionType.MeleeCavalry), objectTypeList, isDefault: false);
					customBattleTroopTypeVM3.IsSelected = true;
					ItemList.CavalryTroopTypes.Add(customBattleTroopTypeVM3);
					break;
				}
				case FormationClass.Ranged:
				{
					CustomBattleTroopTypeVM customBattleTroopTypeVM2 = new CustomBattleTroopTypeVM(basicCharacterObject, OnItemSelectionToggled, SCArmyCompositionItemVM.GetTroopTypeIconData(SCArmyCompositionItemVM.CompositionType.RangedInfantry), objectTypeList, isDefault: false);
					customBattleTroopTypeVM2.IsSelected = true;
					ItemList.RangedTroopTypes.Add(customBattleTroopTypeVM2);
					break;
				}
				case FormationClass.Infantry:
				{
					CustomBattleTroopTypeVM customBattleTroopTypeVM = new CustomBattleTroopTypeVM(basicCharacterObject, OnItemSelectionToggled, SCArmyCompositionItemVM.GetTroopTypeIconData(SCArmyCompositionItemVM.CompositionType.MeleeInfantry), objectTypeList, isDefault: false);
					customBattleTroopTypeVM.IsSelected = true;
					ItemList.MeleeTroopTypes.Add(customBattleTroopTypeVM);
					break;
				}
				}
			}
		}
		OnDone?.Invoke();
	}

	public void SetCancelInputKey(HotKey hotkey)
	{
		CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, isConsoleOnly: true);
	}

	public void SetDoneInputKey(HotKey hotkey)
	{
		DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, isConsoleOnly: true);
	}

	public void SetResetInputKey(HotKey hotkey)
	{
		ResetInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, isConsoleOnly: true);
	}
}
