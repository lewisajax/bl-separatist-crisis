using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SCBountyScore;

public sealed class ScoreBehavior : CampaignBehaviorBase
{
	internal static ScoreBehavior Instance;

	internal string HunterId = "";

	internal static bool StartingEncounter;

	internal static MobileParty EncounterHunter;

	internal List<string> HunterIds = new List<string>();

	private List<string> spawnSiteIds = new List<string>();

	private List<string> leaderIds = new List<string>();

	internal int waveTarget;

	private int waveSpawned;

	private bool cooldownV3;

	private List<string> formerCaptainIds = new List<string>();

	private List<string> ids = new List<string>();

	private List<int> scores = new List<int>();

	private bool dispatched;

	private double nextHuntHour;

	private readonly Dictionary<MapEvent, BattleSideEnum> raidRelief = new Dictionary<MapEvent, BattleSideEnum>();

	public ScoreBehavior()
	{
		Instance = this;
	}

	public override void SyncData(IDataStore store)
	{
		store.SyncData("sc_wanted_ids_v1", ref ids);
		store.SyncData("sc_wanted_scores_v1", ref scores);
		store.SyncData("sc_wanted_hunter_v1", ref HunterId);
		store.SyncData("sc_wanted_dispatched_v1", ref dispatched);
		store.SyncData("sc_wanted_next_hunt_v2", ref nextHuntHour);
		store.SyncData("sc_wanted_hunters_v3", ref HunterIds);
		store.SyncData("sc_wanted_spawn_sites_v3", ref spawnSiteIds);
		store.SyncData("sc_wanted_leaders_v3", ref leaderIds);
		store.SyncData("sc_wanted_wave_target_v3", ref waveTarget);
		store.SyncData("sc_wanted_wave_spawned_v3", ref waveSpawned);
		store.SyncData("sc_wanted_cooldown_version_v3", ref cooldownV3);
		store.SyncData("sc_wanted_former_captains_v3", ref formerCaptainIds);
		if (ids == null)
		{
			ids = new List<string>();
		}
		if (scores == null)
		{
			scores = new List<int>();
		}
		if (HunterIds == null)
		{
			HunterIds = new List<string>();
		}
		if (spawnSiteIds == null)
		{
			spawnSiteIds = new List<string>();
		}
		if (leaderIds == null)
		{
			leaderIds = new List<string>();
		}
		if (formerCaptainIds == null)
		{
			formerCaptainIds = new List<string>();
		}
	}

	public override void RegisterEvents()
	{
		CampaignEvents.MapEventStarted.AddNonSerializedListener(this, OnAttack);
		CampaignEvents.RaidCompletedEvent.AddNonSerializedListener(this, OnRaid);
		CampaignEvents.QuarterHourlyTickEvent.AddNonSerializedListener(this, Tick);
		CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this, OnQuest);
		CampaignEvents.OnPrisonerDonatedToSettlementEvent.AddNonSerializedListener(this, OnPrisonerDonation);
		CampaignEvents.OnTroopGivenToSettlementEvent.AddNonSerializedListener(this, OnTroopDonation);
		CampaignEvents.MapEventEnded.AddNonSerializedListener(this, OnBattleWon);
	}

	public int GetScore(Hero hero)
	{
		if (hero == null || ids == null || scores == null)
		{
			return 0;
		}
		int num = ids.IndexOf(hero.StringId);
		if (num < 0 || num >= scores.Count)
		{
			return 0;
		}
		int num2 = scores[num];
		if (num2 > 400)
		{
			SetScore(hero, 400);
			num2 = 400;
		}
		return num2;
	}

	private void SetScore(Hero hero, int value)
	{
		int num = ids.IndexOf(hero.StringId);
		if (num < 0)
		{
			ids.Add(hero.StringId);
			scores.Add(value);
		}
		else
		{
			scores[num] = value;
		}
	}

	private void Add(Hero hero, int points)
	{
		if (hero == null)
		{
			return;
		}
		int score = GetScore(hero);
		int num = Math.Min(400, score + points);
		if (num != score)
		{
			SetScore(hero, num);
			if (hero == Hero.MainHero)
			{
				InformationManager.DisplayMessage(new InformationMessage("Bounty score: " + num + "/400 (+" + (num - score) + ")."));
			}
		}
	}

	private void Reduce(Hero hero, int points, string reason)
	{
		if (hero == null || points <= 0)
		{
			return;
		}
		int score = GetScore(hero);
		int num = Math.Max(0, score - points);
		if (num != score)
		{
			SetScore(hero, num);
			if (hero == Hero.MainHero)
			{
				InformationManager.DisplayMessage(new InformationMessage("Bounty score: " + num + "/400 (-" + (score - num) + ", " + reason + ")."));
			}
		}
	}

	public void RegisterDonationMenu(CampaignGameStarter starter)
	{
		starter.AddGameMenuOption("town", "sc_bounty_relief_donation", "Donate 1,000 credits to local relief (-10 bounty)", (MenuCallbackArgs args) =>
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			return Hero.MainHero != null && GetScore(Hero.MainHero) > 0 && Hero.MainHero.Gold >= 1000 && currentSettlement != null && currentSettlement.IsTown && currentSettlement.OwnerClan != Clan.PlayerClan;
		}, (MenuCallbackArgs args) =>
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			if (currentSettlement != null && currentSettlement.IsTown && currentSettlement.OwnerClan != Clan.PlayerClan && Hero.MainHero.Gold >= 1000 && GetScore(Hero.MainHero) > 0)
			{
				GiveGoldAction.ApplyForCharacterToSettlement(Hero.MainHero, currentSettlement, 1000);
				Reduce(Hero.MainHero, 10, "credits donated");
				GameMenu.SwitchToMenu("town");
			}
		});
	}

	private static bool IsRaider(PartyBase party)
	{
		if (party == null || party.MobileParty == null)
		{
			return false;
		}
		Settlement targetSettlement = party.MobileParty.TargetSettlement;
		if (targetSettlement != null && targetSettlement.IsVillage && targetSettlement.IsUnderRaid)
		{
			return party.MobileParty.DefaultBehavior == AiBehavior.RaidSettlement;
		}
		return false;
	}

	private void OnQuest(QuestBase quest, QuestBase.QuestCompleteDetails detail)
	{
		if (detail == QuestBase.QuestCompleteDetails.Success)
		{
			Reduce(Hero.MainHero, 25, "quest completed");
		}
	}

	private void OnPrisonerDonation(MobileParty party, FlattenedTroopRoster roster, Settlement settlement)
	{
		if (party != null && roster != null && settlement != null && settlement.OwnerClan != null && settlement.OwnerClan != party.ActualClan)
		{
			int val = roster.Troops.Count();
			Reduce(Leader(party.Party), Math.Min(25, val), "prisoners donated");
		}
	}

	private void OnTroopDonation(Hero hero, Settlement settlement, TroopRoster roster)
	{
		if (hero != null && settlement != null && roster != null && settlement.OwnerClan != null && settlement.OwnerClan != hero.Clan)
		{
			Reduce(hero, Math.Min(25, roster.TotalManCount), "troops donated");
		}
	}

	private void OnBattleWon(MapEvent evt)
	{
		if (evt == null)
		{
			return;
		}
		bool flag = raidRelief.TryGetValue(evt, out var value);
		raidRelief.Remove(evt);
		if (evt.HasWinner && evt.Winner != null && evt.Winner.IsMainPartyAmongParties() && !evt.InvolvedParties.Any((PartyBase p) => IsHunter(p)))
		{
			if ((evt.IsRaid && evt.WinningSide == BattleSideEnum.Defender) || (flag && evt.WinningSide != value))
			{
				Reduce(Hero.MainHero, 50, "village defended");
			}
			else if (evt.IsFieldBattle && evt.Winner.LeaderParty != null && evt.Winner.LeaderParty.MobileParty != MobileParty.MainParty && evt.Winner.LeaderParty.MapFaction == MobileParty.MainParty.MapFaction)
			{
				Reduce(Hero.MainHero, 35, "allied party aided");
			}
		}
	}

	private static Hero Leader(PartyBase party)
	{
		if (party != null && party.MobileParty != null)
		{
			if (!party.MobileParty.IsMainParty)
			{
				return party.MobileParty.LeaderHero;
			}
			return Hero.MainHero;
		}
		return null;
	}

	private void OnAttack(MapEvent evt, PartyBase attacker, PartyBase defender)
	{
		if (evt != null && evt.IsFieldBattle)
		{
			if (IsRaider(attacker))
			{
				raidRelief[evt] = BattleSideEnum.Attacker;
			}
			else if (IsRaider(defender))
			{
				raidRelief[evt] = BattleSideEnum.Defender;
			}
		}
		if (evt != null && evt.IsFieldBattle && defender != null && defender.MobileParty != null && !IsHunter(attacker) && !IsHunter(defender))
		{
			MobileParty mobileParty = defender.MobileParty;
			if (mobileParty.IsVillager)
			{
				Add(Leader(attacker), 10);
			}
			else if (mobileParty.IsCaravan)
			{
				Add(Leader(attacker), 25);
			}
		}
	}

	private void OnRaid(BattleSideEnum winner, RaidEventComponent raid)
	{
		if (winner == BattleSideEnum.Attacker && raid != null)
		{
			Add(Leader(raid.AttackerSide.LeaderParty), 50);
		}
	}

	internal static bool IsHunter(PartyBase p)
	{
		if (p != null)
		{
			return IsHunter(p.MobileParty);
		}
		return false;
	}

	internal static bool IsHunter(MobileParty p)
	{
		if (p != null && Instance != null)
		{
			if (Instance.HunterIds == null || !Instance.HunterIds.Contains(p.StringId))
			{
				if (!string.IsNullOrEmpty(Instance.HunterId))
				{
					return p.StringId == Instance.HunterId;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool PairAllowed(PartyBase a, PartyBase b)
	{
		if (IsHunter(a))
		{
			if (b != null)
			{
				return b.MobileParty == MobileParty.MainParty;
			}
			return false;
		}
		if (IsHunter(b))
		{
			if (a != null)
			{
				return a.MobileParty == MobileParty.MainParty;
			}
			return false;
		}
		return true;
	}

	private List<MobileParty> Hunters()
	{
		return MobileParty.All.Where((MobileParty p) => p.IsActive && IsHunter(p)).ToList();
	}

	private void Retire(MobileParty hunter)
	{
		if (hunter != null && hunter.IsActive && !hunter.IsDisbanding && hunter.MapEvent == null)
		{
			Hero leaderHero = hunter.LeaderHero;
			DestroyPartyAction.Apply(null, hunter);
			if (leaderHero != null && leaderIds.Contains(leaderHero.StringId) && !formerCaptainIds.Contains(leaderHero.StringId))
			{
				formerCaptainIds.Add(leaderHero.StringId);
			}
			HunterIds.Remove(hunter.StringId);
		}
	}

	private void ClearWave()
	{
		dispatched = false;
		waveTarget = 0;
		waveSpawned = 0;
		HunterIds.Clear();
		spawnSiteIds.Clear();
		foreach (string leaderId in leaderIds)
		{
			if (!formerCaptainIds.Contains(leaderId))
			{
				formerCaptainIds.Add(leaderId);
			}
		}
		leaderIds.Clear();
		HunterId = "";
	}

	private void Tick()
	{
		if (Hero.MainHero == null || MobileParty.MainParty == null)
		{
			return;
		}
		if (HunterIds == null)
		{
			HunterIds = new List<string>();
		}
		if (spawnSiteIds == null)
		{
			spawnSiteIds = new List<string>();
		}
		if (leaderIds == null)
		{
			leaderIds = new List<string>();
		}
		if (formerCaptainIds == null)
		{
			formerCaptainIds = new List<string>();
		}
		if (!cooldownV3)
		{
			cooldownV3 = true;
			if (nextHuntHour > CampaignTime.Now.ToHours)
			{
				nextHuntHour += 168.0;
			}
		}
		MobileParty mainParty = MobileParty.MainParty;
		List<MobileParty> hunters = Hunters();
		if (!string.IsNullOrEmpty(HunterId))
		{
			MobileParty mobileParty = hunters.FirstOrDefault((MobileParty p) => p.StringId == HunterId);
			if (mobileParty != null && mobileParty.MapEvent != null)
			{
				return;
			}
			if (mobileParty != null)
			{
				Retire(mobileParty);
			}
			ClearWave();
			hunters = Hunters();
		}
		foreach (string id in formerCaptainIds.ToList())
		{
			Hero hero = Hero.AllAliveHeroes.FirstOrDefault((Hero x) => x.StringId == id);
			if (hero == null)
			{
				formerCaptainIds.Remove(id);
			}
			else if (hero.IsAlive && !hero.IsPrisoner && (hero.PartyBelongedTo == null || !hero.PartyBelongedTo.IsActive))
			{
				hero.ChangeState(Hero.CharacterStates.Disabled);
				formerCaptainIds.Remove(id);
			}
		}
		int score = GetScore(Hero.MainHero);
		bool flag = mainParty.CurrentSettlement == null && mainParty.MapEvent == null && !Hero.MainHero.IsPrisoner;
		HunterIds.RemoveAll((string text) => !hunters.Any((MobileParty p) => p.StringId == text));
		if (dispatched && waveSpawned >= waveTarget && hunters.Count == 0)
		{
			ClearWave();
			nextHuntHour = CampaignTime.Now.ToHours + 240.0;
			InformationManager.DisplayMessage(new InformationMessage("Bounty hunters dispersed. Bounty unchanged: " + score + "/400. New hunters may arrive in ten days."));
			return;
		}
		if (((score >= 400 && dispatched && waveTarget == 1) & flag) && hunters.All((MobileParty p) => p.MapEvent == null))
		{
			foreach (MobileParty item in hunters)
			{
				Retire(item);
			}
			ClearWave();
			hunters = Hunters();
			nextHuntHour = 0.0;
		}
		if (((!dispatched && score >= 200) & flag) && CampaignTime.Now.ToHours >= nextHuntHour)
		{
			waveTarget = ((score < 400) ? 1 : 3);
			waveSpawned = 0;
			spawnSiteIds.Clear();
			dispatched = true;
		}
		if ((dispatched & flag) && waveSpawned < waveTarget)
		{
			while (waveSpawned < waveTarget)
			{
				MobileParty mobileParty2 = Spawn(mainParty, waveTarget == 3, waveSpawned + 1);
				if (mobileParty2 == null)
				{
					break;
				}
				waveSpawned++;
				hunters.Add(mobileParty2);
			}
			if (waveSpawned == 0)
			{
				dispatched = false;
				waveTarget = 0;
			}
		}
		foreach (MobileParty item2 in hunters)
		{
			if (!item2.IsActive || item2.MapEvent != null)
			{
				continue;
			}
			if (!flag || mainParty.MapEvent != null || PlayerEncounter.Current != null)
			{
				item2.SetMoveModeHold();
				continue;
			}
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>("grain");
			if (itemObject != null && item2.Food < 20f)
			{
				item2.ItemRoster.AddToCounts(itemObject, 15);
			}
			item2.SetMoveGoToPoint(mainParty.Position, MobileParty.NavigationType.Default);
			if (!(item2.Position.Distance(mainParty.Position) < 0.8f) || PlayerEncounter.Current != null)
			{
				continue;
			}
			try
			{
				StartingEncounter = true;
				EncounterHunter = item2;
				EncounterManager.StartPartyEncounter(item2.Party, mainParty.Party);
				break;
			}
			finally
			{
				StartingEncounter = false;
				EncounterHunter = null;
			}
		}
	}

	private MobileParty Spawn(MobileParty main, bool eliteWave, int ordinal)
	{
		Clan clan = Clan.All.FirstOrDefault((Clan c) => c != Clan.PlayerClan && c.MapFaction != main.MapFaction && !c.IsBanditFaction && !c.IsEliminated && c.Leader != null && c.Culture != null && c.Culture.StringId == "new_mandalorians" && !c.IsAtWarWith(main.MapFaction));
		if (clan == null)
		{
			clan = Clan.All.FirstOrDefault((Clan c) => c != Clan.PlayerClan && c.Kingdom == null && !c.IsBanditFaction && !c.IsEliminated && c.Leader != null && !c.IsAtWarWith(main.MapFaction));
		}
		if (clan == null)
		{
			clan = Clan.All.FirstOrDefault((Clan c) => c != Clan.PlayerClan && c.MapFaction != main.MapFaction && !c.IsBanditFaction && !c.IsEliminated && c.Leader != null && !c.IsAtWarWith(main.MapFaction));
		}
		if (clan == null)
		{
			clan = Clan.All.FirstOrDefault((Clan c) => c != Clan.PlayerClan && c.MapFaction != main.MapFaction && !c.IsBanditFaction && !c.IsEliminated && c.Leader != null);
		}
		if (clan == null)
		{
			return null;
		}
		CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>("sc_guard_mandalorian");
		CharacterObject characterObject2 = MBObjectManager.Instance.GetObject<CharacterObject>("sc_mandalorian_veteran");
		CharacterObject characterObject3 = MBObjectManager.Instance.GetObject<CharacterObject>("sc_mandalorian_elite");
		if (characterObject3 == null || (!eliteWave && (characterObject == null || characterObject2 == null)))
		{
			return null;
		}
		Settlement settlement = null;
		float num = float.MaxValue;
		List<Settlement> list = Settlement.All.Where((Settlement settlement2) => spawnSiteIds.Contains(settlement2.StringId)).ToList();
		foreach (Settlement st in Settlement.All)
		{
			if (st.IsHideout || spawnSiteIds.Contains(st.StringId))
			{
				continue;
			}
			float num2 = main.Position.Distance(st.GatePosition);
			if (num2 < 25f || num2 > 100f)
			{
				continue;
			}
			float distance = Campaign.Current.Models.MapDistanceModel.GetDistance(main, st, isTargetingPort: false, MobileParty.NavigationType.Default, out var _);
			if (!float.IsNaN(distance) && !float.IsInfinity(distance) && !(distance <= 0f) && !(distance > 150f))
			{
				float num3 = ((list.Count == 0) ? 50f : list.Min((Settlement other) => st.GatePosition.Distance(other.GatePosition)));
				float num4 = Math.Abs(num2 - 40f) + Math.Max(0f, 30f - num3) * 3f;
				if (num4 < num)
				{
					settlement = st;
					num = num4;
				}
			}
		}
		if (settlement == null && list.Count > 0)
		{
			foreach (Settlement item in list)
			{
				float num5 = main.Position.Distance(item.GatePosition);
				if (!(num5 < 25f) && !(num5 > 100f))
				{
					float distance2 = Campaign.Current.Models.MapDistanceModel.GetDistance(main, item, isTargetingPort: false, MobileParty.NavigationType.Default, out var _);
					if (!float.IsNaN(distance2) && !float.IsInfinity(distance2) && distance2 > 0f && distance2 <= 150f)
					{
						settlement = item;
						break;
					}
				}
			}
		}
		if (settlement == null)
		{
			return null;
		}
		CharacterObject characterObject4 = MBObjectManager.Instance.GetObject<CharacterObject>("sc_local_spc_wanderer_sturgia_" + ordinal % 3);
		Hero hero = null;
		if (characterObject4 != null)
		{
			try
			{
				hero = HeroCreator.CreateSpecialHero(CharacterObject.CreateFrom(characterObject4), settlement, clan, null, 30 + ordinal);
				if (hero != null)
				{
					TextObject textObject = new TextObject(eliteWave ? ("Mandalorian Hunt Commander " + ordinal) : "Mandalorian Bounty Captain");
					hero.SetName(textObject, textObject);
					hero.ChangeState(Hero.CharacterStates.Active);
					hero.BattleEquipment.FillFrom(characterObject3.Equipment);
					hero.CivilianEquipment.FillFrom(characterObject3.Equipment);
					hero.SetSkillValue(DefaultSkills.Crossbow, 190);
					hero.SetSkillValue(DefaultSkills.OneHanded, 190);
					hero.SetSkillValue(DefaultSkills.Athletics, 190);
					hero.SetSkillValue(DefaultSkills.Scouting, 180);
					hero.IsKnownToPlayer = true;
				}
			}
			catch (Exception)
			{
				if (hero != null)
				{
					hero.ChangeState(Hero.CharacterStates.Disabled);
					hero = null;
				}
			}
		}
		int num6 = (eliteWave ? 60 : MBRandom.RandomInt(30, 46));
		int num7 = num6 - ((hero != null) ? 1 : 0);
		TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
		if (eliteWave)
		{
			troopRoster.AddToCounts(characterObject3, num7);
		}
		else
		{
			int num8 = num7 / 3;
			int num9 = num7 / 2;
			troopRoster.AddToCounts(characterObject3, num8);
			troopRoster.AddToCounts(characterObject2, num9);
			troopRoster.AddToCounts(characterObject, num7 - num8 - num9);
		}
		MobileParty mobileParty = CustomPartyComponent.CreateCustomPartyWithTroopRoster(settlement.GatePosition, 1f, null, new TextObject(eliteWave ? ("Mandalorian Elite Hunters " + ordinal) : "Mandalorian Bounty Hunters"), clan, troopRoster, TroopRoster.CreateDummyTroopRoster(), null, null, null, eliteWave ? 10f : 6.5f, avoidHostileActions: true);
		if (mobileParty == null)
		{
			return null;
		}
		HunterIds.Add(mobileParty.StringId);
		if (!spawnSiteIds.Contains(settlement.StringId))
		{
			spawnSiteIds.Add(settlement.StringId);
		}
		if (hero != null)
		{
			leaderIds.Add(hero.StringId);
			AddHeroToPartyAction.Apply(hero, mobileParty);
			if (mobileParty.MemberRoster.GetTroopCount(hero.CharacterObject) == 0)
			{
				mobileParty.MemberRoster.AddToCounts(hero.CharacterObject, 1);
			}
			mobileParty.ChangePartyLeader(hero);
		}
		mobileParty.SetPartyUsedByQuest(isActivelyUsed: true);
		mobileParty.Ai.DisableAi();
		ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>("grain");
		if (itemObject != null)
		{
			mobileParty.ItemRoster.AddToCounts(itemObject, 30);
		}
		InformationManager.DisplayMessage(new InformationMessage(eliteWave ? ("Maximum bounty: elite Mandalorian hunt squad " + ordinal + " dispatched (" + num6 + " troops).") : ("Mandalorian bounty hunters dispatched (" + num6 + " troops).")));
		return mobileParty;
	}
}
