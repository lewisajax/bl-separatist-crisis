using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Items
{
    internal sealed class SCMountMarketBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, SeedMarkets);
            CampaignEvents.DailyTickTownEvent.AddNonSerializedListener(this, Restock);
        }

        public override void SyncData(IDataStore dataStore) { }

        private static void SeedMarkets(CampaignGameStarter starter)
        {
            foreach (Town town in Town.AllTowns)
                Restock(town);
        }

        private static void Restock(Town town)
        {
            if (!town.IsTown || town.Settlement.ItemRoster is not ItemRoster roster)
                return;

            EnsureStock(roster, "saddle_horse", 2);
            EnsureStock(roster, "stripped_leather_harness", 2);
        }

        private static void EnsureStock(ItemRoster roster, string itemId, int minimum)
        {
            var item = MBObjectManager.Instance.GetObject<ItemObject>(itemId);
            if (item == null)
                return;

            int count = 0;
            foreach (ItemRosterElement entry in roster)
                if (entry.EquipmentElement.Item == item)
                    count += entry.Amount;

            if (count < minimum)
                roster.AddToCounts(item, minimum - count);
        }
    }
}
