using System;
using System.Collections.Generic;
using System.Linq;
using SandBox.Missions.MissionLogics;
using SeparatistCrisis.BountyHunting.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.BountyHunting;

public class BountyHunterBehavior : CampaignBehaviorBase
{
	private List<BountyTarget> _activeBounties = new List<BountyTarget>();

	private List<string> _usedDefinitionIds = new List<string>();

	private List<string> _pendingHideoutDefinitionIds = new List<string>();

	private readonly HashSet<string> _gangPartiesEngagingBattle = new HashSet<string>();

	private readonly HashSet<string> _gangPartiesBeingCleanedUp = new HashSet<string>();

	private readonly HashSet<string> _bountySpawnedThisMission = new HashSet<string>();

	private const int MaxActiveBounties = 15;

	private const float DailyBountySpawnChance = 0.4f;

	private const float HideoutResolutionChancePerSettlementEntry = 0.15f;

	private const int MinBountyValue = 500;

	private const int MaxBountyValue = 5000;

	private const int MinExpiryDays = 10;

	private const int MaxExpiryDays = 30;

	private const int MaxDisplayedBountySlots = 15;

	private const string PatrolFoodItemId = "grain";

	private const int PatrolFoodTopUpThreshold = 50;

	private const int PatrolFoodTopUpAmount = 200;

	private const float MarkerRefreshIntervalSeconds = 10f;

	private int _tickLogCounter;

	private float _markerRefreshTimer;

	private Hero _pendingBountyDialogueHero;

	private bool _bountyConversationInProgress;

	private HashSet<Hero> _pendingForcedCaptures = new HashSet<Hero>();

	public bool IsBountyConversationInProgress => _bountyConversationInProgress;

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
		CampaignEvents.TickEvent.AddNonSerializedListener(this, OnTick);
		CampaignEvents.HeroPrisonerTaken.AddNonSerializedListener(this, OnHeroPrisonerTaken);
		CampaignEvents.CanHeroDieEvent.AddNonSerializedListener(this, OnCanHeroDie);
		CampaignEvents.CanHeroBecomePrisonerEvent.AddNonSerializedListener(this, OnCanHeroBecomePrisoner);
		CampaignEvents.MapEventEnded.AddNonSerializedListener(this, OnMapEventEnded);
		CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, OnMobilePartyDestroyed);
		CampaignEvents.SettlementEntered.AddNonSerializedListener(this, OnSettlementEntered);
		CampaignEvents.OnSettlementLeftEvent.AddNonSerializedListener(this, OnSettlementLeft);
		CampaignEvents.OnHideoutDeactivatedEvent.AddNonSerializedListener(this, OnHideoutDeactivated);
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);
		CampaignEvents.OnMissionStartedEvent.AddNonSerializedListener(this, OnMissionStarted);
		BountyLogger.Log("RegisterEvents called — behavior initialized.");
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData("_bh_activeBounties", ref _activeBounties);
		if (_activeBounties == null)
		{
			_activeBounties = new List<BountyTarget>();
		}
		dataStore.SyncData("_bh_usedDefinitionIds", ref _usedDefinitionIds);
		if (_usedDefinitionIds == null)
		{
			_usedDefinitionIds = new List<string>();
		}
		dataStore.SyncData("_bh_pendingHideoutDefinitionIds", ref _pendingHideoutDefinitionIds);
		if (_pendingHideoutDefinitionIds == null)
		{
			_pendingHideoutDefinitionIds = new List<string>();
		}
		BountyLogger.Log($"SyncData completed — {_activeBounties.Count} bounties in list, {_usedDefinitionIds.Count} definition(s) already used, {_pendingHideoutDefinitionIds.Count} hideout definition(s) pending settlement entry.");
	}

	private void OnSessionLaunched(CampaignGameStarter starter)
	{
		BountyDefinitionRegistry.LoadDefinitions();
		AddGameMenus(starter);
		AddDialogs(starter);
		RefreshTrackedMarkers();
		LogAllSettlementIds();
		BountyLogger.Log("Session launched — game menus and dialogs registered.");
	}

	private void LogAllSettlementIds()
	{
		IOrderedEnumerable<Settlement> orderedEnumerable = from s in Settlement.All
			where s?.IsVillage ?? false
			orderby s.Name.ToString()
			select s;
		IOrderedEnumerable<Settlement> orderedEnumerable2 = from s in Settlement.All
			where s?.IsTown ?? false
			orderby s.Name.ToString()
			select s;
		BountyLogger.Log("--- Settlement StringId reference (for BountyDefinitions.xml <SettlementId> entries) ---");
		foreach (Settlement item in orderedEnumerable)
		{
			BountyLogger.Log($"  [Village] {item.Name} -> {item.StringId}");
		}
		foreach (Settlement item2 in orderedEnumerable2)
		{
			BountyLogger.Log($"  [Town] {item2.Name} -> {item2.StringId}");
		}
		BountyLogger.Log("--- End settlement StringId reference ---");
	}

	private void OnTick(float dt)
	{
		_tickLogCounter++;
		if (_tickLogCounter % 300 == 0)
		{
			BountyLogger.Log($"OnTick heartbeat — still running. Counter={_tickLogCounter}");
		}
		_markerRefreshTimer += dt;
		if (_markerRefreshTimer >= 10f)
		{
			_markerRefreshTimer = 0f;
			RefreshTrackedMarkers();
		}
		if (!Input.IsKeyPressed(InputKey.F10))
		{
			return;
		}
		List<BountyDefinition> list = BountyDefinitionRegistry.Definitions.Where((BountyDefinition d) => !_usedDefinitionIds.Contains(d.Id)).ToList();
		BountyLogger.Log($"DEBUG_FORCE_SPAWN_F10: F10 pressed — {list.Count}/{BountyDefinitionRegistry.Definitions.Count} definition(s) not yet used, force-resolving each.");
		foreach (BountyDefinition item in list)
		{
			ResolveDefinitionAndMarkUsedIfProduced(item, "DEBUG_FORCE_SPAWN_F10");
		}
		AddDebugPlayerBounty();
	}

	private void AddDebugPlayerBounty()
	{
		if (_activeBounties.Any((BountyTarget b) => b.Status == BountyStatus.Active && b.IsPlayerBounty && b.FactionId == "galactic_republic"))
		{
			BountyLogger.Log("DEBUG_FORCE_SPAWN_F10 (AddDebugPlayerBounty): a 'galactic_republic' bounty on the player already exists — skipping.");
			return;
		}
		BountyTarget item = new BountyTarget(Hero.MainHero, 2000, 0, 30, isPlayerBounty: true)
		{
			FactionId = "galactic_republic",
			Description = "DEBUG: test bounty on the player, Galactic Republic."
		};
		_activeBounties.Add(item);
		BountyLogger.Log(string.Format("DEBUG_FORCE_SPAWN_F10 (AddDebugPlayerBounty): created player bounty — FactionId='{0}', value={1}, expiryDays={2}.", "galactic_republic", 2000, 30));
		InformationManager.DisplayMessage(new InformationMessage($"[DEBUG] The Galactic Republic has placed a {2000} gold bounty on your head."));
	}

	private void RefreshTrackedMarkers()
	{
		List<BountyTarget> list = _activeBounties.Where((BountyTarget b) => b.Status == BountyStatus.Active && b.IsTracked).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (BountyTarget item in list)
		{
			UpdateMarkerPosition(item);
		}
	}

	private void UpdateMarkerPosition(BountyTarget bounty)
	{
		if (bounty.IsSettlementAnchored && !bounty.IsPatrolBounty)
		{
			Settlement settlement = Settlement.All.FirstOrDefault((Settlement s) => s.StringId == bounty.TargetSettlementId);
			if (settlement == null)
			{
				BountyLogger.Log($"UpdateMarkerPosition: settlement '{bounty.TargetSettlementId}' for {bounty.TargetHero?.Name} did not resolve — leaving last known marker in place.");
				return;
			}
			Campaign.Current.MapTrackerManager.RemoveAllMapMarkersByQuestId(bounty.TrackerId);
			MapMarker mapMarker = Campaign.Current.MapTrackerManager.CreateMapMarker(settlement.Party.Banner, new TextObject("{=BountyMarker}Bounty: {HERO_NAME}").SetTextVariable("HERO_NAME", bounty.TargetHero?.Name).SetTextVariable("SETTLEMENT_NAME", settlement.Name), settlement.GatePosition.AsVec3(), isVisibleOnMap: true, bounty.TrackerId);
			BountyLogger.Log($"Refreshed settlement-anchored marker for {bounty.TargetHero?.Name} at {mapMarker.Position} ({settlement.Name}).");
		}
		else
		{
			MobileParty mobileParty = bounty.TargetHero?.PartyBelongedTo;
			if (mobileParty == null)
			{
				BountyLogger.Log($"UpdateMarkerPosition: {bounty.TargetHero?.Name} has no party — leaving last known marker in place.");
				return;
			}
			Campaign.Current.MapTrackerManager.RemoveAllMapMarkersByQuestId(bounty.TrackerId);
			MapMarker mapMarker2 = Campaign.Current.MapTrackerManager.CreateMapMarker(mobileParty.Banner, new TextObject("{=BountyMarker}Bounty: {HERO_NAME}").SetTextVariable("HERO_NAME", bounty.TargetHero.Name), mobileParty.GetPositionAsVec3(), isVisibleOnMap: true, bounty.TrackerId);
			BountyLogger.Log($"Refreshed marker for {bounty.TargetHero.Name} at {mapMarker2.Position}.");
		}
	}

	private void OnDailyTick()
	{
		BountyLogger.Log("Daily tick fired.");
		CleanupExpiredBounties();
		CleanupUnresolvableBounties();
		GenerateBounty(forced: false);
	}

	private void CleanupUnresolvableBounties()
	{
		List<BountyTarget> list = _activeBounties.Where((BountyTarget b) => b.Status == BountyStatus.Active && (!b.IsSettlementAnchored || b.IsPatrolBounty) && b.TargetHero != null && b.TargetHero.IsAlive && b.TargetHero.PartyBelongedTo == null && b.TargetHero.PartyBelongedToAsPrisoner != PartyBase.MainParty).ToList();
		foreach (BountyTarget item in list)
		{
			RemoveUnresolvableBounty(item, "their party no longer exists.");
		}
	}

	private void CleanupExpiredBounties()
	{
		List<BountyTarget> list = _activeBounties.Where((BountyTarget b) => b.Status == BountyStatus.Active && b.IsExpired).ToList();
		foreach (BountyTarget item in list)
		{
			item.Status = BountyStatus.Expired;
			UntrackBounty(item);
			item.AssociatedQuest?.CompleteBountyQuest(success: false);
			BountyLogger.Log($"Bounty expired: {item.TargetHero?.Name} ({item.BountyValue} gold).");
			if (item.IsAlleyBounty)
			{
				Alley alley = FindAlleyForBounty(item);
				if (alley != null)
				{
					alley.SetOwner(null);
					BountyLogger.Log("CleanupExpiredBounties: reset alley '" + item.AlleyTag + "' back to unowned after expiry.");
				}
			}
		}
		int count = _activeBounties.Count;
		_activeBounties.RemoveAll((BountyTarget b) => b.Status != BountyStatus.Active && b.Status != BountyStatus.Captured && b.ExpiryDate.ElapsedDaysUntilNow > 30f);
		int num = count - _activeBounties.Count;
		if (num > 0)
		{
			BountyLogger.Log($"Pruned {num} old resolved bounty record(s).");
		}
	}

	private void GenerateBounty(bool forced)
	{
		int num = Enumerable.Count(_activeBounties, (BountyTarget b) => b.Status == BountyStatus.Active);
		BountyLogger.Log($"GenerateBounty called (forced={forced}). Current active: {num}/{15}.");
		if (num >= 15)
		{
			BountyLogger.Log("Bounty board full — skipping generation.");
			return;
		}
		if (!forced && MBRandom.RandomFloat > 0.4f)
		{
			BountyLogger.Log("Random chance roll failed — no bounty generated this tick.");
			return;
		}
		IReadOnlyList<BountyDefinition> definitions = BountyDefinitionRegistry.Definitions;
		if (definitions.Count == 0)
		{
			BountyLogger.Log("GenerateBounty: ABORT — no BountyDefinitions loaded at all.");
			return;
		}
		List<BountyDefinition> list = definitions.Where((BountyDefinition d) => !_usedDefinitionIds.Contains(d.Id)).ToList();
		if (list.Count == 0)
		{
			BountyLogger.Log($"GenerateBounty: ABORT — all {definitions.Count} loaded definition(s) have already been used once each; none left to generate.");
			return;
		}
		BountyDefinition bountyDefinition = list[MBRandom.RandomInt(list.Count)];
		BountyLogger.Log($"GenerateBounty: selected definition '{bountyDefinition.Id}' (SpawnType={bountyDefinition.SpawnType}) — {list.Count}/{definitions.Count} definition(s) still available.");
		ResolveDefinitionAndMarkUsedIfProduced(bountyDefinition, "GenerateBounty");
	}

	private void ResolveDefinitionAndMarkUsedIfProduced(BountyDefinition definition, string callerLabel)
	{
		int count = _activeBounties.Count;
		ResolveDefinition(definition);
		bool flag = _activeBounties.Count > count;
		bool flag2 = _pendingHideoutDefinitionIds.Contains(definition.Id);
		if (flag | flag2)
		{
			_usedDefinitionIds.Add(definition.Id);
		}
		else
		{
			BountyLogger.Log(callerLabel + ": '" + definition.Id + "' did not actually produce a bounty this time (see the ABORT log line above) — NOT marking it as used, it can still be picked again later.");
		}
	}

	private void ResolveDefinition(BountyDefinition definition)
	{
		switch (definition.SpawnType)
		{
		case BountySpawnType.Wandering:
			ResolveWanderingBounty(definition);
			break;
		case BountySpawnType.SettlementGang:
			ResolveSettlementGangBounty(definition);
			break;
		case BountySpawnType.PatrolParty:
			ResolvePatrolParty(definition);
			break;
		case BountySpawnType.HideoutBoss:
			ResolveHideoutBossBounty(definition);
			break;
		case BountySpawnType.Alley:
			ResolveAlleyBounty(definition);
			break;
		case BountySpawnType.InSettlement:
			ResolveInSettlementBounty(definition);
			break;
		case BountySpawnType.Tavern:
			ResolveTavernBounty(definition);
			break;
		default:
			BountyLogger.Log($"ResolveDefinition: ABORT — unhandled SpawnType '{definition.SpawnType}' for definition '{definition.Id}'.");
			break;
		}
	}

	private void ResolveHideoutBossBounty(BountyDefinition definition)
	{
		if (definition?.Template == null)
		{
			BountyLogger.Log("ResolveHideoutBossBounty: ABORT — definition '" + definition?.Id + "' has no HeroTemplate.");
			return;
		}
		_pendingHideoutDefinitionIds.Add(definition.Id);
		BountyLogger.Log("ResolveHideoutBossBounty: queued '" + definition.Id + "' for resolution on next settlement entry.");
	}

	private void ResolveHideoutBossBountyAt(BountyDefinition definition, CampaignVec2 referencePosition, string referenceDescription)
	{
		List<Hideout> list = Hideout.All.Where((Hideout h) => h?.Settlement != null).ToList();
		if (list.Count == 0)
		{
			BountyLogger.Log("ResolveHideoutBossBountyAt: no hideouts exist on the map — aborting this roll.");
			return;
		}
		BountyLogger.Log($"ResolveHideoutBossBountyAt: referencePosition={referencePosition} (source={referenceDescription}).");
		var list2 = (from h in list
			select new
			{
				Hideout = h,
				PositionDistance = h.Settlement.Position.Distance(referencePosition),
				GatePositionDistance = h.Settlement.GatePosition.Distance(referencePosition)
			} into x
			orderby x.PositionDistance
			select x).ToList();
		float positionDistance = list2.First().PositionDistance;
		float positionDistance2 = list2.Last().PositionDistance;
		float positionDistance3 = list2[list2.Count / 2].PositionDistance;
		BountyLogger.Log(string.Format("ResolveHideoutBossBountyAt: Position-based distance distribution across {0} candidates — min={1:0.0}, median={2:0.0}, max={3:0.0}. Closest 5 (Position dist / GatePosition dist): [{4}].", list2.Count, positionDistance, positionDistance3, positionDistance2, string.Join(", ", from x in list2.Take(5)
			select $"{x.Hideout.Settlement.StringId}={x.PositionDistance:0.0}/{x.GatePositionDistance:0.0}")));
		Hideout hideout = list2.First().Hideout;
		CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(definition.Template.CharacterTemplateId);
		if (characterObject == null)
		{
			BountyLogger.Log("ResolveHideoutBossBountyAt: ABORT — CharacterTemplateId '" + definition.Template.CharacterTemplateId + "' did not resolve.");
			return;
		}
		characterObject = CharacterObject.CreateFrom(characterObject);
		Clan clan = ((!string.IsNullOrEmpty(definition.FactionId) && !string.Equals(definition.FactionId, "Bandit", StringComparison.OrdinalIgnoreCase)) ? (Clan.All.FirstOrDefault((Clan c) => c.StringId == definition.FactionId) ?? Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == definition.FactionId)?.RulingClan) : (Clan.BanditFactions.FirstOrDefault((Clan c) => c.Culture == hideout.Settlement.Culture) ?? Clan.BanditFactions.FirstOrDefault()));
		if (clan == null)
		{
			BountyLogger.Log("ResolveHideoutBossBountyAt: ABORT — FactionId '" + definition.FactionId + "' did not resolve to any Clan, bandit faction, or Kingdom's ruling clan.");
			return;
		}
		int age = MBRandom.RandomInt(definition.Template.MinAge, definition.Template.MaxAge);
		Hero hero = HeroCreator.CreateSpecialHero(characterObject, hideout.Settlement, clan, null, age);
		if (hero == null)
		{
			BountyLogger.Log("ResolveHideoutBossBountyAt: ABORT — HeroCreator.CreateSpecialHero returned null.");
			return;
		}
		TextObject textObject = new TextObject(definition.Template.NameText ?? "Hideout Boss");
		hero.SetName(textObject, textObject);
		hero.ChangeState(Hero.CharacterStates.Active);
		ApplyHeroTemplateEquipment(hero, definition.Template);
		ApplyHeroTemplateBodyProperties(hero, definition.Template);
		hero.IsKnownToPlayer = true;
		hideout.Settlement.IsVisible = true;
		int num = MBRandom.RandomInt(definition.MinValue, definition.MaxValue);
		int num2 = MBRandom.RandomInt(definition.MinExpiryDays, definition.MaxExpiryDays);
		BountyTarget item = new BountyTarget(hero, num, definition.TroopCount, num2)
		{
			TargetSettlementId = hideout.Settlement.StringId,
			IsHideoutBounty = true,
			TroopId = definition.TroopId,
			Description = definition.Description,
			FactionId = definition.FactionId
		};
		_activeBounties.Add(item);
		BountyLogger.Log($"ResolveHideoutBossBountyAt: nearest hideout selected — '{hideout.Settlement.Name}' ({hideout.Settlement.StringId}), {list.Count} candidate(s) considered relative to {referenceDescription}. Created leader hero '{hero.Name}' (no party spawned — never visible on the map until captured/removed). value={num}, expiryDays={num2}.");
		InformationManager.DisplayMessage(new InformationMessage(string.Format("[BountyHunting] {0} ({1}, near {2})", string.IsNullOrEmpty(definition.Description) ? "A bandit boss has been located." : definition.Description, hero.Name, hideout.Settlement.Name)));
	}

	private void ResolveWanderingBounty(BountyDefinition definition)
	{
		Hero hero;
		if (!string.IsNullOrEmpty(definition.ExistingLordId))
		{
			hero = Hero.AllAliveHeroes.FirstOrDefault((Hero h) => h != null && h != Hero.MainHero && h.StringId == definition.ExistingLordId);
			if (hero == null)
			{
				BountyLogger.Log("ResolveWanderingBounty: ABORT — ExistingLordId '" + definition.ExistingLordId + "' did not resolve to a living hero.");
				return;
			}
		}
		else
		{
			hero = FindBountyCandidate(definition.FactionId);
			if (hero == null)
			{
				BountyLogger.Log("ResolveWanderingBounty: no eligible bounty candidates found (FactionId='" + (definition.FactionId ?? "none") + "').");
				return;
			}
		}
		int num = MBRandom.RandomInt(definition.MinValue, definition.MaxValue);
		int num2 = MBRandom.RandomInt(0, 6);
		int num3 = MBRandom.RandomInt(definition.MinExpiryDays, definition.MaxExpiryDays);
		hero.IsKnownToPlayer = true;
		BountyTarget item = new BountyTarget(hero, num, num2, num3)
		{
			Description = definition.Description,
			FactionId = (definition.BountyFactionId ?? definition.FactionId)
		};
		_activeBounties.Add(item);
		BountyLogger.Log($"ResolveWanderingBounty: new bounty generated on '{definition.Id}': Target={hero.Name}, Value={num}, GuardSize={num2}, ExpiryDays={num3}.");
	}

	private Hero FindBountyCandidate(string factionId = null)
	{
		HashSet<Hero> alreadyTargeted = (from b in _activeBounties
			where b.Status == BountyStatus.Active
			select b.TargetHero).ToHashSet();
		List<Hero> list = Hero.AllAliveHeroes.Where((Hero h) =>
		{
			if (h == null || h == Hero.MainHero)
			{
				return false;
			}
			return h.IsLord && !h.IsPrisoner && h.PartyBelongedTo != null && !alreadyTargeted.Contains(h) && (string.IsNullOrEmpty(factionId) || (h.MapFaction != null && h.MapFaction.StringId == factionId));
		}).ToList();
		BountyLogger.Log(string.Format("FindBountyCandidate: {0} eligible heroes found (excluding {1} already-targeted, FactionId='{2}').", list.Count, alreadyTargeted.Count, factionId ?? "none"));
		if (list.Count == 0)
		{
			return null;
		}
		return list[MBRandom.RandomInt(list.Count)];
	}

	public IReadOnlyList<BountyTarget> GetActiveBounties()
	{
		return _activeBounties.Where((BountyTarget b) => b != null && !b.IsPlayerBounty && b.TargetHero != null && b.TargetHero != Hero.MainHero && b.Status == BountyStatus.Active).ToList();
	}

	public IReadOnlyList<BountyTarget> GetActiveBountiesOnPlayer()
	{
		return _activeBounties.Where((BountyTarget b) => b.Status == BountyStatus.Active && b.IsPlayerBounty).ToList();
	}

	private void RemoveUnresolvableBounty(BountyTarget bounty, string reason)
	{
		BountyLogger.Log($"RemoveUnresolvableBounty: removing bounty on {bounty.TargetHero?.Name} — {reason}");
		if (bounty.IsSettlementAnchored && !bounty.IsHideoutBounty && !bounty.IsPatrolBounty && !bounty.IsAlleyBounty && !bounty.IsInSettlementBounty && !bounty.IsTavernBounty)
		{
			Settlement settlement = Settlement.All.FirstOrDefault((Settlement s) => s.StringId == bounty.TargetSettlementId);
			if (settlement != null)
			{
				ChangeVillageStateAction.ApplyBySettingToNormal(settlement);
				BountyLogger.Log($"RemoveUnresolvableBounty: reset '{settlement.Name}' back to normal state.");
			}
		}
		if (bounty.IsAlleyBounty)
		{
			Alley alley = FindAlleyForBounty(bounty);
			if (alley != null)
			{
				alley.SetOwner(null);
				BountyLogger.Log("RemoveUnresolvableBounty: reset alley '" + bounty.AlleyTag + "' at settlement '" + bounty.TargetSettlementId + "' back to unowned.");
			}
		}
		if (bounty.IsHideoutBounty && !string.IsNullOrEmpty(bounty.GangPartyId))
		{
			MobileParty mobileParty = FindMobilePartyByStringId(bounty.GangPartyId);
			if (mobileParty != null && mobileParty.IsActive)
			{
				_gangPartiesBeingCleanedUp.Add(bounty.GangPartyId);
				DestroyPartyAction.Apply(null, mobileParty);
				BountyLogger.Log("RemoveUnresolvableBounty: despawned hideout bounty party '" + bounty.GangPartyId + "'.");
			}
		}
		UntrackBounty(bounty);
		bounty.AssociatedQuest?.CompleteBountyQuest(success: false);
		_activeBounties.Remove(bounty);
		InformationManager.DisplayMessage(new InformationMessage($"[BountyHunting] {bounty.TargetHero?.Name}'s bounty is no longer available — {reason}"));
	}

	private void OnMobilePartyDestroyed(MobileParty destroyedParty, PartyBase destroyerParty)
	{
		if (destroyedParty == null || destroyerParty == PartyBase.MainParty)
		{
			return;
		}
		if (_gangPartiesBeingCleanedUp.Remove(destroyedParty.StringId))
		{
			BountyLogger.Log("OnMobilePartyDestroyed: party '" + destroyedParty.StringId + "' was our own intentional ephemeral cleanup (settlement-leave despawn), not a real combat loss — bounty preserved.");
			return;
		}
		BountyTarget bountyTarget = _activeBounties.FirstOrDefault((BountyTarget b) => b.Status == BountyStatus.Active && !string.IsNullOrEmpty(b.GangPartyId) && b.GangPartyId == destroyedParty.StringId);
		if (bountyTarget == null)
		{
			bountyTarget = _activeBounties.FirstOrDefault((BountyTarget b) => b.Status == BountyStatus.Active && b.TargetHero != null && (destroyedParty.LeaderHero == b.TargetHero || destroyedParty.MemberRoster.Contains(b.TargetHero.CharacterObject)));
		}
		if (bountyTarget == null)
		{
			BountyLogger.Log($"OnMobilePartyDestroyed: party '{destroyedParty.StringId}' destroyed by '{destroyerParty?.Name}' — no matching active bounty found.");
		}
		else
		{
			RemoveUnresolvableBounty(bountyTarget, "their party was destroyed by " + (destroyerParty?.Name?.ToString() ?? "someone else") + ".");
		}
	}

	private void ApplyHeroTemplateEquipment(Hero hero, HeroTemplate template)
	{
		if (hero == null || template == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> equipmentSlot in template.EquipmentSlots)
		{
			if (!Enum.TryParse<EquipmentIndex>(equipmentSlot.Key, out var result))
			{
				BountyLogger.Log("ApplyHeroTemplateEquipment: invalid slot name '" + equipmentSlot.Key + "' — skipped.");
				continue;
			}
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>(equipmentSlot.Value);
			if (itemObject == null)
			{
				BountyLogger.Log("ApplyHeroTemplateEquipment: item '" + equipmentSlot.Value + "' for slot '" + equipmentSlot.Key + "' did not resolve — skipped.");
			}
			else
			{
				hero.BattleEquipment[result] = new EquipmentElement(itemObject);
				hero.CivilianEquipment[result] = new EquipmentElement(itemObject);
				BountyLogger.Log("ApplyHeroTemplateEquipment: equipped '" + equipmentSlot.Value + "' in slot '" + equipmentSlot.Key + "' (both Battle and Civilian).");
			}
		}
	}

	private void ApplyHeroTemplateBodyProperties(Hero hero, HeroTemplate template)
	{
		if (hero == null || template == null || !template.HasBodyProperties)
		{
			return;
		}
		string text = template.BodyPropertiesKeyHex ?? "";
		text = text.PadRight(128, '0');
		try
		{
			ulong[] array = new ulong[8];
			for (int i = 0; i < 8; i++)
			{
				string value = text.Substring(i * 16, 16);
				array[i] = Convert.ToUInt64(value, 16);
			}
			StaticBodyProperties staticBodyProperties = new StaticBodyProperties(array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7]);
			hero.StaticBodyProperties = staticBodyProperties;
			hero.Weight = template.BodyPropertiesWeight;
			hero.Build = template.BodyPropertiesBuild;
			BountyLogger.Log($"ApplyHeroTemplateBodyProperties: applied custom body/face to {hero.Name} " + $"(CharacterTemplateId='{template.CharacterTemplateId}', TemplateRace={hero.CharacterObject?.Race}, " + $"HasBodyProperties={template.HasBodyProperties}, weight={hero.Weight}, build={hero.Build}).");
		}
		catch (Exception arg)
		{
			BountyLogger.Log($"ApplyHeroTemplateBodyProperties: EXCEPTION parsing/applying BodyPropertiesKeyHex '{template.BodyPropertiesKeyHex}': {arg}");
		}
	}

	private Settlement ResolveDefinitionSettlement(BountyDefinition definition, string callerName, Func<Settlement, bool> settlementKindFilter)
	{
		if (definition == null)
		{
			BountyLogger.Log(callerName + ": ABORT — definition is null.");
			return null;
		}
		IEnumerable<Settlement> source = Settlement.All.Where((Settlement s) => s != null && settlementKindFilter(s));
		if (!string.IsNullOrEmpty(definition.FactionId))
		{
			source = source.Where((Settlement s) => s.MapFaction != null && s.MapFaction.StringId == definition.FactionId);
		}
		if (definition.SettlementIds != null && definition.SettlementIds.Count > 0)
		{
			HashSet<string> idSet = definition.SettlementIds.ToHashSet();
			source = source.Where((Settlement s) => idSet.Contains(s.StringId));
		}
		List<Settlement> list = source.ToList();
		if (list.Count == 0)
		{
			BountyLogger.Log(callerName + ": ABORT — no eligible settlement found (FactionId='" + (definition.FactionId ?? "none") + "', SettlementIds=[" + string.Join(",", definition.SettlementIds ?? new List<string>()) + "]). Check that the faction actually owns a matching settlement right now.");
			return null;
		}
		Settlement settlement = list[MBRandom.RandomInt(list.Count)];
		BountyLogger.Log(string.Format("{0}: resolved settlement '{1}' ({2}) — {3} eligible candidate(s) for FactionId='{4}'.", callerName, settlement.Name, settlement.StringId, list.Count, definition.FactionId ?? "none"));
		return settlement;
	}

	private void ResolveInSettlementBounty(BountyDefinition definition)
	{
		if (definition?.Template == null)
		{
			BountyLogger.Log("ResolveInSettlementBounty: ABORT — definition '" + definition?.Id + "' has no HeroTemplate.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] In-settlement bounty definition missing or invalid."));
			return;
		}
		Settlement targetSettlement = ResolveDefinitionSettlement(definition, "ResolveInSettlementBounty", (Settlement s) => s.IsVillage || s.IsTown);
		if (targetSettlement == null)
		{
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] No valid settlement configured for this bounty."));
			return;
		}
		string targetFactionId = definition.TargetFactionId ?? definition.FactionId;
		Clan clan = ((!string.IsNullOrEmpty(targetFactionId) && !string.Equals(targetFactionId, "Bandit", StringComparison.OrdinalIgnoreCase)) ? (Clan.All.FirstOrDefault((Clan c) => c.StringId == targetFactionId) ?? Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == targetFactionId)?.RulingClan) : (Clan.BanditFactions.FirstOrDefault((Clan c) => c.Culture == targetSettlement.Culture && c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault((Clan c) => c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault()));
		if (clan == null)
		{
			BountyLogger.Log("ResolveInSettlementBounty: ABORT — TargetFactionId '" + targetFactionId + "' did not resolve to any Clan, bandit faction, or Kingdom's ruling clan.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] No bandit clan found."));
			return;
		}
		CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(definition.Template.CharacterTemplateId);
		if (characterObject == null)
		{
			BountyLogger.Log("ResolveInSettlementBounty: ABORT — CharacterTemplateId '" + definition.Template.CharacterTemplateId + "' did not resolve.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] Could not resolve hero template."));
			return;
		}
		CharacterObject template = CharacterObject.CreateFrom(characterObject);
		int age = MBRandom.RandomInt(definition.Template.MinAge, definition.Template.MaxAge);
		Hero hero = HeroCreator.CreateSpecialHero(template, targetSettlement, clan, null, age);
		if (hero == null)
		{
			BountyLogger.Log("ResolveInSettlementBounty: ABORT — HeroCreator.CreateSpecialHero returned null.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] Failed to create bounty hero."));
			return;
		}
		TextObject textObject = new TextObject(definition.Template.NameText ?? "Hidden Fugitive");
		hero.SetName(textObject, textObject);
		hero.ChangeState(Hero.CharacterStates.Active);
		ApplyHeroTemplateEquipment(hero, definition.Template);
		ApplyHeroTemplateBodyProperties(hero, definition.Template);
		hero.IsKnownToPlayer = true;
		int num = MBRandom.RandomInt(definition.MinValue, definition.MaxValue);
		int num2 = MBRandom.RandomInt(definition.MinExpiryDays, definition.MaxExpiryDays);
		BountyTarget item = new BountyTarget(hero, num, 0, num2)
		{
			TargetSettlementId = targetSettlement.StringId,
			IsInSettlementBounty = true,
			Description = definition.Description,
			FactionId = targetSettlement.MapFaction?.StringId,
			TargetFactionId = targetFactionId
		};
		_activeBounties.Add(item);
		BountyLogger.Log($"ResolveInSettlementBounty: bounty created on {hero.Name}, hiding in '{targetSettlement.Name}', value={num}, expiryDays={num2}.");
		InformationManager.DisplayMessage(new InformationMessage(string.Format("[BountyHunting] {0} ({1} gold, hiding in {2})", string.IsNullOrEmpty(definition.Description) ? "A fugitive is hiding in a settlement." : definition.Description, num, targetSettlement.Name)));
	}

	private void ResolveTavernBounty(BountyDefinition definition)
	{
		if (definition?.Template == null)
		{
			BountyLogger.Log("ResolveTavernBounty: ABORT — definition '" + definition?.Id + "' has no HeroTemplate.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] Tavern bounty definition missing or invalid."));
			return;
		}
		Settlement targetSettlement = ResolveDefinitionSettlement(definition, "ResolveTavernBounty", (Settlement s) => s.IsTown);
		if (targetSettlement == null)
		{
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] No valid settlement configured for this bounty."));
			return;
		}
		string targetFactionId = definition.TargetFactionId ?? definition.FactionId;
		Clan clan = ((!string.IsNullOrEmpty(targetFactionId) && !string.Equals(targetFactionId, "Bandit", StringComparison.OrdinalIgnoreCase)) ? (Clan.All.FirstOrDefault((Clan c) => c.StringId == targetFactionId) ?? Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == targetFactionId)?.RulingClan) : (Clan.BanditFactions.FirstOrDefault((Clan c) => c.Culture == targetSettlement.Culture && c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault((Clan c) => c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault()));
		if (clan == null)
		{
			BountyLogger.Log("ResolveTavernBounty: ABORT — TargetFactionId '" + targetFactionId + "' did not resolve to any Clan, bandit faction, or Kingdom's ruling clan.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] No bandit clan found."));
			return;
		}
		CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(definition.Template.CharacterTemplateId);
		if (characterObject == null)
		{
			BountyLogger.Log("ResolveTavernBounty: ABORT — CharacterTemplateId '" + definition.Template.CharacterTemplateId + "' did not resolve.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] Could not resolve hero template."));
			return;
		}
		CharacterObject template = CharacterObject.CreateFrom(characterObject);
		int age = MBRandom.RandomInt(definition.Template.MinAge, definition.Template.MaxAge);
		Hero hero = HeroCreator.CreateSpecialHero(template, targetSettlement, clan, null, age);
		if (hero == null)
		{
			BountyLogger.Log("ResolveTavernBounty: ABORT — HeroCreator.CreateSpecialHero returned null.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] Failed to create tavern bounty hero."));
			return;
		}
		TextObject textObject = new TextObject(definition.Template.NameText ?? "Gang Boss");
		hero.SetName(textObject, textObject);
		hero.ChangeState(Hero.CharacterStates.Active);
		ApplyHeroTemplateEquipment(hero, definition.Template);
		ApplyHeroTemplateBodyProperties(hero, definition.Template);
		hero.IsKnownToPlayer = true;
		BountyLogger.Log($"ResolveTavernBounty: created target hero '{hero.Name}' ({hero.StringId}) at '{targetSettlement.Name}'.");
		CharacterObject characterObject2 = MBObjectManager.Instance.GetObject<CharacterObject>(definition.TroopId) ?? MBObjectManager.Instance.GetObject<CharacterObject>("looter");
		MBList<string> mBList = new MBList<string>();
		if (characterObject2 != null)
		{
			for (int num = 0; num < definition.ThugCount; num++)
			{
				mBList.Add(characterObject2.StringId);
			}
			BountyLogger.Log($"ResolveTavernBounty: queued {mBList.Count}/{definition.ThugCount} thug slot(s) referencing '{characterObject2.StringId}' (shared template, no cloning).");
		}
		else
		{
			BountyLogger.Log("ResolveTavernBounty: TroopId '" + definition.TroopId + "' (and fallback 'looter') both failed to resolve — no thugs will spawn in the tavern.");
		}
		int num2 = MBRandom.RandomInt(definition.MinValue, definition.MaxValue);
		int num3 = MBRandom.RandomInt(definition.MinExpiryDays, definition.MaxExpiryDays);
		BountyTarget item = new BountyTarget(hero, num2, definition.TroopCount, num3)
		{
			TargetSettlementId = targetSettlement.StringId,
			IsTavernBounty = true,
			ThugCharacterIds = mBList,
			Description = definition.Description,
			FactionId = targetSettlement.MapFaction?.StringId,
			TargetFactionId = targetFactionId
		};
		_activeBounties.Add(item);
		BountyLogger.Log($"ResolveTavernBounty: bounty created on {hero.Name} at '{targetSettlement.Name}', value={num2}, expiryDays={num3}. Ready to spawn in the tavern immediately.");
		InformationManager.DisplayMessage(new InformationMessage(string.Format("[BountyHunting] {0} ({1} gold, near {2})", string.IsNullOrEmpty(definition.Description) ? "A gang has taken hold of a settlement." : definition.Description, num2, targetSettlement.Name)));
	}

	private void OnMissionStarted(IMission mission)
	{
		_bountySpawnedThisMission.Clear();
		try
		{
			if (CampaignMission.Current == null || CampaignMission.Current.Location == null)
			{
				return;
			}
			Settlement currentSettlement = PlayerEncounter.LocationEncounter?.Settlement;
			if (currentSettlement == null)
			{
				return;
			}
			Location location = CampaignMission.Current.Location;
			foreach (BountyTarget item3 in _activeBounties.Where((BountyTarget b) => b.Status == BountyStatus.Active && b.IsInSettlementBounty && b.TargetSettlementId == currentSettlement.StringId).ToList())
			{
				string item = item3.TrackerId + "@" + currentSettlement.StringId + ":" + location.StringId;
				if (_bountySpawnedThisMission.Contains(item))
				{
					continue;
				}
				if (item3.TargetHero?.CharacterObject == null)
				{
					BountyLogger.Log($"OnMissionStarted: in-settlement bounty for {item3.TargetHero?.Name} has no resolvable CharacterObject — skipping spawn.");
					continue;
				}
				LocationCharacter locationCharacter = CreateLocationCharacter(item3.TargetHero.CharacterObject);
				if (locationCharacter != null)
				{
					location.AddCharacter(locationCharacter);
					_bountySpawnedThisMission.Add(item);
					BountyLogger.Log($"OnMissionStarted: spawned in-settlement bounty target '{item3.TargetHero.Name}' in '{currentSettlement.Name}' ({location.StringId}).");
				}
				else
				{
					BountyLogger.Log($"OnMissionStarted: CreateLocationCharacter returned null for {item3.TargetHero.Name}.");
				}
			}
			foreach (BountyTarget item4 in _activeBounties.Where((BountyTarget b) => b.Status == BountyStatus.Active && b.IsTavernBounty && b.TargetSettlementId == currentSettlement.StringId).ToList())
			{
				if (!string.Equals(location.StringId, "tavern", StringComparison.OrdinalIgnoreCase))
				{
					BountyLogger.Log($"OnMissionStarted: tavern bounty for {item4.TargetHero?.Name} is active, but current location is '{location.StringId}', not 'tavern' — not spawning here.");
					continue;
				}
				string item2 = item4.TrackerId + "@" + currentSettlement.StringId + ":" + location.StringId;
				if (_bountySpawnedThisMission.Contains(item2))
				{
					continue;
				}
				if (item4.TargetHero?.CharacterObject == null)
				{
					BountyLogger.Log($"OnMissionStarted: tavern bounty for {item4.TargetHero?.Name} has no resolvable CharacterObject — skipping spawn.");
					continue;
				}
				LocationCharacter locationCharacter2 = CreateLocationCharacter(item4.TargetHero.CharacterObject);
				if (locationCharacter2 != null)
				{
					location.AddCharacter(locationCharacter2);
					_bountySpawnedThisMission.Add(item2);
					BountyLogger.Log($"OnMissionStarted: spawned tavern bounty target '{item4.TargetHero.Name}' in the tavern at '{currentSettlement.Name}'.");
				}
				else
				{
					BountyLogger.Log($"OnMissionStarted: CreateLocationCharacter returned null for tavern bounty target {item4.TargetHero.Name}.");
				}
				int num = 0;
				if (item4.ThugCharacterIds != null)
				{
					foreach (string thugCharacterId in item4.ThugCharacterIds)
					{
						CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(thugCharacterId);
						if (characterObject == null)
						{
							BountyLogger.Log("OnMissionStarted: thug CharacterObject '" + thugCharacterId + "' did not resolve — skipping this thug.");
							continue;
						}
						LocationCharacter locationCharacter3 = CreateLocationCharacter(characterObject);
						if (locationCharacter3 != null)
						{
							location.AddCharacter(locationCharacter3);
							num++;
						}
					}
				}
				BountyLogger.Log($"OnMissionStarted: spawned {num}/{item4.ThugCharacterIds?.Count ?? 0} thugs alongside {item4.TargetHero.Name} in the tavern.");
			}
		}
		catch (Exception arg)
		{
			BountyLogger.Log($"OnMissionStarted: EXCEPTION — {arg}");
		}
	}

	private static LocationCharacter CreateLocationCharacter(CharacterObject character)
	{
		Campaign.Current.Models.AgeModel.GetAgeLimitForLocation(character, out var minimumAge, out var maximumAge);
		Monster monsterWithSuffix = TaleWorlds.Core.FaceGen.GetMonsterWithSuffix(character.Race, "_settlement");
		AgentData agentData = new AgentData(new SimpleAgentOrigin(character)).Monster(monsterWithSuffix).Age(MBRandom.RandomInt(minimumAge, maximumAge));
		return new LocationCharacter(agentData, SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors, "sp_lordshall_hero", fixedLocation: true, LocationCharacter.CharacterRelations.Neutral, null, useCivilianEquipment: true);
	}

	private bool IsAlleyClaimable(Alley alley)
	{
		if (alley != null && alley.Owner != Hero.MainHero)
		{
			return !_activeBounties.Any((BountyTarget b) => b.Status == BountyStatus.Active && b.IsAlleyBounty && b.TargetHero == alley.Owner);
		}
		return false;
	}

	private Alley FindAlleyForBounty(BountyTarget bounty)
	{
		if (bounty == null || !bounty.IsAlleyBounty)
		{
			return null;
		}
		return Settlement.All.FirstOrDefault((Settlement s) => s.StringId == bounty.TargetSettlementId)?.Alleys.FirstOrDefault((Alley a) => a.Tag == bounty.AlleyTag);
	}

	public BountyTarget FindActiveAlleyBountyForAlley(Alley alley)
	{
		if (alley == null)
		{
			return null;
		}
		return _activeBounties.FirstOrDefault((BountyTarget b) => b.Status == BountyStatus.Active && b.IsAlleyBounty && b.TargetSettlementId == alley.Settlement?.StringId && b.AlleyTag == alley.Tag);
	}

	private void ResolveAlleyBounty(BountyDefinition definition)
	{
		if (definition?.Template == null)
		{
			BountyLogger.Log("ResolveAlleyBounty: ABORT — definition '" + definition?.Id + "' has no HeroTemplate.");
			return;
		}
		IEnumerable<Settlement> source = Settlement.All.Where((Settlement s) => s != null && s.IsTown && s.Alleys.Any(IsAlleyClaimable));
		if (!string.IsNullOrEmpty(definition.FactionId))
		{
			source = source.Where((Settlement s) => s.MapFaction != null && s.MapFaction.StringId == definition.FactionId);
		}
		if (definition.SettlementIds != null && definition.SettlementIds.Count > 0)
		{
			HashSet<string> idSet = definition.SettlementIds.ToHashSet();
			source = source.Where((Settlement s) => idSet.Contains(s.StringId));
		}
		List<Settlement> list = source.ToList();
		if (list.Count == 0)
		{
			BountyLogger.Log("ResolveAlleyBounty: ABORT — no eligible town with a claimable alley found (FactionId='" + (definition.FactionId ?? "none") + "').");
			return;
		}
		Settlement targetSettlement = list[MBRandom.RandomInt(list.Count)];
		List<Alley> list2 = targetSettlement.Alleys.Where(IsAlleyClaimable).ToList();
		Alley alley = list2[MBRandom.RandomInt(list2.Count)];
		BountyLogger.Log($"ResolveAlleyBounty: resolved settlement '{targetSettlement.Name}' ({targetSettlement.StringId}), alley '{alley.Tag}' — {list.Count} eligible town(s), {list2.Count} claimable alley(s) there.");
		string targetFactionId = definition.TargetFactionId ?? definition.FactionId;
		Clan clan = ((!string.IsNullOrEmpty(targetFactionId) && !string.Equals(targetFactionId, "Bandit", StringComparison.OrdinalIgnoreCase)) ? (Clan.All.FirstOrDefault((Clan c) => c.StringId == targetFactionId) ?? Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == targetFactionId)?.RulingClan) : (Clan.BanditFactions.FirstOrDefault((Clan c) => c.Culture == targetSettlement.Culture && c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault((Clan c) => c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault()));
		if (clan == null)
		{
			BountyLogger.Log("ResolveAlleyBounty: ABORT — TargetFactionId '" + targetFactionId + "' did not resolve to any Clan, bandit faction, or Kingdom's ruling clan.");
			return;
		}
		CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(definition.Template.CharacterTemplateId);
		if (characterObject == null)
		{
			BountyLogger.Log("ResolveAlleyBounty: ABORT — CharacterTemplateId '" + definition.Template.CharacterTemplateId + "' did not resolve.");
			return;
		}
		CharacterObject template = CharacterObject.CreateFrom(characterObject);
		int age = MBRandom.RandomInt(definition.Template.MinAge, definition.Template.MaxAge);
		Hero hero = HeroCreator.CreateSpecialHero(template, targetSettlement, clan, null, age);
		if (hero == null)
		{
			BountyLogger.Log("ResolveAlleyBounty: ABORT — HeroCreator.CreateSpecialHero returned null.");
			return;
		}
		TextObject textObject = new TextObject(definition.Template.NameText ?? "Alley Boss");
		hero.SetName(textObject, textObject);
		hero.ChangeState(Hero.CharacterStates.Active);
		ApplyHeroTemplateEquipment(hero, definition.Template);
		ApplyHeroTemplateBodyProperties(hero, definition.Template);
		hero.IsKnownToPlayer = true;
		alley.SetOwner(hero);
		int num = MBRandom.RandomInt(definition.MinValue, definition.MaxValue);
		int num2 = MBRandom.RandomInt(definition.MinExpiryDays, definition.MaxExpiryDays);
		BountyTarget item = new BountyTarget(hero, num, definition.TroopCount, num2)
		{
			TargetSettlementId = targetSettlement.StringId,
			IsAlleyBounty = true,
			AlleyTag = alley.Tag,
			TroopId = definition.TroopId,
			Description = definition.Description,
			FactionId = targetSettlement.MapFaction?.StringId,
			TargetFactionId = targetFactionId
		};
		_activeBounties.Add(item);
		BountyLogger.Log($"ResolveAlleyBounty: bounty created on {hero.Name}, claimed alley '{alley.Tag}' at '{targetSettlement.Name}', value={num}, expiryDays={num2}.");
		InformationManager.DisplayMessage(new InformationMessage(string.Format("[BountyHunting] {0} ({1}, {2} gold, near {3})", string.IsNullOrEmpty(definition.Description) ? "A gang has muscled into a back alley." : definition.Description, hero.Name, num, targetSettlement.Name)));
	}

	public void HandleAlleyBountyCaptured(BountyTarget bounty, Alley alley)
	{
		if (bounty?.TargetHero != null)
		{
			if (!bounty.TargetHero.IsPrisoner)
			{
				ForceCaptureHero(bounty.TargetHero);
			}
			bounty.Status = BountyStatus.Captured;
			alley?.SetOwner(null);
			BountyLogger.Log($"HandleAlleyBountyCaptured: captured {bounty.TargetHero.Name} in alley '{alley?.Tag}' at '{alley?.Settlement?.Name}', alley reset to unowned.");
		}
	}

	private void ResolvePatrolParty(BountyDefinition definition)
	{
		if (definition?.Template == null)
		{
			BountyLogger.Log("ResolvePatrolParty: ABORT — definition '" + definition?.Id + "' has no HeroTemplate.");
			return;
		}
		Settlement patrolCenter;
		if (!string.IsNullOrEmpty(definition.PatrolCenterSettlementId))
		{
			patrolCenter = Settlement.All.FirstOrDefault((Settlement s) => s.StringId == definition.PatrolCenterSettlementId);
			if (patrolCenter == null)
			{
				BountyLogger.Log("ResolvePatrolParty: ABORT — PatrolCenterSettlementId '" + definition.PatrolCenterSettlementId + "' did not resolve to a real settlement.");
				return;
			}
		}
		else
		{
			patrolCenter = ResolveDefinitionSettlement(definition, "ResolvePatrolParty", (Settlement s) => true);
			if (patrolCenter == null)
			{
				return;
			}
		}
		Clan clan = ((!string.IsNullOrEmpty(definition.FactionId) && !string.Equals(definition.FactionId, "Bandit", StringComparison.OrdinalIgnoreCase)) ? (Clan.All.FirstOrDefault((Clan c) => c.StringId == definition.FactionId) ?? Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == definition.FactionId)?.RulingClan) : (Clan.BanditFactions.FirstOrDefault((Clan c) => c.Culture == patrolCenter.Culture && c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault((Clan c) => c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault()));
		if (clan == null)
		{
			BountyLogger.Log("ResolvePatrolParty: ABORT — FactionId '" + definition.FactionId + "' did not resolve to any Clan, bandit faction, or Kingdom's ruling clan.");
			return;
		}
		CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(definition.Template.CharacterTemplateId);
		if (characterObject == null)
		{
			BountyLogger.Log("ResolvePatrolParty: ABORT — CharacterTemplateId '" + definition.Template.CharacterTemplateId + "' did not resolve.");
			return;
		}
		characterObject = CharacterObject.CreateFrom(characterObject);
		int age = MBRandom.RandomInt(definition.Template.MinAge, definition.Template.MaxAge);
		Hero hero = HeroCreator.CreateSpecialHero(characterObject, patrolCenter, clan, null, age);
		if (hero == null)
		{
			BountyLogger.Log("ResolvePatrolParty: ABORT — HeroCreator.CreateSpecialHero returned null.");
			return;
		}
		TextObject textObject = new TextObject(definition.Template.NameText ?? "{CLAN_NAME} Patrol Leader").SetTextVariable("CLAN_NAME", clan.Name);
		hero.SetName(textObject, textObject);
		hero.ChangeState(Hero.CharacterStates.Active);
		ApplyHeroTemplateEquipment(hero, definition.Template);
		ApplyHeroTemplateBodyProperties(hero, definition.Template);
		hero.IsKnownToPlayer = true;
		BountyLogger.Log($"ResolvePatrolParty: created leader hero '{hero.Name}' ({hero.StringId}), clan='{clan.StringId}', patrolling near '{patrolCenter.Name}' (radius={definition.PatrolRadius}).");
		TextObject name = new TextObject("{=BountyPatrolPartyName}{LEADER_NAME}'s Patrol").SetTextVariable("LEADER_NAME", hero.Name);
		MobileParty mobileParty = CustomPartyComponent.CreateCustomPartyWithTroopRoster(patrolCenter.GatePosition, 1f, null, name, clan, TroopRoster.CreateDummyTroopRoster(), TroopRoster.CreateDummyTroopRoster(), null);
		CharacterObject characterObject2 = MBObjectManager.Instance.GetObject<CharacterObject>(definition.TroopId);
		if (characterObject2 != null)
		{
			mobileParty.MemberRoster.AddToCounts(characterObject2, definition.TroopCount);
			BountyLogger.Log($"ResolvePatrolParty: added {definition.TroopCount}x '{definition.TroopId}' to patrol roster.");
		}
		else
		{
			BountyLogger.Log("ResolvePatrolParty: TroopId '" + definition.TroopId + "' did not resolve — patrol party has no rank-and-file troops.");
		}
		mobileParty.MemberRoster.AddToCounts(hero.CharacterObject, 1);
		AddHeroToPartyAction.Apply(hero, mobileParty);
		mobileParty.ChangePartyLeader(hero);
		mobileParty.ActualClan = clan;
		mobileParty.SetPartyUsedByQuest(isActivelyUsed: true);
		mobileParty.SetMovePatrolAroundPoint(patrolCenter.GatePosition, MobileParty.NavigationType.Default);
		BountyLogger.Log($"ResolvePatrolParty: spawned '{mobileParty.StringId}' at '{patrolCenter.Name}' gate, leader='{hero.Name}', roster total={mobileParty.MemberRoster.TotalManCount}, patrol radius={definition.PatrolRadius}.");
		int num = MBRandom.RandomInt(definition.MinValue, definition.MaxValue);
		int num2 = MBRandom.RandomInt(definition.MinExpiryDays, definition.MaxExpiryDays);
		BountyTarget item = new BountyTarget(hero, num, definition.TroopCount, num2)
		{
			Description = definition.Description,
			FactionId = (definition.BountyFactionId ?? (string.Equals(definition.FactionId, "Bandit", StringComparison.OrdinalIgnoreCase) ? null : definition.FactionId)),
			TargetSettlementId = patrolCenter.StringId,
			GangPartyId = mobileParty.StringId,
			IsPatrolBounty = true,
			PatrolRadius = definition.PatrolRadius
		};
		_activeBounties.Add(item);
		BountyLogger.Log($"ResolvePatrolParty: bounty created on {hero.Name}, value={num}, expiryDays={num2} — now capturable via the normal pipeline.");
		InformationManager.DisplayMessage(new InformationMessage(string.Format("[BountyHunting] {0} ({1}, near {2})", string.IsNullOrEmpty(definition.Description) ? "A patrol has been spotted." : definition.Description, hero.Name, patrolCenter.Name)));
	}

	private void ResolveSettlementGangBounty(BountyDefinition definition)
	{
		if (definition?.Template == null)
		{
			BountyLogger.Log("ResolveSettlementGangBounty: ABORT — definition '" + definition?.Id + "' has no HeroTemplate.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] Gang bounty definition missing or invalid."));
			return;
		}
		Settlement targetSettlement = ResolveDefinitionSettlement(definition, "ResolveSettlementGangBounty", (Settlement s) => s.IsVillage);
		if (targetSettlement == null)
		{
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] No valid settlement configured for this bounty."));
			return;
		}
		string targetFactionId = definition.TargetFactionId ?? definition.FactionId;
		Clan clan = ((!string.IsNullOrEmpty(targetFactionId) && !string.Equals(targetFactionId, "Bandit", StringComparison.OrdinalIgnoreCase)) ? (Clan.All.FirstOrDefault((Clan c) => c.StringId == targetFactionId) ?? Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == targetFactionId)?.RulingClan) : (Clan.BanditFactions.FirstOrDefault((Clan c) => c.Culture == targetSettlement.Culture && c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault((Clan c) => c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault()));
		if (clan == null)
		{
			BountyLogger.Log("ResolveSettlementGangBounty: ABORT — TargetFactionId '" + targetFactionId + "' did not resolve to any Clan, bandit faction, or Kingdom's ruling clan.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] No bandit clan found."));
			return;
		}
		CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(definition.Template.CharacterTemplateId);
		if (characterObject == null)
		{
			BountyLogger.Log("ResolveSettlementGangBounty: ABORT — CharacterTemplateId '" + definition.Template.CharacterTemplateId + "' did not resolve.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] Could not resolve hero template."));
			return;
		}
		characterObject = CharacterObject.CreateFrom(characterObject);
		int age = MBRandom.RandomInt(definition.Template.MinAge, definition.Template.MaxAge);
		Hero hero = HeroCreator.CreateSpecialHero(characterObject, targetSettlement, clan, null, age);
		if (hero == null)
		{
			BountyLogger.Log("ResolveSettlementGangBounty: ABORT — HeroCreator.CreateSpecialHero returned null.");
			InformationManager.DisplayMessage(new InformationMessage("[BountyHunting] Failed to create gang leader hero."));
			return;
		}
		TextObject textObject = new TextObject(definition.Template.NameText ?? "{CLAN_NAME} Gang Leader").SetTextVariable("CLAN_NAME", clan.Name);
		hero.SetName(textObject, textObject);
		hero.ChangeState(Hero.CharacterStates.Active);
		ApplyHeroTemplateEquipment(hero, definition.Template);
		ApplyHeroTemplateBodyProperties(hero, definition.Template);
		BountyLogger.Log($"ResolveSettlementGangBounty: created gang leader hero '{hero.Name}' ({hero.StringId}) at '{targetSettlement.Name}'.");
		int num = MBRandom.RandomInt(definition.MinValue, definition.MaxValue);
		int num2 = MBRandom.RandomInt(definition.MinExpiryDays, definition.MaxExpiryDays);
		BountyTarget item = new BountyTarget(hero, num, 12, num2)
		{
			TargetSettlementId = targetSettlement.StringId,
			Description = definition.Description,
			FactionId = targetSettlement.MapFaction?.StringId,
			TargetFactionId = targetFactionId
		};
		hero.IsKnownToPlayer = true;
		_activeBounties.Add(item);
		BountyLogger.Log($"ResolveSettlementGangBounty: bounty created on {hero.Name}, anchored to '{targetSettlement.Name}' (party NOT yet spawned), value={num}, expiryDays={num2}.");
		InformationManager.DisplayMessage(new InformationMessage(string.Format("[BountyHunting] {0} ({1}, {2} gold, near {3})", string.IsNullOrEmpty(definition.Description) ? "Gang bounty posted." : definition.Description, hero.Name, num, targetSettlement.Name)));
	}

	private void EnsureGangPartySpawnedNow(BountyTarget bounty, Settlement settlement)
	{
		if (!string.IsNullOrEmpty(bounty.GangPartyId))
		{
			MobileParty mobileParty = FindMobilePartyByStringId(bounty.GangPartyId);
			if (mobileParty != null && mobileParty.IsActive)
			{
				BountyLogger.Log($"EnsureGangPartySpawnedNow: bounty for {bounty.TargetHero?.Name} already has an active party '{bounty.GangPartyId}' — skipping spawn.");
				return;
			}
		}
		string bountyTargetFactionId = bounty.TargetFactionId ?? bounty.FactionId;
		Clan clan = ((!string.IsNullOrEmpty(bountyTargetFactionId) && !string.Equals(bountyTargetFactionId, "Bandit", StringComparison.OrdinalIgnoreCase)) ? (Clan.All.FirstOrDefault((Clan c) => c.StringId == bountyTargetFactionId) ?? Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == bountyTargetFactionId)?.RulingClan) : (Clan.BanditFactions.FirstOrDefault((Clan c) => c.Culture == settlement.Culture && c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault((Clan c) => c.StringId != "looters") ?? Clan.BanditFactions.FirstOrDefault()));
		if (clan == null)
		{
			BountyLogger.Log($"EnsureGangPartySpawnedNow: ABORT for {bounty.TargetHero?.Name} — TargetFactionId '{bountyTargetFactionId}' did not resolve to any Clan, bandit faction, or Kingdom's ruling clan at spawn time.");
			return;
		}
		TextObject name = new TextObject("{=BountyGangPartyName}{LEADER_NAME}'s Gang").SetTextVariable("LEADER_NAME", bounty.TargetHero?.Name);
		MobileParty mobileParty2 = CustomPartyComponent.CreateCustomPartyWithTroopRoster(settlement.GatePosition, 1f, null, name, clan, TroopRoster.CreateDummyTroopRoster(), TroopRoster.CreateDummyTroopRoster(), null);
		BountyLogger.Log($"EnsureGangPartySpawnedNow: spawned gang party '{mobileParty2.StringId}' at '{settlement.Name}' gate for {bounty.TargetHero?.Name}.");
		int num = ((bounty.GuardPartySize > 0) ? bounty.GuardPartySize : 12);
		CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>("looter");
		if (characterObject != null)
		{
			mobileParty2.MemberRoster.AddToCounts(characterObject, num);
			BountyLogger.Log(string.Format("EnsureGangPartySpawnedNow: added {0}x '{1}' to gang roster.", num, "looter"));
		}
		else
		{
			BountyLogger.Log("EnsureGangPartySpawnedNow: troopId 'looter' did not resolve — gang party has no troops.");
		}
		if (bounty.TargetHero != null)
		{
			mobileParty2.MemberRoster.AddToCounts(bounty.TargetHero.CharacterObject, 1);
			AddHeroToPartyAction.Apply(bounty.TargetHero, mobileParty2);
			mobileParty2.ChangePartyLeader(bounty.TargetHero);
			mobileParty2.ActualClan = clan;
			BountyLogger.Log($"EnsureGangPartySpawnedNow: {bounty.TargetHero.Name} assigned as leader of gang party '{mobileParty2.StringId}'. " + "party.MapFaction='" + (mobileParty2.MapFaction?.StringId ?? "NULL") + "', party.ActualClan='" + (mobileParty2.ActualClan?.StringId ?? "NULL") + "'.");
		}
		else
		{
			BountyLogger.Log("EnsureGangPartySpawnedNow: bounty.TargetHero is null — gang party spawned with no leader.");
		}
		mobileParty2.SetPartyUsedByQuest(isActivelyUsed: true);
		mobileParty2.Ai.DisableAi();
		BountyLogger.Log("EnsureGangPartySpawnedNow: called SetPartyUsedByQuest(true) and Ai.DisableAi() on '" + mobileParty2.StringId + "'.");
		BountyLogger.Log($"EnsureGangPartySpawnedNow: FINAL roster check — MemberRoster.TotalManCount={mobileParty2.MemberRoster.TotalManCount}, TotalHeroes={mobileParty2.MemberRoster.TotalHeroes}, TotalRegulars={mobileParty2.MemberRoster.TotalRegulars}, party.LeaderHero='{mobileParty2.LeaderHero?.Name}'.");
		bounty.GangPartyId = mobileParty2.StringId;
	}

	private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
	{
		if (hero != Hero.MainHero || party != MobileParty.MainParty || settlement == null)
		{
			return;
		}
		foreach (BountyTarget item in _activeBounties.Where((BountyTarget b) => b.Status == BountyStatus.Active && b.IsSettlementAnchored && !b.IsHideoutBounty && !b.IsPatrolBounty && !b.IsAlleyBounty && !b.IsInSettlementBounty && !b.IsTavernBounty && b.TargetSettlementId == settlement.StringId).ToList())
		{
			EnsureGangPartySpawnedNow(item, settlement);
		}
		if (_pendingHideoutDefinitionIds.Count <= 0)
		{
			return;
		}
		foreach (string item2 in _pendingHideoutDefinitionIds.ToList())
		{
			BountyDefinition byId = BountyDefinitionRegistry.GetById(item2);
			if (byId == null)
			{
				BountyLogger.Log("OnSettlementEntered: pending hideout definition '" + item2 + "' no longer resolves in the registry — dropping it from the queue.");
				_pendingHideoutDefinitionIds.Remove(item2);
			}
			else if (MBRandom.RandomFloat > 0.15f)
			{
				BountyLogger.Log($"OnSettlementEntered: chance roll failed for pending hideout definition '{item2}' at '{settlement.Name}' — still queued, will retry on the next settlement entered.");
			}
			else
			{
				ResolveHideoutBossBountyAt(byId, settlement.GatePosition, $"entered settlement '{settlement.Name}' ({settlement.StringId})");
				_pendingHideoutDefinitionIds.Remove(item2);
			}
		}
	}

	private void OnSettlementLeft(MobileParty party, Settlement settlement)
	{
		if (party?.LeaderHero != Hero.MainHero || settlement == null)
		{
			return;
		}
		foreach (BountyTarget item in _activeBounties.Where((BountyTarget b) => b.Status == BountyStatus.Active && b.IsSettlementAnchored && !b.IsPatrolBounty && b.TargetSettlementId == settlement.StringId && !string.IsNullOrEmpty(b.GangPartyId)).ToList())
		{
			if (_gangPartiesEngagingBattle.Contains(item.GangPartyId))
			{
				BountyLogger.Log($"OnSettlementLeft: SKIPPED despawn for '{item.GangPartyId}' ({item.TargetHero?.Name}) — battle currently being initiated against this party.");
				continue;
			}
			MobileParty mobileParty = FindMobilePartyByStringId(item.GangPartyId);
			if (mobileParty != null && mobileParty.IsActive)
			{
				BountyLogger.Log($"OnSettlementLeft: despawning unresolved gang party '{item.GangPartyId}' for {item.TargetHero?.Name} as player leaves '{settlement.Name}'.");
				_gangPartiesBeingCleanedUp.Add(item.GangPartyId);
				DestroyPartyAction.Apply(null, mobileParty);
			}
			item.GangPartyId = null;
		}
	}

	private static MobileParty FindMobilePartyByStringId(string stringId)
	{
		if (string.IsNullOrEmpty(stringId))
		{
			return null;
		}
		return (Campaign.Current?.MobileParties)?.FirstOrDefault((MobileParty p) => p != null && p.StringId == stringId);
	}

	public IReadOnlyList<BountyTarget> GetCapturedAwaitingTurnIn()
	{
		return _activeBounties.Where((BountyTarget b) => b != null && !b.IsPlayerBounty && b.TargetHero != null && b.TargetHero != Hero.MainHero && b.Status == BountyStatus.Captured).ToList();
	}

	public BountyTarget FindBountyByTrackerId(string trackerId)
	{
		if (string.IsNullOrEmpty(trackerId))
		{
			return null;
		}
		return _activeBounties.FirstOrDefault((BountyTarget b) => b.TrackerId == trackerId);
	}

	public bool HasActiveBountyOn(Hero hero)
	{
		if (hero == null || hero == Hero.MainHero)
		{
			return false;
		}
		Hero hero2 = hero;
		if (hero2 == null)
		{
			return false;
		}
		return _activeBounties.Any((BountyTarget b) => b.Status == BountyStatus.Active && b.TargetHero == hero2);
	}

	public Hero TakeNextPendingDeathVetoCapture()
	{
		if (_bountyConversationInProgress)
		{
			return null;
		}
		foreach (Hero hero in _pendingForcedCaptures.ToList())
		{
			if (!_activeBounties.Any((BountyTarget b) =>
			{
				if (b == null || b.IsPlayerBounty || b.TargetHero == null || b.TargetHero == Hero.MainHero)
				{
					return false;
				}
				return b.Status == BountyStatus.Active && b.TargetHero == hero;
			}))
			{
				_pendingForcedCaptures.Remove(hero);
				continue;
			}
			_pendingForcedCaptures.Remove(hero);
			return hero;
		}
		return null;
	}

	public void HandleBountyTargetCapturedInBattle(Hero hero)
	{
		if (hero == null || hero == Hero.MainHero)
		{
			return;
		}
		Hero hero2 = hero;
		if (hero2 == null)
		{
			return;
		}
		BountyLogger.Log($"[Harmony/DoCaptureHeroes] Intercepting vanilla captured-lord dialogue for bounty target {hero2.Name}. IsPrisoner={hero2.IsPrisoner}");
		if (!hero2.IsPrisoner)
		{
			try
			{
				ForceCaptureHero(hero2);
			}
			catch (Exception arg)
			{
				BountyLogger.Log($"[Harmony/DoCaptureHeroes] ForceCaptureHero THREW for {hero2.Name}: {arg}");
			}
		}
		else
		{
			BountyLogger.Log($"[Harmony/DoCaptureHeroes] {hero2.Name} was already a prisoner — vanilla capture handled it, just showing dialogue.");
		}
		_pendingBountyDialogueHero = hero2;
		_bountyConversationInProgress = true;
		try
		{
			CampaignMapConversation.OpenConversation(new ConversationCharacterData(Hero.MainHero.CharacterObject), new ConversationCharacterData(hero2.CharacterObject));
			BountyLogger.Log($"[Harmony/DoCaptureHeroes] OpenConversation called successfully for {hero2.Name}.");
		}
		catch (Exception arg2)
		{
			BountyLogger.Log($"[Harmony/DoCaptureHeroes] OpenConversation THREW for {hero2.Name}: {arg2}");
			_bountyConversationInProgress = false;
			return;
		}
		Campaign.Current.ConversationManager.ConversationEndOneShot += () =>
		{
			_bountyConversationInProgress = false;
			BountyLogger.Log($"[Harmony/DoCaptureHeroes] Bounty conversation with {hero2.Name} ended — clear to process next capture.");
		};
	}

	private void OnPlayerBattleEnd(MapEvent mapEvent)
	{
		BountyLogger.Log($"OnPlayerBattleEnd fired. WinningSide={mapEvent.WinningSide}, DefeatedSide={mapEvent.DefeatedSide}");
		ProcessBattleCaptures(mapEvent, "OnPlayerBattleEnd");
	}

	private void OnMapEventEnded(MapEvent mapEvent)
	{
		BountyLogger.Log($"OnMapEventEnded fired. WinningSide={mapEvent.WinningSide}, DefeatedSide={mapEvent.DefeatedSide}");
		if (mapEvent.IsHideoutBattle && mapEvent.MapEventSettlement != null)
		{
			ResolveHideoutBountyOutcome(mapEvent);
		}
		ProcessGangBountyOutcome(mapEvent);
		ProcessBattleCaptures(mapEvent, "OnMapEventEnded");
	}

	private void ProcessGangBountyOutcome(MapEvent mapEvent)
	{
		if (mapEvent.WinningSide == BattleSideEnum.None || mapEvent.DefeatedSide == BattleSideEnum.None)
		{
			return;
		}
		MapEventSide mapEventSide = mapEvent.GetMapEventSide(mapEvent.WinningSide);
		if (!mapEventSide.IsMainPartyAmongParties())
		{
			return;
		}
		MapEventSide mapEventSide2 = mapEvent.GetMapEventSide(mapEvent.DefeatedSide);
		HashSet<string> defeatedPartyIds = (from p in mapEventSide2.Parties
			select p.Party?.MobileParty?.StringId into id
			where !string.IsNullOrEmpty(id)
			select id).ToHashSet();
		foreach (BountyTarget item in _activeBounties.Where((BountyTarget b) => b.Status == BountyStatus.Active && !b.IsHideoutBounty && !string.IsNullOrEmpty(b.GangPartyId) && defeatedPartyIds.Contains(b.GangPartyId)).ToList())
		{
			BountyLogger.Log($"ProcessGangBountyOutcome: party '{item.GangPartyId}' for {item.TargetHero?.Name} was on the defeated side and player won — capturing directly (party-ID match, bypassing LeaderHero).");
			if (item.TargetHero != null && !item.TargetHero.IsPrisoner)
			{
				ForceCaptureHero(item.TargetHero);
			}
			item.Status = BountyStatus.Captured;
		}
	}

	private void ResolveHideoutBountyOutcome(MapEvent mapEvent)
	{
		string settlementId = mapEvent.MapEventSettlement.StringId;
		BountyTarget bountyTarget = _activeBounties.FirstOrDefault((BountyTarget b) => b.Status == BountyStatus.Active && b.IsHideoutBounty && b.TargetSettlementId == settlementId);
		if (bountyTarget == null)
		{
			return;
		}
		if (mapEvent.WinningSide != BattleSideEnum.None && mapEvent.GetMapEventSide(mapEvent.WinningSide).IsMainPartyAmongParties())
		{
			BountyLogger.Log($"ResolveHideoutBountyOutcome: player WON the hideout raid at '{settlementId}' — capturing '{bountyTarget.TargetHero.Name}'.");
			if (!bountyTarget.TargetHero.IsPrisoner)
			{
				ForceCaptureHero(bountyTarget.TargetHero);
			}
			bountyTarget.Status = BountyStatus.Captured;
			MobileParty mobileParty = FindMobilePartyByStringId(bountyTarget.GangPartyId);
			if (mobileParty != null && mobileParty.IsActive)
			{
				if (!string.IsNullOrEmpty(bountyTarget.GangPartyId))
				{
					_gangPartiesBeingCleanedUp.Add(bountyTarget.GangPartyId);
				}
				DestroyPartyAction.Apply(null, mobileParty);
				BountyLogger.Log("ResolveHideoutBountyOutcome: despawned remaining party '" + bountyTarget.GangPartyId + "' after capture.");
			}
			return;
		}
		BountyLogger.Log($"ResolveHideoutBountyOutcome: player LOST the hideout raid at '{settlementId}' — '{bountyTarget.TargetHero.Name}' disappears, bounty removed.");
		InformationManager.DisplayMessage(new InformationMessage($"[BountyHunting] The bounty on {bountyTarget.TargetHero?.Name} has been cancelled."));
		MobileParty mobileParty2 = FindMobilePartyByStringId(bountyTarget.GangPartyId);
		if (mobileParty2 != null && mobileParty2.IsActive)
		{
			if (!string.IsNullOrEmpty(bountyTarget.GangPartyId))
			{
				_gangPartiesBeingCleanedUp.Add(bountyTarget.GangPartyId);
			}
			DestroyPartyAction.Apply(null, mobileParty2);
		}
		_activeBounties.Remove(bountyTarget);
	}

	private void OnHideoutDeactivated(Settlement settlement)
	{
		if (settlement == null)
		{
			return;
		}
		BountyTarget bountyTarget = _activeBounties.FirstOrDefault((BountyTarget b) => b.Status == BountyStatus.Active && b.IsHideoutBounty && b.TargetSettlementId == settlement.StringId);
		if (bountyTarget == null)
		{
			return;
		}
		BountyLogger.Log($"OnHideoutDeactivated: hideout '{settlement.StringId}' cleared — capturing hideout bounty target '{bountyTarget.TargetHero?.Name}' (covers Send Troops and personal-raid resolution alike).");
		if (bountyTarget.TargetHero != null && !bountyTarget.TargetHero.IsPrisoner)
		{
			ForceCaptureHero(bountyTarget.TargetHero);
		}
		bountyTarget.Status = BountyStatus.Captured;
		MobileParty mobileParty = FindMobilePartyByStringId(bountyTarget.GangPartyId);
		if (mobileParty != null && mobileParty.IsActive)
		{
			if (!string.IsNullOrEmpty(bountyTarget.GangPartyId))
			{
				_gangPartiesBeingCleanedUp.Add(bountyTarget.GangPartyId);
			}
			DestroyPartyAction.Apply(null, mobileParty);
			BountyLogger.Log("OnHideoutDeactivated: despawned lingering hideout bounty party '" + bountyTarget.GangPartyId + "'.");
		}
	}

	private void OnHourlyTick()
	{
		foreach (BountyTarget bounty in _activeBounties.Where((BountyTarget b) => b.Status == BountyStatus.Active && b.IsPatrolBounty))
		{
			MobileParty mobileParty = FindMobilePartyByStringId(bounty.GangPartyId);
			if (mobileParty != null && mobileParty.IsActive)
			{
				Settlement settlement = Settlement.All.FirstOrDefault((Settlement s) => s.StringId == bounty.TargetSettlementId);
				if (settlement == null)
				{
					BountyLogger.Log($"OnHourlyTick: patrol bounty on '{bounty.TargetHero?.Name}' has TargetSettlementId '{bounty.TargetSettlementId}' that no longer resolves — skipping re-issue this hour.");
					continue;
				}
				float num = ((bounty.PatrolRadius > 0f) ? bounty.PatrolRadius : 15f);
				float num2 = MBRandom.RandomFloat * ((float)Math.PI * 2f);
				float num3 = MBRandom.RandomFloat * num;
				float num4 = (float)Math.Cos(num2) * num3;
				float num5 = (float)Math.Sin(num2) * num3;
				CampaignVec2 gatePosition = settlement.GatePosition;
				CampaignVec2 point = new CampaignVec2(new Vec2(gatePosition.X + num4, gatePosition.Y + num5), isOnLand: true);
				mobileParty.SetMovePatrolAroundPoint(point, MobileParty.NavigationType.Default);
				BountyLogger.Log($"OnHourlyTick: re-issued patrol point for '{bounty.TargetHero?.Name}' near '{settlement.Name}' — offset ({num4:0.0}, {num5:0.0}) within radius {num}.");
				EnsurePatrolPartyFed(mobileParty, bounty);
			}
		}
	}

	private void EnsurePatrolPartyFed(MobileParty party, BountyTarget bounty)
	{
		int num = party.ItemRoster.Where((ItemRosterElement e) => e.EquipmentElement.Item != null && e.EquipmentElement.Item.IsFood).Sum((ItemRosterElement e) => e.Amount);
		if (num < 50)
		{
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>("grain");
			if (itemObject == null)
			{
				BountyLogger.Log(string.Format("EnsurePatrolPartyFed: ABORT — food item '{0}' did not resolve. Patrol party '{1}' ({2}) will not be topped up; pick a valid food item id for this mod.", "grain", party.StringId, bounty.TargetHero?.Name));
				return;
			}
			party.ItemRoster.AddToCounts(itemObject, 200);
			BountyLogger.Log(string.Format("EnsurePatrolPartyFed: topped up '{0}' ({1}) with {2}x '{3}' (was {4}, threshold {5}).", party.StringId, bounty.TargetHero?.Name, 200, "grain", num, 50));
		}
	}

	private void ProcessBattleCaptures(MapEvent mapEvent, string source)
	{
		//Discarded unreachable code: IL_0394, IL_0396, IL_03a7, IL_0409, IL_0412
		if (mapEvent.WinningSide == BattleSideEnum.None || mapEvent.DefeatedSide == BattleSideEnum.None)
		{
			BountyLogger.Log(source + ": no clear winner/defeated side — skipping.");
			_pendingForcedCaptures.Clear();
			return;
		}
		MapEventSide mapEventSide = mapEvent.GetMapEventSide(mapEvent.WinningSide);
		bool flag = mapEventSide.IsMainPartyAmongParties();
		BountyLogger.Log($"{source}: MainPartyAmongWinners={flag}");
		if (!flag)
		{
			BountyLogger.Log(source + ": player was not among the winning side — skipping capture logic.");
			_pendingForcedCaptures.Clear();
			return;
		}
		MapEventSide mapEventSide2 = mapEvent.GetMapEventSide(mapEvent.DefeatedSide);
		BountyLogger.Log($"{source}: defeated side has {mapEventSide2.Parties.Count} parties.");
		foreach (MapEventParty party in mapEventSide2.Parties)
		{
			BountyLogger.Log(string.Format("  Defeated party: {0}, LeaderHero={1}", party.Party.Name, party.Party.MobileParty?.LeaderHero?.Name?.ToString() ?? "none"));
		}
		HashSet<Hero> hashSet = new HashSet<Hero>();
		HashSet<Hero> hashSet2 = new HashSet<Hero>();
		foreach (BountyTarget item in _activeBounties.Where((BountyTarget b) => b != null && !b.IsPlayerBounty && b.TargetHero != null && b.TargetHero != Hero.MainHero && b.Status == BountyStatus.Active).ToList())
		{
			Hero hero = item.TargetHero;
			BountyLogger.Log($"Checking bounty {hero?.Name}: IsPrisoner={hero?.IsPrisoner}");
			if (hero == null)
			{
				continue;
			}
			bool flag2 = mapEventSide2.Parties.Any((MapEventParty p) => p.Party.MobileParty?.LeaderHero == hero);
			BountyLogger.Log($"  wasOnDefeatedSide for {hero.Name} = {flag2}");
			if (flag2)
			{
				hashSet2.Add(hero);
				if (!hero.IsPrisoner)
				{
					hashSet.Add(hero);
				}
			}
		}
		foreach (Hero hero2 in _pendingForcedCaptures)
		{
			if (_activeBounties.Any((BountyTarget b) =>
			{
				if (b == null || b.IsPlayerBounty || b.TargetHero == null || b.TargetHero == Hero.MainHero)
				{
					return false;
				}
				return b.Status == BountyStatus.Active && b.TargetHero == hero2;
			}))
			{
				BountyLogger.Log($"  {hero2.Name} queued via death-veto (IsPrisoner={hero2.IsPrisoner}).");
				hashSet2.Add(hero2);
				if (!hero2.IsPrisoner)
				{
					hashSet.Add(hero2);
				}
			}
		}
		foreach (Hero item2 in hashSet)
		{
			BountyLogger.Log($"{source}: forcing bounty target {item2.Name} into prison roster.");
			try
			{
				ForceCaptureHero(item2);
			}
			catch (Exception arg)
			{
				BountyLogger.Log($"ForceCaptureHero THREW an exception for {item2.Name}: {arg}");
			}
		}
		_pendingForcedCaptures.Clear();
	}

	private void ForceCaptureHero(Hero hero)
	{
		if (hero != null && hero != Hero.MainHero && !hero.IsDead && !hero.IsPrisoner && hero.PartyBelongedTo != MobileParty.MainParty)
		{
			TakePrisonerAction.Apply(PartyBase.MainParty, hero);
		}
	}

	private void AddDialogs(CampaignGameStarter starter)
	{
		starter.AddDialogLine("bh_bounty_captured_start", "start", "bh_bounty_captured_response", "{=BountyCapturedLine}So, you've caught me. Don't think this is over.", () => Hero.OneToOneConversationHero != null && Hero.OneToOneConversationHero == _pendingBountyDialogueHero, null, 200);
		starter.AddPlayerLine("bh_bounty_captured_player_response", "bh_bounty_captured_response", "close_window", "{=BountyPlayerResponse}You're worth a fair sum. Try to run, and it won't end well for you.", null, () =>
		{
			_pendingBountyDialogueHero = null;
		});
		starter.AddDialogLine("bh_insettlement_bounty_start", "start", "bh_insettlement_bounty_response", "{=BountyInSettlementLine}Please, don't hurt me. I'm... I'm not who you think I am.", () => GetActiveInSettlementBountyForConversation() != null, null, 200);
		starter.AddPlayerLine("bh_insettlement_bounty_attack", "bh_insettlement_bounty_response", "close_window", "{=BountyInSettlementAttack}You're exactly who I think you are. Draw your weapon.", null, ExecuteInSettlementBountyAttack);
		starter.AddPlayerLine("bh_insettlement_bounty_leave", "bh_insettlement_bounty_response", "close_window", "{=BountyInSettlementLeave}...Never mind. Carry on.", null, null);
		starter.AddDialogLine("bh_tavern_bounty_start", "start", "bh_tavern_bounty_response", "{=BountyTavernLine}You've got no business here. Turn around while you still can.", () => GetActiveTavernBountyForConversation() != null, null, 200);
		starter.AddPlayerLine("bh_tavern_bounty_attack", "bh_tavern_bounty_response", "close_window", "{=BountyTavernAttack}Your reign here is over. Draw your weapon.", null, ExecuteTavernBountyAttack);
		starter.AddPlayerLine("bh_tavern_bounty_leave", "bh_tavern_bounty_response", "close_window", "{=BountyTavernLeave}...Not yet. I'll return.", null, null);
	}

	private BountyTarget GetActiveInSettlementBountyForConversation()
	{
		Hero conversationHero = Hero.OneToOneConversationHero;
		if (conversationHero == null)
		{
			return null;
		}
		return _activeBounties.FirstOrDefault((BountyTarget b) => b.Status == BountyStatus.Active && b.IsInSettlementBounty && b.TargetHero == conversationHero);
	}

	private BountyTarget GetActiveTavernBountyForConversation()
	{
		Hero conversationHero = Hero.OneToOneConversationHero;
		if (conversationHero == null)
		{
			return null;
		}
		return _activeBounties.FirstOrDefault((BountyTarget b) => b.Status == BountyStatus.Active && b.IsTavernBounty && b.TargetHero == conversationHero);
	}

	private void ExecuteInSettlementBountyAttack()
	{
		BountyTarget bounty = GetActiveInSettlementBountyForConversation();
		if (bounty?.TargetHero?.CharacterObject == null)
		{
			BountyLogger.Log("ExecuteInSettlementBountyAttack: no matching in-settlement bounty found for current conversation.");
			return;
		}
		try
		{
			if (Mission.Current == null)
			{
				BountyLogger.Log("ExecuteInSettlementBountyAttack: ABORT — Mission.Current is null.");
				return;
			}
			Agent agent = Mission.Current.Agents.FirstOrDefault((Agent a) => a.Character == bounty.TargetHero.CharacterObject);
			if (agent == null)
			{
				BountyLogger.Log($"ExecuteInSettlementBountyAttack: ABORT — could not find an Agent for {bounty.TargetHero.Name} in the current mission.");
				return;
			}
			List<Agent> playerSideAgents = new List<Agent> { Agent.Main };
			List<Agent> opponentSideAgents = new List<Agent> { agent };
			Mission.Current.GetMissionBehavior<MissionFightHandler>().StartCustomFight(playerSideAgents, opponentSideAgents, dropWeapons: false, isItemUseDisabled: false, (bool isPlayerSideWon) =>
			{
				OnInSettlementOrTavernBountyFightEnd(bounty, isPlayerSideWon);
			});
			BountyLogger.Log($"ExecuteInSettlementBountyAttack: started custom fight against {bounty.TargetHero.Name}.");
		}
		catch (Exception arg)
		{
			BountyLogger.Log($"ExecuteInSettlementBountyAttack: EXCEPTION — {arg}");
		}
	}

	private void ExecuteTavernBountyAttack()
	{
		BountyTarget bounty = GetActiveTavernBountyForConversation();
		if (bounty?.TargetHero?.CharacterObject == null)
		{
			BountyLogger.Log("ExecuteTavernBountyAttack: no matching tavern bounty found for current conversation.");
			return;
		}
		try
		{
			if (Mission.Current == null)
			{
				BountyLogger.Log("ExecuteTavernBountyAttack: ABORT — Mission.Current is null.");
				return;
			}
			Agent targetAgent = Mission.Current.Agents.FirstOrDefault((Agent a) => a.Character == bounty.TargetHero.CharacterObject);
			if (targetAgent == null)
			{
				BountyLogger.Log($"ExecuteTavernBountyAttack: ABORT — could not find an Agent for {bounty.TargetHero.Name} in the current mission.");
				return;
			}
			List<Agent> opponentSideAgents = new List<Agent> { targetAgent };
			if (bounty.ThugCharacterIds != null)
			{
				foreach (string thugCharacterId in bounty.ThugCharacterIds)
				{
					CharacterObject thugCharacter = MBObjectManager.Instance.GetObject<CharacterObject>(thugCharacterId);
					if (thugCharacter != null)
					{
						Agent agent = Mission.Current.Agents.FirstOrDefault((Agent a) => a.Character == thugCharacter && a != targetAgent && !opponentSideAgents.Contains(a));
						if (agent != null)
						{
							opponentSideAgents.Add(agent);
						}
					}
				}
			}
			List<Agent> playerSideAgents = new List<Agent> { Agent.Main };
			Mission.Current.GetMissionBehavior<MissionFightHandler>().StartCustomFight(playerSideAgents, opponentSideAgents, dropWeapons: false, isItemUseDisabled: false, (bool isPlayerSideWon) =>
			{
				OnInSettlementOrTavernBountyFightEnd(bounty, isPlayerSideWon);
			});
			BountyLogger.Log($"ExecuteTavernBountyAttack: started custom fight against {bounty.TargetHero.Name} plus {opponentSideAgents.Count - 1} thug(s).");
		}
		catch (Exception arg)
		{
			BountyLogger.Log($"ExecuteTavernBountyAttack: EXCEPTION — {arg}");
		}
	}

	private void OnInSettlementOrTavernBountyFightEnd(BountyTarget bounty, bool isPlayerSideWon)
	{
		if (isPlayerSideWon)
		{
			if (bounty.TargetHero != null && !bounty.TargetHero.IsPrisoner)
			{
				ForceCaptureHero(bounty.TargetHero);
			}
			bounty.Status = BountyStatus.Captured;
			BountyLogger.Log($"OnInSettlementOrTavernBountyFightEnd: captured {bounty.TargetHero?.Name}.");
		}
		else
		{
			BountyLogger.Log($"OnInSettlementOrTavernBountyFightEnd: player lost against {bounty.TargetHero?.Name} — removing bounty.");
			RemoveUnresolvableBounty(bounty, "you were defeated.");
		}
	}

	private void OnHeroPrisonerTaken(PartyBase capturer, Hero prisoner)
	{
		if (capturer != PartyBase.MainParty || prisoner == null || prisoner == Hero.MainHero)
		{
			return;
		}
		Hero prisoner2 = prisoner;
		BountyTarget bountyTarget = _activeBounties.FirstOrDefault((BountyTarget b) => b.Status == BountyStatus.Active && b.TargetHero == prisoner2);
		if (bountyTarget != null)
		{
			bountyTarget.Status = BountyStatus.Captured;
			UntrackBounty(bountyTarget);
			bountyTarget.AssociatedQuest?.NotifyBountyCaptured();
			bool flag = capturer?.MobileParty == MobileParty.MainParty;
			BountyLogger.Log($"Bounty target captured: {prisoner2.Name}. TakenByPlayer={flag}, Capturer={capturer?.Name}.");
			if (flag)
			{
				InformationManager.DisplayMessage(new InformationMessage($"You've captured {prisoner2.Name}!", Colors.Green));
			}
		}
	}

	private void OnCanHeroDie(Hero hero, KillCharacterAction.KillCharacterActionDetail detail, ref bool result)
	{
		if (hero != null && hero != Hero.MainHero && hero.PartyBelongedTo != null && MapEvent.PlayerMapEvent != null && hero.PartyBelongedTo.MapEvent == MapEvent.PlayerMapEvent && hero.PartyBelongedTo.MapEventSide != MobileParty.MainParty.MapEventSide)
		{
			Hero hero2 = hero;
			if (_activeBounties.Any((BountyTarget b) =>
			{
				if (b == null || b.IsPlayerBounty || b.TargetHero == null || b.TargetHero == Hero.MainHero)
				{
					return false;
				}
				return b.Status == BountyStatus.Active && b.TargetHero == hero2;
			}))
			{
				result = false;
				_pendingForcedCaptures.Add(hero2);
				BountyLogger.Log($"CanHeroDie: vetoed death for bounty target {hero2.Name} (detail={detail}); queued for forced capture.");
			}
		}
	}

	private void OnCanHeroBecomePrisoner(Hero hero, ref bool result)
	{
		if (hero != null && hero != Hero.MainHero && hero.PartyBelongedTo != null && MapEvent.PlayerMapEvent != null && hero.PartyBelongedTo.MapEvent == MapEvent.PlayerMapEvent && hero.PartyBelongedTo.MapEventSide != MobileParty.MainParty.MapEventSide)
		{
			Hero hero2 = hero;
			if (_activeBounties.Any((BountyTarget b) =>
			{
				if (b == null || b.IsPlayerBounty || b.TargetHero == null || b.TargetHero == Hero.MainHero)
				{
					return false;
				}
				return b.Status == BountyStatus.Active && b.TargetHero == hero2;
			}))
			{
				result = true;
				BountyLogger.Log($"CanHeroBecomePrisoner: forced capture for bounty target {hero2.Name}.");
			}
		}
	}

	public void MarkKilled(BountyTarget bounty)
	{
		bounty.Status = BountyStatus.Killed;
		UntrackBounty(bounty);
		BountyLogger.Log($"Bounty marked KILLED: {bounty.TargetHero?.Name}.");
	}

	private bool IsHeroInMainPartyPrisonRoster(Hero hero)
	{
		TroopRoster prisonRoster = MobileParty.MainParty.PrisonRoster;
		return prisonRoster.GetTroopRoster().Any((TroopRosterElement element) => element.Character.IsHero && element.Character.HeroObject == hero && element.Number > 0);
	}

	public void TurnInBounty(BountyTarget bounty)
	{
		if (bounty == null || bounty.IsPlayerBounty || bounty.Status != BountyStatus.Captured || !_activeBounties.Contains(bounty))
		{
			return;
		}
		if (bounty.TargetHero == null || (bounty.AssociatedQuest != null && !bounty.AssociatedQuest.IsOngoing) || !IsHeroInMainPartyPrisonRoster(bounty.TargetHero))
		{
			FailLostCapturedBounty(bounty);
			return;
		}
		if (!IsHeroInMainPartyPrisonRoster(bounty.TargetHero))
		{
			InformationManager.DisplayMessage(new InformationMessage($"You don't have {bounty.TargetHero.Name} in your prison roster — bring them here first."));
			BountyLogger.Log($"TurnInBounty failed — {bounty.TargetHero.Name} not found in main party prison roster.");
			return;
		}
		MobileParty.MainParty.PrisonRoster.AddToCounts(bounty.TargetHero.CharacterObject, -1);
		_activeBounties.Remove(bounty);
		GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, bounty.BountyValue);
		BountyLogger.Log($"Bounty turned in: {bounty.TargetHero.Name}. Paid {bounty.BountyValue} gold.");
		InformationManager.DisplayMessage(new InformationMessage($"Bounty collected: {bounty.BountyValue} gold for {bounty.TargetHero.Name}.", Colors.Green));
		EndCaptivityAction.ApplyByReleasedByChoice(bounty.TargetHero);
		BountyQuest associatedQuest = bounty.AssociatedQuest;
		if (associatedQuest != null)
		{
			associatedQuest.CompleteBountyQuest(success: true);
			bounty.TurnInRewardPending = true;
		}
	}

	public void TrackBounty(BountyTarget bounty)
	{
		if (bounty != null && bounty.IsSettlementAnchored && !bounty.IsPatrolBounty)
		{
			Settlement settlement = Settlement.All.FirstOrDefault((Settlement s) => s.StringId == bounty.TargetSettlementId);
			if (settlement == null)
			{
				InformationManager.DisplayMessage(new InformationMessage($"Could not resolve the settlement for {bounty.TargetHero?.Name}'s bounty — cannot track right now."));
				BountyLogger.Log($"TrackBounty failed — settlement '{bounty.TargetSettlementId}' did not resolve for {bounty.TargetHero?.Name}.");
				return;
			}
			MapMarker mapMarker = Campaign.Current.MapTrackerManager.CreateMapMarker(settlement.Party.Banner, new TextObject("{=BountyMarker}Bounty: {HERO_NAME}").SetTextVariable("HERO_NAME", bounty.TargetHero?.Name).SetTextVariable("SETTLEMENT_NAME", settlement.Name), settlement.GatePosition.AsVec3(), isVisibleOnMap: true, bounty.TrackerId);
			bounty.IsTracked = true;
			EnsureBountyQuestCreated(bounty);
			BountyLogger.Log($"Now tracking settlement-anchored bounty: {bounty.TargetHero?.Name} at {mapMarker.Position} ({settlement.Name}).");
			InformationManager.DisplayMessage(new InformationMessage(string.Format("Now tracking {0} on the map.", bounty.TargetHero?.Name, settlement.Name)));
		}
		else
		{
			MobileParty mobileParty = bounty?.TargetHero?.PartyBelongedTo;
			if (mobileParty == null)
			{
				InformationManager.DisplayMessage(new InformationMessage($"{bounty?.TargetHero?.Name} is not currently with a visible party — cannot track right now."));
				BountyLogger.Log($"TrackBounty failed — no visible party for {bounty?.TargetHero?.Name}.");
				return;
			}
			MapMarker mapMarker2 = Campaign.Current.MapTrackerManager.CreateMapMarker(mobileParty.Banner, new TextObject("{=BountyMarker}Bounty: {HERO_NAME}").SetTextVariable("HERO_NAME", bounty.TargetHero.Name), mobileParty.GetPositionAsVec3(), isVisibleOnMap: true, bounty.TrackerId);
			bounty.IsTracked = true;
			EnsureBountyQuestCreated(bounty);
			BountyLogger.Log($"Now tracking bounty via MapMarker: {bounty.TargetHero.Name} at {mapMarker2.Position}.");
			InformationManager.DisplayMessage(new InformationMessage($"Now tracking {bounty.TargetHero.Name} on the map."));
		}
	}

	private void EnsureBountyQuestCreated(BountyTarget bounty)
	{
		BountyTarget bounty2 = bounty;
		if (bounty2 == null || bounty2.AssociatedQuest != null)
		{
			return;
		}
		Hero hero = null;
		if (bounty2.IsSettlementAnchored)
		{
			hero = Settlement.All.FirstOrDefault((Settlement s) => s.StringId == bounty2.TargetSettlementId)?.OwnerClan?.Leader;
		}
		if (hero == null)
		{
			hero = Hero.MainHero;
		}
		if (bounty.ExpiryDate < CampaignTime.DaysFromNow(30f))
		{
			bounty.ExpiryDate = CampaignTime.DaysFromNow(30f);
		}
		try
		{
			bounty2.AssociatedQuest = new BountyQuest(bounty2, hero, bounty.ExpiryDate);
			bounty2.AssociatedQuest.StartQuest();
			BountyLogger.Log($"EnsureBountyQuestCreated: created BountyQuest for {bounty2.TargetHero?.Name} (giver='{hero?.Name}').");
		}
		catch (Exception arg)
		{
			BountyLogger.Log($"EnsureBountyQuestCreated: EXCEPTION creating BountyQuest for {bounty2.TargetHero?.Name} — {arg}");
		}
	}

	public void UntrackBounty(BountyTarget bounty)
	{
		if (bounty != null && bounty.IsTracked)
		{
			Campaign.Current.MapTrackerManager.RemoveAllMapMarkersByQuestId(bounty.TrackerId);
			bounty.IsTracked = false;
			BountyLogger.Log($"Stopped tracking bounty: {bounty.TargetHero?.Name}.");
		}
	}

	private void AddGameMenus(CampaignGameStarter starter)
	{
		starter.AddGameMenuOption("town", "bh_bounty_board", "Bounty Board", (MenuCallbackArgs args) =>
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Trade;
			return Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.IsTown;
		}, (MenuCallbackArgs args) =>
		{
			try
			{
				BountyLogger.Log("[BountyBoard] Menu clicked — about to call CreateState<BountyBoardState>().");
				BountyBoardState bountyBoardState = Game.Current.GameStateManager.CreateState<BountyBoardState>();
				BountyLogger.Log("[BountyBoard] CreateState returned successfully. About to assign Behavior.");
				bountyBoardState.Behavior = this;
				BountyLogger.Log("[BountyBoard] Behavior assigned. About to call PushState.");
				Game.Current.GameStateManager.PushState(bountyBoardState);
				BountyLogger.Log("[BountyBoard] PushState returned successfully.");
			}
			catch (Exception arg)
			{
				BountyLogger.Log($"[BountyBoard] Failed to open bounty board screen: {arg}");
			}
		}, isLeave: false, 4);
		starter.AddGameMenuOption("village", "bh_gang_attack", "{=BountyAttackGangOption}Attack the {GANG_FACTION_NAME}", (MenuCallbackArgs args) =>
		{
			args.optionLeaveType = GameMenuOption.LeaveType.HostileAction;
			if (!TryGetActiveGangBountyForCurrentVillage(out BountyTarget bounty))
			{
				return false;
			}
			TextObject textObject = bounty.TargetHero?.MapFaction?.Name ?? bounty.TargetHero?.Clan?.Name;
			MBTextManager.SetTextVariable("GANG_FACTION_NAME", textObject ?? new TextObject("{=BountyUnknownGangFaction}gang"));
			return true;
		}, (MenuCallbackArgs args) =>
		{
			if (TryGetActiveGangBountyForCurrentVillage(out BountyTarget bounty))
			{
				StartBattleWithGangParty(bounty);
			}
		}, isLeave: false, 10);
		starter.AddGameMenu("bh_bounty_board_menu", "Select a bounty to view details, track it, or turn in a captured target.", InitBountyBoardMenu);
		for (int num = 0; num < 15; num++)
		{
			int slotIndex = num;
			starter.AddGameMenuOption("bh_bounty_board_menu", $"bh_bounty_slot_{slotIndex}", "{BOUNTY_SLOT_TEXT_" + slotIndex + "}", (MenuCallbackArgs args) =>
			{
				List<BountyTarget> list = GetActiveBounties().Concat(GetCapturedAwaitingTurnIn()).ToList();
				args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
				return slotIndex < list.Count;
			}, (MenuCallbackArgs args) =>
			{
				OnBountySlotSelected(slotIndex);
			});
		}
		starter.AddGameMenuOption("bh_bounty_board_menu", "bh_back", "Back", (MenuCallbackArgs args) =>
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Leave;
			return true;
		}, (MenuCallbackArgs args) =>
		{
			GameMenu.SwitchToMenu("town");
		});
	}

	private bool TryGetActiveGangBountyForCurrentVillage(out BountyTarget bounty)
	{
		bounty = null;
		if (Settlement.CurrentSettlement == null || !Settlement.CurrentSettlement.IsVillage)
		{
			return false;
		}
		bounty = _activeBounties.FirstOrDefault((BountyTarget b) => b.Status == BountyStatus.Active && b.IsSettlementAnchored && !b.IsPatrolBounty && b.TargetSettlementId == Settlement.CurrentSettlement.StringId && !string.IsNullOrEmpty(b.GangPartyId));
		if (bounty == null)
		{
			return false;
		}
		return FindMobilePartyByStringId(bounty.GangPartyId)?.IsActive ?? false;
	}

	private void StartBattleWithGangParty(BountyTarget bounty)
	{
		if (bounty == null || string.IsNullOrEmpty(bounty.GangPartyId))
		{
			return;
		}
		MobileParty mobileParty = FindMobilePartyByStringId(bounty.GangPartyId);
		if (mobileParty == null || !mobileParty.IsActive)
		{
			BountyLogger.Log($"StartBattleWithGangParty: ABORT — party '{bounty.GangPartyId}' for {bounty.TargetHero?.Name} is null or inactive.");
			return;
		}
		Settlement settlement = Settlement.All.FirstOrDefault((Settlement s) => s.StringId == bounty.TargetSettlementId);
		if (settlement == null)
		{
			BountyLogger.Log("StartBattleWithGangParty: ABORT — settlement '" + bounty.TargetSettlementId + "' did not resolve.");
			return;
		}
		_gangPartiesEngagingBattle.Add(bounty.GangPartyId);
		try
		{
			BountyLogger.Log(string.Format("StartBattleWithGangParty: entered. party='{0}', party.MapFaction='{1}', party.LeaderHero='{2}', party.IsActive={3}, party.MemberRoster.TotalManCount={4}.", mobileParty.StringId, mobileParty.MapFaction?.StringId ?? "NULL", mobileParty.LeaderHero?.Name, mobileParty.IsActive, mobileParty.MemberRoster.TotalManCount));
			IFaction mapFaction = mobileParty.MapFaction;
			IFaction mapFaction2 = Hero.MainHero.MapFaction;
			BountyLogger.Log("StartBattleWithGangParty: about to check/declare war. gangFaction='" + (mapFaction?.StringId ?? "NULL") + "', playerFaction='" + (mapFaction2?.StringId ?? "NULL") + "'.");
			if (mapFaction != null && mapFaction2 != null && mapFaction != mapFaction2)
			{
				BountyLogger.Log("StartBattleWithGangParty: calling DeclareWarAction.ApplyByPlayerHostility('" + mapFaction.StringId + "', '" + mapFaction2.StringId + "')...");
				DeclareWarAction.ApplyByPlayerHostility(mapFaction, mapFaction2);
				BountyLogger.Log("StartBattleWithGangParty: DeclareWarAction.ApplyByPlayerHostility returned successfully.");
			}
			else
			{
				BountyLogger.Log("StartBattleWithGangParty: skipped DeclareWarAction (one faction null, or factions are the same).");
			}
			BountyLogger.Log($"StartBattleWithGangParty: about to call RestartPlayerEncounter(defender=settlement '{settlement.Name}', attacker=gang '{bounty.GangPartyId}').");
			PlayerEncounter.RestartPlayerEncounter(settlement.Party, mobileParty.Party, forcePlayerOutFromSettlement: false);
			BountyLogger.Log("StartBattleWithGangParty: RestartPlayerEncounter returned successfully. About to call StartBattle.");
			PlayerEncounter.StartBattle();
			BountyLogger.Log("StartBattleWithGangParty: StartBattle returned successfully.");
			MapEvent battle = PlayerEncounter.Battle;
			if (battle?.DefenderSide != null)
			{
				PartyBase settlementLeaderParty = battle.DefenderSide.LeaderParty;
				List<MapEventParty> list = battle.DefenderSide.Parties.Where((MapEventParty mp) => mp.Party != PartyBase.MainParty && mp.Party != settlementLeaderParty).ToList();
				foreach (MapEventParty item in list)
				{
					BountyLogger.Log($"StartBattleWithGangParty: removing non-player defender '{item.Party?.Name}' from raid defender side (player-only fight requested).");
					item.Party.MapEventSide = null;
				}
				if (list.Count == 0)
				{
					BountyLogger.Log("StartBattleWithGangParty: no extra non-player defenders to remove (settlement's own leader party always preserved).");
				}
			}
			else
			{
				BountyLogger.Log("StartBattleWithGangParty: PlayerEncounter.Battle or DefenderSide was null — could not check for non-player defenders.");
			}
			BountyLogger.Log("StartBattleWithGangParty: about to call JoinBattle(Defender) to attach the player's party to the raid.");
			PlayerEncounter.JoinBattle(BattleSideEnum.Defender);
			BountyLogger.Log("StartBattleWithGangParty: JoinBattle returned successfully. About to call Update.");
			PlayerEncounter.Update();
			BountyLogger.Log("StartBattleWithGangParty: Update returned successfully. All steps completed.");
		}
		catch (Exception arg)
		{
			BountyLogger.Log($"StartBattleWithGangParty: EXCEPTION — {arg}");
		}
		finally
		{
			_gangPartiesEngagingBattle.Remove(bounty.GangPartyId);
		}
	}

	private void InitBountyBoardMenu(MenuCallbackArgs args)
	{
		List<BountyTarget> list = GetActiveBounties().Concat(GetCapturedAwaitingTurnIn()).ToList();
		BountyLogger.Log($"Bounty board opened — {list.Count} bounties displayed (active + captured).");
		for (int i = 0; i < 15; i++)
		{
			string text;
			if (i < list.Count)
			{
				BountyTarget bountyTarget = list[i];
				if (bountyTarget.Status == BountyStatus.Captured)
				{
					text = $"{bountyTarget.TargetHero.Name} — CAPTURED, awaiting turn-in ({bountyTarget.BountyValue} gold)";
				}
				else
				{
					string arg = ((bountyTarget.GuardPartySize > 0) ? $" (guarded by ~{bountyTarget.GuardPartySize} men)" : " (unguarded)");
					string arg2 = (bountyTarget.IsTracked ? " [TRACKING]" : "");
					text = $"{bountyTarget.TargetHero.Name} — {bountyTarget.BountyValue} gold{arg}, " + $"expires in {bountyTarget.ExpiryDate.RemainingDaysFromNow:0} days{arg2}";
				}
			}
			else
			{
				text = "";
			}
			MBTextManager.SetTextVariable($"BOUNTY_SLOT_TEXT_{i}", text);
		}
	}

	private void OnBountySlotSelected(int slotIndex)
	{
		List<BountyTarget> list = GetActiveBounties().Concat(GetCapturedAwaitingTurnIn()).ToList();
		if (slotIndex < list.Count)
		{
			BountyTarget bounty = list[slotIndex];
			ShowBountyDetail(bounty);
		}
	}

	private void ShowBountyDetail(BountyTarget bounty)
	{
		string text = bounty.TargetHero.EncyclopediaLinkWithName.ToString();
		if (bounty.Status == BountyStatus.Captured)
		{
			bool flag = IsHeroInMainPartyPrisonRoster(bounty.TargetHero);
			string text2 = text + "\n\n" + $"Bounty: {bounty.BountyValue} gold\n" + (flag ? "This target is in your prison roster — turn them in for the reward." : "This target was captured elsewhere and is not currently in your prison roster.");
			InformationManager.ShowInquiry(new InquiryData("Bounty Details", text2, flag, isNegativeOptionShown: true, "Turn In", "Close", () =>
			{
				TurnInBounty(bounty);
				GameMenu.SwitchToMenu("bh_bounty_board_menu");
			}, () =>
			{
				GameMenu.SwitchToMenu("bh_bounty_board_menu");
			}));
			return;
		}
		string text3 = text + "\n\n" + $"Bounty: {bounty.BountyValue} gold\n" + $"Guard size: {bounty.GuardPartySize}\n" + $"Expires in {bounty.ExpiryDate.RemainingDaysFromNow:0} days\n" + (bounty.IsTracked ? "Currently tracking this target." : "Not currently tracked.");
		InformationManager.ShowInquiry(new InquiryData("Bounty Details", text3, isAffirmativeOptionShown: true, isNegativeOptionShown: true, bounty.IsTracked ? "Stop Tracking" : "Track on Map", "Close", () =>
		{
			if (bounty.IsTracked)
			{
				UntrackBounty(bounty);
			}
			else
			{
				TrackBounty(bounty);
			}
			GameMenu.SwitchToMenu("bh_bounty_board_menu");
		}, () =>
		{
			GameMenu.SwitchToMenu("bh_bounty_board_menu");
		}));
	}

	private void FailLostCapturedBounty(BountyTarget bounty)
	{
		if (bounty != null && bounty.Status == BountyStatus.Captured && _activeBounties.Contains(bounty))
		{
			bounty.Status = BountyStatus.Expired;
			_activeBounties.Remove(bounty);
			UntrackBounty(bounty);
			bounty.AssociatedQuest?.CompleteBountyQuest(success: false);
		}
	}
}
