using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace SeparatistCrisis.RegionalClones
{
	public sealed class EliteRecruitmentBehavior : CampaignBehaviorBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static Func<KeyValuePair<string, int>, string> _003C_003E9__5_0;

			public static GameMenuOption.OnConditionDelegate _003C_003E9__9_0;

			public static GameMenuOption.OnConsequenceDelegate _003C_003E9__9_1;

			public static GameMenuOption.OnConditionDelegate _003C_003E9__9_5;

			public static GameMenuOption.OnConsequenceDelegate _003C_003E9__9_6;

			internal string _003CSyncData_003Eb__5_0(KeyValuePair<string, int> k)
			{
				return k.Key + "=" + k.Value;
			}

			internal bool _003CMenus_003Eb__9_0(MenuCallbackArgs a)
			{
				return EliteRules.Friendly(Settlement.CurrentSettlement);
			}

			internal void _003CMenus_003Eb__9_1(MenuCallbackArgs a)
			{
				GameMenu.SwitchToMenu("sc_clan_elite_recruitment");
			}

			internal bool _003CMenus_003Eb__9_5(MenuCallbackArgs a)
			{
				return true;
			}

			internal void _003CMenus_003Eb__9_6(MenuCallbackArgs a)
			{
				Settlement currentSettlement = Settlement.CurrentSettlement;
				if (currentSettlement == null)
				{
					goto IL_0042;
				}
				string menuId;
				if (currentSettlement.IsVillage)
				{
					menuId = "village";
				}
				else
				{
					if (!currentSettlement.IsCastle)
					{
						goto IL_0042;
					}
					menuId = "castle";
				}
				goto IL_0047;
				IL_0042:
				menuId = "town";
				goto IL_0047;
				IL_0047:
				GameMenu.SwitchToMenu(menuId);
			}
		}

		private string saved = "";

		private Dictionary<string, int> used = new Dictionary<string, int>();

		private const string Menu = "sc_clan_elite_recruitment";

		private const int Capacity = 6;

		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Menus);
		}

		public override void SyncData(IDataStore store)
		{
			if (store.IsSaving)
			{
				saved = string.Join(";", used.Select((KeyValuePair<string, int> k) => k.Key + "=" + k.Value));
			}
			store.SyncData("sc_clan_elite_stock_v1", ref saved);
			if (!store.IsLoading)
			{
				return;
			}
			used.Clear();
			string[] array = (saved ?? "").Split(new char[1] { ';' });
			for (int num = 0; num < array.Length; num++)
			{
				string[] array2 = array[num].Split(new char[1] { '=' });
				if (array2.Length == 2 && int.TryParse(array2[1], out var result))
				{
					used[array2[0]] = result;
				}
			}
		}

		private string Key(Settlement s)
		{
			return s.StringId + ":" + (int)CampaignTime.Now.ToDays / 3;
		}

		private int Stock(Settlement s)
		{
			if (!used.TryGetValue(Key(s), out var value))
			{
				return 6;
			}
			return Math.Max(0, 6 - value);
		}

		private int Cost(CharacterObject c)
		{
			return Math.Max(1, Campaign.Current.Models.PartyWageModel.GetTroopRecruitmentCost(c, Hero.MainHero).RoundedResultNumber);
		}

		private void Menus(CampaignGameStarter c)
		{
			c.AddGameMenuOption("town", "sc_clan_elites", "Recruit Elite Troops", (MenuCallbackArgs a) => EliteRules.Friendly(Settlement.CurrentSettlement), (MenuCallbackArgs a) =>
			{
				GameMenu.SwitchToMenu("sc_clan_elite_recruitment");
			}, isLeave: false, 4);
			c.AddGameMenuOption("village", "sc_clan_elites", "Recruit Elite Troops", _003C_003Ec._003C_003E9__9_0, _003C_003Ec._003C_003E9__9_1, isLeave: false, 4);
			c.AddGameMenu("sc_clan_elite_recruitment", "Elite recruitment - {SC_ELITE_CLAN}\n{SC_ELITE_TROOP}\nAvailable recruits: {SC_ELITE_STOCK}\nCost per recruit: {SC_ELITE_COST} credits", (MenuCallbackArgs a) =>
			{
				Settlement currentSettlement = Settlement.CurrentSettlement;
				CharacterObject characterObject = EliteRules.Recruit(currentSettlement);
				MBTextManager.SetTextVariable("SC_ELITE_CLAN", currentSettlement?.OwnerClan?.Name ?? new TextObject("Unavailable"));
				MBTextManager.SetTextVariable("SC_ELITE_TROOP", characterObject?.Name ?? new TextObject("Unavailable"));
				MBTextManager.SetTextVariable("SC_ELITE_STOCK", (currentSettlement != null) ? Stock(currentSettlement) : 0);
				MBTextManager.SetTextVariable("SC_ELITE_COST", (characterObject != null) ? Cost(characterObject) : 0);
			});
			c.AddGameMenuOption("sc_clan_elite_recruitment", "sc_clan_elite_buy", "Recruit one elite troop", (MenuCallbackArgs a) =>
			{
				Settlement currentSettlement = Settlement.CurrentSettlement;
				CharacterObject characterObject = EliteRules.Recruit(currentSettlement);
				MobileParty mainParty = MobileParty.MainParty;
				a.IsEnabled = EliteRules.Friendly(currentSettlement) && characterObject != null && Stock(currentSettlement) > 0 && Hero.MainHero.Gold >= Cost(characterObject) && mainParty != null && mainParty.Party.NumberOfAllMembers < mainParty.Party.PartySizeLimit;
				return true;
			}, (MenuCallbackArgs a) =>
			{
				Settlement s = Settlement.CurrentSettlement;
				CharacterObject characterObject = EliteRules.Recruit(s);
				MobileParty mainParty = MobileParty.MainParty;
				if (EliteRules.Friendly(s) && characterObject != null && Stock(s) > 0 && mainParty != null && mainParty.Party.NumberOfAllMembers < mainParty.Party.PartySizeLimit)
				{
					int num = Cost(characterObject);
					if (Hero.MainHero.Gold >= num)
					{
						int troopCount = mainParty.MemberRoster.GetTroopCount(characterObject);
						mainParty.MemberRoster.AddToCounts(characterObject, 1);
						if (mainParty.MemberRoster.GetTroopCount(characterObject) == troopCount + 1)
						{
							GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero, null, num);
							string key = Key(s);
							string[] array = used.Keys.Where((string x) => x.StartsWith(s.StringId + ":") && x != key).ToArray();
							foreach (string key2 in array)
							{
								used.Remove(key2);
							}
							used.TryGetValue(key, out var value);
							used[key] = value + 1;
							GameMenu.SwitchToMenu("sc_clan_elite_recruitment");
						}
					}
				}
			});
			c.AddGameMenuOption("sc_clan_elite_recruitment", "sc_clan_elite_back", "Back", (MenuCallbackArgs a) => true, (MenuCallbackArgs a) =>
			{
				Settlement currentSettlement = Settlement.CurrentSettlement;
				if (currentSettlement == null)
				{
					goto IL_0042;
				}
				string menuId;
				if (currentSettlement.IsVillage)
				{
					menuId = "village";
				}
				else
				{
					if (!currentSettlement.IsCastle)
					{
						goto IL_0042;
					}
					menuId = "castle";
				}
				goto IL_0047;
				IL_0042:
				menuId = "town";
				goto IL_0047;
				IL_0047:
				GameMenu.SwitchToMenu(menuId);
			}, isLeave: true);
		}
	}
}
