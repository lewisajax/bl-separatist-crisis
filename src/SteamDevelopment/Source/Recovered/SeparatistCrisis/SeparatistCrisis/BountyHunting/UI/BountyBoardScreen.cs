using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.BountyHunting.UI;

[GameStateScreen(typeof(BountyBoardState))]
public class BountyBoardScreen : ScreenBase, IGameStateListener
{
	private readonly BountyBoardState _state;

	private GauntletLayer _gauntletLayer;

	private BountyBoardVM _dataSource;

	private bool _loggedFirstFrame;

	public BountyBoardScreen(BountyBoardState state)
	{
		_state = state;
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		BountyLogger.Log("[BountyBoardScreen] OnInitialize entered. About to construct BountyBoardVM.");
		_dataSource = new BountyBoardVM(_state.Behavior, CloseScreen);
		BountyLogger.Log("[BountyBoardScreen] BountyBoardVM constructed. About to construct GauntletLayer.");
		_gauntletLayer = new GauntletLayer("BountyBoard", 1);
		BountyLogger.Log("[BountyBoardScreen] GauntletLayer constructed. About to set IsFocusLayer.");
		_gauntletLayer.IsFocusLayer = true;
		BountyLogger.Log("[BountyBoardScreen] IsFocusLayer set. About to call LoadMovie.");
		_gauntletLayer.LoadMovie("BountyBoard", _dataSource);
		BountyLogger.Log("[BountyBoardScreen] LoadMovie returned successfully. About to call AddLayer.");
		AddLayer(_gauntletLayer);
		BountyLogger.Log("[BountyBoardScreen] AddLayer returned successfully. About to call SetInputRestrictions.");
		_gauntletLayer.InputRestrictions.SetInputRestrictions();
		ScreenManager.TrySetFocus(_gauntletLayer);
		BountyLogger.Log("[BountyBoardScreen] SetInputRestrictions returned successfully. OnInitialize complete.");
	}

	protected override void OnFinalize()
	{
		base.OnFinalize();
		if (_gauntletLayer != null)
		{
			_gauntletLayer.InputRestrictions.ResetInputRestrictions();
			RemoveLayer(_gauntletLayer);
		}
		if (_dataSource != null)
		{
			_dataSource.OnFinalize();
		}
		_dataSource = null;
		_gauntletLayer = null;
	}

	protected override void OnFrameTick(float dt)
	{
		base.OnFrameTick(dt);
		if (!_loggedFirstFrame)
		{
			_loggedFirstFrame = true;
			BountyLogger.Log("[BountyBoardScreen] First OnFrameTick reached.");
		}
		_dataSource?.Tick(dt);
	}

	private void CloseScreen()
	{
		Game.Current.GameStateManager.PopState();
	}

	void IGameStateListener.OnActivate()
	{
	}

	void IGameStateListener.OnDeactivate()
	{
	}

	void IGameStateListener.OnInitialize()
	{
	}

	void IGameStateListener.OnFinalize()
	{
	}
}
