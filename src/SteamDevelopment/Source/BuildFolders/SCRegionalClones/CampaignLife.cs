using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Xml.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SCRegionalClones {
 public sealed class CampaignLifeBehavior : CampaignBehaviorBase {
  string recent="", commanderId="", trainingFocus="";
  int nextHour=0, serviceDays=0, victories=0, lastPayDay=-1, rankXp=-1, personalKills=0, personalKnockouts=0, trainingDay=-1, trainingHours=0, eventRollDay=-1;
  bool open=false, followRequested=false;
  List<XElement> events=new List<XElement>();
  Dictionary<string,int> seen=new Dictionary<string,int>();
  static int Hour => (int)(CampaignTime.Now.ToDays*24);
  static bool OnMap => Game.Current?.GameStateManager?.ActiveState is MapState m && !m.AtMenu && !m.MapConversationActive && !m.IsSimulationActive && PlayerEncounter.Current==null && MobileParty.MainParty?.MapEvent==null && MobileParty.MainParty?.CurrentSettlement==null && Hero.MainHero?.IsPrisoner==false;
  static void Say(string s) => InformationManager.DisplayMessage(new InformationMessage(s));
  public override void RegisterEvents(){
   CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,Start);
   CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this,Hourly);
   CampaignEvents.DailyTickEvent.AddNonSerializedListener(this,Daily);
   CampaignEvents.MapEventEnded.AddNonSerializedListener(this,BattleEnded); 
  }
  public override void SyncData(IDataStore d){
   if(d.IsSaving) recent=string.Join(";",seen.Select(k=>k.Key+"="+k.Value));
   d.SyncData("sc_life_recent_v1",ref recent);
   d.SyncData("sc_life_next_v1",ref nextHour); d.SyncData("sc_life_roll_day_v3",ref eventRollDay);
   d.SyncData("sc_service_commander_v1",ref commanderId);
   d.SyncData("sc_service_days_v1",ref serviceDays);
   d.SyncData("sc_service_victories_v1",ref victories);
   d.SyncData("sc_service_payday_v1",ref lastPayDay);
   d.SyncData("sc_service_rank_xp_v2",ref rankXp);
   d.SyncData("sc_service_kills_v2",ref personalKills);
   d.SyncData("sc_service_knockouts_v2",ref personalKnockouts);
   d.SyncData("sc_service_training_focus_v2",ref trainingFocus);
   d.SyncData("sc_service_training_day_v2",ref trainingDay);
   d.SyncData("sc_service_training_hours_v2",ref trainingHours);
   if(d.IsLoading){seen.Clear();foreach(var t in (recent??"").Split(';')){var p=t.Split('=');if(p.Length==2&&int.TryParse(p[1],out int n))seen[p[0]]=n;}}
  }
  static string A(XElement e,string n,string fallback="") => (string)e.Attribute(n)??fallback;
  static int N(XElement e,string n,int fallback=0) => int.TryParse(A(e,n),out int x)?x:fallback;
  static SkillObject Skill(string k){
   switch(k.ToLowerInvariant()){
    case "charm":return DefaultSkills.Charm;
    case "trade":return DefaultSkills.Trade;
    case "roguery":return DefaultSkills.Roguery;
    case "scouting":return DefaultSkills.Scouting;
    case "engineering":return DefaultSkills.Engineering;
    case "medicine":return DefaultSkills.Medicine;
    case "leadership":return DefaultSkills.Leadership;
    case "tactics":return DefaultSkills.Tactics;
    case "athletics":return DefaultSkills.Athletics;
    case "steward":return DefaultSkills.Steward;
    case "force":return DefaultSkills.Bow;
    case "blasters":return DefaultSkills.Crossbow;
    case "heavy":return DefaultSkills.Throwing;
    case "onehanded":return DefaultSkills.OneHanded;
    case "twohanded":return DefaultSkills.TwoHanded;
    case "polearm":return DefaultSkills.Polearm;
    case "riding":return DefaultSkills.Riding;
    case "aviation":return DefaultSkills.Crafting;
    default:return null;
   }
  }
  static ItemObject Item(string id)=>string.IsNullOrEmpty(id)?null:MBObjectManager.Instance.GetObject<ItemObject>(id);
  static string SkillLabel(string k)=>k=="force"?"Force Powers":k=="blasters"?"Blasters":k=="heavy"?"Heavy Weapons":k=="aviation"?"Aviation":Skill(k)?.Name.ToString()??k;
  static readonly string[] TrainingSkills={"blasters","heavy","onehanded","twohanded","polearm","athletics","riding","aviation","tactics","leadership","scouting","medicine","engineering","steward","charm","roguery","trade","force"};
  bool RepublicService => Commander()?.MapFaction?.StringId=="galactic_republic";
  bool TrainingAllowed(string key) => Skill(key)!=null && (!RepublicService || key=="blasters" || key=="heavy" || key=="tactics") && (key!="force" || (Commander()?.GetSkillValue(DefaultSkills.Bow)??0)>=50);
  void SelectTraining(string key){
   if(string.IsNullOrEmpty(commanderId))return;
   if(key!=""&&!TrainingAllowed(key))return;
   trainingFocus=key;Say(key==""?"Military training paused.":"Military training focus: "+SkillLabel(key)+". Travel with your commander to earn experience.");
  }
  void TrainingTick(){
   if(string.IsNullOrEmpty(commanderId)||string.IsNullOrEmpty(trainingFocus))return;if(!TrainingAllowed(trainingFocus)){trainingFocus="";return;}
   var h=Commander();var p=h?.PartyBelongedTo;var m=MobileParty.MainParty;
   if(!CommanderValid(h)||p==null||m==null||p.MapEvent!=null||m.MapEvent!=null||p.CurrentSettlement!=null||m.CurrentSettlement!=null||Hero.MainHero.IsPrisoner)return;
   if(!p.IsMoving||m.GetPosition2D.Distance(p.GetPosition2D)>5f)return;
   
   int day=(int)CampaignTime.Now.ToDays;
   if(day!=trainingDay){trainingDay=day;trainingHours=0;}
   if(trainingHours>=8)return;
   var skill=Skill(trainingFocus);
   int instructor=h.GetSkillValue(skill), student=Hero.MainHero.GetSkillValue(skill);
   int xp=20+Math.Min(20,Math.Max(0,(instructor-student)/5));
   Hero.MainHero.AddSkillXp(skill,xp);trainingHours++;
   if(trainingHours==1||trainingHours==4||trainingHours==8)Say("Field training: "+SkillLabel(trainingFocus)+" +"+xp+" base XP ("+trainingHours+"/8 hours today).");
  }
  void AwardRankXp(int amount){
   if(string.IsNullOrEmpty(commanderId)||amount<=0)return;
   string old=Rank;rankXp=Math.Min(100000,Math.Max(0,rankXp)+amount);
   if(Rank!=old)Say("MILITARY PROMOTION: "+Rank+" | Daily pay: "+Pay+" credits.");
  }
  internal void RecordDefeat(bool killed){
   if(string.IsNullOrEmpty(commanderId)||Hero.MainHero==null)return;
   var h=Commander();var p=h?.PartyBelongedTo;var evt=MapEvent.PlayerMapEvent;
   if(!CommanderValid(h)||p==null||evt==null||!evt.IsPlayerMapEvent||evt.PlayerSide==BattleSideEnum.None)return;
   if(!IsServiceBattle(evt))return;
   if(killed)personalKills++;else personalKnockouts++;
   AwardRankXp(killed?25:15);
   Say("Military rank XP +"+(killed?25:15)+" ("+RankProgress+").");
  }
  static int Best(SkillObject skill){
   if(skill==null)return 0;
   int n=Hero.MainHero.GetSkillValue(skill);
   foreach(var e in MobileParty.MainParty.MemberRoster.GetTroopRoster())if(e.Character?.IsHero==true && e.Character.HeroObject!=null && e.Number>e.WoundedNumber)
    n=Math.Max(n,e.Character.HeroObject.GetSkillValue(skill));
   return n;
  }
  void Start(CampaignGameStarter c){
   try{
    string file=Path.Combine(Path.GetDirectoryName(typeof(CampaignLifeBehavior).Assembly.Location),"..","..","ModuleData","sc_campaign_events.xml");
    events=XDocument.Load(file).Root.Elements("event").Where(e=>A(e,"id")!="" && e.Elements("choice").Any()).GroupBy(e=>A(e,"id")).Select(x=>x.First()).ToList();
   }catch{events.Clear();}
   if(nextHour<=0)nextHour=Hour+48; if(seen.Count>0)nextHour=Math.Max(nextHour,seen.Values.Max()+48);
   if(rankXp<0){
    rankXp=string.IsNullOrEmpty(commanderId)?0:victories>=10&&serviceDays>=18?1200:victories>=6&&serviceDays>=10?650:victories>=3&&serviceDays>=5?300:serviceDays>=2?100:0;
   }
   c.AddPlayerLine("sc_service_enlist","hero_main_options","sc_service_offer","I would like to enlist under your command.",()=>Eligible(Hero.OneToOneConversationHero),null,105);
   c.AddDialogLine("sc_service_offer_line","sc_service_offer","sc_service_decision","I can offer you a field-service contract. Stay with my force, assist in battles, and you will receive daily pay and promotions. Your companions and other heroes may accompany you, but all regular troops, including wounded ones, will be permanently dismissed upon enlistment. You may request discharge.",null,null);
   c.AddPlayerLine("sc_service_accept","sc_service_decision","sc_service_accepted","I accept and permanently dismiss my regular troops.",()=>Eligible(Hero.OneToOneConversationHero),()=>Enlist(Hero.OneToOneConversationHero));
   c.AddDialogLine("sc_service_accepted_line","sc_service_accepted","close_window","Report to my force. You are on active duty.",null,null);
   c.AddPlayerLine("sc_service_decline","sc_service_decision","close_window","No, I have changed my mind.",null,null);
   c.AddPlayerLine("sc_service_follow","hero_main_options","close_window","I am ready to return to duty.",()=>IsCommander(Hero.OneToOneConversationHero),()=>followRequested=true);
   c.AddPlayerLine("sc_service_training","hero_main_options","sc_service_training_prompt","I would like to practice a skill during our travels.",()=>IsCommander(Hero.OneToOneConversationHero),null);
   c.AddDialogLine("sc_service_training_prompt_line","sc_service_training_prompt","sc_service_training_choice","Choose your field training. While we travel together, you can practice for up to eight hours a day.",null,null);
   foreach(var k in TrainingSkills){
    string key=k;
    c.AddPlayerLine("sc_service_training_"+key,"sc_service_training_choice","sc_service_training_ack",SkillLabel(key),()=>TrainingAllowed(key),()=>SelectTraining(key));
   }
   c.AddPlayerLine("sc_service_training_pause","sc_service_training_choice","sc_service_training_ack","Rest instead of training.",null,()=>SelectTraining(""));
   c.AddPlayerLine("sc_service_training_cancel","sc_service_training_choice","hero_main_options","Never mind.",null,null);
   c.AddDialogLine("sc_service_training_ack_line","sc_service_training_ack","hero_main_options","Very well. Keep pace with the force.",null,null);
   c.AddPlayerLine("sc_service_status","hero_main_options","sc_service_report","May I see my service record?",()=>IsCommander(Hero.OneToOneConversationHero),()=>SetRecord());
   c.AddDialogLine("sc_service_report_line","sc_service_report","hero_main_options","{SC_SERVICE_RECORD}",null,null);
   c.AddPlayerLine("sc_service_discharge","hero_main_options","sc_service_end","I request discharge from active service.",()=>IsCommander(Hero.OneToOneConversationHero),()=>Discharge("Discharged from military service."));
   c.AddDialogLine("sc_service_end_line","sc_service_end","hero_main_options","Your service is concluded. Dismissed.",null,null);
   foreach(string root in new[]{"town","castle","village"}){
    c.AddGameMenuOption(root,"sc_life_service_wait_"+root,"Wait on duty with your commander",a=>AtCommanderSettlement(),a=>GameMenu.SwitchToMenu("sc_service_travel"),false,0); c.AddGameMenuOption(root,"sc_life_service_"+root,"Military service record",a=>!string.IsNullOrEmpty(commanderId),a=>GameMenu.SwitchToMenu("sc_service_record"),false,5);
   }
   c.AddWaitGameMenu("sc_service_travel","{SC_SERVICE_DUTY}",a=>{SetDutyText();a.MenuContext.GameMenu.StartWait();Campaign.Current.TimeControlMode=CampaignTimeControlMode.StoppablePlay;},a=>HasServiceContract,null,(a,dt)=>{SetDutyText();},GameMenu.MenuAndOptionType.WaitMenuHideProgressAndHoursOption);
    c.AddGameMenuOption("sc_service_travel","sc_service_travel_dock","Visit the settlement",a=>AtCommanderSettlement(),a=>GameMenu.SwitchToMenu(SettlementMenu(MobileParty.MainParty.CurrentSettlement)));
   c.AddGameMenuOption("sc_service_travel","sc_service_travel_training","Field training",a=>HasServiceContract,a=>GameMenu.SwitchToMenu("sc_service_training_menu")); c.AddGameMenuOption("sc_service_travel","sc_service_travel_record","Service record",a=>HasServiceContract,a=>GameMenu.SwitchToMenu("sc_service_record"));
   c.AddGameMenuOption("sc_service_travel","sc_service_travel_discharge","Request discharge",a=>HasServiceContract,a=>GameMenu.SwitchToMenu("sc_service_discharge"),true);
   c.AddGameMenu("sc_service_battle","{SC_SERVICE_BATTLE}",a=>{SetBattleText();Campaign.Current.TimeControlMode=CampaignTimeControlMode.Stop;});
   c.AddGameMenuOption("sc_service_battle","sc_service_battle_join","Join your commander's battle",a=>FindServiceBattle(out _,out _),a=>JoinServiceBattle(a));
   c.AddGameMenuOption("sc_service_battle","sc_service_battle_skip","Stay with the reserve",a=>true,a=>{if(FindServiceBattle(out var e,out _))ignoredBattle=e;GameMenu.SwitchToMenu("sc_service_travel");},true);
   c.AddGameMenu("sc_service_record","{SC_SERVICE_RECORD}",a=>SetRecord());
   c.AddGameMenuOption("sc_service_record","sc_service_record_training","Choose field training",a=>!string.IsNullOrEmpty(commanderId),a=>GameMenu.SwitchToMenu("sc_service_training_menu"));
   c.AddGameMenu("sc_service_training_menu","Field training - select a skill to practice while traveling with your commander. Training is limited to eight hours per day.",a=>{});
   foreach(var k in TrainingSkills){
    string key=k;
    c.AddGameMenuOption("sc_service_training_menu","sc_service_training_menu_"+key,SkillLabel(key),a=>TrainingAllowed(key),a=>{SelectTraining(key);GameMenu.SwitchToMenu("sc_service_travel");});
   }
   c.AddGameMenuOption("sc_service_training_menu","sc_service_training_menu_pause","Rest instead of training",a=>true,a=>{SelectTraining("");GameMenu.SwitchToMenu("sc_service_travel");});
   c.AddGameMenuOption("sc_service_training_menu","sc_service_training_menu_back","Back",a=>true,a=>GameMenu.SwitchToMenu("sc_service_travel"),true);
   c.AddGameMenuOption("sc_service_record","sc_service_record_companion_only","Permanently dismiss all regular troops (keep companions)",a=>HasServiceContract&&MobileParty.MainParty.MemberRoster.TotalRegulars>0,a=>{DismissRegulars();GameMenu.SwitchToMenu("sc_service_record");});
   c.AddGameMenuOption("sc_service_record","sc_service_record_discharge","Request discharge",a=>HasServiceContract,a=>GameMenu.SwitchToMenu("sc_service_discharge"));
    c.AddGameMenu("sc_service_discharge","End your military contract? You will return to independent travel and lose your current service rank and progress.",a=>{});
    c.AddGameMenuOption("sc_service_discharge","sc_service_discharge_confirm","Confirm discharge",a=>HasServiceContract,a=>{Discharge("You resigned from military service.");ReturnTown();});
    c.AddGameMenuOption("sc_service_discharge","sc_service_discharge_cancel","Remain on duty",a=>HasServiceContract,a=>GameMenu.SwitchToMenu("sc_service_travel"),true);
   c.AddGameMenuOption("sc_service_record","sc_service_record_back","Back",a=>true,a=>ReturnTown(),true);
  }
  static string SettlementMenu(Settlement settlement)=>settlement.IsCastle?"castle":settlement.IsVillage?"village":"town";
   bool AtCommanderSettlement()=>HasServiceContract&&MobileParty.MainParty?.CurrentSettlement is Settlement current&&Commander()?.PartyBelongedTo?.CurrentSettlement==current;
   void ReturnTown(){if(HasServiceContract)GameMenu.SwitchToMenu("sc_service_travel");else if(MobileParty.MainParty?.CurrentSettlement is Settlement current)GameMenu.SwitchToMenu(SettlementMenu(current));else GameMenu.ExitToLast();}
   void SetDutyText(){
    var h=Commander();
    var p=h?.PartyBelongedTo;
    var current=MobileParty.MainParty?.CurrentSettlement;
    string status=p==null?"Awaiting orders":p.CurrentSettlement!=null?(current==p.CurrentSettlement?"Stationed at ":"Traveling to ")+p.CurrentSettlement.Name:p.IsMoving?"Traveling with the force":"Awaiting orders";
    string focus=string.IsNullOrEmpty(trainingFocus)?"Resting":SkillLabel(trainingFocus);
    MBTextManager.SetTextVariable("SC_SERVICE_DUTY",new TextObject(h==null?"Awaiting orders.":"ACTIVE DUTY\n"+h.Name+"\n"+status+"\n\n"+Rank+" | "+RankProgress+"\nDaily pay: "+Pay+" credits\nTraining: "+focus));
   }
  Hero Commander()=>string.IsNullOrEmpty(commanderId)?null:Hero.AllAliveHeroes.FirstOrDefault(h=>h.StringId==commanderId);
  bool IsCommander(Hero h)=>h!=null&&h.StringId==commanderId;
  bool Eligible(Hero h)=>string.IsNullOrEmpty(commanderId)&&h!=null&&h!=Hero.MainHero&&h.IsLord&&h.PartyBelongedTo?.LeaderHero==h&&h.PartyBelongedTo.IsLordParty&&h.MapFaction!=null&&Hero.MainHero.MapFaction!=null&&!Hero.MainHero.MapFaction.IsAtWarWith(h.MapFaction);
  void Enlist(Hero h){
   if(!Eligible(h))return;
   DismissRegulars();
   commanderId=h.StringId;serviceDays=0;victories=0;rankXp=0;personalKills=0;personalKnockouts=0;trainingFocus="";lastPayDay=(int)CampaignTime.Now.ToDays;followRequested=true;
   Say("Military service: enlisted under "+h.Name+". Rank: Recruit.");
  }
  internal bool HasServiceContract=>!string.IsNullOrEmpty(commanderId);
  internal bool IsServiceBattle(MapEvent e){
   var p=Commander()?.PartyBelongedTo;
   return HasServiceContract&&p!=null&&e!=null&&e.PlayerSide!=BattleSideEnum.None&&e.PartiesOnSide(e.PlayerSide).Any(x=>x.Party==PartyBase.MainParty)&&(CommanderSide(p,e)==e.PlayerSide||joinedServiceBattle==e);
  }
  void DismissRegulars(){
   var r=MobileParty.MainParty.MemberRoster;int count=0;
   foreach(var e in r.GetTroopRoster().Where(x=>x.Character!=null&&!x.Character.IsHero&&x.Number>0).ToList()){
    r.AddToCounts(e.Character,-e.Number,false,-e.WoundedNumber,-e.Xp);count+=e.Number;
   }
   if(count>0)Say("Military enlistment: "+count+" regular troops permanently dismissed. Companions remain.");
  }
  string Rank=>rankXp>=1200?"Veteran":rankXp>=650?"Sergeant":rankXp>=300?"Corporal":rankXp>=100?"Trooper":"Recruit";
  int NextRank=>rankXp>=1200?0:rankXp>=650?1200:rankXp>=300?650:rankXp>=100?300:100;
  string RankProgress=>NextRank==0?rankXp+" XP | Max rank":rankXp+" / "+NextRank+" XP";
  int Pay=>Rank=="Veteran"?400:Rank=="Sergeant"?300:Rank=="Corporal"?225:Rank=="Trooper"?150:100;
  void SetRecord(){
   var h=Commander();
   MBTextManager.SetTextVariable("SC_SERVICE_RECORD",new TextObject(h==null?"No active commander.":"Commander: "+h.Name+"\nRank: "+Rank+" ("+RankProgress+")\nPersonal kills: "+personalKills+" | Knockouts: "+personalKnockouts+"\nDays served: "+serviceDays+"\nShared victories: "+victories+"\nDaily pay: "+Pay+" credits\nTraining: "+(string.IsNullOrEmpty(trainingFocus)?"Resting":SkillLabel(trainingFocus))+" ("+(trainingDay==(int)CampaignTime.Now.ToDays?trainingHours:0)+"/8 hours today)"));
  }
  void Discharge(string message){commanderId="";serviceDays=0;victories=0;rankXp=0;personalKills=0;personalKnockouts=0;trainingFocus="";lastPayDay=-1;followRequested=false;ignoredBattle=null;joinedServiceBattle=null;if(MobileParty.MainParty!=null){MobileParty.MainParty.IsVisible=true;if(MobileParty.MainParty.MapEvent==null)MobileParty.MainParty.SetMoveModeHold();}Say(message);}
  bool CommanderValid(Hero h)=>h!=null&&!h.IsPrisoner&&h.MapFaction!=null&&Hero.MainHero.MapFaction!=null&&!Hero.MainHero.MapFaction.IsAtWarWith(h.MapFaction);
  void Daily(){
   if(string.IsNullOrEmpty(commanderId))return;
   var h=Commander();
   if(!CommanderValid(h)){Discharge("Military contract ended: commander lost or hostile.");return;}
   var p=h.PartyBelongedTo;var m=MobileParty.MainParty;
   int day=(int)CampaignTime.Now.ToDays;
   if(day<=lastPayDay||p==null||m==null||Hero.MainHero.IsPrisoner||m.GetPosition2D.Distance(p.GetPosition2D)>8f)return;
   lastPayDay=day;string previous=Rank;serviceDays++;AwardRankXp(10);
   int pay=Math.Min(Pay,h.Gold);if(pay>0)GiveGoldAction.ApplyBetweenCharacters(h,Hero.MainHero,pay,false);
   Say("Military service: "+pay+" credits received."+ (Rank!=previous?" Promoted to "+Rank+".":""));
  }
  void BattleEnded(MapEvent e){
   if(string.IsNullOrEmpty(commanderId)||e==null)return;
   var h=Commander();var p=h?.PartyBelongedTo;
   if(p==null||e.WinningSide==BattleSideEnum.None)return;
   var winners=e.PartiesOnSide(e.WinningSide);
   if(!winners.Any(x=>x.Party==PartyBase.MainParty)||(CommanderSide(p,e)!=e.WinningSide&&joinedServiceBattle!=e))return;
   string previous=Rank;victories++;AwardRankXp(50);
   Hero.MainHero.AddSkillXp(DefaultSkills.Tactics,60);
   Say("Military service: shared victory recorded."+ (Rank!=previous?" Promoted to "+Rank+".":""));
  }
  float serviceClock;
  MapEvent ignoredBattle,joinedServiceBattle;
  static BattleSideEnum CommanderSide(MobileParty p,MapEvent e){
   if(p==null||e==null)return BattleSideEnum.None;
   foreach(var side in new[]{BattleSideEnum.Attacker,BattleSideEnum.Defender}){
    var parties=e.PartiesOnSide(side);
    if(parties.Any(x=>x.Party==p.Party))return side;
    var leader=p.Army?.LeaderParty;
    if(leader!=null&&parties.Any(x=>x.Party==leader.Party))return side;
   }
   var target=e.MapEventSettlement;
   if(target!=null&&(e.IsSiegeAssault||e.IsSiegeOutside||e.IsSallyOut)){
    if(p.BesiegerCamp!=null&&p.BesiegerCamp.SiegeEvent==target.SiegeEvent)return BattleSideEnum.Attacker;
    if(p.CurrentSettlement==target&&p.MapFaction==target.MapFaction)return BattleSideEnum.Defender;
   }
   return BattleSideEnum.None;
  }
  bool FindServiceBattle(out MapEvent battle,out BattleSideEnum side){
   battle=null;side=BattleSideEnum.None;
   var p=Commander()?.PartyBelongedTo;if(p==null)return false;
   var town=p.CurrentSettlement;
   var camp=p.BesiegerCamp;
   foreach(var e in new[]{p.MapEvent,p.Army?.LeaderParty?.MapEvent,camp?.LeaderParty?.MapEvent,town?.Party?.MapEvent,town?.Town?.GarrisonParty?.MapEvent,town?.SiegeEvent?.BesiegerCamp?.LeaderParty?.MapEvent}){
    if(e==null||e.HasWinner||e.IsFinalized||!(e.IsFieldBattle||e.IsSiegeAssault||e.IsSiegeOutside||e.IsSallyOut))continue;
    var s=CommanderSide(p,e);if(s==BattleSideEnum.None)continue;
    battle=e;side=s;return true;
   }
   return false;
  }
  void SetBattleText(){
   if(!FindServiceBattle(out var e,out var side)){MBTextManager.SetTextVariable("SC_SERVICE_BATTLE",new TextObject("Your commander is no longer engaged."));return;}
   var target=e.MapEventSettlement;
   string operation=e.IsSiegeAssault?(side==BattleSideEnum.Attacker?"Siege assault":"Siege defence"):e.IsSiegeOutside?"Battle outside the fortifications":e.IsSallyOut?"Sally out":"Field engagement";
   MBTextManager.SetTextVariable("SC_SERVICE_BATTLE",new TextObject(operation+(target==null?"":" at "+target.Name)+".\nYour commander has called you and your companions into action. Join their side of the battle."));
  }
  bool OwnServiceMenu(MapState state)=>state.GameMenuId=="sc_service_travel"||state.GameMenuId=="sc_service_record"||state.GameMenuId=="sc_service_training_menu"||state.GameMenuId=="sc_service_battle"||state.GameMenuId=="sc_service_discharge";
  void JoinServiceBattle(MenuCallbackArgs args){
   var m=MobileParty.MainParty;
   if(m==null||m.MapEvent!=null||!FindServiceBattle(out var e,out var side)){GameMenu.SwitchToMenu("sc_service_travel");return;}
   if(Hero.MainHero.IsWounded){Say("You are too wounded to fight.");return;}
   var target=e.MapEventSettlement;
   bool assault=e.IsSiegeAssault&&target!=null;
   try{
    if(PlayerEncounter.Current!=null)PlayerEncounter.Finish(false);
    if(m.CurrentSettlement!=null&&(!assault||side!=BattleSideEnum.Defender||m.CurrentSettlement!=target))LeaveSettlementAction.ApplyForParty(m);
    if(assault&&side==BattleSideEnum.Defender&&m.CurrentSettlement!=target)EnterSettlementAction.ApplyForParty(m,target);
    // Register the actual existing siege or field encounter, never create a new war.
    if(assault)PlayerEncounter.RestartPlayerEncounter(target.Party,e.AttackerSide.LeaderParty,false);
    else{
     var enemy=e.GetMapEventSide(side==BattleSideEnum.Attacker?BattleSideEnum.Defender:BattleSideEnum.Attacker).LeaderParty;
     if(enemy==null)return;PlayerEncounter.RestartPlayerEncounter(enemy,m.Party,false);
    }
    if(PlayerEncounter.Current==null||PlayerEncounter.EncounteredBattle!=e){PlayerEncounter.Finish(false);Say("The engagement is no longer available.");return;}
    PlayerEncounter.JoinBattle(side);
    if(m.MapEvent!=e||m.Party.Side!=side){PlayerEncounter.Finish(false);Say("Unable to join this engagement.");return;}
    joinedServiceBattle=e;ignoredBattle=null;m.IsVisible=true;
    if(assault&&side==BattleSideEnum.Attacker&&m.BesiegerCamp==null&&target.SiegeEvent!=null)m.BesiegerCamp=target.SiegeEvent.BesiegerCamp;
    if(assault&&TaleWorlds.CampaignSystem.Siege.PlayerSiege.PlayerSiegeEvent==null)TaleWorlds.CampaignSystem.Siege.PlayerSiege.StartPlayerSiege(side,false,target);
    Helpers.MenuHelper.EncounterAttackConsequence(args);
   }catch(Exception){if(m.MapEvent!=e){try{PlayerEncounter.Finish(false);}catch{}GameMenu.SwitchToMenu("sc_service_travel");}else{GameMenu.SwitchToMenu("encounter");}Say("Military service: the battle encounter could not open directly.");}
  }
  bool IsSettlementRoot(MapState state)=>state.GameMenuId=="town"||state.GameMenuId=="castle"||state.GameMenuId=="village";
   bool CanLeaveServiceSettlement(MapState state)=>!state.AtMenu||OwnServiceMenu(state)||IsSettlementRoot(state)||state.GameMenuId=="town_wait"||state.GameMenuId=="castle_wait"||state.GameMenuId=="village_wait";
   internal void ServiceTick(float dt){
    if(EventPopup.Active||InformationManager.IsAnyInquiryActive())return;
    serviceClock+=dt;if(serviceClock<0.2f)return;serviceClock=0;
    if(!(Game.Current?.GameStateManager?.ActiveState is MapState state)||state.MapConversationActive||state.IsSimulationActive)return;
    var m=MobileParty.MainParty;if(m==null||Hero.MainHero==null||m.MapEvent!=null||Hero.MainHero.IsPrisoner)return;
    if(!HasServiceContract){
     if(state.AtMenu&&OwnServiceMenu(state))ReturnTown();
     return;
    }
    var h=Commander();var p=h?.PartyBelongedTo;
    if(!CommanderValid(h)||p==null||!p.IsActive){m.IsVisible=true;return;}
    try{
     m.IsVisible=true;
     if(PlayerEncounter.EncounteredMobileParty==p){PlayerEncounter.Finish(false);followRequested=false;}
     // Existing battles take priority over travel.
     if(FindServiceBattle(out var battle,out var side)&&battle!=ignoredBattle&&m.GetPosition2D.Distance(p.GetPosition2D)<8f){
      if(!state.AtMenu){GameMenu.ActivateGameMenu("sc_service_battle");return;}
      if((OwnServiceMenu(state)||(m.CurrentSettlement!=null&&m.CurrentSettlement==battle.MapEventSettlement&&CanLeaveServiceSettlement(state)))&&state.GameMenuId!="sc_service_battle"){GameMenu.SwitchToMenu("sc_service_battle");return;}
      if(state.GameMenuId=="sc_service_battle")return;
      if(PlayerEncounter.Current!=null&&PlayerEncounter.EncounteredBattle==battle){PlayerEncounter.Finish(false);GameMenu.ActivateGameMenu("sc_service_battle");return;}
     }
     if(state.GameMenuId=="sc_service_battle"&&!FindServiceBattle(out _,out _)){GameMenu.SwitchToMenu("sc_service_travel");return;}
     var target=p.CurrentSettlement;
     var current=m.CurrentSettlement;
     if(current!=null){
      if(current==target){
       if(!state.AtMenu&&PlayerEncounter.Current==null)GameMenu.ActivateGameMenu(SettlementMenu(current));
       return;
      }
      if(!CanLeaveServiceSettlement(state))return;
      PlayerEncounter.LeaveSettlement();
      if(PlayerEncounter.Current!=null)PlayerEncounter.Finish(false);
      else if(state.AtMenu)GameMenu.ExitToLast();
      Say("Orders received: departing "+current.Name+" with "+h.Name+"."); if(state.AtMenu)GameMenu.SwitchToMenu("sc_service_travel");
     }
     if(PlayerEncounter.Current!=null)return;
     var nav=m.NavigationCapability;
     if(nav==MobileParty.NavigationType.None)nav=MobileParty.NavigationType.Default;
     // Route to the real gate instead of holding outside the settlement.
     if(target!=null&&!target.IsUnderSiege&&!target.IsUnderRaid&&(target.MapFaction==null||m.MapFaction==null||!m.MapFaction.IsAtWarWith(target.MapFaction))){
      bool port=m.IsCurrentlyAtSea&&target.HasPort;
      if(m.DefaultBehavior!=AiBehavior.GoToSettlement||m.TargetSettlement!=target||m.IsTargetingPort!=port)m.SetMoveGoToSettlement(target,nav,port);
      if(m.GetPosition2D.Distance(p.GetPosition2D)<1.5f&&(!state.AtMenu||state.GameMenuId=="sc_service_travel")){
       if(state.AtMenu)GameMenu.ExitToLast();
       EncounterManager.StartSettlementEncounter(m,target);
       return;
      }
     }else if(m.TargetParty!=p||m.DefaultBehavior!=AiBehavior.EscortParty){
      m.SetMoveEscortParty(p,nav,false);
     }
     followRequested=false;
     if(!state.AtMenu)GameMenu.ActivateGameMenu("sc_service_travel");
    }catch(Exception){/* Retry on the next safe map tick. */}
   }
   
void Hourly(){
   if(HasServiceContract)TrainingTick();
   if(!OnMap)return;
   if(open||InformationManager.IsAnyInquiryActive()||Hour<nextHour||!MobileParty.MainParty.IsMoving||events.Count==0)return;
   int day=(int)CampaignTime.Now.ToDays;if(eventRollDay==day)return;eventRollDay=day;
   if(MBRandom.RandomFloat>=0.30f)return;
   var eligible=events.Where(e=>!seen.TryGetValue(A(e,"id"),out int last)||Hour-last>=N(e,"cooldown",168)).ToList();
   if(eligible.Count==0)return;
   int total=eligible.Sum(e=>Math.Max(1,N(e,"weight",1)));int roll=MBRandom.RandomInt(total);
   XElement selected=eligible[0];
   foreach(var e in eligible){roll-=Math.Max(1,N(e,"weight",1));if(roll<0){selected=e;break;}}
   seen[A(selected,"id")]=Hour;nextHour=Hour+48;
   Show(selected);
  }
  bool CanChoose(XElement c){
   int cost=Math.Max(0,-N(c,"gold"));if(Hero.MainHero.Gold<cost)return false;
   string id=A(c,"item");return id==""||Item(id)!=null;
  }
  void Show(XElement e){
   var choices=e.Elements("choice").ToList();
   var list=new List<InquiryElement>();
   foreach(var c in choices){
    string skill=A(c,"skill");int dc=N(c,"dc"),gold=N(c,"gold");
    string hint=skill==""?"":SkillLabel(skill)+" check: "+dc+" (party best: "+Best(Skill(skill))+", "+Math.Max(10,Math.Min(95,60+Best(Skill(skill))-dc))+"% success)";
    if(gold<0)hint+=(hint==""?"":" | ")+(-gold)+" credits required";
    string title=A(c,"label")+(skill!=""?" ["+SkillLabel(skill)+" "+dc+"]":"")+(gold<0?" ("+(-gold)+" cr)":"");
    list.Add(new InquiryElement(c,title,null,CanChoose(c),hint));
   }
   list.Add(new InquiryElement("leave","Leave / ignore",null));
   open=true;
   if(EventPopup.TryShow(A(e,"title"),A(e,"text"),A(e,"id"),list,picked=>{open=false;var selected=picked?.Identifier as XElement;if(selected!=null)Resolve(selected);}))return;
   MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(A(e,"title"),A(e,"text"),list,true,1,1,"Confirm","Leave",picked=>{
    open=false;var selected=picked.FirstOrDefault()?.Identifier as XElement;if(selected!=null)Resolve(selected);
   },_=>open=false),true);
  }
  void Resolve(XElement c){
   if(!CanChoose(c))return;
   string sk=A(c,"skill");var skill=Skill(sk);int diff=N(c,"dc");
   int chance=Math.Max(10,Math.Min(95,60+(Best(skill)-diff)));
   bool success=skill==null||MBRandom.RandomInt(100)<chance;
   if(skill!=null)Hero.MainHero.AddSkillXp(skill,success?40:15);
   int gold=success?N(c,"gold"):N(c,"failGold");
   gold=Math.Max(-Hero.MainHero.Gold,gold);
   if(gold>0)GiveGoldAction.ApplyBetweenCharacters(null,Hero.MainHero,gold,false);
   else if(gold<0)GiveGoldAction.ApplyBetweenCharacters(Hero.MainHero,null,-gold,false);
   string reward="";
   if(success){
    var item=Item(A(c,"item"));int count=Math.Max(1,N(c,"count",1));
    if(item!=null){MobileParty.MainParty.ItemRoster.AddToCounts(item,count);reward="\nReceived: "+count+" x "+item.Name;}
   }
   if(gold!=0)reward+="\nCredits: "+(gold>0?"+":"")+gold;
   string message=A(c,success?"success":"failure",success?"The encounter is resolved.":"The attempt fails.");
   Say((skill==null?"":SkillLabel(sk)+(success?" check passed. ":" check failed. "))+message+reward);
  }
 }
}



