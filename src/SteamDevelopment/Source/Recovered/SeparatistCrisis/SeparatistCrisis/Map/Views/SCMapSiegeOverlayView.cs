using SandBox.GauntletUI.Map;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using SeparatistCrisis.Map.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.Map.Views;

[OverrideView(typeof(MapSiegeOverlayView))]
public class SCMapSiegeOverlayView : MapView
{
	private GauntletLayer _layerAsGauntletLayer;

	private SCMapSiegeVM _dataSource;

	private GauntletMovieIdentifier _movie;

	protected override void CreateLayout()
	{
		base.CreateLayout();
		GauntletMapBasicView mapView = MapScreen.GetMapView<GauntletMapBasicView>();
		Layer = mapView.GauntletNameplateLayer;
		_layerAsGauntletLayer = Layer as GauntletLayer;
		SCSettlementVisual sCSettlementVisual = (SCSettlementVisual)SettlementVisualManager.Current.GetSettlementVisual(PlayerSiege.PlayerSiegeEvent.BesiegedSettlement);
		_dataSource = new SCMapSiegeVM(MapScreen.MapCameraView.Camera, sCSettlementVisual.SCGetAttackerBatteringRamSiegeEngineFrames(), sCSettlementVisual.SCGetAttackerRangedSiegeEngineFrames(), sCSettlementVisual.SCGetAttackerTowerSiegeEngineFrames(), sCSettlementVisual.SCGetDefenderRangedSiegeEngineFrames(), sCSettlementVisual.SCGetBreachableWallFrames());
		CampaignEvents.SiegeEngineBuiltEvent.AddNonSerializedListener(this, OnSiegeEngineBuilt);
		_movie = _layerAsGauntletLayer.LoadMovie("MapSiegeOverlay", _dataSource);
	}

	protected override void OnMapScreenUpdate(float dt)
	{
		base.OnMapScreenUpdate(dt);
		_dataSource?.Update(MapScreen.MapCameraView.CameraDistance);
	}

	protected override void OnFinalize()
	{
		_layerAsGauntletLayer.ReleaseMovie(_movie);
		_movie = null;
		_dataSource = null;
		Layer = null;
		_layerAsGauntletLayer = null;
		CampaignEvents.SiegeEngineBuiltEvent.ClearListeners(this);
		base.OnFinalize();
	}

	protected override void OnMapConversationStart()
	{
		base.OnMapConversationStart();
		if (_layerAsGauntletLayer != null)
		{
			ScreenManager.SetSuspendLayer(_layerAsGauntletLayer, isSuspended: true);
		}
	}

	protected override void OnMapConversationOver()
	{
		base.OnMapConversationOver();
		if (_layerAsGauntletLayer != null)
		{
			ScreenManager.SetSuspendLayer(_layerAsGauntletLayer, isSuspended: false);
		}
	}

	protected override void OnSiegeEngineClick(MatrixFrame siegeEngineFrame)
	{
		base.OnSiegeEngineClick(siegeEngineFrame);
		UISoundsHelper.PlayUISound("event:/ui/panels/siege/engine_click");
		SCMapSiegeVM dataSource = _dataSource;
		if (dataSource != null && dataSource.ProductionController.IsEnabled && _dataSource.ProductionController.LatestSelectedPOI.MapSceneLocationFrame.NearlyEquals(siegeEngineFrame))
		{
			_dataSource.ProductionController.ExecuteDisable();
			return;
		}
		_dataSource?.OnSelectionFromScene(siegeEngineFrame);
		MapState.OnSiegeEngineClick(siegeEngineFrame);
	}

	protected override void OnMapTerrainClick()
	{
		base.OnMapTerrainClick();
		_dataSource?.ProductionController.ExecuteDisable();
	}

	private void OnSiegeEngineBuilt(SiegeEvent siegeEvent, BattleSideEnum side, SiegeEngineType siegeEngineType)
	{
		if (siegeEvent.IsPlayerSiegeEvent && side == PlayerSiege.PlayerSide)
		{
			UISoundsHelper.PlayUISound("event:/ui/panels/siege/engine_build_complete");
		}
	}
}
