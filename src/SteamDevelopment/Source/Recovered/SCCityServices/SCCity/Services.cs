using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SCCity;

public sealed class Services : CampaignBehaviorBase
{
	private const string Board = "sc_local_bounty";

	private const string Shop = "sc_vehicle_workshop";

	private const string Factory = "sc_droid_factory";

	private const string Bike = "swsc_clone_barc_trooper";

	private const string Ship = "swsc_clone_gunship_pilot";

	private const string Droideka = "separatist_droideka_test";

	private string origin = "";

	public static Services Instance;

	private string custody = "";

	private string factorySave = "";

	private readonly Dictionary<string, double> factoryNext = new Dictionary<string, double>();

	private readonly Dictionary<string, string> proxies = new Dictionary<string, string>();

	private readonly HashSet<string> retired = new HashSet<string>();

	private bool sweeping;

	private bool done;

	private string tracker = "";

	private string preview = "";

	private const string ListMenu = "sc_postings";

	private const string Detail = "sc_contract";

	private string[] slots = new string[15];

	private bool Named => !string.IsNullOrEmpty(tracker);

	private BountyHunterBehavior Jobs => Campaign.Current.GetCampaignBehavior<BountyHunterBehavior>();

	private bool Open => !string.IsNullOrEmpty(origin);

	public Services()
	{
		Instance = this;
	}

	private static bool Generated(BountyTarget t)
	{
		if (t != null && !t.IsPlayerBounty)
		{
			if (!t.IsSettlementAnchored && !t.IsPatrolBounty && !t.IsAlleyBounty && !t.IsHideoutBounty && !t.IsTavernBounty)
			{
				return t.IsInSettlementBounty;
			}
			return true;
		}
		return false;
	}

	private static string Category(BountyTarget t)
	{
		if (!t.IsPatrolBounty)
		{
			if (!t.IsAlleyBounty)
			{
				if (!t.IsHideoutBounty)
				{
					if (!t.IsTavernBounty)
					{
						if (!t.IsInSettlementBounty)
						{
							return "gang";
						}
						return "fugitive";
					}
					return "tavern";
				}
				return "hideout";
			}
			return "alley";
		}
		return "patrol";
	}

	public CharacterObject Proxy(BountyTarget t)
	{
		if (t == null || !proxies.TryGetValue(t.TrackerId, out var value))
		{
			return null;
		}
		return Troop(value);
	}

	public bool HasProxy(Hero h)
	{
		BountyTarget t = Jobs?.GetCapturedAwaitingTurnIn().FirstOrDefault((BountyTarget b) => b.TargetHero == h);
		CharacterObject characterObject = Proxy(t);
		if (characterObject != null)
		{
			return MobileParty.MainParty.PrisonRoster.GetTroopCount(characterObject) > 0;
		}
		return false;
	}

	private void LoadCustody()
	{
		proxies.Clear();
		retired.Clear();
		string[] array = (custody ?? "").Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(new char[1] { '|' });
			if (array2.Length == 2)
			{
				if (array2[0] == "retired")
				{
					retired.Add(array2[1]);
				}
				else
				{
					proxies[array2[0]] = array2[1];
				}
			}
		}
	}

	private void SaveCustody()
	{
		custody = string.Join(";", proxies.Select((KeyValuePair<string, string> p) => p.Key + "|" + p.Value).Concat(retired.Select((string id) => "retired|" + id)));
	}

	private void Sweep()
	{
		if (sweeping || Jobs == null || MobileParty.MainParty == null || Mission.Current != null || Campaign.Current.ConversationManager.IsConversationInProgress)
		{
			return;
		}
		sweeping = true;
		try
		{
			TroopRoster roster = MobileParty.MainParty.PrisonRoster;
			foreach (BountyTarget t in Jobs.GetCapturedAwaitingTurnIn().ToList())
			{
				if (!Generated(t) || t.TargetHero == null || string.IsNullOrEmpty(t.TrackerId))
				{
					continue;
				}
				if (proxies.TryGetValue(t.TrackerId, out var value))
				{
					CharacterObject characterObject = Troop(value);
					if (characterObject == null || roster.GetTroopCount(characterObject) <= 0)
					{
						retired.Add(value);
						proxies.Remove(t.TrackerId);
						t.Status = BountyStatus.Expired;
						Jobs.UntrackBounty(t);
						t.AssociatedQuest?.CompleteBountyQuest(success: false);
						Say("Bounty prisoner no longer in custody. Contract lost.");
					}
					continue;
				}
				Hero targetHero = t.TargetHero;
				if (roster.GetTroopCount(targetHero.CharacterObject) <= 0)
				{
					continue;
				}
				string text = (from i in Enumerable.Range(1, 64)
					select "sc_bounty_prisoner_" + Category(t) + "_" + i.ToString("00")).FirstOrDefault((string k) => !retired.Contains(k) && !proxies.ContainsValue(k) && Troop(k) != null && roster.GetTroopCount(Troop(k)) == 0);
				if (text == null)
				{
					continue;
				}
				CharacterObject characterObject2 = Troop(text);
				int troopCount = roster.GetTroopCount(characterObject2);
				roster.AddToCounts(characterObject2, 1);
				if (roster.GetTroopCount(characterObject2) != troopCount + 1)
				{
					continue;
				}
				try
				{
					if (roster.GetTroopCount(targetHero.CharacterObject) > 0)
					{
						roster.AddToCounts(targetHero.CharacterObject, -1);
					}
					targetHero.ChangeState(Hero.CharacterStates.Disabled);
					proxies[t.TrackerId] = text;
					Debug.Print("[SC Custody] Converted " + targetHero.Name?.ToString() + " to ordinary prisoner " + text);
				}
				catch (Exception ex)
				{
					roster.AddToCounts(characterObject2, -1);
					if (roster.GetTroopCount(targetHero.CharacterObject) <= 0)
					{
						targetHero.ChangeState(Hero.CharacterStates.Prisoner);
						roster.AddToCounts(targetHero.CharacterObject, 1);
					}
					proxies.Remove(t.TrackerId);
					Debug.Print("[SC Custody] Conversion failed: " + ex.Message);
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.Print("[SC Custody] " + ex2.Message);
		}
		finally
		{
			SaveCustody();
			sweeping = false;
		}
	}

	public bool RestoreForTurnIn(BountyTarget t)
	{
		if (t == null || !proxies.ContainsKey(t.TrackerId))
		{
			return true;
		}
		CharacterObject characterObject = Proxy(t);
		if (characterObject == null)
		{
			return false;
		}
		TroopRoster prisonRoster = MobileParty.MainParty.PrisonRoster;
		if (prisonRoster.GetTroopCount(characterObject) <= 0)
		{
			Sweep();
			Say("Bring this prisoner back before claiming the reward.");
			return false;
		}
		Hero targetHero = t.TargetHero;
		try
		{
			targetHero.ChangeState(Hero.CharacterStates.Prisoner);
			targetHero.CaptivityStartTime = CampaignTime.Now;
			prisonRoster.AddToCounts(targetHero.CharacterObject, 1);
			if (prisonRoster.GetTroopCount(targetHero.CharacterObject) <= 0)
			{
				targetHero.ChangeState(Hero.CharacterStates.Disabled);
				return false;
			}
			prisonRoster.AddToCounts(characterObject, -1);
			proxies.Remove(t.TrackerId);
			SaveCustody();
			return true;
		}
		catch (Exception ex)
		{
			if (prisonRoster.GetTroopCount(characterObject) == 0)
			{
				prisonRoster.AddToCounts(characterObject, 1);
			}
			if (prisonRoster.GetTroopCount(targetHero.CharacterObject) > 0)
			{
				prisonRoster.AddToCounts(targetHero.CharacterObject, -1);
			}
			targetHero.ChangeState(Hero.CharacterStates.Disabled);
			Debug.Print("[SC Custody] Turn-in restore failed: " + ex.Message);
			return false;
		}
	}

	private BountyTarget Find(string id)
	{
		if (Jobs != null && !string.IsNullOrEmpty(id))
		{
			return Jobs.FindBountyByTrackerId(id);
		}
		return null;
	}

	private static bool Held(BountyTarget t)
	{
		if (t != null && t.TargetHero != null && t.TargetHero.CharacterObject != null)
		{
			if (MobileParty.MainParty.PrisonRoster.GetTroopCount(t.TargetHero.CharacterObject) <= 0)
			{
				if (Instance != null)
				{
					return Instance.HasProxy(t.TargetHero);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static bool Valid(BountyTarget t)
	{
		if (t != null && !t.IsPlayerBounty && t.TargetHero != null && t.TargetHero.IsAlive && t.BountyValue > 0 && !string.IsNullOrEmpty(t.TrackerId))
		{
			if (t.Status != BountyStatus.Captured)
			{
				if (t.Status == BountyStatus.Active && !t.IsExpired)
				{
					if (t.IsSettlementAnchored)
					{
						return Settlement.Find(t.TargetSettlementId) != null;
					}
					return true;
				}
				return false;
			}
			return Held(t);
		}
		return false;
	}

	private static string Kind(BountyTarget t)
	{
		if (!t.IsPatrolBounty)
		{
			if (!t.IsAlleyBounty)
			{
				if (!t.IsHideoutBounty)
				{
					if (!t.IsTavernBounty)
					{
						if (!t.IsInSettlementBounty)
						{
							if (!t.IsSettlementAnchored)
							{
								return "Wanted Criminal";
							}
							return "Gang Leader";
						}
						return "Hidden Fugitive";
					}
					return "Tavern Gang Boss";
				}
				return "Hideout Boss";
			}
			return "Alley Boss";
		}
		return "Separatist Patrol";
	}

	private static string Describe(BountyTarget t, string home)
	{
		string text = (t.IsSettlementAnchored ? (" near " + Settlement.Find(t.TargetSettlementId).Name) : " in the field");
		return Kind(t) + " - " + t.TargetHero.Name?.ToString() + "\n" + ((t.Status == BountyStatus.Captured) ? "Prisoner in custody." : ("Capture alive" + text + " within " + t.ExpiryDate.RemainingDaysFromNow.ToString("0.0") + " days.")) + "\nBring the prisoner back to " + home + " for " + t.BountyValue + " credits.";
	}

	private void ResetJob()
	{
		BountyTarget bountyTarget = Find(tracker);
		if (bountyTarget != null && bountyTarget.IsTracked)
		{
			Jobs.UntrackBounty(bountyTarget);
		}
		origin = "";
		tracker = "";
		done = false;
	}

	private void Listings(MenuCallbackArgs a)
	{
		Array.Clear(slots, 0, slots.Length);
		int num = 0;
		if (Jobs != null)
		{
			foreach (BountyTarget item in Jobs.GetCapturedAwaitingTurnIn().Concat(Jobs.GetActiveBounties()).Where(Valid)
				.Take(slots.Length))
			{
				slots[num] = item.TrackerId;
				MBTextManager.SetTextVariable("SC_POST_" + num, Kind(item) + " - " + item.TargetHero.Name?.ToString() + " (" + item.BountyValue + " credits)");
				num++;
			}
		}
		MBTextManager.SetTextVariable("SC_AVAILABLE", (num == 0) ? "No named contracts available. Check back later." : "Select a contract to review it.");
	}

	private void Take(MenuCallbackArgs a)
	{
		BountyTarget bountyTarget = Find(preview);
		if (!Open && Town(a) && Valid(bountyTarget))
		{
			tracker = bountyTarget.TrackerId;
			origin = Settlement.CurrentSettlement.StringId;
			done = false;
			if (!bountyTarget.IsTracked && bountyTarget.Status == BountyStatus.Active)
			{
				try
				{
					Jobs.TrackBounty(bountyTarget);
				}
				catch (Exception ex)
				{
					Debug.Print("[SC City] " + ex);
					Say("Map tracking unavailable. Check the board for details.");
				}
			}
			Say("Contract accepted. Bring " + bountyTarget.TargetHero.Name?.ToString() + " alive to " + Name() + ".");
		}
		Back(a);
	}

	private void Contracts(CampaignGameStarter c)
	{
		c.AddGameMenuOption("sc_local_bounty", "sc_more", "Browse named bounties", (MenuCallbackArgs a) => !Open && Jobs != null, (MenuCallbackArgs a) =>
		{
			GameMenu.SwitchToMenu("sc_postings");
		});
		c.AddGameMenu("sc_postings", "{SC_AVAILABLE}", Listings);
		for (int num = 0; num < slots.Length; num++)
		{
			int k = num;
			c.AddGameMenuOption("sc_postings", "sc_post_" + k, "{SC_POST_" + k + "}", (MenuCallbackArgs a) => slots[k] != null, (MenuCallbackArgs a) =>
			{
				preview = slots[k];
				GameMenu.SwitchToMenu("sc_contract");
			});
		}
		c.AddGameMenuOption("sc_postings", "sc_return", "Back", (MenuCallbackArgs a) => true, Show, isLeave: true);
		c.AddGameMenu("sc_contract", "{SC_DETAILS}", (MenuCallbackArgs a) =>
		{
			BountyTarget t = Find(preview);
			MBTextManager.SetTextVariable("SC_DETAILS", Valid(t) ? (Describe(t, Settlement.CurrentSettlement.Name.ToString()) + "\nAccept this contract?") : "Contract unavailable.");
		});
		c.AddGameMenuOption("sc_contract", "sc_take", "Yes", (MenuCallbackArgs a) => !Open && Valid(Find(preview)), Take);
		c.AddGameMenuOption("sc_contract", "sc_skip", "No", (MenuCallbackArgs a) => true, (MenuCallbackArgs a) =>
		{
			GameMenu.SwitchToMenu("sc_postings");
		}, isLeave: true);
	}

	public override void SyncData(IDataStore data)
	{
		if (data.IsSaving)
		{
			SaveCustody();
		}
		data.SyncData("sc_bounty_custody_v1", ref custody);
		if (data.IsLoading)
		{
			LoadCustody();
		}
		data.SyncData("sc_named_tracker_v1", ref tracker);
		data.SyncData("sc_local_bounty_origin_v1", ref origin);
		data.SyncData("sc_local_bounty_ready_v1", ref done);
		if (data.IsSaving)
		{
			factorySave = string.Join(";", factoryNext.Select((KeyValuePair<string, double> k) => k.Key + "|" + k.Value.ToString("R", CultureInfo.InvariantCulture)));
		}
		data.SyncData("sc_factory_stock_v1", ref factorySave);
		if (!data.IsLoading)
		{
			return;
		}
		factoryNext.Clear();
		string[] array = (factorySave ?? "").Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		for (int num = 0; num < array.Length; num++)
		{
			string[] array2 = array[num].Split(new char[1] { '|' });
			if (array2.Length == 2 && double.TryParse(array2[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && !double.IsNaN(result) && !double.IsInfinity(result))
			{
				factoryNext[array2[0]] = result;
			}
		}
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Menus);
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, Sweep);
		CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this, Wire);
		CampaignEvents.MapEventEnded.AddNonSerializedListener(this, End);
		CampaignEvents.SettlementEntered.AddNonSerializedListener(this, Enter);
	}

	private static void Say(string text)
	{
		InformationManager.DisplayMessage(new InformationMessage(text));
	}

	private static bool Town(MenuCallbackArgs a)
	{
		return Settlement.CurrentSettlement?.IsTown ?? false;
	}

	private static void Back(MenuCallbackArgs a)
	{
		GameMenu.SwitchToMenu("town");
	}

	private static void Show(MenuCallbackArgs a)
	{
		GameMenu.SwitchToMenu("sc_local_bounty");
	}

	private void Wire(CampaignGameStarter c)
	{
		c.AddGameMenuOption("town", "sc_local_patrol_board", "Local Patrol Contract", Town, Show, isLeave: false, 5);
		Debug.Print("[SC City] Native Gauntlet Bounty Board restored; Local Patrol Contract added separately.");
	}

	private string Name()
	{
		Settlement settlement = Settlement.Find(origin);
		if (settlement != null)
		{
			return settlement.Name.ToString();
		}
		return origin;
	}

	private void BoardInit(MenuCallbackArgs a)
	{
		Sweep();
		if (Named && !Valid(Find(tracker)))
		{
			ResetJob();
			Say("Contract no longer available.");
		}
		string text;
		if (Named)
		{
			text = Describe(Find(tracker), Name());
		}
		else if (Open)
		{
			text = ((!done) ? ("Defeat one bandit party in a field battle. Return to " + Name() + " for " + 500 + " credits.") : ("Bounty complete. Return to " + Name() + " to collect " + 500 + " credits automatically."));
		}
		else
		{
			text = "Defeat one bandit party in a field battle, then return to " + Settlement.CurrentSettlement.Name?.ToString() + " for " + 500 + " credits. Accept this bounty?";
		}
		MBTextManager.SetTextVariable("SC_LOCAL_JOB", text);
	}

	private void Accept(MenuCallbackArgs a)
	{
		if (!Open && Town(a))
		{
			origin = Settlement.CurrentSettlement.StringId;
			done = false;
			Say("Bounty accepted. Defeat a bandit party and return to " + Name() + ".");
		}
		Back(a);
	}

	private void End(MapEvent e)
	{
		if (Named || !Open || done || e == null || !e.IsFieldBattle || e.WinningSide < BattleSideEnum.Defender || e.DefeatedSide < BattleSideEnum.Defender)
		{
			return;
		}
		MapEventSide mapEventSide = e.GetMapEventSide(e.WinningSide);
		MapEventSide mapEventSide2 = e.GetMapEventSide(e.DefeatedSide);
		if (mapEventSide == null || mapEventSide2 == null || !mapEventSide.IsMainPartyAmongParties())
		{
			return;
		}
		foreach (MapEventParty party2 in mapEventSide2.Parties)
		{
			PartyBase party = party2.Party;
			if (party != null && party.MobileParty != null && Rules.Win(Open, done, e.IsFieldBattle, playerWon: true, party.MobileParty.IsBandit))
			{
				done = true;
				Say("Bounty complete! Return to " + Name() + " for " + 500 + " credits.");
				break;
			}
		}
	}

	private void Enter(MobileParty party, Settlement town, Hero hero)
	{
		if (party == MobileParty.MainParty)
		{
			Sweep();
		}
		if (Named)
		{
			if (town != null && party != null && party == MobileParty.MainParty && !(town.StringId != origin))
			{
				BountyTarget bountyTarget = Find(tracker);
				if (Valid(bountyTarget) && bountyTarget.Status == BountyStatus.Captured)
				{
					ResetJob();
					Jobs.TurnInBounty(bountyTarget);
				}
			}
		}
		else if (town != null && party != null && Rules.Pay(origin, town.StringId, done, party == MobileParty.MainParty))
		{
			GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, 500);
			origin = "";
			done = false;
			Say("Bounty paid at " + town.Name?.ToString() + ". Received " + 500 + " credits.");
		}
	}

	private static CharacterObject Troop(string id)
	{
		return MBObjectManager.Instance.GetObject<CharacterObject>(id);
	}

	private static string Check(CharacterObject troop, int price)
	{
		PartyBase mainParty = PartyBase.MainParty;
		return Rules.Problem(Hero.MainHero.Gold, mainParty.NumberOfAllMembers, mainParty.PartySizeLimit, price, troop != null);
	}

	public static bool IsFactoryKingdom(string id)
	{
		if (!(id == "separatist") && !(id == "trade_federation"))
		{
			return id == "techno_union";
		}
		return true;
	}

	private static bool FactoryTown(MenuCallbackArgs a)
	{
		Settlement currentSettlement = Settlement.CurrentSettlement;
		if (currentSettlement != null && currentSettlement.IsTown)
		{
			return IsFactoryKingdom((currentSettlement.MapFaction as Kingdom)?.StringId);
		}
		return false;
	}

	private double FactoryDaysRemaining()
	{
		Settlement currentSettlement = Settlement.CurrentSettlement;
		if (currentSettlement == null)
		{
			return 0.0;
		}
		if (!factoryNext.TryGetValue(currentSettlement.StringId, out var value))
		{
			return 0.0;
		}
		return Math.Max(0.0, value - CampaignTime.Now.ToDays);
	}

	private string FactoryStockProblem()
	{
		double num = FactoryDaysRemaining();
		if (!(num > 0.0))
		{
			return null;
		}
		return "Out of stock. Next Droideka in " + Math.Ceiling(num) + " campaign day(s).";
	}

	private void FactoryInit(MenuCallbackArgs a)
	{
		MBTextManager.SetTextVariable("SC_FUNDS", Hero.MainHero.Gold);
		string text = FactoryStockProblem();
		MBTextManager.SetTextVariable("SC_FACTORY_STOCK", text ?? "Stock: 1 Droideka available.");
	}

	private void Offer(CampaignGameStarter c, string id, string label, int cost, string menu = "sc_vehicle_workshop", Func<MenuCallbackArgs, bool> allowed = null)
	{
		c.AddGameMenuOption(menu, "sc_buy_" + id, label + " for " + cost, (MenuCallbackArgs a) =>
		{
			if (allowed != null && !allowed(a))
			{
				return false;
			}
			string text = ((id == "separatist_droideka_test") ? FactoryStockProblem() : null) ?? Check(Troop(id), cost);
			a.IsEnabled = text == null;
			if (text != null)
			{
				a.Tooltip = new TextObject(text);
			}
			return true;
		}, (MenuCallbackArgs a) =>
		{
			if (Town(a) && (allowed == null || allowed(a)))
			{
				CharacterObject characterObject = Troop(id);
				string text = ((id == "separatist_droideka_test") ? FactoryStockProblem() : null) ?? Check(characterObject, cost);
				if (text != null)
				{
					Say(text);
				}
				else
				{
					TroopRoster memberRoster = MobileParty.MainParty.MemberRoster;
					int troopCount = memberRoster.GetTroopCount(characterObject);
					memberRoster.AddToCounts(characterObject, 1);
					if (memberRoster.GetTroopCount(characterObject) != troopCount + 1)
					{
						Say("Recruitment failed. No credits charged.");
					}
					else
					{
						GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, cost);
						if (id == "separatist_droideka_test")
						{
							factoryNext[Settlement.CurrentSettlement.StringId] = CampaignTime.Now.ToDays + 7.0;
						}
						Say(characterObject.Name?.ToString() + " joined your party for " + cost + " credits.");
						GameMenu.SwitchToMenu(menu);
					}
				}
			}
		});
	}

	private void Menus(CampaignGameStarter c)
	{
		c.AddGameMenu("sc_local_bounty", "{SC_LOCAL_JOB}", BoardInit);
		c.AddGameMenuOption("sc_local_bounty", "sc_accept", "Yes", (MenuCallbackArgs a) => !Open, Accept);
		Contracts(c);
		c.AddGameMenuOption("sc_local_bounty", "sc_decline", "No", (MenuCallbackArgs a) => !Open, Back, isLeave: true);
		c.AddGameMenuOption("sc_local_bounty", "sc_cancel", "Abandon bounty", (MenuCallbackArgs a) => Open && !done, (MenuCallbackArgs a) =>
		{
			ResetJob();
			Back(a);
		});
		c.AddGameMenuOption("sc_local_bounty", "sc_back", "Leave", (MenuCallbackArgs a) => Open, Back, isLeave: true);
		c.AddGameMenuOption("town", "sc_workshop", "Enter Vehicle Workshop", Town, (MenuCallbackArgs a) =>
		{
			GameMenu.SwitchToMenu("sc_vehicle_workshop");
		}, isLeave: false, 5);
		c.AddGameMenu("sc_vehicle_workshop", "Vehicle Workshop\nCredits available: {SC_FUNDS}\nEach purchase adds one troop to your party.", (MenuCallbackArgs a) =>
		{
			MBTextManager.SetTextVariable("SC_FUNDS", Hero.MainHero.Gold);
		});
		Offer(c, "swsc_clone_barc_trooper", "Buy Speeder Troop", 250);
		Offer(c, "swsc_clone_gunship_pilot", "Buy LAAT Gunship", 10000);
		c.AddGameMenuOption("town", "sc_factory", "Enter Droid Factory", FactoryTown, (MenuCallbackArgs a) =>
		{
			if (FactoryTown(a))
			{
				GameMenu.SwitchToMenu("sc_droid_factory");
			}
		}, isLeave: false, 5);
		c.AddGameMenu("sc_droid_factory", "Droid Factory\nCredits available: {SC_FUNDS}\n{SC_FACTORY_STOCK}\nOne Droideka replenished every 7 campaign days after purchase.", FactoryInit);
		Offer(c, "separatist_droideka_test", "Buy Droideka", 2500, "sc_droid_factory", FactoryTown);
		c.AddGameMenuOption("sc_droid_factory", "sc_factory_leave", "Leave", (MenuCallbackArgs a) => true, Back, isLeave: true);
		c.AddGameMenuOption("sc_vehicle_workshop", "sc_shop_leave", "Leave", (MenuCallbackArgs a) => true, Back, isLeave: true);
	}
}
