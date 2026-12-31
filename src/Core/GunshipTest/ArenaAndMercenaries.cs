using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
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

namespace SeparatistCrisis.GunshipTest
{
	public sealed class ArenaAndMercenaries : CampaignBehaviorBase
	{
		private const string InfoId = "sc_archives_info_vey";

		private static readonly string[] Brothers = new string[3] { "sc_archives_brother_ren", "sc_archives_brother_kael", "sc_archives_brother_tovin" };

		private static readonly string[] BrotherNames = new string[3] { "Ren", "Kael", "Tovin" };

		private static readonly string[] JediTiers = new string[8] { "initiate", "apprentice", "padawan", "knight", "guardian", "consular", "sentinel", "master" };

		private static readonly string[] BrotherReplies = new string[3] { "I am Ren Vey. My brother sent you? Remember this: listen before you act. The Archives hold more answers than any lightsaber. Tell Dalen you found me.", "Kael Vey, at your service. A Jedi must be ready to admit what they do not know. I am glad Dalen has sent someone willing to learn. You may give him my word.", "Tovin Vey. I keep the Archives' records safe. Power without restraint is dangerous. Remember that when you receive your first blade. Tell Dalen I am well." };

		private bool archivesTrialAccepted;

		private bool archivesInitiated;

		private int archivesBrothersMask;

		private static readonly string[] ArchiveSlots = new string[114]
		{
			"sc_archive_slot_001|", "sc_archive_slot_002|", "sc_archive_slot_003|", "sc_archive_slot_004|", "sc_archive_slot_005|", "sc_archive_slot_006|", "sc_archive_slot_007|", "sc_archive_slot_008|", "sc_archive_slot_009|", "sc_archive_slot_010|",
			"sc_archive_slot_011|", "sc_archive_slot_012|", "sc_archive_slot_013|", "sc_archive_slot_014|", "sc_archive_slot_015|", "sc_archive_slot_016|sc_archives_ambient_group1", "sc_archive_slot_017|sc_archives_ambient_group2", "sc_archive_slot_018|", "sc_archive_slot_019|sc_archives_ambient_walker2", "sc_archive_slot_020|sc_archives_ambient_walker1",
			"sc_archive_slot_021|", "sc_archive_slot_022|", "sc_archive_slot_023|", "sc_archive_slot_024|", "sc_archive_slot_025|", "sc_archive_slot_026|sc_archives_info_vey", "sc_archive_slot_027|sc_jedi_archives_master", "sc_archive_slot_028|sc_jedi_council_sela", "sc_archive_slot_029|sc_wandering_force_adept", "sc_archive_slot_030|sc_jedi_council_taren",
			"sc_archive_slot_031|sc_archives_ambient_group3", "sc_archive_slot_032|", "sc_archive_slot_033|", "sc_archive_slot_034|", "sc_archive_slot_035|", "sc_archive_slot_036|", "sc_archive_slot_037|", "sc_archive_slot_038|", "sc_archive_slot_039|", "sc_archive_slot_040|",
			"sc_archive_slot_041|", "sc_archive_slot_042|", "sc_archive_slot_043|", "sc_archive_slot_044|", "sc_archive_slot_045|", "sc_archive_slot_046|", "sc_archive_slot_047|", "sc_archive_slot_048|", "sc_archive_slot_049|", "sc_archive_slot_050|",
			"sc_archive_slot_051|", "sc_archive_slot_052|", "sc_archive_slot_053|", "sc_archive_slot_054|", "sc_archive_slot_055|", "sc_archive_slot_056|", "sc_archive_slot_057|", "sc_archive_slot_058|", "sc_archive_slot_059|", "sc_archive_slot_060|",
			"sc_archive_slot_061|", "sc_archive_slot_062|", "sc_archive_slot_063|", "sc_archive_slot_064|", "sc_archive_slot_065|", "sc_archive_slot_066|", "sc_archive_slot_067|", "sc_archive_slot_068|", "sc_archive_slot_069|", "sc_archive_slot_070|",
			"sc_archive_slot_071|", "sc_archive_slot_072|", "sc_archive_slot_073|", "sc_archive_slot_074|", "sc_archive_slot_075|", "sc_archive_slot_076|", "sc_archive_slot_077|", "sc_archive_slot_078|sc_archives_brother_ren", "sc_archive_slot_079|", "sc_archive_slot_080|",
			"sc_archive_slot_081|", "sc_archive_slot_082|", "sc_archive_slot_083|", "sc_archive_slot_084|", "sc_archive_slot_085|", "sc_archive_slot_086|", "sc_archive_slot_087|", "sc_archive_slot_088|", "sc_archive_slot_089|", "sc_archive_slot_090|",
			"sc_archive_slot_091|", "sc_archive_slot_092|", "sc_archive_slot_093|sc_archives_brother_tovin", "sc_archive_slot_094|", "sc_archive_slot_095|", "sc_archive_slot_096|", "sc_archive_slot_097|", "sc_archive_slot_098|", "sc_archive_slot_099|", "sc_archive_slot_100|",
			"sc_archive_slot_101|", "sc_archive_slot_102|", "sc_archive_slot_103|", "sc_archive_slot_104|", "sc_archive_slot_105|", "sc_archive_slot_106|", "sc_archive_slot_107|", "sc_archive_slot_108|", "sc_archive_slot_109|", "sc_archive_slot_110|",
			"sc_archive_slot_111|", "sc_archive_slot_112|", "sc_archive_slot_113|", "sc_archive_slot_114|sc_archives_brother_kael"
		};

		internal const string TrainerId = "sc_wandering_force_adept";

		internal const string ArchivesTown = "town_GR1";

		internal const string ArchivesId = "sc_jedi_archives";

		internal const string MasterId = "sc_jedi_archives_master";

		internal const string CouncilOneId = "sc_jedi_council_taren";

		internal const string CouncilTwoId = "sc_jedi_council_sela";

		private static readonly int[] RankThresholds = new int[5] { 0, 25, 75, 125, 200 };

		private static readonly string[] RankTitles = new string[5] { "Initiate", "Padawan", "Knight", "Master", "Grand Master" };

		private static readonly int[] LessonRanks = new int[3] { 0, 1, 2 };

		private static readonly string[] SaberIds = new string[4] { "sc_weak_training_lightsaber", "sc_force_saber_blue", "sc_force_saber_green", "sc_force_saber_yellow" };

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

		private static bool IsInitiated
		{
			get
			{
				if (Current != null)
				{
					if (!Current.archivesInitiated && !Knows(0) && !Knows(1))
					{
						return Knows(2);
					}
					return true;
				}
				return false;
			}
		}

		private static int ForceSkill => Hero.MainHero?.GetSkillValue(DefaultSkills.Bow) ?? 0;

		private static int JediRank
		{
			get
			{
				if (!IsInitiated)
				{
					return -1;
				}
				int result = 0;
				for (int i = 1; i < RankThresholds.Length; i++)
				{
					if (ForceSkill >= RankThresholds[i])
					{
						result = i;
					}
				}
				return result;
			}
		}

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
					return Settlement.CurrentSettlement?.StringId == "town_GR1";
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

		private void SyncArchivesTrial(IDataStore store)
		{
			store.SyncData("sc_archives_trial_accepted", ref archivesTrialAccepted);
			store.SyncData("sc_archives_trial_brothers_mask", ref archivesBrothersMask);
			store.SyncData("sc_archives_trial_initiated", ref archivesInitiated);
		}

		private void RegisterArchivesTrial(CampaignGameStarter starter)
		{
			starter.AddDialogLine("sc_archives_vey_start", "start", "sc_archives_vey_menu", "Welcome to the Archives. I am Archivist Dalen Vey. If you have come to study the Force, you have come to the right place.", () => AtArchivesTown() && Talking("sc_archives_info_vey"), null, 1100);
			starter.AddPlayerLine("sc_archives_vey_guide", "sc_archives_vey_menu", "close_window", "How does Jedi training work?", AtArchivesTown, ShowJediGuide, 150);
			starter.AddPlayerLine("sc_archives_vey_trial", "sc_archives_vey_menu", "sc_archives_vey_trial_offer", "How do I become a Jedi Initiate?", () => !archivesTrialAccepted && !archivesInitiated, null, 200);
			starter.AddDialogLine("sc_archives_vey_offer", "sc_archives_vey_trial_offer", "sc_archives_vey_trial_choice", "Before I can admit you, seek out my three brothers: Ren among the library shelves, Kael in the far reading hall, and Tovin in the server wing. Listen to what each has to teach you. Return here, and I will give you your first training lightsaber.", null, null, 150);
			starter.AddPlayerLine("sc_archives_vey_accept", "sc_archives_vey_trial_choice", "close_window", "I'll find them.", () => !archivesTrialAccepted && !archivesInitiated, () =>
			{
				archivesTrialAccepted = true;
				Say("Trial of the Three Brothers: Speak to Ren, Kael and Tovin Vey in the Archives.");
			}, 150);
			starter.AddPlayerLine("sc_archives_vey_decline", "sc_archives_vey_trial_choice", "sc_archives_vey_menu", "Perhaps later.", null, null);
			starter.AddPlayerLine("sc_archives_vey_progress", "sc_archives_vey_menu", "sc_archives_vey_progress_answer", "Can you remind me where your brothers are?", () => archivesTrialAccepted && !archivesInitiated && archivesBrothersMask != 7, () =>
			{
				string text2 = string.Join(", ", BrotherNames.Where((string name, int num2) => (archivesBrothersMask & (1 << num2)) == 0));
				Say("Still to find: " + text2 + ".");
			}, 175);
			starter.AddDialogLine("sc_archives_vey_progress_reply", "sc_archives_vey_progress_answer", "sc_archives_vey_menu", "Ren watches the library shelves, Kael is in the far reading hall, and Tovin keeps watch in the server wing.", null, null, 150);
			starter.AddPlayerLine("sc_archives_vey_finish", "sc_archives_vey_menu", "sc_archives_vey_reward", "I have spoken to all three of your brothers.", () => archivesTrialAccepted && !archivesInitiated && archivesBrothersMask == 7, null, 250);
			starter.AddDialogLine("sc_archives_vey_reward_line", "sc_archives_vey_reward", "close_window", "You have shown patience and a willingness to listen. Take this training lightsaber. From this moment, you are a Jedi Initiate. Speak with the trainers here to begin your lessons.", null, CompleteArchivesTrial, 150);
			starter.AddPlayerLine("sc_archives_vey_leave", "sc_archives_vey_menu", "close_window", "Thank you. I'll be going.", null, null);
			for (int num = 0; num < Brothers.Length; num++)
			{
				int index = num;
				string text = "sc_archives_brother_dialog_" + index;
				starter.AddDialogLine(text + "_meet", "start", text + "_choice", "Greetings, traveler. What brings you to this part of the Archives?", () => AtArchivesTown() && Talking(Brothers[index]), null, 1100);
				starter.AddPlayerLine(text + "_ask", text + "_choice", text + "_reply", "Dalen sent me to find you and learn from you.", () => archivesTrialAccepted && !archivesInitiated && (archivesBrothersMask & (1 << index)) == 0, null, 200);
				starter.AddDialogLine(text + "_answer", text + "_reply", "close_window", BrotherReplies[index], null, () =>
				{
					if (archivesTrialAccepted && !archivesInitiated)
					{
						archivesBrothersMask |= 1 << index;
						Say("Trial of the Three Brothers: " + BrotherNames[index] + " found (" + BrotherNames.Where((string n, int j) => (archivesBrothersMask & (1 << j)) != 0).Count() + "/3).");
					}
				}, 150);
				starter.AddPlayerLine(text + "_leave", text + "_choice", "close_window", "May the Force be with you.", null, null);
			}
		}

		private void CompleteArchivesTrial()
		{
			if (archivesTrialAccepted && !archivesInitiated && archivesBrothersMask == 7)
			{
				ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>("sc_weak_training_lightsaber");
				if (itemObject == null || MobileParty.MainParty == null)
				{
					Say("The reward is unavailable. Speak to Dalen again.");
					return;
				}
				MobileParty.MainParty.ItemRoster.AddToCounts(itemObject, 1);
				archivesInitiated = true;
				Say("Trial complete: Jedi Initiate rank unlocked. Received a Low-Power Training Lightsaber.");
			}
		}

		private static void PopulateArchives(Location location, Dictionary<string, int> unused)
		{
			if (location == null || unused == null || !unused.Keys.Any((string k) => k.StartsWith("sc_archive_slot_", StringComparison.Ordinal)))
			{
				return;
			}
			int num = 0;
			HashSet<string> hashSet = new HashSet<string> { "sc_archive_slot_013", "sc_archive_slot_014", "sc_archive_slot_015", "sc_archive_slot_018", "sc_archive_slot_035", "sc_archive_slot_036" };
			foreach (string item in ArchiveSlots.OrderByDescending((string s) => !s.EndsWith("|", StringComparison.Ordinal)))
			{
				string[] array = item.Split(new char[1] { '|' });
				string tag = array[0];
				if (!unused.TryGetValue(tag, out var value) || value < 1 || (string.IsNullOrEmpty(array[1]) && !hashSet.Contains(tag)))
				{
					continue;
				}
				IEnumerable<LocationCharacter> characterList = location.GetCharacterList();
				if (characterList != null && characterList.Any((LocationCharacter c) => c.SpecialTargetTag == tag))
				{
					continue;
				}
				bool flag = !string.IsNullOrEmpty(array[1]);
				string text = array[1];
				if (!flag)
				{
					text = "sc_jedi_" + JediTiers[MBRandom.RandomInt(JediTiers.Length)];
					if (MBRandom.RandomInt(2) == 1)
					{
						text += "_female";
					}
				}
				CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(text);
				if (characterObject != null)
				{
					Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(characterObject.Race, "_settlement");
					if (monsterWithSuffix == null)
					{
						Debug.Print("[SC Archives] Missing settlement monster: " + text);
						continue;
					}
					int age = text switch
					{
						"sc_archives_info_vey" => 45, 
						"sc_jedi_council_sela" => 48, 
						"sc_jedi_council_taren" => 54, 
						"sc_jedi_archives_master" => 60, 
						_ => text.StartsWith("sc_archives_brother_") ? 32 : (text.StartsWith("sc_jedi_master") ? 60 : (22 + MBRandom.RandomInt(24))), 
					};
					LocationCharacter locationCharacter = new LocationCharacter(new AgentData(new SimpleAgentOrigin(characterObject)).Monster(monsterWithSuffix).NoHorses(noHorses: true).Age(age), FixedBehaviors, tag, fixedLocation: true, LocationCharacter.CharacterRelations.Friendly, null, useCivilianEquipment: false, isFixedCharacter: true, null, isHidden: false, flag);
					location.AddCharacter(locationCharacter);
					num++;
					Debug.Print("[SC Archives] Spawn queued: " + tag + " / " + text);
				}
			}
			Debug.Print("[SC Archives] Queued " + num + " location characters.");
		}

		private static bool RankAllows(int power)
		{
			if (power >= 0 && power < LessonRanks.Length)
			{
				return JediRank >= LessonRanks[power];
			}
			return false;
		}

		private static bool CouncilMember()
		{
			if (!Talking("sc_jedi_council_taren"))
			{
				return Talking("sc_jedi_council_sela");
			}
			return true;
		}

		private static void ShowJediGuide()
		{
			int jediRank = JediRank;
			if (jediRank < 0)
			{
				InformationManager.ShowInquiry(new InquiryData("Jedi Archives - Force Training", "You are not yet an Initiate. Speak to Archivist Dalen Vey at the central counter and complete the Trial of the Three Brothers. Then return to the trainers.", isAffirmativeOptionShown: true, isNegativeOptionShown: false, "Understood", "", null, null), pauseGameActiveState: true);
				return;
			}
			string text = ((jediRank + 1 < RankTitles.Length) ? ("Next rank: " + RankTitles[jediRank + 1] + " at Force skill " + RankThresholds[jediRank + 1] + ".") : "You have reached the highest rank.");
			string text2 = string.Join("\n", Powers.Select((string power, int i) => power + " - " + (Knows(i) ? "Learned" : (RankAllows(i) ? "Available for training" : ("Requires " + RankTitles[LessonRanks[i]])))));
			InformationManager.ShowInquiry(new InquiryData("Jedi Archives - Force Training", "Your rank: " + RankTitles[jediRank] + "\nForce skill: " + ForceSkill + "\n" + text + "\n\n" + text2 + "\n\nSpeak to the wandering Force adept to study a power for three uninterrupted campaign days. Use learned powers in battle to earn Force experience. Hold C to select a power and press B to cast. Existing learned powers are retained.", isAffirmativeOptionShown: true, isNegativeOptionShown: false, "Understood", "", null, null), pauseGameActiveState: true);
		}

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
			SyncArchivesTrial(store);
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
			RegisterArchivesTrial(starter);
			Current = this;
			choosing = false;
			if (trainerTown != "town_GR1")
			{
				if (trainingActive)
				{
					trainingActive = (trainingQueued = false);
				}
				trainerTown = "town_GR1";
			}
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
			starter.AddDialogLine("sc_force_rumor_answer", "sc_force_rumor_reply", "arena_master_talk", "The Force adept teaches at the Jedi Archives on {SC_FORCE_TOWN}. Visit the Archives to seek instruction.", RumorText, null, 150);
			starter.AddGameMenuOption("town", "sc_visit_jedi_archives", "Visit the Jedi Archives", (MenuCallbackArgs args) =>
			{
				args.optionLeaveType = GameMenuOption.LeaveType.Submenu;
				return AtArchivesTown() && !Campaign.Current.IsMainHeroDisguised && PlayerEncounter.LocationEncounter != null;
			}, (MenuCallbackArgs args) =>
			{
				OpenArchives();
			}, isLeave: false, 5);
			starter.AddDialogLine("sc_archives_master_start", "start", "sc_archives_master_menu", "Welcome to the Jedi Archives. A lightsaber is a tool of discipline and protection. How may I help you?", () => Talking("sc_jedi_archives_master"), null, 1000);
			starter.AddPlayerLine("sc_archives_master_guide", "sc_archives_master_menu", "close_window", "Teach me about Jedi ranks and Force training.", AtArchivesTown, ShowJediGuide, 175);
			starter.AddDialogLine("sc_council_start", "start", "sc_council_menu", "Knowledge and patience are the foundation of mastery. What would you learn?", CouncilMember, null, 1000);
			starter.AddPlayerLine("sc_council_guide", "sc_council_menu", "close_window", "How do I advance through the Jedi ranks?", AtArchivesTown, ShowJediGuide, 150);
			starter.AddPlayerLine("sc_council_leave", "sc_council_menu", "close_window", "May the Force be with you.", null, null);
			starter.AddPlayerLine("sc_archives_master_trade", "sc_archives_master_menu", "close_window", "Show me your lightsabers.", AtArchivesTown, ShowSabers, 150);
			starter.AddPlayerLine("sc_archives_master_leave", "sc_archives_master_menu", "close_window", "May the Force be with you.", null, null);
			starter.AddDialogLine("sc_force_trainer_start", "start", "sc_force_trainer_menu", "The Force is not the privilege of a single order. Tell me, what do you seek?", () => Talking("sc_wandering_force_adept"), null, 1000);
			starter.AddPlayerLine("sc_force_trainer_guide", "sc_force_trainer_menu", "close_window", "What is my rank, and what can I learn?", AtArchivesTown, ShowJediGuide, 175);
			for (int num = 0; num < Powers.Length; num++)
			{
				int power = num;
				starter.AddPlayerLine("sc_force_train_" + num, "sc_force_trainer_menu", "sc_force_train_confirm_" + num, "Teach me " + Powers[num] + ".", () => !trainingActive && !Knows(power) && ForceReady() && RankAllows(power), null, 150);
				starter.AddDialogLine("sc_force_confirm_" + num, "sc_force_train_confirm_" + num, "sc_force_train_choice_" + num, "This requires three uninterrupted days of training. If you leave early, the lesson will be lost. Are you ready?", null, null, 150);
				starter.AddPlayerLine("sc_force_accept_" + num, "sc_force_train_choice_" + num, "close_window", "I am ready.", () => !trainingActive && !Knows(power) && RankAllows(power), () =>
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
			trainerTown = "town_GR1";
			Say("The Force adept teaches at the Jedi Archives on Coruscant.");
		}

		private static bool AtArchivesTown()
		{
			return Settlement.CurrentSettlement?.StringId == "town_GR1";
		}

		private static void OpenArchives()
		{
			Location location = Settlement.CurrentSettlement?.LocationComplex?.GetLocationWithId("sc_jedi_archives");
			if (AtArchivesTown() && location != null && PlayerEncounter.LocationEncounter != null)
			{
				Debug.Print("[SC Archives] Opening native location mission.");
				PlayerEncounter.LocationEncounter.CreateAndOpenMissionController(location);
			}
		}

		private void ShowSabers()
		{
			if (!AtArchivesTown())
			{
				return;
			}
			List<InquiryElement> list = new List<InquiryElement>();
			string[] saberIds = SaberIds;
			foreach (string objectName in saberIds)
			{
				ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>(objectName);
				if (itemObject != null)
				{
					int num = SaberPrice(itemObject);
					list.Add(new InquiryElement(itemObject, itemObject.Name?.ToString() + " | " + num.ToString("N0") + " credits", null, Hero.MainHero.Gold >= num, "Purchase a lightsaber."));
				}
			}
			if (list.Count == 0)
			{
				Say("No lightsabers are available.");
				return;
			}
			Choose("Jedi Archives", "Choose a lightsaber to purchase.", list, (object choice) =>
			{
				ItemObject itemObject2 = choice as ItemObject;
				if (AtArchivesTown() && itemObject2 != null && SaberIds.Contains(itemObject2.StringId))
				{
					int num2 = SaberPrice(itemObject2);
					if (Hero.MainHero.Gold < num2)
					{
						Say("Not enough credits.");
					}
					else
					{
						MobileParty.MainParty.ItemRoster.AddToCounts(itemObject2, 1);
						GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, num2);
						Say("Purchased " + itemObject2.Name?.ToString() + " for " + num2.ToString("N0") + " credits.");
					}
				}
			});
		}

		private static int SaberPrice(ItemObject item)
		{
			if (!(item.StringId == "sc_weak_training_lightsaber"))
			{
				return Math.Max(10000, item.Value);
			}
			return Math.Max(1250, item.Value);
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
			if (!trainingActive && ShouldPlaceTrainer && ForceReady() && !Knows(power) && RankAllows(power))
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
			AgentData agentData = new AgentData(new SimpleAgentOrigin(characterObject)).Monster(monsterWithSuffix).NoHorses(noHorses: true);
			int age;
			if (id == "sc_jedi_archives_master")
			{
				age = 60;
			}
			else if (id == "sc_jedi_council_taren")
			{
				age = 54;
			}
			else
			{
				age = ((id == "sc_jedi_council_sela") ? 48 : 43);
			}
			LocationCharacter locationCharacter2 = new LocationCharacter(agentData.Age(age), FixedBehaviors, tag, fixedLocation: true, LocationCharacter.CharacterRelations.Friendly, null, useCivilianEquipment: false, isFixedCharacter: true, null, isHidden: false, isVisualTracked: true);
			location.AddCharacter(locationCharacter2);
			return locationCharacter2;
		}

		private static void IndoorAmbientBehaviors(IAgent agent)
		{
			try
			{
				SandBoxManager.Instance?.AgentBehaviorManager?.AddIndoorWandererBehaviors(agent);
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Archives] indoor ambient: " + ex.Message);
			}
		}

		private static void PutAmbient(Location location, string id, bool wander, int age)
		{
			if (location == null)
			{
				return;
			}
			IEnumerable<LocationCharacter> characterList = location.GetCharacterList();
			if (characterList == null || !characterList.Any((LocationCharacter c) => c.Character.StringId == id))
			{
				CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(id);
				if (characterObject != null)
				{
					Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(characterObject.Race, "_settlement");
					AgentData agentData = new AgentData(new SimpleAgentOrigin(characterObject)).Monster(monsterWithSuffix).NoHorses(noHorses: true).Age(age);
					LocationCharacter.AddBehaviorsDelegate addBehaviorsDelegate = (wander ? new LocationCharacter.AddBehaviorsDelegate(IndoorAmbientBehaviors) : new LocationCharacter.AddBehaviorsDelegate(FixedBehaviors));
					LocationCharacter locationCharacter = new LocationCharacter(agentData, addBehaviorsDelegate, wander ? "npc_common_limited" : "npc_common", !wander, LocationCharacter.CharacterRelations.Friendly, null, useCivilianEquipment: true, !wander);
					location.AddCharacter(locationCharacter);
				}
			}
		}

		private void AddLocationCharacters(Dictionary<string, int> unused)
		{
			try
			{
				Settlement currentSettlement = Settlement.CurrentSettlement;
				if (currentSettlement == null)
				{
					return;
				}
				if (currentSettlement.StringId == "town_GR1")
				{
					Location locationWithId = currentSettlement.LocationComplex.GetLocationWithId("sc_jedi_archives");
					Debug.Print("[SC Archives] LocationCharactersAreReadyToSpawn reached; available tags=" + (unused?.Count ?? 0) + "; archive slots=" + ((unused != null) ? Enumerable.Count(unused.Keys, (string key) => key.StartsWith("sc_archive_slot_", StringComparison.Ordinal)) : 0));
					PopulateArchives(locationWithId, unused);
				}
				if (AtBroker())
				{
					string id = (currentSettlement.IsTown ? "center" : "lordshall");
					PutNpc(currentSettlement.LocationComplex.GetLocationWithId(id), "sc_elite_mercenary_broker", currentSettlement.IsTown ? "npc_common" : "npc_common_limited");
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
}
