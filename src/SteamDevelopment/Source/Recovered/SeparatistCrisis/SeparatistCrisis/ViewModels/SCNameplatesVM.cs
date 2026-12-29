using System;
using System.Collections.Generic;
using System.Linq;
using SeparatistCrisis.Components;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SeparatistCrisis.ViewModels;

public class SCNameplatesVM : ViewModel
{
	private readonly Camera _mapCamera;

	private Vec3 _cachedCameraPosition;

	private readonly TWParallel.ParallelForAuxPredicate UpdateNameplateAuxMTPredicate;

	private readonly Action<CampaignVec2> _fastMoveCameraToPosition;

	private IEnumerable<Tuple<Settlement, GameEntity>> _allHideouts;

	private IEnumerable<Tuple<Settlement, GameEntity>> _allRetreats;

	private IEnumerable<Tuple<Settlement, GameEntity>> _allRegularSettlements;

	private IEnumerable<Tuple<Settlement, GameEntity?>> _allGroups;

	private MBBindingList<SCNameplateVM> _nameplates;

	[DataSourceProperty]
	public MBBindingList<SCNameplateVM> Nameplates
	{
		get
		{
			return _nameplates;
		}
		set
		{
			if (_nameplates != value)
			{
				_nameplates = value;
				OnPropertyChangedWithValue(value, "Nameplates");
			}
		}
	}

	public SCNameplatesVM(Camera mapCamera, Action<CampaignVec2> fastMoveCameraToPosition)
	{
		Nameplates = new MBBindingList<SCNameplateVM>();
		_mapCamera = mapCamera;
		_fastMoveCameraToPosition = fastMoveCameraToPosition;
		CampaignEvents.PartyVisibilityChangedEvent.AddNonSerializedListener(this, OnPartyBaseVisibilityChange);
		CampaignEvents.WarDeclared.AddNonSerializedListener(this, OnWarDeclared);
		CampaignEvents.MakePeace.AddNonSerializedListener(this, OnPeaceDeclared);
		CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, OnClanChangeKingdom);
		CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, OnSettlementOwnerChanged);
		CampaignEvents.OnSiegeEventStartedEvent.AddNonSerializedListener(this, OnSiegeEventStartedOnSettlement);
		CampaignEvents.OnSiegeEventEndedEvent.AddNonSerializedListener(this, OnSiegeEventEndedOnSettlement);
		CampaignEvents.RebelliousClanDisbandedAtSettlement.AddNonSerializedListener(this, OnRebelliousClanDisbandedAtSettlement);
		UpdateNameplateAuxMTPredicate = UpdateNameplateAuxMT;
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		Nameplates.ApplyActionOnAllItems((SCNameplateVM x) =>
		{
			x.RefreshValues();
		});
	}

	public void Initialize(IEnumerable<Tuple<Settlement, GameEntity>> settlements)
	{
		_allRegularSettlements = settlements.Where((Tuple<Settlement, GameEntity> x) => !x.Item1.IsHideout && !(x.Item1.SettlementComponent is RetirementSettlementComponent) && !(x.Item1.SettlementComponent is SettlementGroupComponent));
		_allHideouts = settlements.Where((Tuple<Settlement, GameEntity> x) => x.Item1.IsHideout && !(x.Item1.SettlementComponent is RetirementSettlementComponent));
		_allRetreats = settlements.Where((Tuple<Settlement, GameEntity> x) => !x.Item1.IsHideout && x.Item1.SettlementComponent is RetirementSettlementComponent);
		_allGroups = settlements.Where((Tuple<Settlement, GameEntity> x) => !x.Item1.IsHideout && x.Item1.SettlementComponent is SettlementGroupComponent);
		foreach (Tuple<Settlement, GameEntity> allRegularSettlement in _allRegularSettlements)
		{
			if (allRegularSettlement.Item1.IsVisible)
			{
				Nameplates.Add(new SCNameplateVM(allRegularSettlement.Item1, allRegularSettlement.Item2, _mapCamera, _fastMoveCameraToPosition));
			}
		}
		foreach (Tuple<Settlement, GameEntity> allGroup in _allGroups)
		{
			if (allGroup.Item1.SettlementComponent is SettlementGroupComponent settlementGroupComponent)
			{
				if (settlementGroupComponent.Settlement.IsVisible)
				{
					Nameplates.Add(new SCNameplateVM(allGroup.Item1, allGroup.Item2, _mapCamera, _fastMoveCameraToPosition, isGroup: true));
				}
			}
			else
			{
				Debug.FailedAssert("A group settlement is not comparing to SettlementGroupComponent", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.ViewModelCollection\\Nameplate\\SCNameplatesVM.cs", "Initialize", 87);
			}
		}
		foreach (Tuple<Settlement, GameEntity> allHideout in _allHideouts)
		{
			if (allHideout.Item1.IsVisible)
			{
				Nameplates.Add(new SCNameplateVM(allHideout.Item1, allHideout.Item2, _mapCamera, _fastMoveCameraToPosition));
			}
		}
		foreach (Tuple<Settlement, GameEntity> allRetreat in _allRetreats)
		{
			if (allRetreat.Item1.SettlementComponent is RetirementSettlementComponent retirementSettlementComponent)
			{
				if (retirementSettlementComponent.Settlement.IsVisible)
				{
					Nameplates.Add(new SCNameplateVM(allRetreat.Item1, allRetreat.Item2, _mapCamera, _fastMoveCameraToPosition));
				}
			}
			else
			{
				Debug.FailedAssert("A seetlement which is IsRetreat doesn't have a retirement component.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.ViewModelCollection\\Nameplate\\SCNameplatesVM.cs", "Initialize", 87);
			}
		}
		foreach (SCNameplateVM nameplate in Nameplates)
		{
			if (nameplate.Settlement?.SiegeEvent != null)
			{
				nameplate.OnSiegeEventStartedOnSettlement(nameplate.Settlement?.SiegeEvent);
			}
			else if (nameplate.Settlement.IsTown || nameplate.Settlement.IsCastle)
			{
				Clan ownerClan = nameplate.Settlement.OwnerClan;
				if (ownerClan != null && ownerClan.IsRebelClan)
				{
					nameplate.OnRebelliousClanFormed(nameplate.Settlement.OwnerClan);
				}
			}
		}
		RefreshRelationsOfNameplates();
	}

	private void UpdateNameplateAuxMT(int startInclusive, int endExclusive)
	{
		for (int i = startInclusive; i < endExclusive; i++)
		{
			Nameplates[i].UpdateNameplateMT(_cachedCameraPosition);
		}
	}

	public void Update()
	{
		_cachedCameraPosition = _mapCamera.Position;
		TWParallel.For(0, Nameplates.Count, UpdateNameplateAuxMTPredicate);
		SCNameplateVM.ResolvePlanetMarkerVisibility(Nameplates);
		for (int i = 0; i < Nameplates.Count; i++)
		{
			Nameplates[i].RefreshBindValues();
		}
	}

	private void OnSiegeEventStartedOnSettlement(SiegeEvent siegeEvent)
	{
		Nameplates.FirstOrDefault((SCNameplateVM n) => n.Settlement == siegeEvent.BesiegedSettlement)?.OnSiegeEventStartedOnSettlement(siegeEvent);
	}

	private void OnSiegeEventEndedOnSettlement(SiegeEvent siegeEvent)
	{
		Nameplates.FirstOrDefault((SCNameplateVM n) => n.Settlement == siegeEvent.BesiegedSettlement)?.OnSiegeEventEndedOnSettlement(siegeEvent);
	}

	private void OnMapEventStartedOnSettlement(MapEvent mapEvent, PartyBase attackerParty, PartyBase defenderParty)
	{
		Nameplates.FirstOrDefault((SCNameplateVM n) => n.Settlement == mapEvent.MapEventSettlement)?.OnMapEventStartedOnSettlement(mapEvent);
	}

	private void OnMapEventEndedOnSettlement(MapEvent mapEvent)
	{
		Nameplates.FirstOrDefault((SCNameplateVM n) => n.Settlement == mapEvent.MapEventSettlement)?.OnMapEventEndedOnSettlement();
	}

	private void OnPartyBaseVisibilityChange(PartyBase party)
	{
		if (!party.IsSettlement)
		{
			return;
		}
		Tuple<Settlement, GameEntity> desiredSettlementTuple = null;
		ref Tuple<Settlement, GameEntity> reference = ref desiredSettlementTuple;
		Tuple<Settlement, GameEntity> tuple;
		if (party.Settlement.IsHideout)
		{
			tuple = _allHideouts.SingleOrDefault((Tuple<Settlement, GameEntity> h) => h.Item1.Hideout == party.Settlement.Hideout);
		}
		else
		{
			tuple = ((!(party.Settlement.SettlementComponent is RetirementSettlementComponent)) ? _allRegularSettlements.SingleOrDefault((Tuple<Settlement, GameEntity> h) => h.Item1 == party.Settlement) : _allRetreats.SingleOrDefault((Tuple<Settlement, GameEntity> h) => h.Item1.SettlementComponent as RetirementSettlementComponent == party.Settlement.SettlementComponent as RetirementSettlementComponent));
		}
		reference = tuple;
		if (desiredSettlementTuple != null)
		{
			SCNameplateVM sCNameplateVM = Nameplates.SingleOrDefault((SCNameplateVM n) => n.Settlement == desiredSettlementTuple.Item1);
			if (party.IsVisible && sCNameplateVM == null)
			{
				SCNameplateVM sCNameplateVM2 = new SCNameplateVM(desiredSettlementTuple.Item1, desiredSettlementTuple.Item2, _mapCamera, _fastMoveCameraToPosition);
				Nameplates.Add(sCNameplateVM2);
				sCNameplateVM2.RefreshRelationStatus();
			}
			else if (!party.IsVisible && sCNameplateVM != null)
			{
				Nameplates.Remove(sCNameplateVM);
			}
		}
	}

	private void OnPeaceDeclared(IFaction faction1, IFaction faction2, MakePeaceAction.MakePeaceDetail detail)
	{
		OnPeaceOrWarDeclared(faction1, faction2);
	}

	private void OnWarDeclared(IFaction faction1, IFaction faction2, DeclareWarAction.DeclareWarDetail arg3)
	{
		OnPeaceOrWarDeclared(faction1, faction2);
	}

	private void OnPeaceOrWarDeclared(IFaction faction1, IFaction faction2)
	{
		if (faction1 == Hero.MainHero.MapFaction || faction1 == Hero.MainHero.Clan || faction2 == Hero.MainHero.MapFaction || faction2 == Hero.MainHero.Clan)
		{
			RefreshRelationsOfNameplates();
		}
	}

	private void OnClanChangeKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool showNotification)
	{
		RefreshRelationsOfNameplates();
	}

	private void OnSettlementOwnerChanged(Settlement settlement, bool openToClaim, Hero newOwner, Hero previousOwner, Hero capturerHero, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
	{
		SCNameplateVM sCNameplateVM = Nameplates.SingleOrDefault((SCNameplateVM n) => n.Settlement == settlement);
		sCNameplateVM?.RefreshDynamicProperties(forceUpdate: true);
		sCNameplateVM?.RefreshRelationStatus();
		foreach (Village boundVillage in settlement.BoundVillages)
		{
			Village village = boundVillage;
			SCNameplateVM sCNameplateVM2 = Nameplates.SingleOrDefault((SCNameplateVM n) => n.Settlement.IsVillage && n.Settlement.Village == village);
			sCNameplateVM2?.RefreshDynamicProperties(forceUpdate: true);
			sCNameplateVM2?.RefreshRelationStatus();
		}
		if (detail == ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail.ByRebellion)
		{
			Nameplates.FirstOrDefault((SCNameplateVM n) => n.Settlement == settlement)?.OnRebelliousClanFormed(newOwner.Clan);
		}
		else if (previousOwner != null && previousOwner.IsRebel)
		{
			Nameplates.FirstOrDefault((SCNameplateVM n) => n.Settlement == settlement)?.OnRebelliousClanDisbanded(previousOwner.Clan);
		}
	}

	private void OnRebelliousClanDisbandedAtSettlement(Settlement settlement, Clan clan)
	{
		Nameplates.FirstOrDefault((SCNameplateVM n) => n.Settlement == settlement)?.OnRebelliousClanDisbanded(clan);
	}

	private void RefreshRelationsOfNameplates()
	{
		foreach (SCNameplateVM nameplate in Nameplates)
		{
			nameplate.RefreshRelationStatus();
		}
	}

	private void RefreshDynamicPropertiesOfNameplates()
	{
		foreach (SCNameplateVM nameplate in Nameplates)
		{
			nameplate.RefreshDynamicProperties(forceUpdate: false);
		}
	}

	public override void OnFinalize()
	{
		base.OnFinalize();
		CampaignEventDispatcher.Instance.RemoveListeners(this);
		Nameplates.ApplyActionOnAllItems((SCNameplateVM n) =>
		{
			n.OnFinalize();
		});
	}
}
