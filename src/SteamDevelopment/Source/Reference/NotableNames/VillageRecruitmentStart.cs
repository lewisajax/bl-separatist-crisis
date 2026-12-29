using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
namespace SCNotableNames {
 public sealed class VillageRecruitmentStart:CampaignBehaviorBase {
  bool initialized,fresh;
  public override void SyncData(IDataStore store){store.SyncData("sc_village_recruitment_start_v1",ref initialized);}
  public override void RegisterEvents(){
   CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this,NewGame);
   CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,Session);
  }
  void NewGame(CampaignGameStarter starter){fresh=true;}
  void Session(CampaignGameStarter starter){
   if(initialized)return;
   int count=0;
   foreach(var s in Settlement.All)if(s.IsVillage){GameplayRepairs.ResetVillageStock(s,fresh);count++;}
   initialized=true;
   Debug.Print("[SC VillageRecruitment] Low-tier initial stock applied to "+count+" villages. New game="+fresh);
  }
 }
}
