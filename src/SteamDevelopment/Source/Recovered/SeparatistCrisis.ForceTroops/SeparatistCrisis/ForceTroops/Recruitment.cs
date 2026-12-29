using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace SeparatistCrisis.ForceTroops;

internal static class Recruitment
{
	internal static MethodInfo MarketCulture;

	public static bool KeepForceTroops(CharacterObject troop, ref bool __result)
	{
		if (!Force(troop))
		{
			return true;
		}
		__result = false;
		return false;
	}

	internal static bool Force(CharacterObject c)
	{
		if (c != null)
		{
			if (!c.StringId.StartsWith("sc_jedi_"))
			{
				return c.StringId.StartsWith("sc_sith_");
			}
			return true;
		}
		return false;
	}

	private static bool Eligible(Settlement s)
	{
		if (s != null && s.IsVillage && s.Village.Bound != null && s.Village.Bound.IsCastle)
		{
			return Starter((string)MarketCulture.Invoke(null, new object[1] { s })) != null;
		}
		return false;
	}

	internal static string Starter(string culture)
	{
		if (!(culture == "republic"))
		{
			if (!(culture == "separatist"))
			{
				return null;
			}
			return "sc_sith_initiate";
		}
		return "sc_jedi_initiate";
	}

	internal static string Elite(string culture)
	{
		if (!(culture == "republic"))
		{
			if (!(culture == "separatist"))
			{
				return null;
			}
			return "separatist_b1_battle_droid_enforcer";
		}
		return "republic_clone_arc_recruit";
	}

	public static void Before(Settlement settlement, out Dictionary<Hero, bool[]> __state)
	{
		__state = null;
		if (!Eligible(settlement))
		{
			return;
		}
		__state = new Dictionary<Hero, bool[]>();
		foreach (Hero notable in settlement.Notables)
		{
			if (notable.IsAlive && notable.CanHaveRecruits)
			{
				__state[notable] = notable.VolunteerTypes.Select((CharacterObject c) => c == null).ToArray();
			}
		}
	}

	public static void After(Settlement settlement, Dictionary<Hero, bool[]> __state)
	{
		if (__state == null)
		{
			return;
		}
		string culture = (string)MarketCulture.Invoke(null, new object[1] { settlement });
		string text = Starter(culture);
		if (text == null)
		{
			return;
		}
		CharacterObject characterObject = CharacterObject.Find(text);
		if (characterObject == null)
		{
			return;
		}
		foreach (KeyValuePair<Hero, bool[]> item in __state)
		{
			Hero key = item.Key;
			int num = item.Value.Count((bool empty) => empty) - key.VolunteerTypes.Count((CharacterObject c) => c == null);
			if (num <= 0)
			{
				continue;
			}
			CharacterObject basicVolunteer = Campaign.Current.Models.VolunteerModel.GetBasicVolunteer(key);
			if (!key.IsRuralNotable || basicVolunteer?.StringId != Elite(culture))
			{
				continue;
			}
			for (int num2 = 0; num2 < key.VolunteerTypes.Length; num2++)
			{
				if (num <= 0)
				{
					break;
				}
				if (key.VolunteerTypes[num2] == basicVolunteer)
				{
					num--;
					if (MBRandom.RandomFloat < 1f / 3f)
					{
						key.VolunteerTypes[num2] = characterObject;
					}
				}
			}
		}
	}

	public static void Rate(Hero hero, int index, ref float __result)
	{
		if (hero?.VolunteerTypes != null && index >= 0 && index < hero.VolunteerTypes.Length && Force(hero.VolunteerTypes[index]))
		{
			__result /= 3f;
		}
	}
}
