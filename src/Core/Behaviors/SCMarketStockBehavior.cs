using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Behaviors
{
    /// <summary>
    /// Local military/civilian supply supplements Native trade generation. Basic
    /// Star Wars equipment is available from day one regardless of player level
    /// and town prosperity. Top-ups are bounded and happen once per town/culture/day.
    /// Purchases, sales, crafted modifiers, and the normal economy are preserved.
    /// </summary>
    internal sealed class SCMarketStockBehavior : CampaignBehaviorBase
    {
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
            if (_restockDays == null) _restockDays = new Dictionary<string, int>();
        }

        private void OnSessionLaunched(CampaignGameStarter starter)
        {
            foreach (Town town in Town.AllTowns) Restock(town);
        }

        private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
        {
            if (party == MobileParty.MainParty && settlement?.IsTown == true) Restock(settlement.Town);
        }

        internal static string MarketCulture(Settlement settlement)
        {
            string culture = settlement?.MapFaction?.Culture?.StringId ??
                settlement?.OwnerClan?.Culture?.StringId ?? settlement?.Culture?.StringId;
            switch (culture)
            {
                case "galactic_republic": case "jedi": return "republic";
                case "mandalorians": case "mandalorian": case "death_watch": return "new_mandalorians";
                default: return culture;
            }
        }

        private void Restock(Town town)
        {
            if (town?.IsTown != true || town.Settlement?.ItemRoster == null) return;
            string culture = MarketCulture(town.Settlement);
            Stock[] stock = Catalog(culture);
            if (stock.Length == 0) return;
            int today = (int)CampaignTime.Now.ToDays;
            string key = town.StringId + ":" + culture;
            if (_restockDays.TryGetValue(key, out int day) && day == today) return;

            ItemRoster roster = town.Settlement.ItemRoster;
            foreach (Stock entry in stock)
            {
                ItemObject item = MBObjectManager.Instance.GetObject<ItemObject>(entry.ItemId);
                if (item == null)
                {
                    if (_missingItems.Add(entry.ItemId)) Debug.Print("[SC Market] Missing catalog item: " + entry.ItemId);
                    continue;
                }
                // Count all modifier stacks; GetItemNumber only counts the first
                // matching stack in this game build and would overstock variants.
                int existing = 0;
                foreach (ItemRosterElement element in roster)
                    if (element.EquipmentElement.Item == item) existing += element.Amount;
                if (existing < entry.Minimum) roster.AddToCounts(item, entry.Minimum - existing);
            }
            _restockDays[key] = today;
        }

        internal readonly struct Stock
        {
            internal readonly string ItemId;
            internal readonly int Minimum;
            internal Stock(string itemId, int minimum = 1) { ItemId = itemId; Minimum = minimum; }
        }

        internal static Stock[] Catalog(string culture)
        {
            switch (culture)
            {
                case "republic": return new[] {
                    new Stock("dc_15a_rifle", 2), new Stock("dc_15s_carbine", 2),
                    new Stock("model_73_pistol", 2), new Stock("blaster_bolt_medium_blue", 8),
                    new Stock("clone_riot_baton", 2), new Stock("swept_vibrodagger", 2),
                    new Stock("p1_clone_helmet_trooper"), new Stock("p1_clone_armor_trooper"),
                    new Stock("p1_clone_pauldrons_trooper"), new Stock("p1_clone_gauntlets_trooper"),
                    new Stock("p1_clone_boots_trooper") };
                case "separatist": return new[] {
                    new Stock("e_5_rifle", 3), new Stock("rg_4d_pistol", 2),
                    new Stock("blaster_bolt_medium_red", 8), new Stock("bx_droid_vibrosword", 2),
                    new Stock("block_vibrodagger", 2),
                    new Stock("b1_droid_head_factory_new"), new Stock("b1_droid_body_factory_new"),
                    new Stock("b1_droid_backpack_factory_new"), new Stock("b1_droid_hands_factory_new"),
                    new Stock("b1_droid_feet_factory_new") };
                case "new_mandalorians": return new[] {
                    new Stock("mandalorian_pistol", 2), new Stock("mandalorian_heavy_pistol"),
                    new Stock("ee_3_carbine", 2), new Stock("blaster_bolt_medium_red", 8),
                    new Stock("aran_beskad_durasteel", 2), new Stock("kal_dagger_beskar", 2),
                    new Stock("dw_helmet_t2"), new Stock("dw_armor_t2"),
                    new Stock("dw_gauntlets_t2"), new Stock("dw_boots_t2") };
                case "hutt": return new[] {
                    new Stock("acp_repeater_gun", 2), new Stock("ee_3_carbine", 2),
                    new Stock("model_73_pistol", 2), new Stock("blaster_bolt_medium_red", 8),
                    new Stock("jagged_vibrodagger", 2), new Stock("ancient_vibrosword", 2),
                    new Stock("sc_civilian_suit"), new Stock("sc_civilian_gloves"), new Stock("sc_civilian_boots") };
                default: return Array.Empty<Stock>();
            }
        }
    }
}
