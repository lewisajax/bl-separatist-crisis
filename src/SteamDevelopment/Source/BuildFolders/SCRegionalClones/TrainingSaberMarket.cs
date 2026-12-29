using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SCRegionalClones {
 public sealed class TrainingSaberMarket : CampaignBehaviorBase {
  const string SaberId="sc_weak_training_lightsaber";
  bool seeded;
  public override void SyncData(IDataStore ds) {
   ds.SyncData("sc_weak_training_saber_market_seeded_v1",ref seeded);
  }
  public override void RegisterEvents() {
   CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,Seed);
   CampaignEvents.DailyTickTownEvent.AddNonSerializedListener(this,Restock);
  }
  void Seed(CampaignGameStarter starter) {
   if(seeded)return;
   var item=MBObjectManager.Instance.GetObject<ItemObject>(SaberId);
   if(item==null||item.WeaponComponent==null||item.NotMerchandise)return;
   foreach(var settlement in Settlement.All)
    if(settlement.IsTown)Restock(settlement.Town);
   seeded=true;
  }
  void Restock(Town town) {
   if(town==null||town.Settlement==null||!town.Settlement.IsTown||town.Owner==null||town.Settlement.IsUnderSiege)return;
   var item=MBObjectManager.Instance.GetObject<ItemObject>(SaberId);
   if(item==null||item.WeaponComponent==null||item.NotMerchandise)return;
   var roster=town.Owner.ItemRoster;
   if(roster==null)return;
   int missing=2-roster.GetItemNumber(item);
   if(missing>0)roster.AddToCounts(item,missing);
  }
 }
}