using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Helpers;
using SeparatistCrisis.MilitaryCareer;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.RegionalClones
{
	public sealed class CampaignLifeBehavior : CampaignBehaviorBase
	{
		private string recent = "";

		private string commanderId = "";
        private string serviceFactionId = "";
        private string careerArchive = "";
        private readonly Dictionary<string, FactionCareer> careers = new Dictionary<string, FactionCareer>(StringComparer.Ordinal);

        private void StoreCareer()
        {
            if (!HasServiceContract || string.IsNullOrEmpty(serviceFactionId) || rankXp < 0) return;
            careers[serviceFactionId] = new FactionCareer(rankXp, serviceDays, victories, personalKills, personalKnockouts);
        }

        private void ReadCareerArchive()
        {
            careers.Clear();
            foreach (string entry in (careerArchive ?? "").Split(';'))
            {
                int split = entry.IndexOf('=');
                if (split <= 0) continue;
                if (FactionCareer.TryDecode(entry.Substring(split + 1), out var record))
                    careers[Uri.UnescapeDataString(entry.Substring(0, split))] = record;
            }
        }

        private void RestoreCareer(string factionId)
        {
            if (!careers.TryGetValue(factionId, out var record)) record = new FactionCareer(0, 0, 0, 0, 0);
            rankXp = record.Xp; serviceDays = record.Days; victories = record.Victories;
            personalKills = record.Kills; personalKnockouts = record.Knockouts;
        }

		private string trainingFocus = "";

		private int nextHour;

		private int serviceDays;

		private int victories;

		private int lastPayDay = -1;

		private int rankXp = -1;

		private int personalKills;

		private int personalKnockouts;

		private int trainingDay = -1;

		private int trainingHours;

		private int eventRollDay = -1;

		private bool open;

		private bool followRequested;

		private List<XElement> events = new List<XElement>();

		private Dictionary<string, int> seen = new Dictionary<string, int>();

		private static readonly string[] TrainingSkills = new string[18]
		{
			"blasters", "heavy", "onehanded", "twohanded", "polearm", "athletics", "riding", "aviation", "tactics", "leadership",
			"scouting", "medicine", "engineering", "steward", "charm", "roguery", "trade", "force"
		};

		private float serviceClock;

		private MapEvent ignoredBattle;

		private MapEvent joinedServiceBattle;

		private static int Hour => (int)(CampaignTime.Now.ToDays * 24.0);

		private static bool OnMap
		{
			get
			{
				if (Game.Current?.GameStateManager?.ActiveState is MapState { AtMenu: false, MapConversationActive: false, IsSimulationActive: false } && PlayerEncounter.Current == null && MobileParty.MainParty?.MapEvent == null && MobileParty.MainParty?.CurrentSettlement == null)
				{
					Hero mainHero = Hero.MainHero;
					if (mainHero == null)
					{
						return false;
					}
					return !mainHero.IsPrisoner;
				}
				return false;
			}
		}

		private bool RepublicService => Commander()?.MapFaction?.StringId == "galactic_republic";

		internal bool HasServiceContract => !string.IsNullOrEmpty(commanderId);

		private string Rank => CareerRanks.Title(rankXp);
		private int NextRank => CareerRanks.Next(rankXp);
		private string RankProgress
		{
			get
			{
				if (NextRank != 0)
				{
					return rankXp + " / " + NextRank + " XP";
				}
				return rankXp + " XP | Max rank";
			}
		}

		private int Pay => CareerRanks.Pay(rankXp);
		private static void Say(string s)
		{
			InformationManager.DisplayMessage(new InformationMessage(s));
		}

		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Start);
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, Hourly);
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, Daily);
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, BattleEnded);
		}

		public override void SyncData(IDataStore d)
		{
			if (d.IsSaving)
			{
				recent = string.Join(";", seen.Select((KeyValuePair<string, int> k) => k.Key + "=" + k.Value));
                StoreCareer();
                careerArchive = string.Join(";", careers.OrderBy(x => x.Key).Select(x => Uri.EscapeDataString(x.Key) + "=" + x.Value.Encode()));
			}
			d.SyncData("sc_life_recent_v1", ref recent);
			d.SyncData("sc_life_next_v1", ref nextHour);
			d.SyncData("sc_life_roll_day_v3", ref eventRollDay);
			d.SyncData("sc_service_commander_v1", ref commanderId);
            d.SyncData("sc_service_faction_v3", ref serviceFactionId);
            d.SyncData("sc_service_career_archive_v3", ref careerArchive);
			d.SyncData("sc_service_days_v1", ref serviceDays);
			d.SyncData("sc_service_victories_v1", ref victories);
			d.SyncData("sc_service_payday_v1", ref lastPayDay);
			d.SyncData("sc_service_rank_xp_v2", ref rankXp);
			d.SyncData("sc_service_kills_v2", ref personalKills);
			d.SyncData("sc_service_knockouts_v2", ref personalKnockouts);
			d.SyncData("sc_service_training_focus_v2", ref trainingFocus);
			d.SyncData("sc_service_training_day_v2", ref trainingDay);
			d.SyncData("sc_service_training_hours_v2", ref trainingHours);
			if (!d.IsLoading)
			{
				return;
			}
			ReadCareerArchive();
			seen.Clear();
			string[] array = (recent ?? "").Split(new char[1] { ';' });
			for (int num = 0; num < array.Length; num++)
			{
				string[] array2 = array[num].Split(new char[1] { '=' });
				if (array2.Length == 2 && int.TryParse(array2[1], out var result))
				{
					seen[array2[0]] = result;
				}
			}
		}

		private static string A(XElement e, string n, string fallback = "")
		{
			return ((string?)e.Attribute(n)) ?? fallback;
		}

		private static int N(XElement e, string n, int fallback = 0)
		{
			if (!int.TryParse(A(e, n), out var result))
			{
				return fallback;
			}
			return result;
		}

		private static SkillObject Skill(string k)
		{
			return k.ToLowerInvariant() switch
			{
				"charm" => DefaultSkills.Charm, 
				"trade" => DefaultSkills.Trade, 
				"roguery" => DefaultSkills.Roguery, 
				"scouting" => DefaultSkills.Scouting, 
				"engineering" => DefaultSkills.Engineering, 
				"medicine" => DefaultSkills.Medicine, 
				"leadership" => DefaultSkills.Leadership, 
				"tactics" => DefaultSkills.Tactics, 
				"athletics" => DefaultSkills.Athletics, 
				"steward" => DefaultSkills.Steward, 
				"force" => DefaultSkills.Bow, 
				"blasters" => DefaultSkills.Crossbow, 
				"heavy" => DefaultSkills.Throwing, 
				"onehanded" => DefaultSkills.OneHanded, 
				"twohanded" => DefaultSkills.TwoHanded, 
				"polearm" => DefaultSkills.Polearm, 
				"riding" => DefaultSkills.Riding, 
				"aviation" => TaleWorlds.ObjectSystem.MBObjectManager.Instance.GetObject<SkillObject>("sc_aviation"), 
				_ => null, 
			};
		}

		private static ItemObject Item(string id)
		{
			if (!string.IsNullOrEmpty(id))
			{
				return MBObjectManager.Instance.GetObject<ItemObject>(id);
			}
			return null;
		}

		private static string SkillLabel(string k)
		{
			string text;
			switch (k)
			{
			default:
				text = Skill(k)?.Name.ToString();
				if (text == null)
				{
					return k;
				}
				break;
			case "aviation":
				return "Aviation";
			case "heavy":
				return "Heavy Weapons";
			case "blasters":
				return "Blasters";
			case "force":
				text = "Force Powers";
				break;
			}
			return text;
		}

		private bool TrainingAllowed(string key)
		{
			if (Skill(key) != null)
			{
				if (RepublicService)
				{
					switch (key)
					{
					case "blasters":
					case "heavy":
					case "tactics":
						break;
					default:
						goto IL_0065;
					}
				}
				if (!(key != "force"))
				{
					return (Commander()?.GetSkillValue(DefaultSkills.Bow) ?? 0) >= 50;
				}
				return true;
			}
			goto IL_0065;
			IL_0065:
			return false;
		}

		private void SelectTraining(string key)
		{
			if (!string.IsNullOrEmpty(commanderId) && (!(key != "") || TrainingAllowed(key)))
			{
				trainingFocus = key;
				Say((key == "") ? "Military training paused." : ("Military training focus: " + SkillLabel(key) + ". Travel with your commander to earn experience."));
			}
		}

		private void TrainingTick()
		{
			if (string.IsNullOrEmpty(commanderId) || string.IsNullOrEmpty(trainingFocus))
			{
				return;
			}
			if (!TrainingAllowed(trainingFocus))
			{
				trainingFocus = "";
				return;
			}
			Hero hero = Commander();
			MobileParty mobileParty = hero?.PartyBelongedTo;
			MobileParty mainParty = MobileParty.MainParty;
			if (!CommanderValid(hero) || mobileParty == null || mainParty == null || mobileParty.MapEvent != null || mainParty.MapEvent != null || mobileParty.CurrentSettlement != null || mainParty.CurrentSettlement != null || Hero.MainHero.IsPrisoner || !mobileParty.IsMoving || mainParty.GetPosition2D.Distance(mobileParty.GetPosition2D) > 5f)
			{
				return;
			}
			int num = (int)CampaignTime.Now.ToDays;
			if (num != trainingDay)
			{
				trainingDay = num;
				trainingHours = 0;
			}
			if (trainingHours < 8)
			{
				SkillObject skill = Skill(trainingFocus);
				int skillValue = hero.GetSkillValue(skill);
				int skillValue2 = Hero.MainHero.GetSkillValue(skill);
				int num2 = 20 + Math.Min(20, Math.Max(0, (skillValue - skillValue2) / 5));
				Hero.MainHero.AddSkillXp(skill, num2);
				trainingHours++;
				if (trainingHours == 1 || trainingHours == 4 || trainingHours == 8)
				{
					Say("Field training: " + SkillLabel(trainingFocus) + " +" + num2 + " base XP (" + trainingHours + "/8 hours today).");
				}
			}
		}

		private void AwardRankXp(int amount)
		{
			if (!string.IsNullOrEmpty(commanderId) && amount > 0)
			{
				string rank = Rank;
				rankXp = Math.Min(100000, Math.Max(0, rankXp) + amount);
				if (Rank != rank)
				{
					Say("MILITARY PROMOTION: " + Rank + " | Daily pay: " + Pay + " credits.");
				}
			}
		}

		internal void RecordDefeat(bool killed)
		{
			if (string.IsNullOrEmpty(commanderId) || Hero.MainHero == null)
			{
				return;
			}
			Hero hero = Commander();
			MobileParty mobileParty = hero?.PartyBelongedTo;
			MapEvent playerMapEvent = MapEvent.PlayerMapEvent;
			if (CommanderValid(hero) && mobileParty != null && playerMapEvent != null && playerMapEvent.IsPlayerMapEvent && playerMapEvent.PlayerSide != BattleSideEnum.None && IsServiceBattle(playerMapEvent))
			{
				if (killed)
				{
					personalKills++;
				}
				else
				{
					personalKnockouts++;
				}
				AwardRankXp(killed ? 25 : 15);
				// Rank updates are shown on promotion and in the service record.
			}
		}

		private static int Best(SkillObject skill)
		{
			if (skill == null)
			{
				return 0;
			}
			int num = Hero.MainHero.GetSkillValue(skill);
			foreach (TroopRosterElement item in MobileParty.MainParty.MemberRoster.GetTroopRoster())
			{
				CharacterObject character = item.Character;
				if (character != null && character.IsHero && item.Character.HeroObject != null && item.Number > item.WoundedNumber)
				{
					num = Math.Max(num, item.Character.HeroObject.GetSkillValue(skill));
				}
			}
			return num;
		}

		private void Start(CampaignGameStarter c)
		{
			try
			{
				string uri = Path.Combine(Path.GetDirectoryName(typeof(CampaignLifeBehavior).Assembly.Location), "..", "..", "ModuleData", "sc_campaign_events.xml");
				events = (from e in XDocument.Load(uri).Root.Elements("event")
					where A(e, "id") != "" && e.Elements("choice").Any()
					group e by A(e, "id") into x
					select x.First()).ToList();
			}
			catch
			{
				events.Clear();
			}
			if (nextHour <= 0)
			{
				nextHour = Hour + 48;
			}
			if (seen.Count > 0)
			{
				nextHour = Math.Max(nextHour, seen.Values.Max() + 48);
			}
			if (rankXp < 0)
			{
				rankXp = ((!string.IsNullOrEmpty(commanderId)) ? ((victories >= 10 && serviceDays >= 18) ? 1200 : ((victories >= 6 && serviceDays >= 10) ? 650 : ((victories >= 3 && serviceDays >= 5) ? 300 : ((serviceDays >= 2) ? 100 : 0)))) : 0);
			}
			if (HasServiceContract && string.IsNullOrEmpty(serviceFactionId))
                serviceFactionId = Commander()?.MapFaction?.StringId ?? "";
            StoreCareer();
            c.AddPlayerLine("sc_service_enlist", "hero_main_options", "sc_service_offer", "I would like to enlist under your command.", () => Eligible(Hero.OneToOneConversationHero), null, 105);
			c.AddDialogLine("sc_service_offer_line", "sc_service_offer", "sc_service_decision", "I can offer you a field-service contract. Stay with my force, assist in battles, and you will receive daily pay and promotions. Your companions and other heroes may accompany you, but all regular troops, including wounded ones, will be permanently dismissed upon enlistment. You may request discharge.", null, null);
			c.AddPlayerLine("sc_service_accept", "sc_service_decision", "sc_service_accepted", "I accept and permanently dismiss my regular troops.", () => Eligible(Hero.OneToOneConversationHero), () =>
			{
				Enlist(Hero.OneToOneConversationHero);
			});
			c.AddDialogLine("sc_service_accepted_line", "sc_service_accepted", "close_window", "Report to my force. You are on active duty.", null, null);
			c.AddPlayerLine("sc_service_decline", "sc_service_decision", "close_window", "No, I have changed my mind.", null, null);
			c.AddPlayerLine("sc_service_transfer", "hero_main_options", "sc_service_transfer_accept", "I would like to transfer to your command.", () => CanTransfer(Hero.OneToOneConversationHero), () => TransferCommander(Hero.OneToOneConversationHero), 104);
            c.AddDialogLine("sc_service_transfer_accept_line", "sc_service_transfer_accept", "close_window", "Your military record carries over. Report to my force.", null, null);
            c.AddPlayerLine("sc_service_follow", "hero_main_options", "close_window", "I am ready to return to duty.", () => IsCommander(Hero.OneToOneConversationHero), () =>
			{
				followRequested = true;
			});
			c.AddPlayerLine("sc_service_training", "hero_main_options", "sc_service_training_prompt", "I would like to practice a skill during our travels.", () => IsCommander(Hero.OneToOneConversationHero), null);
			c.AddDialogLine("sc_service_training_prompt_line", "sc_service_training_prompt", "sc_service_training_choice", "Choose your field training. While we travel together, you can practice for up to eight hours a day.", null, null);
			string[] trainingSkills = TrainingSkills;
			foreach (string text in trainingSkills)
			{
				string key = text;
				c.AddPlayerLine("sc_service_training_" + key, "sc_service_training_choice", "sc_service_training_ack", SkillLabel(key), () => TrainingAllowed(key), () =>
				{
					SelectTraining(key);
				});
			}
			c.AddPlayerLine("sc_service_training_pause", "sc_service_training_choice", "sc_service_training_ack", "Rest instead of training.", null, () =>
			{
				SelectTraining("");
			});
			c.AddPlayerLine("sc_service_training_cancel", "sc_service_training_choice", "hero_main_options", "Never mind.", null, null);
			c.AddDialogLine("sc_service_training_ack_line", "sc_service_training_ack", "hero_main_options", "Very well. Keep pace with the force.", null, null);
			c.AddPlayerLine("sc_service_status", "hero_main_options", "sc_service_report", "May I see my service record?", () => IsCommander(Hero.OneToOneConversationHero), () =>
			{
				SetRecord();
			});
			c.AddDialogLine("sc_service_report_line", "sc_service_report", "hero_main_options", "{SC_SERVICE_RECORD}", null, null);
			c.AddPlayerLine("sc_service_discharge", "hero_main_options", "sc_service_end", "I request discharge from active service.", () => IsCommander(Hero.OneToOneConversationHero), () =>
			{
				Discharge("Discharged from military service.");
			});
			c.AddDialogLine("sc_service_end_line", "sc_service_end", "hero_main_options", "Your service is concluded. Dismissed.", null, null);
			trainingSkills = new string[3] { "town", "castle", "village" };
			foreach (string text2 in trainingSkills)
			{
				c.AddGameMenuOption(text2, "sc_life_service_wait_" + text2, "Wait on duty with your commander", (MenuCallbackArgs a) => AtCommanderSettlement(), (MenuCallbackArgs a) =>
				{
					GameMenu.SwitchToMenu("sc_service_travel");
				}, isLeave: false, 0);
				c.AddGameMenuOption(text2, "sc_life_service_" + text2, "Military service record", (MenuCallbackArgs a) => !string.IsNullOrEmpty(commanderId), (MenuCallbackArgs a) =>
				{
					GameMenu.SwitchToMenu("sc_service_record");
				}, isLeave: false, 5);
			}
			c.AddWaitGameMenu("sc_service_travel", "{SC_SERVICE_DUTY}", (MenuCallbackArgs a) =>
			{
				SetDutyText();
				a.MenuContext.GameMenu.StartWait();
				Campaign.Current.TimeControlMode = CampaignTimeControlMode.StoppablePlay;
			}, (MenuCallbackArgs a) => HasServiceContract, null, (MenuCallbackArgs a, CampaignTime dt) =>
			{
				SetDutyText();
			}, GameMenu.MenuAndOptionType.WaitMenuHideProgressAndHoursOption);
			c.AddGameMenuOption("sc_service_travel", "sc_service_travel_dock", "Visit the settlement", (MenuCallbackArgs a) => AtCommanderSettlement(), (MenuCallbackArgs a) =>
			{
				GameMenu.SwitchToMenu(SettlementMenu(MobileParty.MainParty.CurrentSettlement));
			});
			c.AddGameMenuOption("sc_service_travel", "sc_service_travel_training", "Field training", (MenuCallbackArgs a) => HasServiceContract, (MenuCallbackArgs a) =>
			{
				GameMenu.SwitchToMenu("sc_service_training_menu");
			});
			c.AddGameMenuOption("sc_service_travel", "sc_service_travel_record", "Service record", (MenuCallbackArgs a) => HasServiceContract, (MenuCallbackArgs a) =>
			{
				GameMenu.SwitchToMenu("sc_service_record");
			});
			c.AddGameMenuOption("sc_service_travel", "sc_service_travel_discharge", "Request discharge", (MenuCallbackArgs a) => HasServiceContract, (MenuCallbackArgs a) =>
			{
				GameMenu.SwitchToMenu("sc_service_discharge");
			}, isLeave: true);
			c.AddGameMenu("sc_service_battle", "{SC_SERVICE_BATTLE}", (MenuCallbackArgs a) =>
			{
				SetBattleText();
				Campaign.Current.TimeControlMode = CampaignTimeControlMode.Stop;
			});
			c.AddGameMenuOption("sc_service_battle", "sc_service_battle_join", "Join your commander's battle", (MenuCallbackArgs a) => FindServiceBattle(out MapEvent _, out BattleSideEnum _), (MenuCallbackArgs a) =>
			{
				JoinServiceBattle(a);
			});
			c.AddGameMenuOption("sc_service_battle", "sc_service_battle_skip", "Stay with the reserve", (MenuCallbackArgs a) => true, (MenuCallbackArgs a) =>
			{
				if (FindServiceBattle(out MapEvent battle, out BattleSideEnum _))
				{
					ignoredBattle = battle;
				}
				GameMenu.SwitchToMenu("sc_service_travel");
			}, isLeave: true);
			c.AddGameMenu("sc_service_record", "{SC_SERVICE_RECORD}", (MenuCallbackArgs a) =>
			{
				SetRecord();
			});
			c.AddGameMenuOption("sc_service_record", "sc_service_record_training", "Choose field training", (MenuCallbackArgs a) => !string.IsNullOrEmpty(commanderId), (MenuCallbackArgs a) =>
			{
				GameMenu.SwitchToMenu("sc_service_training_menu");
			});
			c.AddGameMenu("sc_service_training_menu", "Field training - select a skill to practice while traveling with your commander. Training is limited to eight hours per day.", (MenuCallbackArgs a) =>
			{
			});
			trainingSkills = TrainingSkills;
			foreach (string text3 in trainingSkills)
			{
				string key2 = text3;
				c.AddGameMenuOption("sc_service_training_menu", "sc_service_training_menu_" + key2, SkillLabel(key2), (MenuCallbackArgs a) => TrainingAllowed(key2), (MenuCallbackArgs a) =>
				{
					SelectTraining(key2);
					GameMenu.SwitchToMenu("sc_service_travel");
				});
			}
			c.AddGameMenuOption("sc_service_training_menu", "sc_service_training_menu_pause", "Rest instead of training", (MenuCallbackArgs a) => true, (MenuCallbackArgs a) =>
			{
				SelectTraining("");
				GameMenu.SwitchToMenu("sc_service_travel");
			});
			c.AddGameMenuOption("sc_service_training_menu", "sc_service_training_menu_back", "Back", (MenuCallbackArgs a) => true, (MenuCallbackArgs a) =>
			{
				GameMenu.SwitchToMenu("sc_service_travel");
			}, isLeave: true);
			c.AddGameMenuOption("sc_service_record", "sc_service_record_companion_only", "Permanently dismiss all regular troops (keep companions)", (MenuCallbackArgs a) => HasServiceContract && MobileParty.MainParty.MemberRoster.TotalRegulars > 0, (MenuCallbackArgs a) =>
			{
				DismissRegulars();
				GameMenu.SwitchToMenu("sc_service_record");
			});
			c.AddGameMenuOption("sc_service_record", "sc_service_record_discharge", "Request discharge", (MenuCallbackArgs a) => HasServiceContract, (MenuCallbackArgs a) =>
			{
				GameMenu.SwitchToMenu("sc_service_discharge");
			});
			c.AddGameMenu("sc_service_discharge", "End your military contract? You will return to independent travel. Your rank and career record will be retained with this faction.", (MenuCallbackArgs a) =>
			{
			});
			c.AddGameMenuOption("sc_service_discharge", "sc_service_discharge_confirm", "Confirm discharge", (MenuCallbackArgs a) => HasServiceContract, (MenuCallbackArgs a) =>
			{
				Discharge("You resigned from military service.");
				ReturnTown();
			});
			c.AddGameMenuOption("sc_service_discharge", "sc_service_discharge_cancel", "Remain on duty", (MenuCallbackArgs a) => HasServiceContract, (MenuCallbackArgs a) =>
			{
				GameMenu.SwitchToMenu("sc_service_travel");
			}, isLeave: true);
			c.AddGameMenuOption("sc_service_record", "sc_service_record_back", "Back", (MenuCallbackArgs a) => true, (MenuCallbackArgs a) =>
			{
				ReturnTown();
			}, isLeave: true);
		}

		private static string SettlementMenu(Settlement settlement)
		{
			if (!settlement.IsCastle)
			{
				if (!settlement.IsVillage)
				{
					return "town";
				}
				return "village";
			}
			return "castle";
		}

		private bool AtCommanderSettlement()
		{
			if (HasServiceContract)
			{
				Settlement settlement = MobileParty.MainParty?.CurrentSettlement;
				if (settlement != null)
				{
					return Commander()?.PartyBelongedTo?.CurrentSettlement == settlement;
				}
			}
			return false;
		}

		private void ReturnTown()
		{
			if (HasServiceContract)
			{
				GameMenu.SwitchToMenu("sc_service_travel");
				return;
			}
			Settlement settlement = MobileParty.MainParty?.CurrentSettlement;
			if (settlement != null)
			{
				GameMenu.SwitchToMenu(SettlementMenu(settlement));
			}
			else
			{
				GameMenu.ExitToLast();
			}
		}

		private void SetDutyText()
		{
			Hero hero = Commander();
			MobileParty mobileParty = hero?.PartyBelongedTo;
			Settlement settlement = MobileParty.MainParty?.CurrentSettlement;
			string text;
			if (mobileParty == null)
			{
				text = "Awaiting orders";
			}
			else if (mobileParty.CurrentSettlement != null)
			{
				text = ((settlement == mobileParty.CurrentSettlement) ? "Stationed at " : "Traveling to ") + mobileParty.CurrentSettlement.Name;
			}
			else
			{
				text = (mobileParty.IsMoving ? "Traveling with the force" : "Awaiting orders");
			}
			string text2 = (string.IsNullOrEmpty(trainingFocus) ? "Resting" : SkillLabel(trainingFocus));
			MBTextManager.SetTextVariable("SC_SERVICE_DUTY", new TextObject((hero == null) ? "Awaiting orders." : ("ACTIVE DUTY\n" + hero.Name?.ToString() + "\n" + text + "\n\n" + Rank + " | " + RankProgress + "\nDaily pay: " + Pay + " credits\nTraining: " + text2)));
		}

		private Hero Commander()
		{
			if (!string.IsNullOrEmpty(commanderId))
			{
				return Hero.AllAliveHeroes.FirstOrDefault((Hero h) => h.StringId == commanderId);
			}
			return null;
		}

		private bool IsCommander(Hero h)
		{
			if (h != null)
			{
				return h.StringId == commanderId;
			}
			return false;
		}

		private bool Eligible(Hero h)
		{
			if (string.IsNullOrEmpty(commanderId) && h != null && h != Hero.MainHero && h.IsLord && h.PartyBelongedTo?.LeaderHero == h && h.PartyBelongedTo.IsLordParty && h.MapFaction != null && Hero.MainHero.MapFaction != null)
			{
				return !Hero.MainHero.MapFaction.IsAtWarWith(h.MapFaction);
			}
			return false;
		}

		private bool CanTransfer(Hero h)
        {
            var main = MobileParty.MainParty;
            return HasServiceContract && h != null && h != Hero.MainHero && !IsCommander(h) && h.IsLord &&
                h.PartyBelongedTo?.LeaderHero == h && h.PartyBelongedTo.IsLordParty && h.PartyBelongedTo.IsActive &&
                h.MapFaction?.StringId == serviceFactionId && CommanderValid(h) &&
                main != null && main.MapEvent == null && !Hero.MainHero.IsPrisoner;
        }

        private void TransferCommander(Hero h)
        {
            if (!CanTransfer(h)) return;
            commanderId = h.StringId;
            ignoredBattle = null;
            joinedServiceBattle = null;
            followRequested = true;
            if (!TrainingAllowed(trainingFocus)) trainingFocus = "";
            Say("Military transfer: " + h.Name + ". Retaining rank " + Rank + " and career record.");
        }

        private void Enlist(Hero h)
		{
			if (Eligible(h))
			{
				DismissRegulars();
				commanderId = h.StringId;
                serviceFactionId = h.MapFaction.StringId;
                RestoreCareer(serviceFactionId);
				// Resume saved faction rank and career statistics.
				trainingFocus = "";
				lastPayDay = (int)CampaignTime.Now.ToDays;
				followRequested = true;
				Say("Military service: enlisted under " + h.Name?.ToString() + ". Rank: " + Rank + ".");
			}
		}

		internal bool IsServiceBattle(MapEvent e)
		{
			MobileParty mobileParty = Commander()?.PartyBelongedTo;
			if (HasServiceContract && mobileParty != null && e != null && e.PlayerSide != BattleSideEnum.None && e.PartiesOnSide(e.PlayerSide).Any((MapEventParty x) => x.Party == PartyBase.MainParty))
			{
				if (CommanderSide(mobileParty, e) != e.PlayerSide)
				{
					return joinedServiceBattle == e;
				}
				return true;
			}
			return false;
		}

		private void DismissRegulars()
		{
			TroopRoster memberRoster = MobileParty.MainParty.MemberRoster;
			int num = 0;
			foreach (TroopRosterElement item in (from x in memberRoster.GetTroopRoster()
				where x.Character != null && !x.Character.IsHero && x.Number > 0
				select x).ToList())
			{
				memberRoster.AddToCounts(item.Character, -item.Number, insertAtFront: false, -item.WoundedNumber, -item.Xp);
				num += item.Number;
			}
			if (num > 0)
			{
				Say("Military enlistment: " + num + " regular troops permanently dismissed. Companions remain.");
			}
		}

		private void SetRecord()
		{
			Hero hero = Commander();
			MBTextManager.SetTextVariable("SC_SERVICE_RECORD", new TextObject((hero == null) ? "No active commander." : ("Commander: " + hero.Name?.ToString() + "\nRank: " + Rank + " (" + RankProgress + ")\nPersonal kills: " + personalKills + " | Knockouts: " + personalKnockouts + "\nCareer days served: " + serviceDays + "\nShared victories: " + victories + "\nDaily pay: " + Pay + " credits\nTraining: " + (string.IsNullOrEmpty(trainingFocus) ? "Resting" : SkillLabel(trainingFocus)) + " (" + ((trainingDay == (int)CampaignTime.Now.ToDays) ? trainingHours : 0) + "/8 hours today)")));
		}

		private void Discharge(string message)
		{
			if (string.IsNullOrEmpty(serviceFactionId)) serviceFactionId = Commander()?.MapFaction?.StringId ?? "";
            StoreCareer();
			commanderId = "";
			serviceFactionId = "";
			serviceDays = 0;
			victories = 0;
			rankXp = 0;
			personalKills = 0;
			personalKnockouts = 0;
			trainingFocus = "";
			lastPayDay = -1;
			followRequested = false;
			ignoredBattle = null;
			joinedServiceBattle = null;
			if (MobileParty.MainParty != null)
			{
				MobileParty.MainParty.IsVisible = true;
				if (MobileParty.MainParty.MapEvent == null)
				{
					MobileParty.MainParty.SetMoveModeHold();
				}
			}
			Say(message);
		}

		private bool CommanderValid(Hero h)
		{
			if (h != null && !h.IsPrisoner && h.MapFaction != null && Hero.MainHero?.MapFaction != null && (string.IsNullOrEmpty(serviceFactionId) || h.MapFaction.StringId == serviceFactionId))
			{
				return !Hero.MainHero.MapFaction.IsAtWarWith(h.MapFaction);
			}
			return false;
		}

		private void Daily()
		{
			if (string.IsNullOrEmpty(commanderId))
			{
				return;
			}
			Hero hero = Commander();
			if (!CommanderValid(hero))
			{
				Discharge("Military contract ended: commander lost or hostile.");
				return;
			}
			MobileParty partyBelongedTo = hero.PartyBelongedTo;
			MobileParty mainParty = MobileParty.MainParty;
			int num = (int)CampaignTime.Now.ToDays;
			if (num > lastPayDay && partyBelongedTo != null && mainParty != null && !Hero.MainHero.IsPrisoner && !(mainParty.GetPosition2D.Distance(partyBelongedTo.GetPosition2D) > 8f))
			{
				lastPayDay = num;
				string rank = Rank;
				serviceDays++;
				AwardRankXp(10);
				int num2 = Math.Min(Pay, hero.Gold);
				if (num2 > 0)
				{
					GiveGoldAction.ApplyBetweenCharacters(hero, Hero.MainHero, num2);
				}
				Say("Military service: " + num2 + " credits received." + ((Rank != rank) ? (" Promoted to " + Rank + ".") : ""));
			}
		}

		private void BattleEnded(MapEvent e)
		{
			if (!string.IsNullOrEmpty(commanderId) && e != null)
			{
				MobileParty mobileParty = Commander()?.PartyBelongedTo;
				if (mobileParty != null && e.WinningSide != BattleSideEnum.None && e.PartiesOnSide(e.WinningSide).Any((MapEventParty x) => x.Party == PartyBase.MainParty) && (CommanderSide(mobileParty, e) == e.WinningSide || joinedServiceBattle == e))
				{
					string rank = Rank;
					victories++;
					AwardRankXp(50);
					Hero.MainHero.AddSkillXp(DefaultSkills.Tactics, 60f);
					Say("Military service: shared victory recorded." + ((Rank != rank) ? (" Promoted to " + Rank + ".") : ""));
				}
			}
		}

		private static BattleSideEnum CommanderSide(MobileParty p, MapEvent e)
		{
			if (p == null || e == null)
			{
				return BattleSideEnum.None;
			}
			BattleSideEnum[] array = new BattleSideEnum[2]
			{
				BattleSideEnum.Attacker,
				BattleSideEnum.Defender
			};
			foreach (BattleSideEnum battleSideEnum in array)
			{
				MBReadOnlyList<MapEventParty> source = e.PartiesOnSide(battleSideEnum);
				if (source.Any((MapEventParty x) => x.Party == p.Party))
				{
					return battleSideEnum;
				}
				MobileParty leader = p.Army?.LeaderParty;
				if (leader != null && source.Any((MapEventParty x) => x.Party == leader.Party))
				{
					return battleSideEnum;
				}
			}
			Settlement mapEventSettlement = e.MapEventSettlement;
			if (mapEventSettlement != null && (e.IsSiegeAssault || e.IsSiegeOutside || e.IsSallyOut))
			{
				if (p.BesiegerCamp != null && p.BesiegerCamp.SiegeEvent == mapEventSettlement.SiegeEvent)
				{
					return BattleSideEnum.Attacker;
				}
				if (p.CurrentSettlement == mapEventSettlement && p.MapFaction == mapEventSettlement.MapFaction)
				{
					return BattleSideEnum.Defender;
				}
			}
			return BattleSideEnum.None;
		}

		private bool FindServiceBattle(out MapEvent battle, out BattleSideEnum side)
		{
			battle = null;
			side = BattleSideEnum.None;
			MobileParty mobileParty = Commander()?.PartyBelongedTo;
			if (mobileParty == null)
			{
				return false;
			}
			Settlement currentSettlement = mobileParty.CurrentSettlement;
			BesiegerCamp besiegerCamp = mobileParty.BesiegerCamp;
			MapEvent[] array = new MapEvent[6]
			{
				mobileParty.MapEvent,
				mobileParty.Army?.LeaderParty?.MapEvent,
				besiegerCamp?.LeaderParty?.MapEvent,
				currentSettlement?.Party?.MapEvent,
				currentSettlement?.Town?.GarrisonParty?.MapEvent,
				currentSettlement?.SiegeEvent?.BesiegerCamp?.LeaderParty?.MapEvent
			};
			foreach (MapEvent mapEvent in array)
			{
				if (mapEvent != null && !mapEvent.HasWinner && !mapEvent.IsFinalized && (mapEvent.IsFieldBattle || mapEvent.IsSiegeAssault || mapEvent.IsSiegeOutside || mapEvent.IsSallyOut))
				{
					BattleSideEnum battleSideEnum = CommanderSide(mobileParty, mapEvent);
					if (battleSideEnum != BattleSideEnum.None)
					{
						battle = mapEvent;
						side = battleSideEnum;
						return true;
					}
				}
			}
			return false;
		}

		private void SetBattleText()
		{
			if (!FindServiceBattle(out MapEvent battle, out BattleSideEnum side))
			{
				MBTextManager.SetTextVariable("SC_SERVICE_BATTLE", new TextObject("Your commander is no longer engaged."));
				return;
			}
			Settlement mapEventSettlement = battle.MapEventSettlement;
			string text;
			if (battle.IsSiegeAssault)
			{
				text = ((side == BattleSideEnum.Attacker) ? "Siege assault" : "Siege defence");
			}
			else if (battle.IsSiegeOutside)
			{
				text = "Battle outside the fortifications";
			}
			else
			{
				text = (battle.IsSallyOut ? "Sally out" : "Field engagement");
			}
			MBTextManager.SetTextVariable("SC_SERVICE_BATTLE", new TextObject(text + ((mapEventSettlement == null) ? "" : (" at " + mapEventSettlement.Name)) + ".\nYour commander has called you and your companions into action. Join their side of the battle."));
		}

		private bool OwnServiceMenu(MapState state)
		{
			if (!(state.GameMenuId == "sc_service_travel") && !(state.GameMenuId == "sc_service_record") && !(state.GameMenuId == "sc_service_training_menu") && !(state.GameMenuId == "sc_service_battle"))
			{
				return state.GameMenuId == "sc_service_discharge";
			}
			return true;
		}

		private void JoinServiceBattle(MenuCallbackArgs args)
		{
			MobileParty mainParty = MobileParty.MainParty;
			if (mainParty == null || mainParty.MapEvent != null || !FindServiceBattle(out MapEvent battle, out BattleSideEnum side))
			{
				GameMenu.SwitchToMenu("sc_service_travel");
				return;
			}
			if (Hero.MainHero.IsWounded)
			{
				Say("You are too wounded to fight.");
				return;
			}
			Settlement mapEventSettlement = battle.MapEventSettlement;
			bool flag = battle.IsSiegeAssault && mapEventSettlement != null;
			try
			{
				if (PlayerEncounter.Current != null)
				{
					PlayerEncounter.Finish(forcePlayerOutFromSettlement: false);
				}
				if (mainParty.CurrentSettlement != null && (!flag || side != BattleSideEnum.Defender || mainParty.CurrentSettlement != mapEventSettlement))
				{
					LeaveSettlementAction.ApplyForParty(mainParty);
				}
				if (flag && side == BattleSideEnum.Defender && mainParty.CurrentSettlement != mapEventSettlement)
				{
					EnterSettlementAction.ApplyForParty(mainParty, mapEventSettlement);
				}
				if (flag)
				{
					PlayerEncounter.RestartPlayerEncounter(mapEventSettlement.Party, battle.AttackerSide.LeaderParty, forcePlayerOutFromSettlement: false);
				}
				else
				{
					PartyBase leaderParty = battle.GetMapEventSide((side != BattleSideEnum.Attacker) ? BattleSideEnum.Attacker : BattleSideEnum.Defender).LeaderParty;
					if (leaderParty == null)
					{
						return;
					}
					PlayerEncounter.RestartPlayerEncounter(leaderParty, mainParty.Party, forcePlayerOutFromSettlement: false);
				}
				if (PlayerEncounter.Current == null || PlayerEncounter.EncounteredBattle != battle)
				{
					PlayerEncounter.Finish(forcePlayerOutFromSettlement: false);
					Say("The engagement is no longer available.");
					return;
				}
				PlayerEncounter.JoinBattle(side);
				if (mainParty.MapEvent != battle || mainParty.Party.Side != side)
				{
					PlayerEncounter.Finish(forcePlayerOutFromSettlement: false);
					Say("Unable to join this engagement.");
					return;
				}
				joinedServiceBattle = battle;
				ignoredBattle = null;
				mainParty.IsVisible = true;
				if (flag && side == BattleSideEnum.Attacker && mainParty.BesiegerCamp == null && mapEventSettlement.SiegeEvent != null)
				{
					mainParty.BesiegerCamp = mapEventSettlement.SiegeEvent.BesiegerCamp;
				}
				if (flag && PlayerSiege.PlayerSiegeEvent == null)
				{
					PlayerSiege.StartPlayerSiege(side, isSimulation: false, mapEventSettlement);
				}
				MenuHelper.EncounterAttackConsequence(args);
			}
			catch (Exception)
			{
				if (mainParty.MapEvent != battle)
				{
					try
					{
						PlayerEncounter.Finish(forcePlayerOutFromSettlement: false);
					}
					catch
					{
					}
					GameMenu.SwitchToMenu("sc_service_travel");
				}
				else
				{
					GameMenu.SwitchToMenu("encounter");
				}
				Say("Military service: the battle encounter could not open directly.");
			}
		}

		private bool IsSettlementRoot(MapState state)
		{
			if (!(state.GameMenuId == "town") && !(state.GameMenuId == "castle"))
			{
				return state.GameMenuId == "village";
			}
			return true;
		}

		private bool CanLeaveServiceSettlement(MapState state)
		{
			if (state.AtMenu && !OwnServiceMenu(state) && !IsSettlementRoot(state) && !(state.GameMenuId == "town_wait") && !(state.GameMenuId == "castle_wait"))
			{
				return state.GameMenuId == "village_wait";
			}
			return true;
		}

		internal void ServiceTick(float dt)
		{
			if (EventPopup.Active || InformationManager.IsAnyInquiryActive())
			{
				return;
			}
			serviceClock += dt;
			if (serviceClock < 0.2f)
			{
				return;
			}
			serviceClock = 0f;
			if (!(Game.Current?.GameStateManager?.ActiveState is MapState { MapConversationActive: false, IsSimulationActive: false } mapState))
			{
				return;
			}
			MobileParty mainParty = MobileParty.MainParty;
			if (mainParty == null || Hero.MainHero == null || mainParty.MapEvent != null || Hero.MainHero.IsPrisoner)
			{
				return;
			}
			if (!HasServiceContract)
			{
				if (mapState.AtMenu && OwnServiceMenu(mapState))
				{
					ReturnTown();
				}
				return;
			}
			Hero hero = Commander();
			MobileParty mobileParty = hero?.PartyBelongedTo;
			if (!CommanderValid(hero) || mobileParty == null || !mobileParty.IsActive)
			{
				mainParty.IsVisible = true;
				return;
			}
			try
			{
				mainParty.IsVisible = true;
				if (PlayerEncounter.EncounteredMobileParty == mobileParty)
				{
					PlayerEncounter.Finish(forcePlayerOutFromSettlement: false);
					followRequested = false;
				}
				if (FindServiceBattle(out MapEvent battle, out BattleSideEnum _) && battle != ignoredBattle && mainParty.GetPosition2D.Distance(mobileParty.GetPosition2D) < 8f)
				{
					if (!mapState.AtMenu)
					{
						GameMenu.ActivateGameMenu("sc_service_battle");
						return;
					}
					if ((OwnServiceMenu(mapState) || (mainParty.CurrentSettlement != null && mainParty.CurrentSettlement == battle.MapEventSettlement && CanLeaveServiceSettlement(mapState))) && mapState.GameMenuId != "sc_service_battle")
					{
						GameMenu.SwitchToMenu("sc_service_battle");
						return;
					}
					if (mapState.GameMenuId == "sc_service_battle")
					{
						return;
					}
					if (PlayerEncounter.Current != null && PlayerEncounter.EncounteredBattle == battle)
					{
						PlayerEncounter.Finish(forcePlayerOutFromSettlement: false);
						GameMenu.ActivateGameMenu("sc_service_battle");
						return;
					}
				}
				if (mapState.GameMenuId == "sc_service_battle" && !FindServiceBattle(out MapEvent _, out BattleSideEnum _))
				{
					GameMenu.SwitchToMenu("sc_service_travel");
					return;
				}
				Settlement currentSettlement = mobileParty.CurrentSettlement;
				Settlement currentSettlement2 = mainParty.CurrentSettlement;
				if (currentSettlement2 != null)
				{
					if (currentSettlement2 == currentSettlement)
					{
						if (!mapState.AtMenu && PlayerEncounter.Current == null)
						{
							GameMenu.ActivateGameMenu(SettlementMenu(currentSettlement2));
						}
						return;
					}
					if (!CanLeaveServiceSettlement(mapState))
					{
						return;
					}
					PlayerEncounter.LeaveSettlement();
					if (PlayerEncounter.Current != null)
					{
						PlayerEncounter.Finish(forcePlayerOutFromSettlement: false);
					}
					else if (mapState.AtMenu)
					{
						GameMenu.ExitToLast();
					}
					Say("Orders received: departing " + currentSettlement2.Name?.ToString() + " with " + hero.Name?.ToString() + ".");
					if (mapState.AtMenu)
					{
						GameMenu.SwitchToMenu("sc_service_travel");
					}
				}
				if (PlayerEncounter.Current != null)
				{
					return;
				}
				MobileParty.NavigationType navigationType = mainParty.NavigationCapability;
				if (navigationType == MobileParty.NavigationType.None)
				{
					navigationType = MobileParty.NavigationType.Default;
				}
				if (currentSettlement != null && !currentSettlement.IsUnderSiege && !currentSettlement.IsUnderRaid && (currentSettlement.MapFaction == null || mainParty.MapFaction == null || !mainParty.MapFaction.IsAtWarWith(currentSettlement.MapFaction)))
				{
					bool flag = mainParty.IsCurrentlyAtSea && currentSettlement.HasPort;
					if (mainParty.DefaultBehavior != AiBehavior.GoToSettlement || mainParty.TargetSettlement != currentSettlement || mainParty.IsTargetingPort != flag)
					{
						mainParty.SetMoveGoToSettlement(currentSettlement, navigationType, flag);
					}
					if (mainParty.GetPosition2D.Distance(mobileParty.GetPosition2D) < 1.5f && (!mapState.AtMenu || mapState.GameMenuId == "sc_service_travel"))
					{
						if (mapState.AtMenu)
						{
							GameMenu.ExitToLast();
						}
						EncounterManager.StartSettlementEncounter(mainParty, currentSettlement);
						return;
					}
				}
				else if (mainParty.TargetParty != mobileParty || mainParty.DefaultBehavior != AiBehavior.EscortParty)
				{
					mainParty.SetMoveEscortParty(mobileParty, navigationType, isTargetingPort: false);
				}
				followRequested = false;
				if (!mapState.AtMenu)
				{
					GameMenu.ActivateGameMenu("sc_service_travel");
				}
			}
			catch (Exception)
			{
			}
		}

		private void Hourly()
		{
			if (HasServiceContract)
			{
				TrainingTick();
			}
			if (!OnMap || open || InformationManager.IsAnyInquiryActive() || Hour < nextHour || !MobileParty.MainParty.IsMoving || events.Count == 0)
			{
				return;
			}
			int num = (int)CampaignTime.Now.ToDays;
			if (eventRollDay == num)
			{
				return;
			}
			eventRollDay = num;
			if (MBRandom.RandomFloat >= 0.3f)
			{
				return;
			}
			List<XElement> list = events.Where((XElement e2) => !seen.TryGetValue(A(e2, "id"), out var value) || Hour - value >= N(e2, "cooldown", 168)).ToList();
			if (list.Count == 0)
			{
				return;
			}
			int num2 = MBRandom.RandomInt(list.Sum((XElement e2) => Math.Max(1, N(e2, "weight", 1))));
			XElement e = list[0];
			foreach (XElement item in list)
			{
				num2 -= Math.Max(1, N(item, "weight", 1));
				if (num2 < 0)
				{
					e = item;
					break;
				}
			}
			seen[A(e, "id")] = Hour;
			nextHour = Hour + 48;
			Show(e);
		}

		private bool CanChoose(XElement c)
		{
			int num = Math.Max(0, -N(c, "gold"));
			if (Hero.MainHero.Gold < num)
			{
				return false;
			}
			string text = A(c, "item");
			if (!(text == ""))
			{
				return Item(text) != null;
			}
			return true;
		}

		private void Show(XElement e)
		{
			List<XElement> list = e.Elements("choice").ToList();
			List<InquiryElement> list2 = new List<InquiryElement>();
			foreach (XElement item in list)
			{
				string text = A(item, "skill");
				int num = N(item, "dc");
				int num2 = N(item, "gold");
				string text2 = ((text == "") ? "" : (SkillLabel(text) + " check: " + num + " (party best: " + Best(Skill(text)) + ", " + Math.Max(10, Math.Min(95, 60 + Best(Skill(text)) - num)) + "% success)"));
				if (num2 < 0)
				{
					text2 = text2 + ((text2 == "") ? "" : " | ") + -num2 + " credits required";
				}
				string title = A(item, "label") + ((text != "") ? (" [" + SkillLabel(text) + " " + num + "]") : "") + ((num2 < 0) ? (" (" + -num2 + " cr)") : "");
				list2.Add(new InquiryElement(item, title, null, CanChoose(item), text2));
			}
			list2.Add(new InquiryElement("leave", "Leave / ignore", null));
			open = true;
			if (EventPopup.TryShow(A(e, "title"), A(e, "text"), A(e, "id"), list2, (InquiryElement picked) =>
			{
				open = false;
				if (picked?.Identifier is XElement c)
				{
					Resolve(c);
				}
			}))
			{
				return;
			}
			MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(A(e, "title"), A(e, "text"), list2, isExitShown: true, 1, 1, "Confirm", "Leave", (List<InquiryElement> picked) =>
			{
				open = false;
				if (picked.FirstOrDefault()?.Identifier is XElement c)
				{
					Resolve(c);
				}
			}, (List<InquiryElement> _) =>
			{
				open = false;
			}), pauseGameActiveState: true);
		}

		private void Resolve(XElement c)
		{
			if (!CanChoose(c))
			{
				return;
			}
			string k = A(c, "skill");
			SkillObject skillObject = Skill(k);
			int num = N(c, "dc");
			int num2 = Math.Max(10, Math.Min(95, 60 + (Best(skillObject) - num)));
			bool flag = skillObject == null || MBRandom.RandomInt(100) < num2;
			if (skillObject != null)
			{
				Hero.MainHero.AddSkillXp(skillObject, flag ? 40 : 15);
			}
			int val = (flag ? N(c, "gold") : N(c, "failGold"));
			val = Math.Max(-Hero.MainHero.Gold, val);
			if (val > 0)
			{
				GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, val);
			}
			else if (val < 0)
			{
				GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, -val);
			}
			string text = "";
			if (flag)
			{
				ItemObject itemObject = Item(A(c, "item"));
				int number = Math.Max(1, N(c, "count", 1));
				if (itemObject != null)
				{
					MobileParty.MainParty.ItemRoster.AddToCounts(itemObject, number);
					text = "\nReceived: " + number + " x " + itemObject.Name;
				}
			}
			if (val != 0)
			{
				text = text + "\nCredits: " + ((val > 0) ? "+" : "") + val;
			}
			string text2 = A(c, flag ? "success" : "failure", flag ? "The encounter is resolved." : "The attempt fails.");
			Say(((skillObject == null) ? "" : (SkillLabel(k) + (flag ? " check passed. " : " check failed. "))) + text2 + text);
		}
	}
}
