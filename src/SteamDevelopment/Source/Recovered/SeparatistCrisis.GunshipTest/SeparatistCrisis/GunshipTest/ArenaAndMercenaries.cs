using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.GunshipTest;

public sealed class ArenaAndMercenaries : CampaignBehaviorBase
{
	internal const string TrainerId = "sc_wandering_force_adept";

	internal const string BrokerId = "sc_elite_mercenary_broker";

	private static ArenaAndMercenaries Current;

	private static bool capacityHook;

	private string trainerTown = "";

	private float nextLesson;

	private bool trainingActive;

	private bool trainingQueued;

	private bool confirmingAbort;

	private int trainingPower;

	private float trainingHours;

	private const string TrainingMenu = "sc_force_training_wait";

	private static readonly string[] Powers = new string[3] { "Force Push", "Force Choke", "Force Lightning" };

	private bool firstConquest;

	private string serviceTown = "";

	private MobileParty band;

	private int bandTier;

	private int mode;

	private string targetSettlement = "";

	private float expires;

	private float nextRoute;

	private bool choosing;

	private static readonly int[] Prices = new int[3] { 5000, 15000, 25000 };

	private static readonly int[] Sizes = new int[3] { 20, 45, 75 };

	private static readonly string[] Names = new string[3] { "Scout company", "Veteran company", "Elite company" };

	private static readonly string[][] TroopIds = new string[3][]
	{
		new string[2] { "sc_goal_neutral_spec_1", "sc_goal_neutral_spec_2" },
		new string[2] { "sc_goal_neutral_spec_2", "sc_goal_neutral_spec_3" },
		new string[2] { "sc_goal_neutral_spec_4", "sc_goal_neutral_spec_5" }
	};

	internal static bool ShouldPlaceTrainer
	{
		get
		{
			if (Current != null && Settlement.CurrentSettlement?.StringId == Current.trainerTown)
			{
				return !string.IsNullOrEmpty(Current.trainerTown);
			}
			return false;
		}
	}

	internal static bool ShouldWatchArena
	{
		get
		{
			if (Current != null)
			{
				return Settlement.CurrentSettlement?.IsTown ?? false;
			}
			return false;
		}
	}

	internal static bool TrainingQueued
	{
		get
		{
			if (Current != null && Current.trainingActive && Current.trainingQueued)
			{
				return ShouldPlaceTrainer;
			}
			return false;
		}
	}

	private static float Day => (float)CampaignTime.Now.ToDays;

	private bool HasBand
	{
		get
		{
			if (band != null && band.IsActive)
			{
				return band.MemberRoster.TotalManCount > 0;
			}
			return false;
		}
	}

	private float Progress => Math.Max(0f, Math.Min(1f, trainingHours / 72f));

	public override void RegisterEvents()
	{
		Current = this;
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Session);
		CampaignEvents.LocationCharactersAreReadyToSpawnEvent.AddNonSerializedListener(this, AddLocationCharacters);
		CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this, OwnerChanged);
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, Tick);
	}

	public override void SyncData(IDataStore store)
	{
		store.SyncData("sc_force_trainer_town", ref trainerTown);
		store.SyncData("sc_force_trainer_next_lesson", ref nextLesson);
		store.SyncData("sc_force_training_active", ref trainingActive);
		store.SyncData("sc_force_training_queued", ref trainingQueued);
		store.SyncData("sc_force_training_power", ref trainingPower);
		store.SyncData("sc_force_training_hours", ref trainingHours);
		store.SyncData("sc_merc_first_conquest", ref firstConquest);
		store.SyncData("sc_merc_service_town", ref serviceTown);
		store.SyncData("sc_merc_active_party", ref band);
		store.SyncData("sc_merc_band_tier", ref bandTier);
		store.SyncData("sc_merc_order_mode", ref mode);
		store.SyncData("sc_merc_order_settlement", ref targetSettlement);
		store.SyncData("sc_merc_contract_expiry", ref expires);
		store.SyncData("sc_merc_next_route", ref nextRoute);
	}

	internal static void CheckMapTraining()
	{
		if (Current == null || Campaign.Current == null || !Current.trainingActive || Campaign.Current.ConversationManager.IsConversationInProgress)
		{
			return;
		}
		if (Game.Current?.GameStateManager.ActiveState is MapState && !ShouldPlaceTrainer)
		{
			Current.trainingActive = (Current.trainingQueued = false);
			Say("Force training interrupted. No power learned.");
		}
		else if (TrainingQueued && Game.Current?.GameStateManager.ActiveState is MapState { AtMenu: not false, MenuContext: var menuContext })
		{
			if (menuContext?.GameMenu?.StringId == "sc_force_training_wait")
			{
				Current.trainingQueued = false;
				return;
			}
			Current.trainingQueued = false;
			GameMenu.SwitchToMenu("sc_force_training_wait");
		}
	}

	private static void Say(string msg)
	{
		InformationManager.DisplayMessage(new InformationMessage(msg));
	}

	private static Settlement Find(string id)
	{
		return Settlement.All.FirstOrDefault((Settlement s) => s.StringId == id);
	}

	private static bool IsFriendly(Settlement s)
	{
		if (s != null && s.IsFortification && s.MapFaction != null && Clan.PlayerClan != null)
		{
			if (s.OwnerClan != Clan.PlayerClan)
			{
				return s.MapFaction == Clan.PlayerClan.MapFaction;
			}
			return true;
		}
		return false;
	}

	private bool AtBroker()
	{
		if (firstConquest && Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.StringId == serviceTown)
		{
			return IsFriendly(Settlement.CurrentSettlement);
		}
		return false;
	}

	private static bool Talking(string id)
	{
		return CharacterObject.OneToOneConversationCharacter?.StringId == id;
	}

	private static bool IsArenaMaster()
	{
		CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
		if (oneToOneConversationCharacter == null)
		{
			return false;
		}
		return oneToOneConversationCharacter.Occupation == Occupation.ArenaMaster;
	}

	private void Session(CampaignGameStarter starter)
	{
		Current = this;
		choosing = false;
		InstallCapacity();
		if (!firstConquest)
		{
			Settlement settlement = Clan.PlayerClan.Settlements.FirstOrDefault((Settlement s) => s.IsFortification);
			if (settlement != null)
			{
				Unlock(settlement, notification: false);
			}
		}
		EnsureBroker();
		starter.AddPlayerLine("sc_force_rumor", "arena_master_talk", "sc_force_rumor_reply", "I've heard whispers of someone who can teach the Force. Is there any truth to it?", IsArenaMaster, Discover, 150);
		starter.AddDialogLine("sc_force_rumor_answer", "sc_force_rumor_reply", "arena_master_talk", "There is a wandering adept. Seek the one in robes at {SC_FORCE_TOWN}'s arena. Say nothing of it outside these walls.", RumorText, null, 150);
		starter.AddDialogLine("sc_force_trainer_start", "start", "sc_force_trainer_menu", "The Force is not the privilege of a single order. Tell me, what do you seek?", () => Talking("sc_wandering_force_adept"), null, 1000);
		for (int num = 0; num < Powers.Length; num++)
		{
			int power = num;
			starter.AddPlayerLine("sc_force_train_" + num, "sc_force_trainer_menu", "sc_force_train_confirm_" + num, "Teach me " + Powers[num] + ".", () => !trainingActive && !Knows(power) && ForceReady(), null, 150);
			starter.AddDialogLine("sc_force_confirm_" + num, "sc_force_train_confirm_" + num, "sc_force_train_choice_" + num, "This requires three uninterrupted days of training. If you leave early, the lesson will be lost. Are you ready?", null, null, 150);
			starter.AddPlayerLine("sc_force_accept_" + num, "sc_force_train_choice_" + num, "close_window", "I am ready.", () => !trainingActive && !Knows(power), () =>
			{
				BeginTraining(power);
			}, 150);
			starter.AddPlayerLine("sc_force_decline_" + num, "sc_force_train_choice_" + num, "sc_force_trainer_menu", "Not yet.", null, null);
		}
		starter.AddWaitGameMenu("sc_force_training_wait", "You are studying with the wandering Force adept.", WaitInit, (MenuCallbackArgs args) => trainingActive, (MenuCallbackArgs args) =>
		{
			FinishTraining();
		}, WaitTick, GameMenu.MenuAndOptionType.WaitMenuShowProgressAndHoursOption, GameMenu.MenuOverlayType.SettlementWithCharacters, 72f);
		starter.AddGameMenuOption("sc_force_training_wait", "sc_force_interrupt", "Interrupt training", (MenuCallbackArgs args) =>
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Leave;
			return trainingActive;
		}, (MenuCallbackArgs args) =>
		{
			ConfirmAbort(args);
		}, isLeave: true);
		starter.AddGameMenuOption("town", "sc_force_resume_training", "Resume Force training", (MenuCallbackArgs args) =>
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
			return trainingActive && ShouldPlaceTrainer;
		}, (MenuCallbackArgs args) =>
		{
			trainingQueued = false;
			GameMenu.SwitchToMenu("sc_force_training_wait");
		}, isLeave: false, 6);
		starter.AddPlayerLine("sc_force_trainer_leave", "sc_force_trainer_menu", "close_window", "I'll be going.", null, null);
		starter.AddDialogLine("sc_merc_broker_start", "start", "sc_merc_broker_menu", "Commander. My people work for credits, not banners. We can patrol your territory, guard a particular settlement, or escort your force.", () => Talking("sc_elite_mercenary_broker"), null, 1000);
		starter.AddPlayerLine("sc_merc_broker_contract", "sc_merc_broker_menu", "close_window", "Let's discuss a contract.", () => AtBroker(), ShowService, 150);
		starter.AddPlayerLine("sc_merc_broker_leave", "sc_merc_broker_menu", "close_window", "Not right now.", null, null);
		string[] array = new string[2] { "town", "castle" };
		foreach (string text in array)
		{
			starter.AddGameMenuOption(text, "sc_merc_contract_" + text, "Speak with the elite mercenary broker", (MenuCallbackArgs args) =>
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
				return AtBroker();
			}, (MenuCallbackArgs args) =>
			{
				ShowService();
			}, isLeave: false, 6);
		}
	}

	private bool RumorText()
	{
		Settlement settlement = Find(trainerTown);
		MBTextManager.SetTextVariable("SC_FORCE_TOWN", settlement?.Name ?? new TextObject("this settlement"));
		return settlement != null;
	}

	private void Discover()
	{
		if (string.IsNullOrEmpty(trainerTown))
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			if (currentSettlement != null && currentSettlement.IsTown)
			{
				trainerTown = currentSettlement.StringId;
				Say("Rumor discovered: a Force adept is in the arena at " + currentSettlement.Name?.ToString() + ". Look near the regular trainer.");
			}
		}
	}

	private static FieldInfo LearnedField(out object study)
	{
		study = null;
		Type type = AccessTools.TypeByName("SeparatistCrisis.Force.ForceStudy");
		if (type == null)
		{
			return null;
		}
		study = AccessTools.Field(type, "Current")?.GetValue(null);
		return AccessTools.Field(type, "_learned");
	}

	private static bool ForceReady()
	{
		try
		{
			object study;
			return LearnedField(out study) != null && study != null;
		}
		catch
		{
			return false;
		}
	}

	private static bool Knows(int power)
	{
		try
		{
			FieldInfo fieldInfo = LearnedField(out var study);
			return study != null && fieldInfo != null && ((int)fieldInfo.GetValue(study) & (1 << power)) != 0;
		}
		catch
		{
			return false;
		}
	}

	private void BeginTraining(int power)
	{
		if (!trainingActive && ShouldPlaceTrainer && ForceReady() && !Knows(power))
		{
			trainingPower = power;
			trainingActive = true;
			trainingQueued = true;
			trainingHours = 0f;
			Say("Training begins: " + Powers[power] + " (three campaign days).");
		}
	}

	private void WaitInit(MenuCallbackArgs args)
	{
		GameMenu gameMenu = args.MenuContext.GameMenu;
		gameMenu.SetTargetedWaitingTimeAndInitialProgress(72f, Progress);
		gameMenu.StartWait();
	}

	private void WaitTick(MenuCallbackArgs args, CampaignTime dt)
	{
		if (trainingActive && !confirmingAbort)
		{
			trainingHours = Math.Min(72f, trainingHours + Math.Max(0f, (float)dt.ToHours));
			args.MenuContext.GameMenu.SetProgressOfWaitingInMenu(Progress);
		}
	}

	private void ConfirmAbort(MenuCallbackArgs args)
	{
		if (trainingActive && !confirmingAbort)
		{
			confirmingAbort = true;
			GameMenu menu = args.MenuContext.GameMenu;
			menu.EndWait();
			InformationManager.ShowInquiry(new InquiryData("Wandering Force Adept", "Are you sure you want to stop training? You will lose all progress on this lesson.", isAffirmativeOptionShown: true, isNegativeOptionShown: true, "Yes", "No", () =>
			{
				confirmingAbort = false;
				trainingActive = (trainingQueued = false);
				Say("Training interrupted. No power learned.");
				GameMenu.SwitchToMenu("town");
			}, () =>
			{
				confirmingAbort = false;
				menu.StartWait();
			}), pauseGameActiveState: true);
		}
	}

	private void FinishTraining()
	{
		if (!trainingActive || confirmingAbort || Progress < 1f || !ShouldPlaceTrainer)
		{
			return;
		}
		try
		{
			FieldInfo fieldInfo = LearnedField(out var study);
			if (fieldInfo == null || study == null || trainingPower < 0 || trainingPower >= Powers.Length)
			{
				throw new InvalidOperationException("Force system unavailable.");
			}
			int num = (int)fieldInfo.GetValue(study);
			if ((num & (1 << trainingPower)) == 0)
			{
				fieldInfo.SetValue(study, num | (1 << trainingPower));
				Hero.MainHero.AddSkillXp(DefaultSkills.Bow, 250f);
				Say("Learned " + Powers[trainingPower] + ". Hold C to select a power, press B to activate.");
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Force Trainer] " + ex);
			Say("Force lesson could not be completed.");
		}
		trainingActive = (trainingQueued = false);
		GameMenu.SwitchToMenu("town");
	}

	private static void FixedBehaviors(IAgent agent)
	{
		try
		{
			SandBoxManager.Instance?.AgentBehaviorManager?.AddFixedCharacterBehaviors(agent);
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Services] fixed character: " + ex.Message);
		}
	}

	internal static LocationCharacter PutNpc(Location location, string id, string tag)
	{
		if (location == null)
		{
			return null;
		}
		LocationCharacter locationCharacter = location.GetCharacterList()?.FirstOrDefault((LocationCharacter c) => c.Character.StringId == id);
		if (locationCharacter != null)
		{
			return locationCharacter;
		}
		CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(id);
		if (characterObject == null)
		{
			return null;
		}
		Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(characterObject.Race, "_settlement");
		LocationCharacter locationCharacter2 = new LocationCharacter(new AgentData(new SimpleAgentOrigin(characterObject)).Monster(monsterWithSuffix).NoHorses(noHorses: true).Age(43), FixedBehaviors, tag, fixedLocation: true, LocationCharacter.CharacterRelations.Friendly, null, useCivilianEquipment: false, isFixedCharacter: true, null, isHidden: false, isVisualTracked: true);
		location.AddCharacter(locationCharacter2);
		return locationCharacter2;
	}

	private void AddLocationCharacters(Dictionary<string, int> unused)
	{
		try
		{
			Settlement currentSettlement = Settlement.CurrentSettlement;
			if (currentSettlement != null)
			{
				if (currentSettlement.StringId == trainerTown)
				{
					PutNpc(currentSettlement.LocationComplex.GetLocationWithId("arena"), "sc_wandering_force_adept", "spawnpoint_tournamentmaster");
				}
				if (AtBroker())
				{
					string id = (currentSettlement.IsTown ? "center" : "lordshall");
					PutNpc(currentSettlement.LocationComplex.GetLocationWithId(id), "sc_elite_mercenary_broker", currentSettlement.IsTown ? "npc_common" : "npc_common_limited");
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Services] location NPC: " + ex.Message);
		}
	}

	private void OwnerChanged(Settlement s, bool openClaim, Hero newOwner, Hero oldOwner, Hero capturer, ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail)
	{
		if (s != null && s.IsFortification)
		{
			if (!firstConquest && ((detail == ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail.BySiege && (capturer == Hero.MainHero || newOwner?.Clan == Clan.PlayerClan)) || (detail == ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail.ByKingDecision && newOwner?.Clan == Clan.PlayerClan)))
			{
				Unlock(s, notification: true);
			}
			if (firstConquest)
			{
				EnsureBroker();
			}
		}
	}

	private void Unlock(Settlement s, bool notification)
	{
		firstConquest = true;
		serviceTown = s.StringId;
		if (notification)
		{
			Say("Your first conquest has attracted an elite mercenary broker to " + s.Name?.ToString() + ". Visit the broker to hire a company.");
		}
	}

	private void EnsureBroker()
	{
		if (firstConquest && !IsFriendly(Find(serviceTown)))
		{
			Settlement settlement = Clan.PlayerClan.Settlements.FirstOrDefault(IsFriendly) ?? Settlement.All.FirstOrDefault(IsFriendly);
			if (settlement != null)
			{
				serviceTown = settlement.StringId;
			}
		}
	}

	private static void InstallCapacity()
	{
		if (capacityHook)
		{
			return;
		}
		try
		{
			Type type = AccessTools.TypeByName("SeparatistCrisis.Models.SCPartySizeLimitModel");
			MethodInfo methodInfo = ((type != null) ? AccessTools.Method(type, "GetPartyMemberSizeLimit") : null);
			if (methodInfo == null)
			{
				Debug.Print("[SC Mercenaries] size model not found.");
				return;
			}
			new Harmony("sc.mercenary.contract.capacity").Patch(methodInfo, null, new HarmonyMethod(typeof(ArenaAndMercenaries), "Capacity"));
			capacityHook = true;
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Mercenaries] capacity hook: " + ex.Message);
		}
	}

	private static void Capacity(PartyBase party, ref ExplainedNumber __result)
	{
		ArenaAndMercenaries current = Current;
		if (current != null && party != null && current.band != null && party.MobileParty == current.band)
		{
			int num = Sizes[Math.Max(0, Math.Min(2, current.bandTier))];
			if (__result.ResultNumber < (float)num)
			{
				__result.Add((float)num - __result.ResultNumber, new TextObject("Hired company capacity"));
			}
		}
	}

	private void Choose(string title, string text, List<InquiryElement> options, Action<object> result)
	{
		if (choosing)
		{
			return;
		}
		choosing = true;
		try
		{
			MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(title, text, options, isExitShown: true, 1, 1, "Confirm", "Cancel", (List<InquiryElement> selected) =>
			{
				choosing = false;
				if (selected != null && selected.Count == 1)
				{
					result(selected[0].Identifier);
				}
			}, (List<InquiryElement> canceled) =>
			{
				choosing = false;
			}, "", isSeachAvailable: true), pauseGameActiveState: true);
		}
		catch
		{
			choosing = false;
			throw;
		}
	}

	private void ShowService()
	{
		if (!AtBroker())
		{
			return;
		}
		if (!HasBand)
		{
			List<InquiryElement> list = new List<InquiryElement>();
			for (int i = 0; i < Prices.Length; i++)
			{
				list.Add(new InquiryElement(i, Names[i] + " | " + Sizes[i] + " mercenaries | " + Prices[i].ToString("N0") + " credits", null, Hero.MainHero.Gold >= Prices[i] && (i == 0 || capacityHook), "30-day contract; higher tiers have stronger troops."));
			}
			Choose("Mercenary contracts", "Hire one independent company. Each contract lasts 30 campaign days.", list, (object selected) =>
			{
				SelectOrders((int)selected, hiring: true);
			});
			return;
		}
		List<InquiryElement> options = new List<InquiryElement>
		{
			new InquiryElement(0, "Change assignment", null),
			new InquiryElement(1, "Extend contract by 30 days (" + Prices[bandTier].ToString("N0") + " credits)", null, Hero.MainHero.Gold >= Prices[bandTier], "Extends the existing company's contract; no replacement troops."),
			new InquiryElement(2, "Dismiss company (no refund)", null)
		};
		Choose("Manage " + Names[bandTier], band.MemberRoster.TotalManCount + " troops remaining; " + Math.Max(0, (int)Math.Ceiling(expires - Day)) + " days left.", options, (object selected) =>
		{
			if ((int)selected == 0)
			{
				SelectOrders(bandTier, hiring: false);
			}
			else if ((int)selected == 1)
			{
				Extend();
			}
			else if (band != null && band.MapEvent == null)
			{
				Dismiss("Mercenary contract ended.");
			}
			else
			{
				Say("The company is currently in battle and cannot be dismissed.");
			}
		});
	}

	private void SelectOrders(int tier, bool hiring)
	{
		List<InquiryElement> options = new List<InquiryElement>
		{
			new InquiryElement(1, "General patrol - patrol friendly territory", null),
			new InquiryElement(2, "Defend a specific settlement", null),
			new InquiryElement(3, "Follow my party", null)
		};
		Choose("Company orders", "Choose the assignment for the mercenary company.", options, (object selected) =>
		{
			int order = (int)selected;
			if (order == 2)
			{
				List<InquiryElement> list = (from s in Settlement.All.Where(IsFriendly)
					orderby s.Name.ToString()
					select new InquiryElement(s, s.Name.ToString(), null)).ToList();
				if (list.Count == 0)
				{
					Say("No friendly settlements available.");
				}
				else
				{
					Choose("Select settlement", "Choose a friendly settlement to patrol and defend.", list, (object chosen) =>
					{
						ApplyContract(tier, hiring, order, chosen as Settlement);
					});
				}
			}
			else
			{
				ApplyContract(tier, hiring, order, null);
			}
		});
	}

	private void ApplyContract(int tier, bool hiring, int order, Settlement selected)
	{
		if (!AtBroker() || tier < 0 || tier >= 3 || (order == 2 && !IsFriendly(selected)))
		{
			return;
		}
		if (!hiring)
		{
			if (HasBand)
			{
				mode = order;
				targetSettlement = selected?.StringId ?? "";
				nextRoute = 0f;
				OrderBand();
				Say("Mercenary orders updated.");
			}
		}
		else
		{
			if (HasBand || Hero.MainHero.Gold < Prices[tier])
			{
				return;
			}
			if (tier <= 0 || capacityHook)
			{
				MobileParty mobileParty = null;
				try
				{
					TroopRoster troopRoster = TroopRoster.CreateDummyTroopRoster();
					CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(TroopIds[tier][0]);
					CharacterObject characterObject2 = MBObjectManager.Instance.GetObject<CharacterObject>(TroopIds[tier][1]);
					if (characterObject == null || characterObject2 == null)
					{
						Say("Mercenary troop templates are missing.");
						return;
					}
					troopRoster.AddToCounts(characterObject, Sizes[tier] / 2);
					troopRoster.AddToCounts(characterObject2, Sizes[tier] - Sizes[tier] / 2);
					Settlement currentSettlement = Settlement.CurrentSettlement;
					mobileParty = CustomPartyComponent.CreateCustomPartyWithTroopRoster(currentSettlement.GatePosition, 0.5f, currentSettlement, new TextObject("Hired Mercenaries - " + Names[tier]), Clan.PlayerClan, troopRoster, TroopRoster.CreateDummyTroopRoster(), Hero.MainHero, "", "", 4.8f);
					if (mobileParty == null || !mobileParty.IsActive)
					{
						throw new InvalidOperationException("Could not create company.");
					}
					band = mobileParty;
					bandTier = tier;
					mode = order;
					targetSettlement = selected?.StringId ?? "";
					expires = Day + 30f;
					nextRoute = 0f;
					band.PartyTradeGold = Prices[tier];
					Supply();
					band.Ai.SetDoNotAttackMainParty(744);
					OrderBand();
					GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, Prices[tier]);
					Say(Names[tier] + " hired: " + Sizes[tier] + " mercenaries for 30 days.");
					return;
				}
				catch (Exception ex)
				{
					Debug.Print("[SC Mercenaries] hiring: " + ex);
					if (mobileParty != null && mobileParty.IsActive)
					{
						DestroyPartyAction.Apply(null, mobileParty);
					}
					band = null;
					Say("The mercenary contract could not be started. No fee charged.");
					return;
				}
			}
			Say("Company capacity service unavailable; no fee charged.");
		}
	}

	private void Extend()
	{
		if (AtBroker() && HasBand && Hero.MainHero.Gold >= Prices[bandTier])
		{
			GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, Prices[bandTier]);
			expires = Math.Max(Day, expires) + 30f;
			band.PartyTradeGold += Prices[bandTier];
			Say("Mercenary contract extended by 30 days.");
		}
	}

	private void Dismiss(string message)
	{
		MobileParty mobileParty = band;
		band = null;
		expires = 0f;
		targetSettlement = "";
		mode = 0;
		if (mobileParty != null && mobileParty.IsActive)
		{
			DestroyPartyAction.ApplyForDisbanding(mobileParty, Find(serviceTown));
		}
		Say(message);
	}

	private void Supply()
	{
		if (!HasBand)
		{
			return;
		}
		ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>("grain");
		if (itemObject != null && itemObject.IsFood)
		{
			int num = Math.Max(40, Sizes[bandTier] * 3);
			int itemNumber = band.ItemRoster.GetItemNumber(itemObject);
			if (itemNumber < num / 2)
			{
				band.ItemRoster.AddToCounts(itemObject, num - itemNumber);
			}
		}
	}

	private void OrderBand()
	{
		if (!HasBand || band.MapEvent != null)
		{
			return;
		}
		MobileParty.NavigationType navigationType = ((band.NavigationCapability == MobileParty.NavigationType.None) ? MobileParty.NavigationType.Default : band.NavigationCapability);
		band.Ai.SetDoNotMakeNewDecisions(doNotMakeNewDecisions: true);
		if (mode == 3)
		{
			band.SetMoveEscortParty(MobileParty.MainParty, navigationType, isTargetingPort: false);
			return;
		}
		Settlement target = Find(targetSettlement);
		if (!IsFriendly(target) || (mode == 1 && Day >= nextRoute))
		{
			List<Settlement> list = (from s in Settlement.All.Where(IsFriendly)
				orderby (s.GetPosition2D - band.GetPosition2D).LengthSquared
				select s).Take(5).ToList();
			if (list.Count == 0)
			{
				band.SetMoveEscortParty(MobileParty.MainParty, navigationType, isTargetingPort: false);
				return;
			}
			List<Settlement> list2 = list.Where((Settlement s) => s.StringId != targetSettlement).ToList();
			target = ((mode == 1 && list2.Count > 0) ? list2[0] : list[0]);
			targetSettlement = target.StringId;
			nextRoute = Day + 0.75f;
		}
		float radius = ((mode == 2) ? 7f : 11f);
		MobileParty mobileParty = (from p in MobileParty.All
			where p != band && p.IsActive && p.MapEvent == null && p.MapFaction != null && p.CurrentSettlement == null && p.MemberRoster.TotalManCount > 0 && (p.IsBandit || FactionManager.IsAtWarAgainstFaction(band.MapFaction, p.MapFaction)) && (float)p.MemberRoster.TotalManCount <= (float)band.MemberRoster.TotalManCount * 0.85f && (p.GetPosition2D - target.GetPosition2D).LengthSquared <= radius * radius && (p.GetPosition2D - band.GetPosition2D).LengthSquared <= 81f
			orderby (p.GetPosition2D - band.GetPosition2D).LengthSquared
			select p).FirstOrDefault();
		if (mobileParty != null)
		{
			band.SetMoveEngageParty(mobileParty, navigationType);
		}
		else
		{
			band.SetMovePatrolAroundSettlement(target, navigationType, isTargetingPort: false);
		}
	}

	private void Tick()
	{
		if (!firstConquest)
		{
			return;
		}
		try
		{
			EnsureBroker();
			if (band == null)
			{
				return;
			}
			if (!HasBand)
			{
				band = null;
				Say("Your hired mercenary company has been lost.");
			}
			else if (band.MapEvent == null)
			{
				if (Day >= expires)
				{
					Dismiss("Mercenary company contract expired.");
					return;
				}
				Supply();
				OrderBand();
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Mercenaries] hourly: " + ex.Message);
		}
	}
}
