using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Behaviors;

internal sealed class SCMarketStockBehavior : CampaignBehaviorBase
{
	internal readonly struct Stock
	{
		internal readonly string ItemId;

		internal readonly int Minimum;

		internal Stock(string itemId, int minimum = 1)
		{
			ItemId = itemId;
			Minimum = minimum;
		}
	}

	private Dictionary<string, int> _restockDays = new Dictionary<string, int>();

	private readonly HashSet<string> _missingItems = new HashSet<string>();

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
		CampaignEvents.DailyTickTownEvent.AddNonSerializedListener(this, Restock);
		CampaignEvents.SettlementEntered.AddNonSerializedListener(this, OnSettlementEntered);
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData("sc_market_restock_days_v1", ref _restockDays);
		if (_restockDays == null)
		{
			_restockDays = new Dictionary<string, int>();
		}
	}

	private void OnSessionLaunched(CampaignGameStarter starter)
	{
		foreach (Town allTown in Town.AllTowns)
		{
			Restock(allTown);
		}
	}

	private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
	{
		if (party == MobileParty.MainParty && settlement != null && settlement.IsTown)
		{
			Restock(settlement.Town);
		}
	}

	internal static string MarketCulture(Settlement settlement)
	{
		string text = settlement?.MapFaction?.Culture?.StringId ?? settlement?.OwnerClan?.Culture?.StringId ?? settlement?.Culture?.StringId;
		switch (text)
		{
		case "galactic_republic":
		case "jedi":
			return "republic";
		case "mandalorians":
		case "mandalorian":
		case "death_watch":
			return "new_mandalorians";
		default:
			return text;
		}
	}

	private void Restock(Town town)
	{
		if (town == null || !town.IsTown || town.Settlement?.ItemRoster == null)
		{
			return;
		}
		string text = MarketCulture(town.Settlement);
		Stock[] array = Catalog(text);
		if (array.Length == 0)
		{
			return;
		}
		int num = (int)CampaignTime.Now.ToDays;
		string key = town.StringId + ":" + text;
		if (_restockDays.TryGetValue(key, out var value) && value == num)
		{
			return;
		}
		ItemRoster itemRoster = town.Settlement.ItemRoster;
		Stock[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Stock stock = array2[i];
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>(stock.ItemId);
			if (itemObject == null)
			{
				if (_missingItems.Add(stock.ItemId))
				{
					Debug.Print("[SC Market] Missing catalog item: " + stock.ItemId);
				}
				continue;
			}
			int num2 = 0;
			foreach (ItemRosterElement item in itemRoster)
			{
				if (item.EquipmentElement.Item == itemObject)
				{
					num2 += item.Amount;
				}
			}
			if (num2 < stock.Minimum)
			{
				itemRoster.AddToCounts(itemObject, stock.Minimum - num2);
			}
		}
		_restockDays[key] = num;
	}

	internal static Stock[] Catalog(string culture)
	{
		return culture switch
		{
			"republic" => new Stock[11]
			{
				new Stock("dc_15a_rifle", 2),
				new Stock("dc_15s_carbine", 2),
				new Stock("model_73_pistol", 2),
				new Stock("blaster_bolt_medium_blue", 8),
				new Stock("clone_riot_baton", 2),
				new Stock("swept_vibrodagger", 2),
				new Stock("p1_clone_helmet_trooper"),
				new Stock("p1_clone_armor_trooper"),
				new Stock("p1_clone_pauldrons_trooper"),
				new Stock("p1_clone_gauntlets_trooper"),
				new Stock("p1_clone_boots_trooper")
			}, 
			"separatist" => new Stock[10]
			{
				new Stock("e_5_rifle", 3),
				new Stock("rg_4d_pistol", 2),
				new Stock("blaster_bolt_medium_red", 8),
				new Stock("bx_droid_vibrosword", 2),
				new Stock("block_vibrodagger", 2),
				new Stock("b1_droid_head_factory_new"),
				new Stock("b1_droid_body_factory_new"),
				new Stock("b1_droid_backpack_factory_new"),
				new Stock("b1_droid_hands_factory_new"),
				new Stock("b1_droid_feet_factory_new")
			}, 
			"new_mandalorians" => new Stock[10]
			{
				new Stock("mandalorian_pistol", 2),
				new Stock("mandalorian_heavy_pistol"),
				new Stock("ee_3_carbine", 2),
				new Stock("blaster_bolt_medium_red", 8),
				new Stock("aran_beskad_durasteel", 2),
				new Stock("kal_dagger_beskar", 2),
				new Stock("dw_helmet_t2"),
				new Stock("dw_armor_t2"),
				new Stock("dw_gauntlets_t2"),
				new Stock("dw_boots_t2")
			}, 
			"hutt" => new Stock[9]
			{
				new Stock("acp_repeater_gun", 2),
				new Stock("ee_3_carbine", 2),
				new Stock("model_73_pistol", 2),
				new Stock("blaster_bolt_medium_red", 8),
				new Stock("jagged_vibrodagger", 2),
				new Stock("ancient_vibrosword", 2),
				new Stock("sc_civilian_suit"),
				new Stock("sc_civilian_gloves"),
				new Stock("sc_civilian_boots")
			}, 
			_ => Array.Empty<Stock>(), 
		};
	}
}
