using System;
using System.Collections.Generic;
using System.Linq;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SCCity;

public sealed class PlayerWantedBehavior : CampaignBehaviorBase
{
	private string activeHunterPartyId = "";

	private string activeHunterFactionId = "";

	private int daysUntilNextHunter = 3;

	private bool seededInitial;

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData("sc_wanted_hunter_party_v1", ref activeHunterPartyId);
		dataStore.SyncData("sc_wanted_hunter_faction_v1", ref activeHunterFactionId);
		dataStore.SyncData("sc_wanted_hunter_cd_v1", ref daysUntilNextHunter);
		dataStore.SyncData("sc_bounty_seeded_v1", ref seededInitial);
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);
		CampaignEvents.MapEventEnded.AddNonSerializedListener(this, OnMapEventEnded);
		CampaignEvents.RaidCompletedEvent.AddNonSerializedListener(this, OnRaidCompleted);
		CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this, OnHeroKilled);
		CampaignEvents.MakePeace.AddNonSerializedListener(this, OnMakePeace);
	}

	private void OnSessionLaunched(CampaignGameStarter starter)
	{
		AddPayoffMenu(starter);
		BountyHunterBehavior bountyHunterBehavior = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
		if (bountyHunterBehavior != null && !seededInitial)
		{
			for (int i = bountyHunterBehavior.GetActiveBounties().Count; i < 5; i++)
			{
				BountySystemFixes.ForceGenerateOne(bountyHunterBehavior);
			}
			seededInitial = true;
		}
	}

	private void AddPayoffMenu(CampaignGameStarter starter)
	{
		starter.AddGameMenuOption("town", "sc_pay_player_bounty", "Clear Bounties on Your Head", (MenuCallbackArgs args) =>
		{
			BountyHunterBehavior bountyHunterBehavior = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
			if (bountyHunterBehavior == null || bountyHunterBehavior.GetActiveBountiesOnPlayer().Count == 0)
			{
				return false;
			}
			args.optionLeaveType = GameMenuOption.LeaveType.Trade;
			return true;
		}, (MenuCallbackArgs args) =>
		{
			GameMenu.SwitchToMenu("sc_payoff_bounty_menu");
		}, isLeave: false, 5);
		starter.AddGameMenu("sc_payoff_bounty_menu", "{SC_PAYOFF_TEXT}", (MenuCallbackArgs args) =>
		{
			IReadOnlyList<BountyTarget> readOnlyList = (Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>())?.GetActiveBountiesOnPlayer();
			if (readOnlyList == null || readOnlyList.Count == 0)
			{
				MBTextManager.SetTextVariable("SC_PAYOFF_TEXT", "You have no active bounties on your head.");
			}
			else
			{
				int num = readOnlyList.Sum((BountyTarget b) => b.BountyValue);
				int num2 = (int)Math.Ceiling((double)num * 1.25);
				string arg = string.Join(", ", readOnlyList.Select((BountyTarget b) => ResolveFactionName(b.FactionId)));
				MBTextManager.SetTextVariable("SC_PAYOFF_TEXT", $"Active bounties on your head ({arg}): {num} credits.\n" + $"A local syndicate broker can wipe your wanted records for {num2} credits.");
			}
		});
		starter.AddGameMenuOption("sc_payoff_bounty_menu", "sc_payoff_confirm", "Pay off all bounties", (MenuCallbackArgs args) =>
		{
			IReadOnlyList<BountyTarget> readOnlyList = (Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>())?.GetActiveBountiesOnPlayer();
			if (readOnlyList == null || readOnlyList.Count == 0)
			{
				return false;
			}
			int num = (int)Math.Ceiling((double)readOnlyList.Sum((BountyTarget b) => b.BountyValue) * 1.25);
			args.IsEnabled = Hero.MainHero.Gold >= num;
			if (!args.IsEnabled)
			{
				args.Tooltip = new TextObject($"You need {num - Hero.MainHero.Gold} more credits.");
			}
			return true;
		}, (MenuCallbackArgs args) =>
		{
			BountyHunterBehavior bountyHunterBehavior = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
			List<BountyTarget> rawActiveList = BountySystemFixes.GetRawActiveList(bountyHunterBehavior);
			List<BountyTarget> list = bountyHunterBehavior?.GetActiveBountiesOnPlayer().ToList();
			if (rawActiveList == null || list == null || list.Count == 0)
			{
				GameMenu.SwitchToMenu("town");
			}
			else
			{
				int num = (int)Math.Ceiling((double)list.Sum((BountyTarget b) => b.BountyValue) * 1.25);
				if (Hero.MainHero.Gold >= num)
				{
					GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, num);
					foreach (BountyTarget item in list)
					{
						item.Status = BountyStatus.Expired;
						rawActiveList.Remove(item);
					}
					DismissActiveHunterParty();
					InformationManager.DisplayMessage(new InformationMessage($"Paid {num} credits. All bounties on your head have been cleared.", Colors.Green));
					GameMenu.SwitchToMenu("town");
				}
			}
		});
		starter.AddGameMenuOption("sc_payoff_bounty_menu", "sc_payoff_back", "Leave", (MenuCallbackArgs args) => true, (MenuCallbackArgs args) =>
		{
			GameMenu.SwitchToMenu("town");
		}, isLeave: true);
	}

	private void OnRaidCompleted(BattleSideEnum winnerSide, RaidEventComponent raidEvent)
	{
		if (raidEvent != null && winnerSide == BattleSideEnum.Attacker && raidEvent.MapEvent.IsPlayerMapEvent && raidEvent.MapEvent.PlayerSide == BattleSideEnum.Attacker && raidEvent.MapEventSettlement?.MapFaction is Kingdom kingdom && kingdom != Hero.MainHero.MapFaction)
		{
			PlaceOrEscalatePlayerBounty(kingdom, 2500, "raiding " + raidEvent.MapEventSettlement.Name);
		}
	}

	private void OnHeroKilled(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool showNotification)
	{
		if (killer == Hero.MainHero && victim != null && detail == KillCharacterAction.KillCharacterActionDetail.Executed && victim.MapFaction is Kingdom kingdom && kingdom != Hero.MainHero.MapFaction)
		{
			PlaceOrEscalatePlayerBounty(kingdom, 5000, "executing " + victim.Name);
		}
	}

	private void OnMapEventEnded(MapEvent mapEvent)
	{
		if (mapEvent == null || !mapEvent.IsPlayerMapEvent)
		{
			return;
		}
		if (!string.IsNullOrEmpty(activeHunterPartyId))
		{
			MobileParty mobileParty = MobileParty.All.FirstOrDefault((MobileParty p) => p.StringId == activeHunterPartyId);
			if (mobileParty == null || !mobileParty.IsActive || mobileParty.MemberRoster.TotalHealthyCount == 0)
			{
				if (mapEvent.WinningSide == mapEvent.PlayerSide)
				{
					Clan.PlayerClan?.AddRenown(5f);
					InformationManager.DisplayMessage(new InformationMessage("You defeated the bounty hunters tracking you! (+5 Renown)", Colors.Green));
				}
				activeHunterPartyId = "";
				activeHunterFactionId = "";
				daysUntilNextHunter = MBRandom.RandomInt(5, 8);
			}
		}
		if (mapEvent.WinningSide != mapEvent.PlayerSide)
		{
			return;
		}
		MapEventSide mapEventSide = mapEvent.GetMapEventSide(mapEvent.DefeatedSide);
		if (mapEventSide == null)
		{
			return;
		}
		foreach (MapEventParty party in mapEventSide.Parties)
		{
			MobileParty mobileParty2 = party.Party?.MobileParty;
			if (mobileParty2 != null && !mobileParty2.IsBandit && !(mobileParty2.StringId == activeHunterPartyId) && mobileParty2.MapFaction is Kingdom kingdom && kingdom != Hero.MainHero.MapFaction)
			{
				int num = (mobileParty2.IsLordParty ? 2500 : ((mobileParty2.IsCaravan || mobileParty2.IsVillager) ? 1500 : 0));
				if (num > 0)
				{
					PlaceOrEscalatePlayerBounty(kingdom, num, "attacking " + kingdom.Name?.ToString() + " forces");
					break;
				}
			}
		}
	}

	private void OnMakePeace(IFaction f1, IFaction f2, MakePeaceAction.MakePeaceDetail detail)
	{
		IFaction faction = Hero.MainHero?.MapFaction;
		if (faction == null)
		{
			return;
		}
		Kingdom other = default;
		ref Kingdom reference = ref other;
		Kingdom kingdom;
		if (f1 == faction)
		{
			kingdom = f2 as Kingdom;
		}
		else
		{
			kingdom = ((f2 == faction) ? (f1 as Kingdom) : null);
		}
		reference = kingdom;
		if (other == null)
		{
			return;
		}
		List<BountyTarget> rawActiveList = BountySystemFixes.GetRawActiveList(Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>());
		if (rawActiveList != null && rawActiveList.RemoveAll((BountyTarget b) => b.IsPlayerBounty && b.FactionId == other.StringId) > 0)
		{
			if (activeHunterFactionId == other.StringId)
			{
				DismissActiveHunterParty();
			}
			InformationManager.DisplayMessage(new InformationMessage($"{other.Name} has rescinded the bounty on your head following peace.", Colors.Green));
		}
	}

	private void PlaceOrEscalatePlayerBounty(Kingdom kingdom, int amount, string reason)
	{
		List<BountyTarget> rawActiveList = BountySystemFixes.GetRawActiveList(Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>());
		if (rawActiveList != null && kingdom != null && Hero.MainHero != null)
		{
			BountyTarget bountyTarget = rawActiveList.FirstOrDefault((BountyTarget b) => b.IsPlayerBounty && b.Status == BountyStatus.Active && b.FactionId == kingdom.StringId);
			if (bountyTarget != null)
			{
				bountyTarget.BountyValue = Math.Min(25000, bountyTarget.BountyValue + amount);
				bountyTarget.ExpiryDate = CampaignTime.DaysFromNow(30f);
				bountyTarget.Description = $"Wanted by {kingdom.Name} for {reason}.";
				InformationManager.DisplayMessage(new InformationMessage($"{kingdom.Name} increased the bounty on your head to {bountyTarget.BountyValue} credits!", Colors.Red));
			}
			else
			{
				BountyTarget bountyTarget2 = new BountyTarget(Hero.MainHero, Math.Min(25000, amount), 0, 30, isPlayerBounty: true)
				{
					FactionId = kingdom.StringId,
					Description = $"Wanted by {kingdom.Name} for {reason}."
				};
				rawActiveList.Add(bountyTarget2);
				InformationManager.DisplayMessage(new InformationMessage($"{kingdom.Name} has placed a {bountyTarget2.BountyValue} credit bounty on your head!", Colors.Red));
			}
		}
	}

	private void OnDailyTick()
	{
		BountyHunterBehavior bountyHunterBehavior = Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
		if (bountyHunterBehavior == null)
		{
			return;
		}
		if (bountyHunterBehavior.GetActiveBounties().Count < 4)
		{
			BountySystemFixes.ForceGenerateOne(bountyHunterBehavior);
		}
		IReadOnlyList<BountyTarget> activeBountiesOnPlayer = bountyHunterBehavior.GetActiveBountiesOnPlayer();
		if (activeBountiesOnPlayer.Count == 0)
		{
			DismissActiveHunterParty();
			return;
		}
		if (!string.IsNullOrEmpty(activeHunterPartyId))
		{
			MobileParty mobileParty = MobileParty.All.FirstOrDefault((MobileParty p) => p.StringId == activeHunterPartyId);
			if (mobileParty != null && mobileParty.IsActive && mobileParty.MemberRoster.TotalManCount > 0)
			{
				return;
			}
			activeHunterPartyId = "";
			activeHunterFactionId = "";
		}
		if (daysUntilNextHunter > 0)
		{
			daysUntilNextHunter--;
			return;
		}
		BountyTarget bountyTarget = activeBountiesOnPlayer.OrderByDescending((BountyTarget b) => b.BountyValue).FirstOrDefault();
		if (bountyTarget != null)
		{
			SpawnHunterSquad(bountyTarget);
		}
	}

	private void OnHourlyTick()
	{
		if (!string.IsNullOrEmpty(activeHunterPartyId) && MobileParty.MainParty != null)
		{
			MobileParty mobileParty = MobileParty.All.FirstOrDefault((MobileParty p) => p.StringId == activeHunterPartyId);
			if (mobileParty == null || !mobileParty.IsActive)
			{
				activeHunterPartyId = "";
				activeHunterFactionId = "";
			}
			else if (mobileParty.MapEvent == null && MobileParty.MainParty.CurrentSettlement == null)
			{
				mobileParty.SetMoveEngageParty(MobileParty.MainParty, MobileParty.NavigationType.Default);
			}
		}
	}

	private void SpawnHunterSquad(BountyTarget bounty)
	{
	}

	private void DismissActiveHunterParty()
	{
		if (string.IsNullOrEmpty(activeHunterPartyId))
		{
			return;
		}
		try
		{
			MobileParty mobileParty = MobileParty.All.FirstOrDefault((MobileParty x) => x.StringId == activeHunterPartyId);
			if (mobileParty != null && mobileParty.IsActive && mobileParty.MapEvent == null)
			{
				DestroyPartyAction.Apply(null, mobileParty);
			}
		}
		catch
		{
		}
		activeHunterPartyId = "";
		activeHunterFactionId = "";
	}

	private static string ResolveFactionName(string factionId)
	{
		if (string.IsNullOrEmpty(factionId))
		{
			return "Unknown";
		}
		Kingdom kingdom = Kingdom.All.FirstOrDefault((Kingdom x) => x.StringId == factionId);
		if (kingdom != null)
		{
			return kingdom.Name.ToString();
		}
		Clan clan = Clan.All.FirstOrDefault((Clan x) => x.StringId == factionId);
		if (clan == null)
		{
			return factionId;
		}
		return clan.Name.ToString();
	}
}
