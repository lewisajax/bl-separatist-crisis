using System;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD;

namespace SeparatistCrisis.ViewModels;

public class MainAgentAbilityEquipVM : ViewModel
{
	private EquipmentActionItemVM _lastSelectedItem;

	private Action<int> _toggleItem;

	private TextObject _dropTextObject = new TextObject("{=d1tCz15N}Hold to Equip");

	private MBBindingList<ControllerEquippedItemVM> _equipActions;

	private bool _isActive;

	private string _holdToDropText;

	private string _pressToEquipText;

	private Mission? boundMission;

	public AbilityHero? AbilityHero { get; private set; }

	public int WieldedIndex { get; set; } = -1;

	[DataSourceProperty]
	public MBBindingList<ControllerEquippedItemVM> EquippedAbilities
	{
		get
		{
			return _equipActions;
		}
		set
		{
			if (value != _equipActions)
			{
				_equipActions = value;
				OnPropertyChangedWithValue(value, "EquippedAbilities");
			}
		}
	}

	[DataSourceProperty]
	public string HoldToDropText
	{
		get
		{
			return _holdToDropText;
		}
		set
		{
			if (value != _holdToDropText)
			{
				_holdToDropText = value;
				OnPropertyChangedWithValue(value, "HoldToDropText");
			}
		}
	}

	[DataSourceProperty]
	public string PressToEquipText
	{
		get
		{
			return _pressToEquipText;
		}
		set
		{
			if (value != _pressToEquipText)
			{
				_pressToEquipText = value;
				OnPropertyChangedWithValue(value, "PressToEquipText");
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

	public MainAgentAbilityEquipVM(Action<int> toggleItem)
	{
		_toggleItem = toggleItem;
		EquippedAbilities = new MBBindingList<ControllerEquippedItemVM>();
		RefreshValues();
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		PressToEquipText = new TextObject("{=HEEZhL90}Press to Equip").ToString();
	}

	public void InitializeMainAgentProperties()
	{
		if (boundMission != null)
		{
			boundMission.OnMainAgentChanged -= OnMainAgentChanged;
		}
		boundMission = Mission.Current;
		if (boundMission != null)
		{
			boundMission.OnMainAgentChanged += OnMainAgentChanged;
		}
		OnMainAgentChanged(null);
	}

	private void OnMainAgentChanged(Agent oldAgent)
	{
		WieldedIndex = -1;
		_lastSelectedItem = null;
		IsActive = false;
		AbilityHero = null;
		if (oldAgent != null)
		{
			EquippedAbilities.Clear();
		}
		if (Agent.Main != null)
		{
			AbilityHero = SeparatistCrisis.ObjectTypes.AbilityHero.Find(Agent.Main.Character);
		}
	}

	private void OnMainAgentWeaponChange()
	{
		UpdateItemsWieldStatus();
	}

	public void OnToggle(bool isEnabled)
	{
		if (AbilityHero == null || AbilityHero.Abilities.Count <= 0)
		{
			return;
		}
		EquippedAbilities.ApplyActionOnAllItems((ControllerEquippedItemVM o) =>
		{
			o.OnFinalize();
		});
		EquippedAbilities.Clear();
		if (isEnabled)
		{
			EquippedAbilities.Add(new ControllerEquippedItemVM(GameTexts.FindText("str_cancel").ToString(), null, -1, null, OnItemSelected));
			int count = AbilityHero.Abilities.Count;
			for (int num = 0; num < count; num++)
			{
				string itemTypeAsString = "Shield";
				string name = AbilityHero.Abilities[num].Name;
				EquippedAbilities.Add(new ControllerEquippedItemVM(name, itemTypeAsString, num, GetWeaponHotKey(num, count), OnItemSelected));
			}
			UpdateItemsWieldStatus();
		}
		else
		{
			if (_lastSelectedItem != null)
			{
				_toggleItem?.Invoke((int)_lastSelectedItem.Identifier);
			}
			_lastSelectedItem = null;
		}
		IsActive = isEnabled;
	}

	private void OnItemSelected(EquipmentActionItemVM selectedItem)
	{
		if (_lastSelectedItem != selectedItem)
		{
			_lastSelectedItem = selectedItem;
		}
	}

	public void OnCancelHoldController()
	{
	}

	private bool IsWieldedWeaponAtIndex(int index)
	{
		return index == WieldedIndex;
	}

	public void OnAbilityEquippedAtIndex(int equippedWeaponIndex)
	{
		UpdateItemsWieldStatus();
	}

	private void UpdateItemsWieldStatus()
	{
		for (int i = 0; i < EquippedAbilities.Count; i++)
		{
			EquippedAbilities[i].IsWielded = EquippedAbilities[i].Identifier is int num && num >= 0 && IsWieldedWeaponAtIndex(num);
		}
	}

	private string GetAbilityName(MissionWeapon weapon)
	{
		string text = weapon.Item.Name.ToString();
		WeaponComponentData currentUsageItem = weapon.CurrentUsageItem;
		if (currentUsageItem != null && currentUsageItem.IsShield)
		{
			text = text + " (" + weapon.HitPoints + " / " + weapon.ModifiedMaxHitPoints + ")";
		}
		else
		{
			WeaponComponentData currentUsageItem2 = weapon.CurrentUsageItem;
			if (currentUsageItem2 != null && currentUsageItem2.IsConsumable && weapon.ModifiedMaxAmount > 1)
			{
				text = text + " (" + weapon.Amount + " / " + weapon.ModifiedMaxAmount + ")";
			}
		}
		return text;
	}

	public override void OnFinalize()
	{
		if (boundMission != null)
		{
			boundMission.OnMainAgentChanged -= OnMainAgentChanged;
		}
		boundMission = null;
		base.OnFinalize();
		EquippedAbilities.ApplyActionOnAllItems((ControllerEquippedItemVM o) =>
		{
			o.OnFinalize();
		});
		EquippedAbilities.Clear();
	}

	private static HotKey GetWeaponHotKey(int currentIndexOfWeapon, int totalNumOfWeapons)
	{
		switch (currentIndexOfWeapon)
		{
		case 0:
			if (totalNumOfWeapons == 1)
			{
				return HotKeyManager.GetCategory("SCCombatHotKeyCategory").GetHotKey("ControllerEquipAbility4");
			}
			if (totalNumOfWeapons > 1)
			{
				return HotKeyManager.GetCategory("SCCombatHotKeyCategory").GetHotKey("ControllerEquipAbility1");
			}
			Debug.FailedAssert("Wrong number of total weapons!", "C:\\Develop\\MB3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.ViewModelCollection\\HUD\\MissionMainAgentControllerEquipDropVM.cs", "GetWeaponHotKey", 182);
			break;
		case 1:
			if (totalNumOfWeapons == 2)
			{
				return HotKeyManager.GetCategory("SCCombatHotKeyCategory").GetHotKey("ControllerEquipAbility3");
			}
			if (totalNumOfWeapons > 2)
			{
				return HotKeyManager.GetCategory("SCCombatHotKeyCategory").GetHotKey("ControllerEquipAbility4");
			}
			break;
		case 2:
			return HotKeyManager.GetCategory("SCCombatHotKeyCategory").GetHotKey("ControllerEquipAbility3");
		case 3:
			return HotKeyManager.GetCategory("SCCombatHotKeyCategory").GetHotKey("ControllerEquipAbility2");
		default:
			Debug.FailedAssert("Wrong index of current weapon. Cannot be higher than 3", "C:\\Develop\\MB3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.ViewModelCollection\\HUD\\MissionMainAgentControllerEquipDropVM.cs", "GetWeaponHotKey", 206);
			break;
		}
		return null;
	}

	public void OnGamepadActiveChanged(bool isActive)
	{
		HoldToDropText = (isActive ? _dropTextObject.ToString() : string.Empty);
	}
}
