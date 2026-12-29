using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
namespace SeparatistCrisis.GunshipTest;
public sealed class MountMarkets : CampaignBehaviorBase {
 Dictionary<string,int> weeks=new Dictionary<string,int>();
 static bool patched;
 public override void SyncData(IDataStore store){
  store.SyncData("sc_mount_weeks_v1",ref weeks);
  if(weeks==null) weeks=new Dictionary<string,int>();
 }
 public override void RegisterEvents(){
  CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,Start);
  CampaignEvents.DailyTickTownEvent.AddNonSerializedListener(this,Stock);
  CampaignEvents.SettlementEntered.AddNonSerializedListener(this,Enter);
 }
 void Enter(MobileParty p,Settlement s,Hero h){if(p==MobileParty.MainParty && s!=null && s.IsTown) Stock(s.Town);}
 void Start(CampaignGameStarter starter){
  if(!patched){
   var method=AccessTools.Method(typeof(TownMarketData),"GetPrice",new Type[]{typeof(EquipmentElement),typeof(MobileParty),typeof(bool),typeof(PartyBase)});
   new Harmony("SC.MountMarkets").Patch(method,postfix:new HarmonyMethod(typeof(MountMarkets),nameof(Price)));
   patched=true;
  }
  foreach(var t in Town.AllTowns) Stock(t);
 }
 public static void Price(EquipmentElement __0,bool __2,ref int __result){
  var id=__0.Item?.StringId;
  int cost=id=="sw_atst"?120000:id=="sw_atrt_light"?76000:0;
  if(cost>0) __result=__2?Math.Min(__result,cost*8/10):cost;
 }
 void Stock(Town t){
  if(t==null || !t.IsTown || t.Settlement?.ItemRoster==null) return;
  var s=t.Settlement;
  var faction=s.MapFaction;
  var culture=faction?.Culture?.StringId ?? s.Culture?.StringId;
  bool cis=faction?.StringId=="separatist" || culture=="separatist";
  bool rep=!cis && (faction?.StringId=="galactic_republic" || culture=="republic" || culture=="galactic_republic");
  int week=(int)CampaignTime.Now.ToDays/7;
  int key=week*3+(cis?1:rep?2:0);
  bool fresh=!weeks.TryGetValue(s.StringId,out int last)||last!=key;
  int rank=0,total=0;
  if(cis || rep) foreach(var other in Town.AllTowns){
   var os=other.Settlement;
   var f=os.MapFaction;
   var c=f?.Culture?.StringId ?? os.Culture?.StringId;
   bool dark=f?.StringId=="separatist" || c=="separatist";
   bool light=!dark && (f?.StringId=="galactic_republic" || c=="republic" || c=="galactic_republic");
   if(cis!=dark || rep!=light)continue;
   total++;
   if(string.CompareOrdinal(os.StringId,s.StringId)<0)rank++;
  }
  int limit=Math.Max(1,(int)Math.Round(total/(cis?12.0:4.0)));
  bool selected=total>0 && (rank+week*limit)%total<limit;
  Supply(s,"sw_atst",cis && selected,fresh,true);
  Supply(s,"sw_atrt_light",rep && selected,fresh,true);
  Supply(s,"swsc_barc_speeder_mount",rep,fresh,false);
  Supply(s,"swsc_barc_speeder_mount_red",cis,fresh,false);
  weeks[s.StringId]=key;
 }
 static void Supply(Settlement s,string id,bool offer,bool fresh,bool walker){
  var item=MBObjectManager.Instance.GetObject<ItemObject>(id);
  if(item==null)return;
  var r=s.ItemRoster;
  int count=r.GetItemNumber(item);
  if(offer && fresh && count==0)r.AddToCounts(item,1);
  if(walker && !offer && count>0){
   for(int i=r.Count-1;i>=0;i--){
    var entry=r.GetElementCopyAtIndex(i);
    if(entry.EquipmentElement.Item==item)r.AddToCounts(entry.EquipmentElement,-entry.Amount);
   }
  }
 }
}
