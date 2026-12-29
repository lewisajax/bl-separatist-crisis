using SeparatistCrisis.BountyHunting;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using System.Linq;
using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.MountAndBlade;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.ObjectSystem;
namespace SCCity {
 public sealed class Entry:MBSubModuleBase {
  protected override void OnSubModuleLoad(){base.OnSubModuleLoad();try{AchievementNavPatch.Install();}catch(Exception ex){Debug.Print("[SC Achievements] "+ex.Message);}try{ShipRepair.Install();}catch(Exception ex){Debug.Print("[SC Ships] "+ex.Message);}try{MapUiRepair.Install();}catch(Exception ex){Debug.Print("[SC UI] "+ex.Message);}try{CustodyPatch.Install();}catch(Exception ex){Debug.Print("[SC Custody] Patch unavailable: "+ex.Message);}try{BountySystemFixes.Install();}catch(Exception ex){Debug.Print("[SC BountyFixes] "+ex.Message);}}
  public override void OnMissionBehaviorInitialize(Mission mission){base.OnMissionBehaviorInitialize(mission);if(Campaign.Current!=null)mission.AddMissionBehavior(new AchievementMission());}
  protected override void OnGameStart(Game game,IGameStarter starter){
   base.OnGameStart(game,starter);
   var c=starter as CampaignGameStarter;
   if(c!=null){c.AddBehavior(new Services());c.AddBehavior(new PlayerWantedBehavior());c.AddBehavior(new GalacticAchievements());c.AddBehavior(new ForceLordReinforcements());}
  }
 }
 public static class ShipRepair {
  public static void Install(){
   var h=new Harmony("sc.city.ships");
   var model=AccessTools.TypeByName("SeparatistCrisis.Models.SCPartySpeedModel");
   h.Patch(AccessTools.Method(model,"CalculateFinalSpeed"),prefix:new HarmonyMethod(typeof(ShipRepair),nameof(FinalSpeed)));
   h.Patch(AccessTools.Method(model,"CalculateBaseSpeed"),postfix:new HarmonyMethod(typeof(ShipRepair),nameof(PartyDefaultSpeed)));
   var behavior=AccessTools.TypeByName("SeparatistCrisis.Behaviors.SpaceShipCampaignBehavior");
   h.Patch(AccessTools.Method(behavior,"WeeklyTickEvent"),postfix:new HarmonyMethod(typeof(ShipRepair),nameof(Restock)));
   h.Patch(AccessTools.Method(behavior,"OnSessionLaunched"),postfix:new HarmonyMethod(typeof(ShipRepair),nameof(Restock)));
   Debug.Print("[SC Ships] Single speed bonus and weekly shipyard stock installed.");
  }
  public static bool FinalSpeed(object __instance,MobileParty mobileParty,ExplainedNumber finalSpeed,ref ExplainedNumber __result){
   var native=AccessTools.Field(__instance.GetType(),"_prevModel")?.GetValue(__instance) as PartySpeedModel;
   if(native==null)return true;
   __result=native.CalculateFinalSpeed(mobileParty,finalSpeed);return false;
  }
  public static void PartyDefaultSpeed(MobileParty party,ref ExplainedNumber __result){
   try{
    if(party==null||party.Party==null||(!party.IsCaravan&&!party.IsVillager&&!party.IsPatrolParty))return;
    if(party.Owner!=null&&AssignedSpaceShip.GetShip(party.Owner.CharacterObject)!=null)return;
    var ship=AssignedSpaceShip.GetShip(party.Party);
    if(ship!=null)__result.Add(ship.BaseSpeed,new TextObject("Ship speed"));
   }catch(Exception){}
  }
  public static void Restock(){
   try{
    var manager=SCCampaign.Current?.CampaignObjectManager;if(manager==null)return;
    var templates=SpaceShip.All.ToList();if(templates.Count==0)return;
    int added=0;
    foreach(var town in Settlement.All.Where(t=>t.IsTown)){
     if(!manager.SettlementShips.TryGetValue(town,out var stock)){stock=new MBList<SpaceShip>();manager.SettlementShips[town]=stock;}
     if(stock.Count>=3)continue;
     var choices=templates.Where(s=>s.Culture==null||s.Culture==town.Culture).ToList();
     if(choices.Count==0)choices=templates;
     while(stock.Count<3){
      var template=choices[(stock.Count+added)%choices.Count];
      var ship=SpaceShip.CopyFrom(template);ship.BasePrisonerEscapeChance=template.BasePrisonerEscapeChance;ship.Location=town;stock.Add(ship);added++;
     }
    }
    Debug.Print("[SC Ships] Restocked "+added+" ships to minimum 3 per town.");
   }catch(Exception ex){Debug.Print("[SC Ships] Restock failed: "+ex.Message);}
  }
 }
 public static class MapUiRepair {
  public static void Install(){
   var h=new Harmony("sc.city.ui.lifecycle");
   var t=AccessTools.TypeByName("SeparatistCrisis.Map.SCMapBarGlobalLayer");
   var tick=AccessTools.Method(t,"OnTick");
   if(tick!=null)h.Patch(tick,prefix:new HarmonyMethod(typeof(MapUiRepair),nameof(BeforeTick)));
   var add=AccessTools.Method(typeof(TaleWorlds.ScreenSystem.ScreenManager),"AddGlobalLayer",new[]{typeof(TaleWorlds.ScreenSystem.GlobalLayer),typeof(bool)});
   if(add!=null)h.Patch(add,prefix:new HarmonyMethod(typeof(MapUiRepair),nameof(LogAdd)),postfix:new HarmonyMethod(typeof(MapUiRepair),nameof(LogAdded)));
   Debug.Print("[SC UI] Bounty overlay isolation and global layer diagnostics installed.");
  }
  public static bool BeforeTick(object __instance){
   var t=TaleWorlds.ScreenSystem.ScreenManager.TopScreen;
   if(t==null||(t.GetType().Name!="BountiesOnPlayerScreen"&&t.GetType().Name!="GalacticAchievementScreen"))return true;
   var vm=AccessTools.Field(__instance.GetType(),"_dataSource")?.GetValue(__instance);
   if(vm!=null)AccessTools.Property(vm.GetType(),"IsEnabled")?.SetValue(vm,false);
   var layer=AccessTools.Field(__instance.GetType(),"_gauntletLayer")?.GetValue(__instance) as TaleWorlds.ScreenSystem.ScreenLayer;
   layer?.InputRestrictions.ResetInputRestrictions();
   return false;
  }
  public static void LogAdd(object __0){Debug.Print("[SC UI] AddGlobalLayer begin: "+(__0?.GetType().FullName??"null"));}
  public static void LogAdded(object __0){Debug.Print("[SC UI] AddGlobalLayer complete: "+(__0?.GetType().FullName??"null"));}
 }
 public static class CustodyPatch {
  public static void Install(){var h=new Harmony("sc.bounty.ordinary.prisoners");var t=typeof(BountyHunterBehavior);
   var a=AccessTools.Method(t,"IsHeroInMainPartyPrisonRoster");var b=AccessTools.Method(t,"TurnInBounty");
   if(a==null||b==null)throw new InvalidOperationException("Native bounty methods unavailable.");
   h.Patch(a,postfix:new HarmonyMethod(typeof(CustodyPatch),nameof(AfterHeld)));
   h.Patch(b,prefix:new HarmonyMethod(typeof(CustodyPatch),nameof(BeforeTurnIn)));
  }
  public static void AfterHeld(Hero hero,ref bool __result){if(!__result&&Services.Instance!=null)__result=Services.Instance.HasProxy(hero);}
  public static bool BeforeTurnIn(BountyTarget bounty){return Services.Instance==null||Services.Instance.RestoreForTurnIn(bounty);}
 }
 public static class Rules {
  public const int Reward=500;
  public static bool Win(bool open,bool done,bool field,bool playerWon,bool bandits){
   return open&&!done&&field&&playerWon&&bandits;
  }
  public static bool Pay(string origin,string town,bool done,bool main){
   return main&&done&&!String.IsNullOrEmpty(origin)&&origin==town;
  }
  public static string Problem(int gold,int members,int limit,int price,bool available){
   if(!available)return "This vehicle is unavailable.";
   if(members>=limit)return "Your party is full.";
   if(gold<price)return "You need "+(price-gold)+" more credits.";
   return null;
  }
 }
 public sealed class Services:CampaignBehaviorBase {
  const string Board="sc_local_bounty",Shop="sc_vehicle_workshop",Factory="sc_droid_factory";
  const string Bike="swsc_clone_barc_trooper",Ship="swsc_clone_gunship_pilot",Droideka="separatist_droideka_test";
  string origin="";
  public static Services Instance;
  string custody="";
  string factorySave="";
  readonly Dictionary<string,double> factoryNext=new Dictionary<string,double>();
  readonly Dictionary<string,string> proxies=new Dictionary<string,string>();
  readonly HashSet<string> retired=new HashSet<string>();
  bool sweeping;
  public Services(){Instance=this;}
  static bool Generated(BountyTarget t){return t!=null&&!t.IsPlayerBounty&&(t.IsSettlementAnchored||t.IsPatrolBounty||t.IsAlleyBounty||t.IsHideoutBounty||t.IsTavernBounty||t.IsInSettlementBounty);}
  static string Category(BountyTarget t){return t.IsPatrolBounty?"patrol":t.IsAlleyBounty?"alley":t.IsHideoutBounty?"hideout":t.IsTavernBounty?"tavern":t.IsInSettlementBounty?"fugitive":"gang";}
  public CharacterObject Proxy(BountyTarget t){return t!=null&&proxies.TryGetValue(t.TrackerId,out var id)?Troop(id):null;}
  public bool HasProxy(Hero h){var t=Jobs?.GetCapturedAwaitingTurnIn().FirstOrDefault(b=>b.TargetHero==h);var c=Proxy(t);return c!=null&&MobileParty.MainParty.PrisonRoster.GetTroopCount(c)>0;}
  void LoadCustody(){proxies.Clear();retired.Clear();foreach(var row in (custody??"").Split(new[]{';'},StringSplitOptions.RemoveEmptyEntries)){var pair=row.Split('|');if(pair.Length!=2)continue;if(pair[0]=="retired")retired.Add(pair[1]);else proxies[pair[0]]=pair[1];}}
  void SaveCustody(){custody=String.Join(";",proxies.Select(p=>p.Key+"|"+p.Value).Concat(retired.Select(id=>"retired|"+id)));}
  void Sweep(){if(sweeping||Jobs==null||MobileParty.MainParty==null||Mission.Current!=null||Campaign.Current.ConversationManager.IsConversationInProgress)return;sweeping=true;
   try{
    var roster=MobileParty.MainParty.PrisonRoster;
    foreach(var t in Jobs.GetCapturedAwaitingTurnIn().ToList()){
     if(!Generated(t)||t.TargetHero==null||String.IsNullOrEmpty(t.TrackerId))continue;
     if(proxies.TryGetValue(t.TrackerId,out var existing)){
      var c=Troop(existing);
      if(c!=null&&roster.GetTroopCount(c)>0)continue;
      retired.Add(existing);proxies.Remove(t.TrackerId);t.Status=BountyStatus.Expired;Jobs.UntrackBounty(t);t.AssociatedQuest?.CompleteBountyQuest(false);Say("Bounty prisoner no longer in custody. Contract lost.");continue;
     }
     var h=t.TargetHero;if(roster.GetTroopCount(h.CharacterObject)<=0)continue;
     string id=Enumerable.Range(1,64).Select(i=>"sc_bounty_prisoner_"+Category(t)+"_"+i.ToString("00")).FirstOrDefault(k=>!retired.Contains(k)&&!proxies.ContainsValue(k)&&Troop(k)!=null&&roster.GetTroopCount(Troop(k))==0);
     if(id==null)continue;
     var proxy=Troop(id);int before=roster.GetTroopCount(proxy);roster.AddToCounts(proxy,1);
     if(roster.GetTroopCount(proxy)!=before+1)continue;
     try{
      // Keep the contract hero disabled until turn-in; no release event during conversion.
      if(roster.GetTroopCount(h.CharacterObject)>0)roster.AddToCounts(h.CharacterObject,-1);
      h.ChangeState(Hero.CharacterStates.Disabled);
      proxies[t.TrackerId]=id;
      Debug.Print("[SC Custody] Converted "+h.Name+" to ordinary prisoner "+id);
     }catch(Exception ex){roster.AddToCounts(proxy,-1);if(roster.GetTroopCount(h.CharacterObject)<=0){h.ChangeState(Hero.CharacterStates.Prisoner);roster.AddToCounts(h.CharacterObject,1);}proxies.Remove(t.TrackerId);Debug.Print("[SC Custody] Conversion failed: "+ex.Message);}
    }
   }catch(Exception ex){Debug.Print("[SC Custody] "+ex.Message);}finally{SaveCustody();sweeping=false;}
  }
  public bool RestoreForTurnIn(BountyTarget t){if(t==null||!proxies.ContainsKey(t.TrackerId))return true;var c=Proxy(t);if(c==null)return false;var r=MobileParty.MainParty.PrisonRoster;if(r.GetTroopCount(c)<=0){Say("Bring this prisoner back before claiming the reward.");return false;}
   var h=t.TargetHero;try{h.ChangeState(Hero.CharacterStates.Prisoner);h.CaptivityStartTime=CampaignTime.Now;r.AddToCounts(h.CharacterObject,1);
    if(r.GetTroopCount(h.CharacterObject)<=0){h.ChangeState(Hero.CharacterStates.Disabled);return false;}
    r.AddToCounts(c,-1);proxies.Remove(t.TrackerId);SaveCustody();return true;
   }catch(Exception ex){if(r.GetTroopCount(c)==0)r.AddToCounts(c,1);if(r.GetTroopCount(h.CharacterObject)>0)r.AddToCounts(h.CharacterObject,-1);h.ChangeState(Hero.CharacterStates.Disabled);Debug.Print("[SC Custody] Turn-in restore failed: "+ex.Message);return false;}
  }
  bool done;
  string tracker="", preview="";
  const string ListMenu="sc_postings", Detail="sc_contract";
  bool Named {get{return !String.IsNullOrEmpty(tracker);}}
  BountyHunterBehavior Jobs {get{return Campaign.Current.GetCampaignBehavior<BountyHunterBehavior>();}}
  BountyTarget Find(string id){return Jobs==null||String.IsNullOrEmpty(id)?null:Jobs.FindBountyByTrackerId(id);}
  static bool Held(BountyTarget t){
   return t!=null&&t.TargetHero!=null&&t.TargetHero.CharacterObject!=null&&(MobileParty.MainParty.PrisonRoster.GetTroopCount(t.TargetHero.CharacterObject)>0||(Instance!=null&&Instance.HasProxy(t.TargetHero)));
  }
  static bool Valid(BountyTarget t){
   return t!=null&&!t.IsPlayerBounty&&t.TargetHero!=null&&t.TargetHero.IsAlive&&t.BountyValue>0&&!String.IsNullOrEmpty(t.TrackerId)&&
    (t.Status==BountyStatus.Captured?Held(t):t.Status==BountyStatus.Active&&!t.IsExpired&&
     (!t.IsSettlementAnchored||Settlement.Find(t.TargetSettlementId)!=null));
  }
  static string Kind(BountyTarget t){
   return t.IsPatrolBounty?"Separatist Patrol":t.IsAlleyBounty?"Alley Boss":t.IsHideoutBounty?"Hideout Boss":
    t.IsTavernBounty?"Tavern Gang Boss":t.IsInSettlementBounty?"Hidden Fugitive":t.IsSettlementAnchored?"Gang Leader":"Wanted Criminal";
  }
  static string Describe(BountyTarget t,string home){
   string where=t.IsSettlementAnchored?" near "+Settlement.Find(t.TargetSettlementId).Name:" in the field";
   return Kind(t)+" - "+t.TargetHero.Name+"\n"+(t.Status==BountyStatus.Captured?"Prisoner in custody.":
    "Capture alive"+where+" within "+t.ExpiryDate.RemainingDaysFromNow.ToString("0.0")+" days.")+
    "\nBring the prisoner back to "+home+" for "+t.BountyValue+" credits.";
  }
  void ResetJob(){
   var t=Find(tracker);
   if(t!=null&&t.IsTracked)Jobs.UntrackBounty(t);
   origin="";tracker="";done=false;
  }
  string[] slots=new string[15];
  void Listings(MenuCallbackArgs a){
   Array.Clear(slots,0,slots.Length);
   int n=0;
   if(Jobs!=null)foreach(var t in Jobs.GetCapturedAwaitingTurnIn().Concat(Jobs.GetActiveBounties()).Where(Valid).Take(slots.Length)){
    slots[n]=t.TrackerId;
    MBTextManager.SetTextVariable("SC_POST_"+n,Kind(t)+" - "+t.TargetHero.Name+" ("+t.BountyValue+" credits)");
    n++;
   }
   MBTextManager.SetTextVariable("SC_AVAILABLE",n==0?"No named contracts available. Check back later.":"Select a contract to review it.");
  }
  void Take(MenuCallbackArgs a){
   var t=Find(preview);
   if(!Open&&Town(a)&&Valid(t)){
    tracker=t.TrackerId;origin=Settlement.CurrentSettlement.StringId;done=false;
    if(!t.IsTracked&&t.Status==BountyStatus.Active){
     try{Jobs.TrackBounty(t);}catch(Exception ex){Debug.Print("[SC City] "+ex);Say("Map tracking unavailable. Check the board for details.");}
    }
    Say("Contract accepted. Bring "+t.TargetHero.Name+" alive to "+Name()+".");
   }
   Back(a);
  }
  void Contracts(CampaignGameStarter c){
   c.AddGameMenuOption(Board,"sc_more","Browse named bounties",a=>!Open&&Jobs!=null,a=>GameMenu.SwitchToMenu(ListMenu));
   c.AddGameMenu(ListMenu,"{SC_AVAILABLE}",Listings);
   for(int i=0;i<slots.Length;i++){
    int k=i;
    c.AddGameMenuOption(ListMenu,"sc_post_"+k,"{SC_POST_"+k+"}",a=>slots[k]!=null,a=>{preview=slots[k];GameMenu.SwitchToMenu(Detail);});
   }
   c.AddGameMenuOption(ListMenu,"sc_return","Back",a=>true,Show,true);
   c.AddGameMenu(Detail,"{SC_DETAILS}",a=>{
    var t=Find(preview);
    MBTextManager.SetTextVariable("SC_DETAILS",Valid(t)?Describe(t,Settlement.CurrentSettlement.Name.ToString())+"\nAccept this contract?":"Contract unavailable.");
   });
   c.AddGameMenuOption(Detail,"sc_take","Yes",a=>!Open&&Valid(Find(preview)),Take);
   c.AddGameMenuOption(Detail,"sc_skip","No",a=>true,a=>GameMenu.SwitchToMenu(ListMenu),true);
  }
  bool Open {get{return !String.IsNullOrEmpty(origin);}}
  public override void SyncData(IDataStore data){
   if(data.IsSaving)SaveCustody();data.SyncData("sc_bounty_custody_v1",ref custody);if(data.IsLoading)LoadCustody();
   data.SyncData("sc_named_tracker_v1",ref tracker);
   data.SyncData("sc_local_bounty_origin_v1",ref origin);
   data.SyncData("sc_local_bounty_ready_v1",ref done);
   if(data.IsSaving)factorySave=String.Join(";",factoryNext.Select(k=>k.Key+"|"+k.Value.ToString("R",System.Globalization.CultureInfo.InvariantCulture)));
   data.SyncData("sc_factory_stock_v1",ref factorySave);
   if(data.IsLoading){factoryNext.Clear();foreach(var row in (factorySave??"").Split(new[]{';'},StringSplitOptions.RemoveEmptyEntries)){var a=row.Split('|');double day;if(a.Length==2&&double.TryParse(a[1],System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out day)&&!Double.IsNaN(day)&&!Double.IsInfinity(day))factoryNext[a[0]]=day;}}
  }
  public override void RegisterEvents(){
   CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,Menus);
   CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this,Sweep);
   CampaignEvents.OnAfterSessionLaunchedEvent.AddNonSerializedListener(this,Wire);
   CampaignEvents.MapEventEnded.AddNonSerializedListener(this,End);
   CampaignEvents.SettlementEntered.AddNonSerializedListener(this,Enter);
  }
  static void Say(string text){InformationManager.DisplayMessage(new InformationMessage(text));}
  static bool Town(MenuCallbackArgs a){var t=Settlement.CurrentSettlement;return t!=null&&t.IsTown;}
  static void Back(MenuCallbackArgs a){GameMenu.SwitchToMenu("town");}
  static void Show(MenuCallbackArgs a){GameMenu.SwitchToMenu(Board);}
  void Wire(CampaignGameStarter c){
   c.AddGameMenuOption("town","sc_local_patrol_board","Local Patrol Contract",Town,Show,false,5);
   Debug.Print("[SC City] Native Gauntlet Bounty Board restored; Local Patrol Contract added separately.");
  }
  string Name(){
   var t=Settlement.Find(origin);return t==null?origin:t.Name.ToString();
  }
  void BoardInit(MenuCallbackArgs a){
   Sweep();
   string text;
   if(Named&&!Valid(Find(tracker))){ResetJob();Say("Contract no longer available.");}
   if(Named)text=Describe(Find(tracker),Name());
   else if(!Open)text="Defeat one bandit party in a field battle, then return to "+Settlement.CurrentSettlement.Name+" for "+Rules.Reward+" credits. Accept this bounty?";
   else if(done)text="Bounty complete. Return to "+Name()+" to collect "+Rules.Reward+" credits automatically.";
   else text="Defeat one bandit party in a field battle. Return to "+Name()+" for "+Rules.Reward+" credits.";
   MBTextManager.SetTextVariable("SC_LOCAL_JOB",text);
  }
  void Accept(MenuCallbackArgs a){
   if(!Open&&Town(a)){
    origin=Settlement.CurrentSettlement.StringId;done=false;
    Say("Bounty accepted. Defeat a bandit party and return to "+Name()+".");
   }
   Back(a);
  }
  void End(MapEvent e){
   if(Named||!Open||done||e==null||!e.IsFieldBattle||(int)e.WinningSide<0||(int)e.DefeatedSide<0)return;
   var win=e.GetMapEventSide(e.WinningSide);var loss=e.GetMapEventSide(e.DefeatedSide);
   if(win==null||loss==null||!win.IsMainPartyAmongParties())return;
   foreach(var side in loss.Parties){
    var party=side.Party;
    if(party==null||party.MobileParty==null)continue;
    if(Rules.Win(Open,done,e.IsFieldBattle,true,party.MobileParty.IsBandit)){
     done=true;Say("Bounty complete! Return to "+Name()+" for "+Rules.Reward+" credits.");return;
    }
   }
  }
  void Enter(MobileParty party,Settlement town,Hero hero){
   if(party==MobileParty.MainParty)Sweep();
   if(Named){
    if(town==null||party==null||party!=MobileParty.MainParty||town.StringId!=origin)return;
    var t=Find(tracker);
    if(Valid(t)&&t.Status==BountyStatus.Captured){
     ResetJob();
     Jobs.TurnInBounty(t);
    }
    return;
   }
   if(town==null||party==null||!Rules.Pay(origin,town.StringId,done,party==MobileParty.MainParty))return;
   GiveGoldAction.ApplyBetweenCharacters(null,Hero.MainHero,Rules.Reward,false);
   origin="";done=false;
   Say("Bounty paid at "+town.Name+". Received "+Rules.Reward+" credits.");
  }
  static CharacterObject Troop(string id){return MBObjectManager.Instance.GetObject<CharacterObject>(id);}
  static string Check(CharacterObject troop,int price){
   var p=PartyBase.MainParty;
   return Rules.Problem(Hero.MainHero.Gold,p.NumberOfAllMembers,p.PartySizeLimit,price,troop!=null);
  }
  public static bool IsFactoryKingdom(string id){return id=="separatist"||id=="trade_federation"||id=="techno_union";}
  static bool FactoryTown(MenuCallbackArgs a){var t=Settlement.CurrentSettlement;return t!=null&&t.IsTown&&IsFactoryKingdom((t.MapFaction as Kingdom)?.StringId);}
  double FactoryDaysRemaining(){var t=Settlement.CurrentSettlement;if(t==null)return 0;double next;if(!factoryNext.TryGetValue(t.StringId,out next))return 0;return Math.Max(0,next-CampaignTime.Now.ToDays);}
  string FactoryStockProblem(){var days=FactoryDaysRemaining();return days>0?"Out of stock. Next Droideka in "+Math.Ceiling(days)+" campaign day(s).":null;}
  void FactoryInit(MenuCallbackArgs a){MBTextManager.SetTextVariable("SC_FUNDS",Hero.MainHero.Gold);var reason=FactoryStockProblem();MBTextManager.SetTextVariable("SC_FACTORY_STOCK",reason??"Stock: 1 Droideka available.");}
  void Offer(CampaignGameStarter c,string id,string label,int cost,string menu=Shop,Func<MenuCallbackArgs,bool> allowed=null){
   c.AddGameMenuOption(menu,"sc_buy_"+id,label+" for "+cost,delegate(MenuCallbackArgs a){
    if(allowed!=null&&!allowed(a))return false;
    var reason=(id==Droideka?FactoryStockProblem():null)??Check(Troop(id),cost);a.IsEnabled=reason==null;
    if(reason!=null)a.Tooltip=new TextObject(reason);
    return true;
   },delegate(MenuCallbackArgs a){
    if(!Town(a)||(allowed!=null&&!allowed(a)))return;
    var troop=Troop(id);var reason=(id==Droideka?FactoryStockProblem():null)??Check(troop,cost);
    if(reason!=null){Say(reason);return;}
    var roster=MobileParty.MainParty.MemberRoster;
    int before=roster.GetTroopCount(troop);
    roster.AddToCounts(troop,1);
    if(roster.GetTroopCount(troop)!=before+1){Say("Recruitment failed. No credits charged.");return;}
    GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero,null,cost,false);
    if(id==Droideka)factoryNext[Settlement.CurrentSettlement.StringId]=CampaignTime.Now.ToDays+7.0;
    Say(troop.Name+" joined your party for "+cost+" credits.");
    GameMenu.SwitchToMenu(menu);
   });
  }
  void Menus(CampaignGameStarter c){
   c.AddGameMenu(Board,"{SC_LOCAL_JOB}",BoardInit);
   c.AddGameMenuOption(Board,"sc_accept","Yes",a=>!Open,Accept);
   Contracts(c);
   c.AddGameMenuOption(Board,"sc_decline","No",a=>!Open,Back,true);
   c.AddGameMenuOption(Board,"sc_cancel","Abandon bounty",a=>Open&&!done,a=>{ResetJob();Back(a);});
   c.AddGameMenuOption(Board,"sc_back","Leave",a=>Open,Back,true);
   c.AddGameMenuOption("town","sc_workshop","Enter Vehicle Workshop",Town,a=>GameMenu.SwitchToMenu(Shop),false,5);
   c.AddGameMenu(Shop,"Vehicle Workshop\nCredits available: {SC_FUNDS}\nEach purchase adds one troop to your party.",a=>MBTextManager.SetTextVariable("SC_FUNDS",Hero.MainHero.Gold));
   Offer(c,Bike,"Buy Speeder Troop",250);
   Offer(c,Ship,"Buy LAAT Gunship",7500);
   c.AddGameMenuOption("town","sc_factory","Enter Droid Factory",FactoryTown,a=>{if(FactoryTown(a))GameMenu.SwitchToMenu(Factory);},false,5);
   c.AddGameMenu(Factory,"Droid Factory\nCredits available: {SC_FUNDS}\n{SC_FACTORY_STOCK}\nOne Droideka replenished every 7 campaign days after purchase.",FactoryInit);
   Offer(c,Droideka,"Buy Droideka",2500,Factory,FactoryTown);
   c.AddGameMenuOption(Factory,"sc_factory_leave","Leave",a=>true,Back,true);
   c.AddGameMenuOption(Shop,"sc_shop_leave","Leave",a=>true,Back,true);
  }
 }
}

