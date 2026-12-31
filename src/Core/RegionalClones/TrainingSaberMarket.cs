using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.RegionalClones
{
	public sealed class TrainingSaberMarket : CampaignBehaviorBase
	{
		private const string SaberId = "sc_weak_training_lightsaber";

		private bool seeded;

		public override void SyncData(IDataStore ds)
		{
			ds.SyncData("sc_weak_training_saber_market_seeded_v1", ref seeded);
		}

		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Seed);
			CampaignEvents.DailyTickTownEvent.AddNonSerializedListener(this, Restock);
		}

		private void Seed(CampaignGameStarter starter)
		{
			if (seeded)
			{
				return;
			}
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>("sc_weak_training_lightsaber");
			if (itemObject == null || itemObject.WeaponComponent == null || itemObject.NotMerchandise)
			{
				return;
			}
			foreach (Settlement item in Settlement.All)
			{
				if (item.IsTown)
				{
					Restock(item.Town);
				}
			}
			seeded = true;
		}

		private void Restock(Town town)
		{
			if (town == null || town.Settlement == null || !town.Settlement.IsTown || town.Owner == null || town.Settlement.IsUnderSiege)
			{
				return;
			}
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>("sc_weak_training_lightsaber");
			if (itemObject == null || itemObject.WeaponComponent == null || itemObject.NotMerchandise)
			{
				return;
			}
			ItemRoster itemRoster = town.Owner.ItemRoster;
			if (itemRoster != null)
			{
				int num = 2 - itemRoster.GetItemNumber(itemObject);
				if (num > 0)
				{
					itemRoster.AddToCounts(itemObject, num);
				}
			}
		}
	}
}
