using System;
using NetworkMessages.FromClient;
using SeparatistCrisis.Missions;
using SeparatistCrisis.ViewModels;
using SeparatistCrisis.Views.Placeholders;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.ViewModelCollection;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.Views;

[OverrideView(typeof(MissionMainAgentAbilityEquipView))]
public class MissionGauntletMainAgentAbilityEquipView : MissionView
{
	private const int _missionTimeSpeedRequestID = 624;

	private const float _slowDownAmountWhileRadialIsOpen = 0.25f;

	private bool _isSlowDownApplied;

	private GauntletLayer _gauntletLayer;

	private MainAgentAbilityEquipVM _dataSource;

	private MissionMainAgentController _missionMainAgentController;

	private AbilityControllerLeaveLogic _missionControllerLeaveLogic;

	private const float _minOpenHoldTime = 0.3f;

	private const float _minDropHoldTime = 0.5f;

	private readonly IMissionScreen _missionScreenAsInterface;

	private bool _holdHandled;

	private float _toggleHoldTime;

	private float _weaponDropHoldTime;

	private bool _prevKeyDown;

	private bool _weaponDropHandled;

	public int? WieldedIndex => _dataSource?.WieldedIndex;

	private bool IsDisplayingADialog
	{
		get
		{
			IMissionScreen missionScreenAsInterface = _missionScreenAsInterface;
			if ((missionScreenAsInterface == null || !missionScreenAsInterface.GetDisplayDialog()) && !MissionScreen.IsRadialMenuActive)
			{
				return Mission.IsOrderMenuOpen;
			}
			return true;
		}
	}

	private bool HoldHandled
	{
		get
		{
			return _holdHandled;
		}
		set
		{
			_holdHandled = value;
		}
	}

	public MissionGauntletMainAgentAbilityEquipView()
	{
		_missionScreenAsInterface = MissionScreen;
		HoldHandled = false;
	}

	public override void EarlyStart()
	{
		base.EarlyStart();
		_gauntletLayer = new GauntletLayer("MissionAbilityEquip", ViewOrderPriority);
		_dataSource = new MainAgentAbilityEquipVM(OnToggleItem);
		_missionMainAgentController = Mission.GetMissionBehavior<MissionMainAgentController>();
		_missionControllerLeaveLogic = Mission.GetMissionBehavior<AbilityControllerLeaveLogic>();
		_gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("SCCombatHotKeyCategory"));
		_gauntletLayer.InputRestrictions.SetInputRestrictions(isMouseVisible: false, InputUsageMask.Invalid);
		_gauntletLayer.LoadMovie("MainAgentAbilityEquip", _dataSource);
		MissionScreen.AddLayer(_gauntletLayer);
		Mission.OnMainAgentChanged += OnMainAgentChanged;
		TaleWorlds.InputSystem.Input.OnGamepadActiveStateChanged = (Action)Delegate.Combine(TaleWorlds.InputSystem.Input.OnGamepadActiveStateChanged, new Action(OnGamepadActiveChanged));
	}

	public override void AfterStart()
	{
		base.AfterStart();
		_dataSource.InitializeMainAgentProperties();
	}

	public override void OnMissionScreenFinalize()
	{
		base.OnMissionScreenFinalize();
		TaleWorlds.InputSystem.Input.OnGamepadActiveStateChanged = (Action)Delegate.Remove(TaleWorlds.InputSystem.Input.OnGamepadActiveStateChanged, new Action(OnGamepadActiveChanged));
		Mission.OnMainAgentChanged -= OnMainAgentChanged;
		MissionScreen.RemoveLayer(_gauntletLayer);
		_gauntletLayer = null;
		_dataSource.OnFinalize();
		_dataSource = null;
		_missionMainAgentController = null;
		_missionControllerLeaveLogic = null;
	}

	public override void OnMissionScreenTick(float dt)
	{
		base.OnMissionScreenTick(dt);
		if (_dataSource.IsActive && !IsMainAgentAvailable())
		{
			HandleClosingHold();
		}
		if (IsMainAgentAvailable() && (!MissionScreen.IsRadialMenuActive || _dataSource.IsActive))
		{
			TickControls(dt);
		}
	}

	private void OnMainAgentChanged(Agent oldAgent)
	{
		if (_isSlowDownApplied)
		{
			HandleClosingHold();
		}
		if (Mission.MainAgent == null)
		{
			if (HoldHandled)
			{
				HoldHandled = false;
			}
			_toggleHoldTime = 0f;
			_dataSource.OnCancelHoldController();
		}
	}

	public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
	{
		if (affectedAgent == Agent.Main)
		{
			HandleClosingHold();
		}
	}

	private void TickControls(float dt)
	{
		bool flag = MissionScreen.SceneLayer.Input.IsGameKeyDown(37);
		if (!flag && _gauntletLayer != null)
		{
			flag = _gauntletLayer.Input.IsGameKeyDown(37);
		}
		if (flag && !IsDisplayingADialog && IsMainAgentAvailable() && Mission.Mode != MissionMode.Deployment && Mission.Mode != MissionMode.CutScene && !MissionScreen.IsRadialMenuActive)
		{
			if (_toggleHoldTime > 0.3f && !HoldHandled && _dataSource.AbilityHero != null)
			{
				HandleOpeningHold();
				HoldHandled = true;
			}
			_toggleHoldTime += dt;
			_prevKeyDown = true;
		}
		else if (_prevKeyDown && !flag)
		{
			if (_toggleHoldTime < 0.3f)
			{
				HandleQuickRelease();
			}
			else
			{
				HandleClosingHold();
			}
			HoldHandled = false;
			_toggleHoldTime = 0f;
			_weaponDropHoldTime = 0f;
			_prevKeyDown = false;
			_weaponDropHandled = false;
		}
		if (!HoldHandled)
		{
			return;
		}
		int keyWeaponIndex = GetKeyWeaponIndex(isReleased: false);
		int keyWeaponIndex2 = GetKeyWeaponIndex(isReleased: true);
		if (keyWeaponIndex2 != -1)
		{
			if (!_weaponDropHandled)
			{
				int num = keyWeaponIndex2;
				if (num >= 0 && num < (_dataSource.AbilityHero?.Abilities?.Count).GetValueOrDefault())
				{
					OnToggleItem(num);
					_dataSource.OnAbilityEquippedAtIndex(keyWeaponIndex2);
					_weaponDropHandled = true;
				}
			}
			_weaponDropHoldTime = 0f;
		}
		else
		{
			_weaponDropHoldTime = 0f;
			_weaponDropHandled = false;
		}
	}

	private void HandleOpeningHold()
	{
		MainAgentAbilityEquipVM dataSource = _dataSource;
		if (dataSource?.AbilityHero?.Abilities == null || dataSource.AbilityHero.Abilities.Count == 0)
		{
			return;
		}
		if (dataSource != null)
		{
			if (dataSource.AbilityHero.Abilities.Count <= 0)
			{
				dataSource.OnToggle(isEnabled: false);
			}
			else
			{
				dataSource.OnToggle(isEnabled: true);
			}
		}
		MissionScreen.RegisterRadialMenuObject(this);
		_missionControllerLeaveLogic?.SetIsAbilitySelectionActive(isActive: true);
		if (!GameNetwork.IsMultiplayer && !_isSlowDownApplied)
		{
			Mission.AddTimeSpeedRequest(new Mission.TimeSpeedRequest(0.25f, 624));
			_isSlowDownApplied = true;
		}
		_gauntletLayer.IsFocusLayer = true;
		ScreenManager.TrySetFocus(_gauntletLayer);
	}

	private void HandleClosingHold()
	{
		_dataSource?.OnToggle(isEnabled: false);
		MissionScreen.UnregisterRadialMenuObject(this);
		_missionControllerLeaveLogic?.SetIsAbilitySelectionActive(isActive: false);
		if (!GameNetwork.IsMultiplayer && _isSlowDownApplied)
		{
			Mission.RemoveTimeSpeedRequest(624);
			_isSlowDownApplied = false;
		}
		_gauntletLayer.IsFocusLayer = false;
		ScreenManager.TryLoseFocus(_gauntletLayer);
	}

	private void HandleQuickRelease()
	{
		_missionMainAgentController.OnWeaponUsageToggleRequested();
		_dataSource?.OnToggle(isEnabled: false);
		MissionScreen.UnregisterRadialMenuObject(this);
		_missionControllerLeaveLogic?.SetIsAbilitySelectionActive(isActive: false);
	}

	private void OnToggleItem(int indexToToggle)
	{
		if (_dataSource != null && indexToToggle >= -1 && indexToToggle < (_dataSource.AbilityHero?.Abilities?.Count).GetValueOrDefault())
		{
			_dataSource.WieldedIndex = indexToToggle;
			if (indexToToggle >= 0 && _dataSource.AbilityHero != null)
			{
				InformationManager.DisplayMessage(new InformationMessage(_dataSource.AbilityHero.Abilities[indexToToggle].StringId ?? ""));
			}
		}
	}

	private void OnDropEquipment(EquipmentIndex indexToDrop)
	{
		if (GameNetwork.IsClient)
		{
			GameNetwork.BeginModuleEventAsClient();
			GameNetwork.WriteMessage(new DropWeapon(Input.IsGameKeyDown(10), indexToDrop));
			GameNetwork.EndModuleEventAsClient();
		}
		else
		{
			Agent.Main.HandleDropWeapon(Input.IsGameKeyDown(10), indexToDrop);
		}
	}

	private bool IsMainAgentAvailable()
	{
		Agent main = Agent.Main;
		if (main != null && main.IsActive())
		{
			Agent main2 = Agent.Main;
			if (main2 == null || main2.Mission.IsNavalBattle)
			{
				return !Agent.Main.IsUsingGameObject;
			}
			return true;
		}
		return false;
	}

	public override void OnPhotoModeActivated()
	{
		base.OnPhotoModeActivated();
		_gauntletLayer.UIContext.ContextAlpha = 0f;
	}

	public override void OnPhotoModeDeactivated()
	{
		base.OnPhotoModeDeactivated();
		_gauntletLayer.UIContext.ContextAlpha = 1f;
	}

	private void OnGamepadActiveChanged()
	{
		_dataSource.OnGamepadActiveChanged(TaleWorlds.InputSystem.Input.IsGamepadActive);
	}

	private int GetKeyWeaponIndex(bool isReleased)
	{
		Func<string, bool> func;
		Func<string, bool> func2;
		if (isReleased)
		{
			func = MissionScreen.SceneLayer.Input.IsHotKeyReleased;
			func2 = _gauntletLayer.Input.IsHotKeyReleased;
		}
		else
		{
			func = MissionScreen.SceneLayer.Input.IsHotKeyDown;
			func2 = _gauntletLayer.Input.IsHotKeyDown;
		}
		string text = string.Empty;
		if (func("ControllerEquipAbility1") || func2("ControllerEquipAbility1"))
		{
			text = "ControllerEquipAbility1";
		}
		else if (func("ControllerEquipAbility2") || func2("ControllerEquipAbility2"))
		{
			text = "ControllerEquipAbility2";
		}
		else if (func("ControllerEquipAbility3") || func2("ControllerEquipAbility3"))
		{
			text = "ControllerEquipAbility3";
		}
		else if (func("ControllerEquipAbility4") || func2("ControllerEquipAbility4"))
		{
			text = "ControllerEquipAbility4";
		}
		if (!string.IsNullOrEmpty(text))
		{
			for (int i = 0; i < _dataSource.EquippedAbilities.Count; i++)
			{
				if (_dataSource.EquippedAbilities[i].ShortcutKey?.HotKey?.Id == text)
				{
					return (int)_dataSource.EquippedAbilities[i].Identifier;
				}
			}
		}
		return -1;
	}
}
