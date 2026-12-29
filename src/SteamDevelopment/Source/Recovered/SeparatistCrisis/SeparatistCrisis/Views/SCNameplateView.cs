using System;
using System.Collections.Generic;
using System.Linq;
using SandBox.GauntletUI.Map;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using SeparatistCrisis.Map;
using SeparatistCrisis.ViewModels;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;

namespace SeparatistCrisis.Views;

[OverrideView(typeof(MapSettlementNameplateView))]
public class SCNameplateView : MapView, IGauntletMapEventVisualHandler
{
	private GauntletLayer _layerAsGauntletLayer;

	private GauntletMovieIdentifier _movie;

	private SCNameplatesVM _dataSource;

	protected override void CreateLayout()
	{
		base.CreateLayout();
		_dataSource = new SCNameplatesVM(MapScreen.MapCameraView.Camera, MapScreen.FastMoveCameraToPosition);
		Layer = MapScreen.GetMapView<GauntletMapBasicView>().GauntletNameplateLayer;
		_layerAsGauntletLayer = Layer as GauntletLayer;
		_movie = _layerAsGauntletLayer.LoadMovie("SCNameplate", _dataSource);
		List<Tuple<Settlement, GameEntity>> list = new List<Tuple<Settlement, GameEntity>>();
		foreach (Settlement item2 in Settlement.All)
		{
			GameEntity sCStrategicEntity = ((SCSettlementVisual)SettlementVisualManager.Current.GetSettlementVisual(item2)).SCStrategicEntity;
			Tuple<Settlement, GameEntity> item = new Tuple<Settlement, GameEntity>(item2, sCStrategicEntity);
			list.Add(item);
		}
		CampaignEvents.OnHideoutSpottedEvent.AddNonSerializedListener(this, OnHideoutSpotted);
		_dataSource.Initialize(list);
		if (!(Campaign.Current.VisualCreator.MapEventVisualCreator is GauntletMapEventVisualCreator gauntletMapEventVisualCreator))
		{
			return;
		}
		gauntletMapEventVisualCreator.Handlers.Add(this);
		foreach (GauntletMapEventVisual currentEvent in gauntletMapEventVisualCreator.GetCurrentEvents())
		{
			GetNameplateOfMapEvent(currentEvent)?.OnMapEventStartedOnSettlement(currentEvent.MapEvent);
		}
	}

	protected override void OnResume()
	{
		base.OnResume();
		foreach (SCNameplateVM nameplate in _dataSource.Nameplates)
		{
			nameplate.RefreshDynamicProperties(forceUpdate: true);
		}
	}

	protected override void OnMapScreenUpdate(float dt)
	{
		base.OnMapScreenUpdate(dt);
		_dataSource.Update();
		foreach (SCNameplateVM nameplate in _dataSource.Nameplates)
		{
			nameplate.CanParley = MapScreen.SceneLayer.Input.IsGameKeyDown(5) && Campaign.Current.Models.EncounterModel.CanMainHeroDoParleyWithParty(nameplate.Settlement.Party, out var _);
		}
	}

	protected override void OnFinalize()
	{
		if (Campaign.Current.VisualCreator.MapEventVisualCreator is GauntletMapEventVisualCreator gauntletMapEventVisualCreator)
		{
			gauntletMapEventVisualCreator.Handlers.Remove(this);
		}
		CampaignEvents.OnHideoutSpottedEvent.ClearListeners(this);
		_layerAsGauntletLayer.ReleaseMovie(_movie);
		_dataSource.OnFinalize();
		_layerAsGauntletLayer = null;
		Layer = null;
		_movie = null;
		_dataSource = null;
		base.OnFinalize();
	}

	private void OnHideoutSpotted(PartyBase party, PartyBase hideoutParty)
	{
		MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/ui/notification/hideout_found"), hideoutParty.Settlement.GetPosition());
	}

	private SCNameplateVM GetNameplateOfMapEvent(GauntletMapEventVisual mapEvent)
	{
		int num;
		if (mapEvent.MapEvent.EventType == MapEvent.BattleTypes.Raid)
		{
			Settlement mapEventSettlement = mapEvent.MapEvent.MapEventSettlement;
			num = (((mapEventSettlement != null && mapEventSettlement.IsUnderRaid) || (mapEvent?.MapEvent.IsFinalized ?? false)) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = num != 0;
		int num2;
		if (mapEvent.MapEvent.EventType == MapEvent.BattleTypes.Siege)
		{
			Settlement mapEventSettlement2 = mapEvent.MapEvent.MapEventSettlement;
			num2 = (((mapEventSettlement2 != null && mapEventSettlement2.IsUnderSiege) || (mapEvent?.MapEvent.IsFinalized ?? false)) ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		bool flag2 = num2 != 0;
		int num3;
		if (mapEvent.MapEvent.EventType == MapEvent.BattleTypes.SallyOut || mapEvent.MapEvent.EventType == MapEvent.BattleTypes.BlockadeSallyOutBattle)
		{
			Settlement mapEventSettlement3 = mapEvent.MapEvent.MapEventSettlement;
			num3 = (((mapEventSettlement3 != null && mapEventSettlement3.IsUnderSiege) || (mapEvent?.MapEvent.IsFinalized ?? false)) ? 1 : 0);
		}
		else
		{
			num3 = 0;
		}
		bool flag3 = num3 != 0;
		if (mapEvent.MapEvent.MapEventSettlement == null || !(flag2 | flag | flag3))
		{
			return null;
		}
		return _dataSource.Nameplates.FirstOrDefault((SCNameplateVM n) => n.Settlement == mapEvent.MapEvent.MapEventSettlement);
	}

	void IGauntletMapEventVisualHandler.OnNewEventStarted(GauntletMapEventVisual newEvent)
	{
		GetNameplateOfMapEvent(newEvent)?.OnMapEventStartedOnSettlement(newEvent.MapEvent);
	}

	void IGauntletMapEventVisualHandler.OnInitialized(GauntletMapEventVisual newEvent)
	{
		GetNameplateOfMapEvent(newEvent)?.OnMapEventStartedOnSettlement(newEvent.MapEvent);
	}

	void IGauntletMapEventVisualHandler.OnEventEnded(GauntletMapEventVisual newEvent)
	{
		GetNameplateOfMapEvent(newEvent)?.OnMapEventEndedOnSettlement();
	}

	void IGauntletMapEventVisualHandler.OnEventVisibilityChanged(GauntletMapEventVisual visibilityChangedEvent)
	{
	}
}
