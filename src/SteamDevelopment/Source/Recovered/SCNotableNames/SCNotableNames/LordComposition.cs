using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SCNotableNames;

public sealed class LordComposition : CampaignBehaviorBase
{
	private readonly Dictionary<CharacterObject, bool> ranged = new Dictionary<CharacterObject, bool>();

	private readonly Dictionary<CultureObject, List<CharacterObject>> pool = new Dictionary<CultureObject, List<CharacterObject>>();

	private bool busy;

	private int reports;

	public override void SyncData(IDataStore store)
	{
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSession);
		CampaignEvents.HourlyTickPartyEvent.AddNonSerializedListener(this, Check);
		CampaignEvents.OnTroopRecruitedEvent.AddNonSerializedListener(this, OnRecruit);
	}

	private void OnSession(CampaignGameStarter starter)
	{
		ranged.Clear();
		pool.Clear();
		MobileParty[] array = MobileParty.All.ToArray();
		foreach (MobileParty p in array)
		{
			Check(p);
		}
	}

	private void OnRecruit(Hero recruiterHero, Settlement settlement, Hero source, CharacterObject troop, int amount)
	{
		Check(recruiterHero?.PartyBelongedTo);
	}

	private bool IsRanged(CharacterObject c)
	{
		if (c == null)
		{
			return false;
		}
		if (ranged.TryGetValue(c, out var value))
		{
			return value;
		}
		bool flag = false;
		bool flag2 = true;
		foreach (Equipment battleEquipment in c.BattleEquipments)
		{
			flag = true;
			bool flag3 = false;
			for (int i = 0; i < 4; i++)
			{
				WeaponComponentData weaponComponentData = battleEquipment[i].Item?.PrimaryWeapon;
				if (weaponComponentData != null)
				{
					WeaponClass weaponClass = weaponComponentData.WeaponClass;
					if ((uint)(weaponClass - 16) <= 2u || (uint)(weaponClass - 24) <= 1u)
					{
						flag3 = true;
					}
				}
			}
			if (!flag3)
			{
				flag2 = false;
				break;
			}
		}
		value = flag & flag2;
		ranged[c] = value;
		return value;
	}

	private List<CharacterObject> Candidates(CultureObject c)
	{
		if (c == null)
		{
			return new List<CharacterObject>();
		}
		if (pool.TryGetValue(c, out var list))
		{
			return list;
		}
		list = new List<CharacterObject>();
		HashSet<CharacterObject> visited = new HashSet<CharacterObject>();
		Action<CharacterObject> walk = null;
		walk = (CharacterObject t) =>
		{
			if (t != null && visited.Add(t) && !t.IsHero)
			{
				if (IsRanged(t))
				{
					list.Add(t);
				}
				if (t.UpgradeTargets != null)
				{
					CharacterObject[] upgradeTargets = t.UpgradeTargets;
					foreach (CharacterObject obj in upgradeTargets)
					{
						walk(obj);
					}
				}
			}
		};
		walk(c.BasicTroop);
		walk(c.EliteBasicTroop);
		foreach (CharacterObject objectType in Game.Current.ObjectManager.GetObjectTypeList<CharacterObject>())
		{
			if (objectType.Culture == c && objectType.IsSoldier && !objectType.IsHero && IsRanged(objectType) && !list.Contains(objectType) && !objectType.StringId.Contains("militia") && !objectType.StringId.Contains("villager") && !objectType.StringId.Contains("tournament"))
			{
				list.Add(objectType);
			}
		}
		pool[c] = list;
		return list;
	}

	private void Check(MobileParty p)
	{
		if (busy || p == null || !p.IsActive || !p.IsLordParty || p.IsMainParty || p.MapEvent != null || p.LeaderHero == null || p.LeaderHero == Hero.MainHero || p.MemberRoster == null)
		{
			return;
		}
		busy = true;
		try
		{
			TroopRoster memberRoster = p.MemberRoster;
			TroopRosterElement[] source = (from x in memberRoster.GetTroopRoster()
				where x.Character != null && !x.Character.IsHero && x.Number > 0
				select x).ToArray();
			int num = source.Sum((TroopRosterElement x) => x.Number);
			int num2 = source.Where((TroopRosterElement x) => !IsRanged(x.Character)).Sum((TroopRosterElement x) => x.Number);
			int num3 = num2 - num / 5;
			CultureObject culture = FactionRules.PartyCulture(p);
			List<CharacterObject> list = Candidates(culture);
			if (list.Count == 0)
			{
				return;
			}
			list = list.Where((CharacterObject t) => FactionRules.Allowed(culture, t)).ToList();
			if (list.Count == 0)
			{
				return;
			}
			int num4 = 0;
			foreach (TroopRosterElement e in from x in source
				where !FactionRules.Allowed(culture, x.Character) || !IsRanged(x.Character)
				orderby FactionRules.Allowed(culture, x.Character) ? 1 : 0, x.Character.Tier
				select x)
			{
				bool flag = !FactionRules.Allowed(culture, e.Character);
				if (!flag && num3 <= 0)
				{
					continue;
				}
				CharacterObject characterObject = (from t in list
					orderby Math.Abs(t.Tier - e.Character.Tier), (t.Tier > e.Character.Tier) ? 1 : 0
					select t).ThenBy((CharacterObject t) => t.StringId, StringComparer.Ordinal).FirstOrDefault();
				if (characterObject != null)
				{
					int num5 = (flag ? e.Number : Math.Min(num3, e.Number));
					int num6 = Math.Min(num5, e.WoundedNumber);
					int num7 = (int)((long)e.Xp * (long)num5 / e.Number);
					memberRoster.AddToCounts(e.Character, -num5, insertAtFront: false, -num6, -num7);
					memberRoster.AddToCounts(characterObject, num5, insertAtFront: false, num6, num7);
					if (!IsRanged(e.Character))
					{
						num3 -= num5;
						num2 -= num5;
					}
					num4 += num5;
				}
			}
			if (num4 > 0 && reports++ < 100)
			{
				Debug.Print("[SC LordComposition] " + p.StringId + " shifted " + num4 + " of " + num + " soldiers to ranged; melee left=" + num2 + ".");
			}
		}
		catch (Exception ex)
		{
			if (reports++ < 100)
			{
				Debug.Print("[SC LordComposition] " + ex.Message);
			}
		}
		finally
		{
			busy = false;
		}
	}
}
