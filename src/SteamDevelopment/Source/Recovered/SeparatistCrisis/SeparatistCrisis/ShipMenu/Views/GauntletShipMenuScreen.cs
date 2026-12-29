using SandBox.View.Map;
using SeparatistCrisis.ShipMenu.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.ShipMenu.Views;

[GameStateScreen(typeof(ShipMenuState))]
public class GauntletShipMenuScreen : ScreenBase, IShipMenuStateHandler, IGameStateListener
{
	protected GauntletLayer _gauntletLayer;

	protected SpriteCategory _clanCategory;

	protected readonly ShipMenuState _shipMenuState;

	public ShipManagementVM _dataSource { get; private set; }

	public GauntletShipMenuScreen(ShipMenuState shipMenuState)
	{
		_shipMenuState = shipMenuState;
	}

	protected virtual ShipManagementVM CreateDataSource()
	{
		return new ShipManagementVM(CloseShipScreen, ShowPlanetOnMap, _shipMenuState);
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		InformationManager.HideAllMessages();
	}

	protected override void OnFrameTick(float dt)
	{
		base.OnFrameTick(dt);
		LoadingWindow.DisableGlobalLoadingWindow();
		ShipManagementVM dataSource = _dataSource;
		dataSource.CanSwitchTabs = true;
		if (_gauntletLayer.Input.IsHotKeyReleased("Exit"))
		{
			CloseShipScreen();
		}
		else if (_gauntletLayer.Input.IsGameKeyPressed(41) || _gauntletLayer.Input.IsHotKeyReleased("Confirm"))
		{
			CloseShipScreen();
		}
		else if (_dataSource.CanSwitchTabs)
		{
			if (_gauntletLayer.Input.IsHotKeyReleased("SwitchToPreviousTab"))
			{
				UISoundsHelper.PlayUISound("event:/ui/tab");
				_dataSource.SelectPreviousCategory();
			}
			else if (_gauntletLayer.Input.IsHotKeyReleased("SwitchToNextTab"))
			{
				UISoundsHelper.PlayUISound("event:/ui/tab");
				_dataSource.SelectNextCategory();
			}
		}
	}

	void IGameStateListener.OnActivate()
	{
		base.OnActivate();
		_clanCategory = UIResourceManager.LoadSpriteCategory("ui_sc_ship_exchange");
		_gauntletLayer = new GauntletLayer("ShipScreen", 1, shouldClear: true);
		_gauntletLayer.InputRestrictions.SetInputRestrictions();
		_gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericPanelGameKeyCategory"));
		_gauntletLayer.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("GenericCampaignPanelsGameKeyCategory"));
		_gauntletLayer.IsFocusLayer = true;
		ScreenManager.TrySetFocus(_gauntletLayer);
		AddLayer(_gauntletLayer);
		_dataSource = CreateDataSource();
		_dataSource.SetPreviousTabInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("SwitchToPreviousTab"));
		_dataSource.SetNextTabInputKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("SwitchToNextTab"));
		_gauntletLayer.LoadMovie("ShipScreen", _dataSource);
		UISoundsHelper.PlayUISound("event:/ui/panels/panel_clan_open");
		_gauntletLayer.GamepadNavigationContext.GainNavigationAfterFrames(2, null);
	}

	protected void ShowPlanetOnMap(Hero hero)
	{
		CloseShipScreen();
		MapScreen.Instance.FastMoveCameraToPosition(hero.GetCampaignPosition());
	}

	void IGameStateListener.OnDeactivate()
	{
		OnDeactivate();
		RemoveLayer(_gauntletLayer);
		_gauntletLayer.IsFocusLayer = false;
		ScreenManager.TryLoseFocus(_gauntletLayer);
		Game.Current.EventManager.TriggerEvent(new TutorialContextChangedEvent(TutorialContexts.None));
	}

	void IGameStateListener.OnInitialize()
	{
	}

	void IGameStateListener.OnFinalize()
	{
		_clanCategory.Unload();
		_dataSource.OnFinalize();
		_dataSource = null;
		_gauntletLayer = null;
	}

	protected override void OnActivate()
	{
		base.OnActivate();
		_dataSource?.RefreshCategoryValues();
	}

	protected void CloseShipScreen()
	{
		Game.Current.GameStateManager.PopState();
		UISoundsHelper.PlayUISound("event:/ui/default");
	}
}
