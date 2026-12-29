using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace SCRegionalClones;

public static class EliteRules
{
	internal static readonly string[] B1 = new string[6] { "sc_b1_fresh_recruit", "separatist_b1_battle_droid", "separatist_b1_battle_droid_veteran", "separatist_b1_security_droid", "separatist_b1_security_droid_veteran", "separatist_b1_droid_commander" };

	internal static readonly string[] Watch = new string[2] { "sc_death_watch_recruit", "sc_death_watch_volunteer" };

	internal static readonly string[] Mando = new string[5] { "sc_new_mandalorians_recruit", "sc_new_mandalorians_volunteer", "sc_goal_mando_guard_0", "sc_goal_mando_guard_1", "sc_goal_mando_guard_2" };

	private static readonly Dictionary<string, string[]> ClanLines = new Dictionary<string, string[]>
	{
		{
			"separatist_army",
			new string[2] { "separatist_b1_battle_droid_enforcer", "separatist_b1_grapple_droid" }
		},
		{
			"new_mandalorians",
			new string[6] { "sc_goal_mando_royal_0", "sc_goal_mando_royal_1", "sc_goal_mando_royal_2", "sc_goal_mando_royal_3", "sc_goal_mando_royal_4", "sc_goal_mando_royal_5" }
		}
	};

	private static readonly string[] WatchElite = new string[4] { "sc_goal_death_watch_0", "sc_goal_death_watch_1", "sc_goal_death_watch_2", "sc_goal_death_watch_3" };

	private static readonly string[] CisElite = new string[2] { "separatist_b1_battle_droid_enforcer", "separatist_b1_grapple_droid" };

	private static readonly Dictionary<string, string[]> AiClanLines = new Dictionary<string, string[]>
	{
		{
			"separatist_army",
			new string[12]
			{
				"separatist_b1_battle_droid_enforcer", "separatist_b1_grapple_droid", "separatist_b1a_air_battle_droid", "separatist_b1a_air_battle_droid_veteran", "sw_bx_commando_droid", "sc_goal_bx_saboteur", "sc_goal_bx_assassin", "sc_goal_bx_captain", "sc_goal_bx_security", "sc_goal_bx_diplomat",
				"sc_goal_bx_scout", "sc_goal_bx_scout_veteran"
			}
		},
		{
			"techno_union",
			new string[3] { "swsc_b2_damaged", "swsc_b2_standard", "swsc_b2_super_battle_droid" }
		},
		{
			"trade_defence_force",
			new string[3] { "separatist_b1_heavy_battle_droid", "separatist_b1_heavy_battle_droid_aa", "separatist_b1_heavy_battle_droid_veteran" }
		},
		{
			"house_vizsla",
			new string[2] { "sc_goal_death_watch_2", "sc_goal_death_watch_3" }
		},
		{
			"house_kryze",
			new string[2] { "sc_goal_death_watch_nite_0", "sc_goal_death_watch_nite_1" }
		},
		{
			"clan_fett",
			new string[2] { "sc_hemp_mando_fett", "sc_hemp_mando_fettelite" }
		},
		{
			"new_mandalorians",
			new string[6] { "sc_goal_mando_royal_0", "sc_goal_mando_royal_1", "sc_goal_mando_royal_2", "sc_goal_mando_royal_3", "sc_goal_mando_royal_4", "sc_goal_mando_royal_5" }
		}
	};

	internal static string[] Line(Clan clan)
	{
		if (clan == null)
		{
			return null;
		}
		if (Logic.Lines.TryGetValue(clan.StringId, out string[] value) || ClanLines.TryGetValue(clan.StringId, out value))
		{
			return value;
		}
		return clan.Culture?.StringId switch
		{
			"separatist" => CisElite, 
			"death_watch" => WatchElite, 
			"new_mandalorians" => ClanLines["new_mandalorians"], 
			_ => null, 
		};
	}

	internal static string[] AiLine(Clan clan)
	{
		if (clan == null)
		{
			return null;
		}
		if (!Logic.Lines.TryGetValue(clan.StringId, out string[] value) && !AiClanLines.TryGetValue(clan.StringId, out value))
		{
			return null;
		}
		return value;
	}

	internal static bool AiOwn(Clan clan, CharacterObject troop)
	{
		if (clan == null || troop == null || troop.IsHero)
		{
			return false;
		}
		if (Logic.Lines.ContainsKey(clan.StringId) && troop.Culture?.StringId == clan.StringId)
		{
			return true;
		}
		string[] array = AiLine(clan);
		if (array != null)
		{
			return Enumerable.Contains(array, troop.StringId);
		}
		return false;
	}

	private static string Family(string culture)
	{
		if (culture == null)
		{
			return null;
		}
		if (culture == "republic" || Logic.Lines.ContainsKey(culture))
		{
			return "republic";
		}
		switch (culture)
		{
		case "separatist":
			return "separatist";
		case "death_watch":
		case "new_mandalorians":
			return "mandalorian";
		default:
			return null;
		}
	}

	internal static bool Allowed(Clan clan, CharacterObject subject)
	{
		if (clan == null || subject == null || subject.IsHero)
		{
			return true;
		}
		if (AiOwn(clan, subject))
		{
			return true;
		}
		if (Logic.Lines.ContainsKey(subject.Culture?.StringId ?? "") || AiClanLines.Values.Any((string[] l) => Enumerable.Contains(l, subject.StringId)))
		{
			return false;
		}
		string text = Family(clan.Culture?.StringId);
		string text2 = Family(subject.Culture?.StringId);
		if (text != null && text2 != null)
		{
			return text == text2;
		}
		return true;
	}

	public static bool RecruitGate(MobileParty side1Party, CharacterObject subject, Hero individual)
	{
		if (side1Party == null || side1Party == MobileParty.MainParty || !side1Party.IsLordParty)
		{
			return true;
		}
		return Allowed(side1Party.LeaderHero?.Clan, subject);
	}

	public static void FilterUpgradeTargets(PartyBase party, object __result)
	{
		if (party?.MobileParty == null || party.MobileParty == MobileParty.MainParty || !party.MobileParty.IsLordParty || !(__result is IList list))
		{
			return;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			object obj = list[num];
			if (obj != null && obj.GetType().GetField("UpgradeTarget")?.GetValue(obj) is CharacterObject subject && !Allowed(party.LeaderHero?.Clan, subject))
			{
				list.RemoveAt(num);
			}
		}
	}

	internal static string[] Regular(string culture)
	{
		if (culture == null)
		{
			return null;
		}
		if (culture == "republic" || Logic.Lines.ContainsKey(culture))
		{
			return Logic.Common;
		}
		return culture switch
		{
			"separatist" => B1, 
			"death_watch" => Watch, 
			"new_mandalorians" => Mando, 
			_ => null, 
		};
	}

	internal static string[] SettlementRegular(Settlement s)
	{
		if (s == null)
		{
			return null;
		}
		return Regular(s.MapFaction?.Culture?.StringId) ?? Regular(s.Culture?.StringId);
	}

	internal static CharacterObject Recruit(Settlement s)
	{
		if (s == null || !s.IsTown)
		{
			return null;
		}
		if (Logic.Worlds.TryGetValue(s.StringId, out string value) && Logic.Lines.TryGetValue(value, out string[] value2))
		{
			return Logic.At(value2, 1);
		}
		if (s.OwnerClan == null)
		{
			return null;
		}
		string[] array = Line(s.OwnerClan);
		if (array == null)
		{
			return null;
		}
		return Logic.At(array, 1);
	}

	internal static bool Friendly(Settlement s)
	{
		if (Recruit(s) != null && Hero.MainHero != null && Hero.MainHero.MapFaction != null && s.MapFaction != null)
		{
			if (Hero.MainHero.MapFaction != s.MapFaction)
			{
				if (Hero.MainHero.Clan.Kingdom == null)
				{
					return !Hero.MainHero.MapFaction.IsAtWarWith(s.MapFaction);
				}
				return false;
			}
			return true;
		}
		return false;
	}
}
