using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.GunshipTest;

public sealed class MountMarkets : CampaignBehaviorBase
{
	private Dictionary<string, int> weeks = new Dictionary<string, int>();

	private static bool patched;

	public override void SyncData(IDataStore store)
	{
		store.SyncData("sc_mount_weeks_v1", ref weeks);
		if (weeks == null)
		{
			weeks = new Dictionary<string, int>();
		}
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Start);
		CampaignEvents.DailyTickTownEvent.AddNonSerializedListener(this, Stock);
		CampaignEvents.SettlementEntered.AddNonSerializedListener(this, Enter);
	}

	private void Enter(MobileParty p, Settlement s, Hero h)
	{
		if (p == MobileParty.MainParty && s != null && s.IsTown)
		{
			Stock(s.Town);
		}
	}

	private void Start(CampaignGameStarter starter)
	{
		if (!patched)
		{
			MethodInfo original = AccessTools.Method(typeof(TownMarketData), "GetPrice", new Type[4]
			{
				typeof(EquipmentElement),
				typeof(MobileParty),
				typeof(bool),
				typeof(PartyBase)
			});
			new Harmony("SC.MountMarkets").Patch(original, null, new HarmonyMethod(typeof(MountMarkets), "Price"));
			patched = true;
		}
		foreach (Town allTown in Town.AllTowns)
		{
			Stock(allTown);
		}
	}

	public static void Price(EquipmentElement __0, bool __2, ref int __result)
	{
		string text = __0.Item?.StringId;
		int num = ((text == "sw_atst") ? 120000 : ((text == "sw_atrt_light") ? 76000 : 0));
		if (num > 0)
		{
			__result = (__2 ? Math.Min(__result, num * 8 / 10) : num);
		}
	}

	private void Stock(Town t)
	{
		if (t == null || !t.IsTown || t.Settlement?.ItemRoster == null)
		{
			return;
		}
		Settlement settlement = t.Settlement;
		IFaction mapFaction = settlement.MapFaction;
		string text = mapFaction?.Culture?.StringId ?? settlement.Culture?.StringId;
		bool flag = mapFaction?.StringId == "separatist" || text == "separatist";
		bool flag2 = !flag && (mapFaction?.StringId == "galactic_republic" || text == "republic" || text == "galactic_republic");
		int num = (int)CampaignTime.Now.ToDays / 7;
		int num2 = num * 3 + (flag ? 1 : (flag2 ? 2 : 0));
		bool fresh = !weeks.TryGetValue(settlement.StringId, out var value) || value != num2;
		int num3 = 0;
		int num4 = 0;
		if (flag | flag2)
		{
			foreach (Town allTown in Town.AllTowns)
			{
				Settlement settlement2 = allTown.Settlement;
				IFaction mapFaction2 = settlement2.MapFaction;
				string text2 = mapFaction2?.Culture?.StringId ?? settlement2.Culture?.StringId;
				bool flag3 = mapFaction2?.StringId == "separatist" || text2 == "separatist";
				bool flag4 = !flag3 && (mapFaction2?.StringId == "galactic_republic" || text2 == "republic" || text2 == "galactic_republic");
				if (flag == flag3 && flag2 == flag4)
				{
					num4++;
					if (string.CompareOrdinal(settlement2.StringId, settlement.StringId) < 0)
					{
						num3++;
					}
				}
			}
		}
		int num5 = Math.Max(1, (int)Math.Round((double)num4 / (flag ? 12.0 : 4.0)));
		bool flag5 = num4 > 0 && (num3 + num * num5) % num4 < num5;
		Supply(settlement, "sw_atst", flag & flag5, fresh, walker: true);
		Supply(settlement, "sw_atrt_light", flag2 & flag5, fresh, walker: true);
		Supply(settlement, "swsc_barc_speeder_mount", flag2, fresh, walker: false);
		Supply(settlement, "swsc_barc_speeder_mount_red", flag, fresh, walker: false);
		weeks[settlement.StringId] = num2;
	}

	private static void Supply(Settlement s, string id, bool offer, bool fresh, bool walker)
	{
		ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>(id);
		if (itemObject == null)
		{
			return;
		}
		ItemRoster itemRoster = s.ItemRoster;
		int itemNumber = itemRoster.GetItemNumber(itemObject);
		if ((offer & fresh) && itemNumber == 0)
		{
			itemRoster.AddToCounts(itemObject, 1);
		}
		if (!walker || offer || itemNumber <= 0)
		{
			return;
		}
		for (int num = itemRoster.Count - 1; num >= 0; num--)
		{
			ItemRosterElement elementCopyAtIndex = itemRoster.GetElementCopyAtIndex(num);
			if (elementCopyAtIndex.EquipmentElement.Item == itemObject)
			{
				itemRoster.AddToCounts(elementCopyAtIndex.EquipmentElement, -elementCopyAtIndex.Amount);
			}
		}
	}
}
