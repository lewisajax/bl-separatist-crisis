using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SeparatistCrisis.ShipMenu;

public static class ShipMenuHelper
{
	public enum MenuMode
	{
		Default,
		Settlement
	}

	public static ShipMenuState GetActiveShipMenuState()
	{
		if (GameStateManager.Current?.ActiveState is ShipMenuState result)
		{
			return result;
		}
		Debug.FailedAssert("GetActiveShipMenuState requested but the active state is not ShipMenuState!", "X:\\StarWarsOldnNew\\RC_Test\\SeparatistCrisis.Core\\SourceRecovery\\ConversionSource\\src\\Core\\ShipMenu\\ShipMenuHelper.cs", "GetActiveShipMenuState", 25);
		return null;
	}

	public static void OpenScreenAsShipMenuOfPlayer(MobileParty party, Action doneLogicExtrasDelegate = null)
	{
		ShipMenuState shipMenuState = Game.Current.GameStateManager.CreateState<ShipMenuState>();
		ShipMenuLogic shipMenuLogic = new ShipMenuLogic();
		shipMenuState.MenuMode = MenuMode.Default;
		shipMenuState.MenuLogic = shipMenuLogic;
		shipMenuState.DoneLogicExtrasDelegate = doneLogicExtrasDelegate;
		shipMenuLogic.Initialize(shipMenuState.MenuMode, party);
		Game.Current.GameStateManager.PushState(shipMenuState);
	}

	public static void OpenScreenAsShipMenuOfSettlement(MobileParty party, Settlement settlement, Action doneLogicExtrasDelegate = null)
	{
		ShipMenuState shipMenuState = Game.Current.GameStateManager.CreateState<ShipMenuState>();
		ShipMenuLogic shipMenuLogic = new ShipMenuLogic();
		shipMenuState.MenuMode = MenuMode.Settlement;
		shipMenuState.MenuLogic = shipMenuLogic;
		shipMenuState.DoneLogicExtrasDelegate = doneLogicExtrasDelegate;
		shipMenuLogic.Initialize(shipMenuState.MenuMode, party, settlement);
		Game.Current.GameStateManager.PushState(shipMenuState);
	}
}
