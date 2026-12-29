using SandBox.View;
using SandBox.View.Map;
using SandBox.View.Map.Navigation;
using SeparatistCrisis.ShipMenu;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.Map.NavElements;

public class SpaceShipNavigationElement : MapNavigationElementBase
{
	public override string StringId => "kingdom";

	public override bool IsActive
	{
		get
		{
			if (!(_game.GameStateManager.ActiveState is MapState))
			{
				return false;
			}
			MapScreen instance = MapScreen.Instance;
			return false;
		}
	}

	public override bool IsLockingNavigation
	{
		get
		{
			ShipMenuState shipMenuState = GameStateManager.Current?.ActiveState as ShipMenuState;
			return shipMenuState != null;
		}
	}

	public override bool HasAlert => false;

	public SpaceShipNavigationElement(MapNavigationHandler handler)
		: base(handler)
	{
	}

	protected override NavigationPermissionItem GetPermission()
	{
		if (!MapNavigationHelper.IsNavigationBarEnabled(_handler))
		{
			return new NavigationPermissionItem(isAuthorized: false, null);
		}
		if (!IsActive)
		{
			return new NavigationPermissionItem(_game.GameStateManager.ActiveState is MapState, null);
		}
		return new NavigationPermissionItem(isAuthorized: false, null);
	}

	protected override TextObject GetTooltip()
	{
		if (Input.IsGamepadActive || (!Permission.IsAuthorized && !IsActive))
		{
			return GameTexts.FindText("str_escape_menu");
		}
		string variable = Game.Current.GameTextManager.GetHotKeyGameText("GenericPanelGameKeyCategory", "ToggleEscapeMenu").ToString();
		TextObject textObject = GameTexts.FindText("str_hotkey_with_hint");
		textObject.SetTextVariable("TEXT", GameTexts.FindText("str_escape_menu").ToString());
		textObject.SetTextVariable("HOTKEY", variable);
		return textObject;
	}

	protected override TextObject GetAlertTooltip()
	{
		return TextObject.GetEmpty();
	}

	public override void OpenView()
	{
		if (!Permission.IsAuthorized)
		{
			return;
		}
		MobileParty mainParty = MobileParty.MainParty;
		if (ScreenManager.TopScreen is IChangeableScreen changeableScreen && changeableScreen.AnyUnsavedChanges())
		{
			InformationManager.ShowInquiry(changeableScreen.CanChangesBeApplied() ? MapNavigationHelper.GetUnsavedChangedInquiry(() =>
			{
				ShipMenuHelper.OpenScreenAsShipMenuOfPlayer(mainParty);
			}) : MapNavigationHelper.GetUnapplicableChangedInquiry());
		}
		else
		{
			MapNavigationHelper.SwitchToANewScreen(() =>
			{
				ShipMenuHelper.OpenScreenAsShipMenuOfPlayer(mainParty);
			});
		}
	}

	public override void OpenView(params object[] parameters)
	{
		Debug.FailedAssert("Space ship menu shouldn't be opened with parameters from navigation", "X:\\StarWarsOldnNew\\RC_Test\\SeparatistCrisis.Core\\SourceRecovery\\ConversionSource\\src\\Core\\Map\\NavElements\\SpaceShipNavigationElement.cs", "OpenView", 89);
		OpenView();
	}

	public override void GoToLink()
	{
	}
}
