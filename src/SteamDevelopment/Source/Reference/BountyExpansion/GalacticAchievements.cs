using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using HarmonyLib;
using SandBox.View.Map.Navigation;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace SCCity {
 public sealed class GalacticAchievement {
  public string Id, Category, Tier, Name, Description, Metric;
  public int Target, Credits, Renown, PartyCapacity, FocusPoints, AttributePoints;
  public string BasicRewardText {
   get {
    var parts=new List<string>();
    if(Credits>0)parts.Add(Credits.ToString("N0")+" credits");
    if(Renown>0)parts.Add(Renown.ToString("N0")+" renown");
    return parts.Count==0?"No reward":string.Join(" + ",parts);
   }
  }
  public string BonusText {
   get {
    var parts=new List<string>();
    if(PartyCapacity>0)parts.Add("+"+PartyCapacity+" troop capacity");
    if(FocusPoints>0)parts.Add("+"+FocusPoints+" focus point"+(FocusPoints==1?"":"s"));
    if(AttributePoints>0)parts.Add("+"+AttributePoints+" attribute point"+(AttributePoints==1?"":"s"));
    return string.Join(" + ",parts);
   }
  }
  public string RewardText=>string.IsNullOrEmpty(BonusText)?BasicRewardText:(Credits==0&&Renown==0?BonusText:BasicRewardText+" + "+BonusText);
  public bool Hidden;
 }
 public sealed class GalacticAchievements : CampaignBehaviorBase {
  private readonly Dictionary<string,int> values=new Dictionary<string,int>(StringComparer.Ordinal);
  private readonly HashSet<string> unlocked=new HashSet<string>(StringComparer.Ordinal);
  private readonly HashSet<string> claimed=new HashSet<string>(StringComparer.Ordinal); private readonly HashSet<string> progressionGranted=new HashSet<string>(StringComparer.Ordinal);
  private readonly List<GalacticAchievement> definitions=new List<GalacticAchievement>();
  private string serialized="";
  private bool loaded;
  public static GalacticAchievements Current => Campaign.Current?.GetCampaignBehavior<GalacticAchievements>();
  public IReadOnlyList<GalacticAchievement> Definitions { get { Load(); return definitions; } }
  private void Load(){
   if(loaded)return;loaded=true;
   try {
    var path=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(GalacticAchievements).Assembly.Location),"..","..","ModuleData","sc_achievements.xml"));
    var ids=new HashSet<string>();
    foreach(var x in XDocument.Load(path).Root.Elements("Achievement")){
     var a=new GalacticAchievement{Id=(string)x.Attribute("id"),Category=(string)x.Attribute("category"),Tier=(string)x.Attribute("tier"),Name=(string)x.Attribute("name"),Description=(string)x.Attribute("description"),Metric=(string)x.Attribute("metric"),Target=(int)x.Attribute("target"),Credits=(int)x.Attribute("credits"),Renown=(int)x.Attribute("renown"),Hidden=(bool)x.Attribute("hidden"),PartyCapacity=(int?)x.Attribute("partycapacity")??0,FocusPoints=(int?)x.Attribute("focuspoints")??0,AttributePoints=(int?)x.Attribute("attributepoints")??0};
     if(string.IsNullOrEmpty(a.Id)||string.IsNullOrEmpty(a.Metric)||a.Target<1||a.Credits<0||a.Renown<0||a.PartyCapacity<0||a.FocusPoints<0||a.AttributePoints<0||a.Id.Any(c=>!char.IsLetterOrDigit(c)&&c!='_')||!ids.Add(a.Id))throw new InvalidDataException("Invalid achievement "+a.Id);
     definitions.Add(a);
    }
   } catch(Exception ex){definitions.Clear();Debug.Print("[SC Achievements] Definitions unavailable: "+ex.Message);}
  }
  public override void SyncData(IDataStore d){
   if(d.IsSaving)serialized=string.Join(";",values.OrderBy(x=>x.Key).Select(x=>"v:"+x.Key+":"+x.Value).Concat(unlocked.OrderBy(x=>x).Select(x=>"u:"+x)).Concat(claimed.OrderBy(x=>x).Select(x=>"c:"+x)).Concat(progressionGranted.OrderBy(x=>x).Select(x=>"p:"+x)));
   d.SyncData("sc_galactic_achievements_v1",ref serialized);
   if(d.IsLoading){
    values.Clear();unlocked.Clear();claimed.Clear();progressionGranted.Clear();
    foreach(var s in (serialized??"").Split(';')){
     var p=s.Split(':');int n;
     if(p.Length==3&&p[0]=="v"&&int.TryParse(p[2],out n)&&n>=0)values[p[1]]=n;
     else if(p.Length==2&&p[0]=="u")unlocked.Add(p[1]);
     else if(p.Length==2&&p[0]=="c") {claimed.Add(p[1]);unlocked.Add(p[1]);} else if(p.Length==2&&p[0]=="p")progressionGranted.Add(p[1]);
    }
   }
  }
  public override void RegisterEvents(){
   CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,OnSessionLaunched);
   CampaignEvents.DailyTickEvent.AddNonSerializedListener(this,Snapshot);
   CampaignEvents.MapEventEnded.AddNonSerializedListener(this,BattleEnd);
   CampaignEvents.OnSettlementOwnerChangedEvent.AddNonSerializedListener(this,SettlementChanged);
   CampaignEvents.OnQuestCompletedEvent.AddNonSerializedListener(this,QuestCompleted);
  }
  private void OnSessionLaunched(CampaignGameStarter c){Load();Snapshot();}
  public int Value(string key)=>values.TryGetValue(key,out var n)?n:0;
  public bool Unlocked(GalacticAchievement a)=>unlocked.Contains(a.Id);
  public bool Claimed(GalacticAchievement a)=>claimed.Contains(a.Id);
  public int PartyCapacityBonus=>Definitions.Where(Claimed).Sum(a=>a.PartyCapacity);
  public bool SecretClickAvailable=>Definitions.Any(a=>a.Metric=="secret_clicks"&&!Claimed(a));
  public void SecretClick(){
   var a=Definitions.FirstOrDefault(x=>x.Metric=="secret_clicks");
   if(a==null||Claimed(a))return;
   if(!Unlocked(a))Add("secret_clicks");
   if(Unlocked(a))Claim(a);
  }
  private void ApplyPendingProgressionRewards(){
   var dev=Hero.MainHero?.HeroDeveloper;
   if(dev==null||!dev.IsDeveloperInitialized)return;
   foreach(var a in Definitions.Where(x=>Claimed(x)&&!progressionGranted.Contains(x.Id)&&(x.FocusPoints>0||x.AttributePoints>0))){
    if(a.FocusPoints>0)dev.UnspentFocusPoints+=a.FocusPoints;
    if(a.AttributePoints>0)dev.UnspentAttributePoints+=a.AttributePoints;
    progressionGranted.Add(a.Id);
   }
  }
  private void Set(string key,int n){if(n<=Value(key))return;values[key]=n;Check(key);}
  public void Add(string key,int n=1){if(n>0)Set(key,(int)Math.Min(int.MaxValue,(long)Value(key)+n));}
  private void Check(string key){
   foreach(var a in Definitions.Where(a=>a.Metric==key&&Value(key)>=a.Target)){
    if(unlocked.Add(a.Id))InformationManager.DisplayMessage(new InformationMessage("Achievement unlocked: "+a.Name+" | Reward available: "+a.RewardText));
   }
  }
  public void Snapshot(){
   try{
    var hero=Hero.MainHero;var clan=Clan.PlayerClan;if(hero==null||clan==null)return;
    Set("wealth",hero.Gold);Set("party",MobileParty.MainParty?.MemberRoster.TotalManCount??0);
    if(clan.Kingdom!=null&&clan.Kingdom.RulingClan==clan)Set("ruler",1);
    foreach(var key in values.Keys.ToArray())Check(key); ApplyPendingProgressionRewards();
   }catch(Exception ex){Debug.Print("[SC Achievements] Snapshot: "+ex.Message);}
  }
  private void BattleEnd(MapEvent e){
   try{
    if(e==null||(int)e.WinningSide<0||(int)e.DefeatedSide<0)return;
    var w=e.GetMapEventSide(e.WinningSide);var l=e.GetMapEventSide(e.DefeatedSide);
    if(w==null||l==null||!w.IsMainPartyAmongParties())return;
    Add("wins");
    var friendly=w.HealthyTroopCountAtMapEventStart;var enemy=l.HealthyTroopCountAtMapEventStart;
    if(friendly>0&&(long)enemy>=3L*friendly)Add("outnumbered");
    if(friendly>0&&(long)enemy>=5L*friendly)Add("impossible");
    switch(Clan.PlayerClan?.Kingdom?.StringId){
     case "galactic_republic":Add("republic");break;
     case "separatist":Add("separatist");break;
     case "death_watch":case "neutral_systems":Add("mandalore");break;
     case "hutt":Add("hutt");break;
    }
    Snapshot();
   }catch(Exception ex){Debug.Print("[SC Achievements] Battle: "+ex.Message);}
  }
  private void SettlementChanged(Settlement s,bool open,Hero newOwner,Hero oldOwner,Hero capturer,ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail detail){
   if(s!=null&&(s.IsTown||s.IsCastle)&&capturer==Hero.MainHero&&detail==ChangeOwnerOfSettlementAction.ChangeOwnerOfSettlementDetail.BySiege)Add("captures");
  }
  private void QuestCompleted(QuestBase q,QuestBase.QuestCompleteDetails result){
   if(result==QuestBase.QuestCompleteDetails.Success&&q!=null&&q.GetType().FullName=="SeparatistCrisis.BountyHunting.BountyQuest")Add("bounties");
  }
  public bool Claim(GalacticAchievement a){
   if(a==null||!Unlocked(a)||Claimed(a)||Hero.MainHero==null)return false;
   claimed.Add(a.Id);
   try{
    if(a.Credits>0)GiveGoldAction.ApplyBetweenCharacters(null,Hero.MainHero,a.Credits,false);
    if(a.Renown>0)GainRenownAction.Apply(Hero.MainHero,a.Renown); ApplyPendingProgressionRewards();
    InformationManager.DisplayMessage(new InformationMessage("Achievement reward claimed: "+a.Name+" | "+a.RewardText));
   }catch(Exception ex){Debug.Print("[SC Achievements] Reward delivery: "+ex.Message);}
   return true;
  }
 }
 public sealed class AchievementMission : MissionBehavior {
  public override MissionBehaviorType BehaviorType=>MissionBehaviorType.Other;
  private readonly HashSet<Agent> counted=new HashSet<Agent>();
  private readonly HashSet<Agent> funnyCounted=new HashSet<Agent>();
  private readonly Dictionary<Agent,int> sithKnightKills=new Dictionary<Agent,int>();
  private static bool IsDroid(Agent agent) {
   var id=(agent.Character?.StringId??"").ToLowerInvariant();
   var monster=(agent.Monster?.StringId??"").ToLowerInvariant();
   return id.Contains("droid")||id.Contains("droideka")||id.Contains("_b1_")||id.Contains("_b2_")||id.Contains("_bx_")||monster.Contains("droid")||monster.Contains("droideka");
  }
  private void FunnyKills(GalacticAchievements a,Agent victim,Agent killer,AgentState state) {
   if(a==null||MobileParty.MainParty?.MapEvent==null||victim==null||killer==null||!victim.IsHuman||!killer.IsHuman||!killer.IsEnemyOf(victim)||state!=AgentState.Killed)return;
   if(killer!=Agent.Main && !ReferenceEquals(killer.Origin?.BattleCombatant,MobileParty.MainParty.Party))return;
   if(!funnyCounted.Add(victim))return;
   var kid=killer.Character?.StringId??"";
   var vid=victim.Character?.StringId??"";
   if(IsDroid(killer)&&vid=="sc_jedi_knight")a.Add("droid_jedi_knight");
   if(IsDroid(killer)&&vid=="sc_sith_knight")a.Add("droid_sith_knight");
   if(kid=="sc_sith_knight"&&vid=="sc_jedi_padawan"){
    int n;sithKnightKills.TryGetValue(killer,out n);sithKnightKills[killer]=++n;
    if(n==3)a.Add("sith_three_padawans");
   }
   if(kid=="sc_jedi_padawan"&&vid=="sc_sith_master")a.Add("padawan_sith_master");
  }
  public override void OnAgentRemoved(Agent victim,Agent killer,AgentState state,KillingBlow blow){
   try{
    var a=GalacticAchievements.Current;
    FunnyKills(a,victim,killer,state);
     if(a==null||MobileParty.MainParty?.MapEvent==null||victim==null||killer==null||killer!=Agent.Main||!victim.IsHuman||!killer.IsEnemyOf(victim)||(state!=AgentState.Killed&&state!=AgentState.Unconscious)||!counted.Add(victim))return;
    a.Add("kills");
    var id=(victim.Character?.StringId??"").ToLowerInvariant();var monster=(victim.Monster?.StringId??"").ToLowerInvariant();
    if(id.Contains("droid")||id.Contains("droideka")||id.Contains("_b1_")||id.Contains("_b2_")||id.Contains("_bx_")||monster.Contains("droid")||monster.Contains("droideka"))a.Add("droids");
    if(killer.MountAgent!=null){a.Add("mounted");var mountId=killer.MountAgent.Monster?.StringId??"";if(mountId=="sw_atst"||mountId=="swsc_barc_speeder_monster"||mountId=="swsc_laat_monster")a.Add("vehiclekills");}
   }catch(Exception ex){Debug.Print("[SC Achievements] Mission: "+ex.Message);}
  }
 }
 public sealed class ForceLordReinforcements : CampaignBehaviorBase {
  private static readonly HashSet<string> Jedi = new HashSet<string>(StringComparer.Ordinal) {"yoda","kenobi","plo","skywalker","ahsoka","secura","mundi","luminara","barriss","windu","gallia"};
  private static readonly HashSet<string> Sith = new HashSet<string>(StringComparer.Ordinal) {"dooku","ventress","grievous"};
  public override void RegisterEvents(){CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this,Daily);}
  public override void SyncData(IDataStore store){}
  private void Daily(MobileParty p){
   try {
    if(p==null||p==MobileParty.MainParty||!p.IsLordParty||!p.IsActive||p.MapEvent!=null||p.LeaderHero==null||p.LeaderHero.IsPrisoner)return;
    var id=p.LeaderHero.CharacterObject?.StringId??"";
    var prefix=Jedi.Contains(id)?"sc_jedi_":Sith.Contains(id)?"sc_sith_":null;
    if(prefix==null)return;
    var roster=p.MemberRoster;
    int limit=p.Party.PartySizeLimit;
    if(limit<8||roster.TotalManCount<8)return;
    int target=Math.Max(2,Math.Min(limit,roster.TotalManCount)/4);
    int force=roster.GetTroopRoster().Where(t=>t.Character!=null&&t.Character.StringId.StartsWith(prefix,StringComparison.Ordinal)).Sum(t=>t.Number);
    int add=Math.Min(4,Math.Max(0,target-force));
    for(int i=0;i<add;i++){
     var rank=(force+i)%4;
     var recruit=TaleWorlds.ObjectSystem.MBObjectManager.Instance.GetObject<CharacterObject>(prefix+(id=="grievous"?(rank%2==0?"knight":"padawan"):(rank==0?"apprentice":rank==3?"knight":"padawan")));
     if(recruit==null)break;
     if(roster.TotalManCount>=limit){
      var candidates=roster.GetTroopRoster().Where(t=>t.Character!=null&&!t.Character.IsHero&&t.Number>t.WoundedNumber&&t.Character.Level<=26&&!t.Character.StringId.StartsWith("sc_jedi_",StringComparison.Ordinal)&&!t.Character.StringId.StartsWith("sc_sith_",StringComparison.Ordinal)).OrderBy(t=>t.Character.Level).ToList();
      if(candidates.Count==0)break;
      roster.AddToCounts(candidates[0].Character,-1);
     }
     roster.AddToCounts(recruit,1);
    }
   }catch(Exception ex){Debug.Print("[SC Force Lords] "+ex.Message);}
  }
 }
 public static class AchievementNavPatch {
  public static void Install(){
   var method=AccessTools.Method(typeof(MapNavigationHandler),"OnCreateElements");
   var harmony=new Harmony("sc.galactic.achievements");
   try {
    var size=AccessTools.DeclaredMethod(typeof(SeparatistCrisis.Models.SCPartySizeLimitModel),"GetPartyMemberSizeLimit",new[]{typeof(PartyBase),typeof(bool),typeof(bool)});
    if(size!=null)harmony.Patch(size,postfix:new HarmonyMethod(typeof(AchievementNavPatch),nameof(AfterPartySize)));
   }catch(Exception ex){Debug.Print("[SC Achievements] Party capacity hook: "+ex.Message);}if(method!=null)harmony.Patch(method,postfix:new HarmonyMethod(typeof(AchievementNavPatch),nameof(AfterCreate)));try{var t=AccessTools.TypeByName("SeparatistCrisis.Force.ForceRuntime");var cast=t==null?null:AccessTools.Method(t,"Cast",new[]{typeof(Mission),typeof(Agent),typeof(int),typeof(float)});if(cast!=null)harmony.Patch(cast,postfix:new HarmonyMethod(typeof(AchievementNavPatch),nameof(AfterForceCast)));}catch(Exception ex){Debug.Print("[SC Achievements] Force hook: "+ex.Message);}
  }
  public static void AfterPartySize(PartyBase party,ref ExplainedNumber __result){
   try{
    if(party==null||MobileParty.MainParty==null||party.MobileParty!=MobileParty.MainParty)return;
    var bonus=GalacticAchievements.Current?.PartyCapacityBonus??0;
    if(bonus>0)__result.Add(bonus,new TextObject("Galactic Achievements"));
   }catch(Exception ex){Debug.Print("[SC Achievements] Party capacity: "+ex.Message);}
  }
  public static void AfterForceCast(Agent __1,int __result){try{if(__result>0&&__1==Agent.Main&&MobileParty.MainParty?.MapEvent!=null)GalacticAchievements.Current?.Add("forcehits",__result);}catch(Exception ex){Debug.Print("[SC Achievements] Force hit: "+ex.Message);}}
  public static void AfterCreate(MapNavigationHandler __instance,ref INavigationElement[] __result){
   if(__result==null||__result.Any(x=>x.StringId=="sc_achievements"))return;
   var list=__result.ToList();var i=list.FindIndex(x=>x.StringId=="kingdom");
   list.Insert(i<0?list.Count:i,new AchievementNavigation(__instance));__result=list.ToArray();
  }
 }
 public sealed class AchievementNavigation : MapNavigationElementBase {
  public AchievementNavigation(MapNavigationHandler h):base(h){}
  public override string StringId=>"sc_achievements";
  public override bool IsActive=>_game.GameStateManager.ActiveState is GalacticAchievementState;
  public override bool IsLockingNavigation=>false;
  public override bool HasAlert=>false;
  protected override NavigationPermissionItem GetPermission()=>new NavigationPermissionItem(!IsActive&&GalacticAchievements.Current!=null,null);
  protected override TextObject GetTooltip()=>new TextObject("Galactic Achievements");
  protected override TextObject GetAlertTooltip()=>TextObject.GetEmpty();
  public override void OpenView(){
   if(IsActive||GalacticAchievements.Current==null)return;
   var s=_game.GameStateManager.CreateState<GalacticAchievementState>();
   _game.GameStateManager.PushState(s,0);
  }
  public override void OpenView(params object[] parameters)=>OpenView();
  public override void GoToLink(){}
 }
 public sealed class GalacticAchievementState:GameState{}
 [GameStateScreen(typeof(GalacticAchievementState))]
 public sealed class GalacticAchievementScreen:ScreenBase,IGameStateListener{
  private GauntletLayer layer;private GalacticAchievementVM vm;
  public GalacticAchievementScreen(GalacticAchievementState s){}
  protected override void OnInitialize(){
   base.OnInitialize();
   vm=new GalacticAchievementVM(GalacticAchievements.Current,()=>Game.Current.GameStateManager.PopState());
   layer=new GauntletLayer("GalacticAchievements",100,false);
   layer.IsFocusLayer=true;layer.LoadMovie("GalacticAchievements",vm);AddLayer(layer);layer.InputRestrictions.SetInputRestrictions(true,InputUsageMask.All);
  }
  protected override void OnFrameTick(float dt){base.OnFrameTick(dt);if(layer!=null&&layer.Input.IsKeyPressed(TaleWorlds.InputSystem.InputKey.Escape))Game.Current.GameStateManager.PopState();}
  protected override void OnFinalize(){
   if(layer!=null){layer.InputRestrictions.ResetInputRestrictions();RemoveLayer(layer);layer=null;}
   vm?.OnFinalize();vm=null;base.OnFinalize();
  }
  void IGameStateListener.OnActivate(){}
  void IGameStateListener.OnDeactivate(){}
  void IGameStateListener.OnInitialize(){}
  void IGameStateListener.OnFinalize(){}
 }
 public sealed class GalacticAchievementVM:ViewModel{
  private readonly GalacticAchievements behavior;private readonly Action close;
  public GalacticAchievementVM(GalacticAchievements b,Action c){behavior=b;close=c;b?.Snapshot();Refresh();}
  [DataSourceProperty] public string TitleText=>"GALACTIC ACHIEVEMENTS";
  [DataSourceProperty] public string Summary=>behavior==null?"Unavailable":behavior.Definitions.Count(behavior.Unlocked)+" / "+behavior.Definitions.Count(a=>a.Metric!="secret_clicks"||behavior.Unlocked(a))+" unlocked";
  [DataSourceProperty] public MBBindingList<GalacticAchievementRowVM> Rows{get;}=new MBBindingList<GalacticAchievementRowVM>();
  [DataSourceProperty] public bool SecretClickEnabled=>behavior!=null&&behavior.SecretClickAvailable;
  [DataSourceProperty] public float SecretClickTop=>Math.Min(600f,Rows.Count*128f);
  [DataSourceProperty] public float SecretClickHeight=>630f-SecretClickTop;
  public void ExecuteSecretClick(){if(!SecretClickEnabled)return;behavior.SecretClick();Refresh();}
  public void Refresh(){
   Rows.Clear();if(behavior==null)return;
   foreach(var a in behavior.Definitions.Where(behavior.Unlocked))Rows.Add(new GalacticAchievementRowVM(behavior,a,Refresh));
   OnPropertyChanged(nameof(Summary));OnPropertyChanged(nameof(SecretClickEnabled));OnPropertyChanged(nameof(SecretClickTop));OnPropertyChanged(nameof(SecretClickHeight));
  }
  public void ExecuteClose()=>close();
 }
 public sealed class GalacticAchievementRowVM:ViewModel{
  private readonly GalacticAchievements b;private readonly GalacticAchievement a;private readonly Action refresh;
  public GalacticAchievementRowVM(GalacticAchievements behavior,GalacticAchievement def,Action r){b=behavior;a=def;refresh=r;}
  private bool Concealed=>a.Hidden&&!b.Unlocked(a);
  [DataSourceProperty] public string Name=>Concealed?"Hidden achievement":a.Name;
  [DataSourceProperty] public string Description=>Concealed?"Discover this milestone through gameplay.":a.Description;
  [DataSourceProperty] public string Category=>Concealed?"SECRET":a.Category.ToUpperInvariant()+"  /  "+a.Tier.ToUpperInvariant();
  [DataSourceProperty] public string Progress=>Concealed?"?":Math.Min(a.Target,b.Value(a.Metric))+" / "+a.Target;
  [DataSourceProperty] public float ProgressWidth=>Concealed?0:300f*Math.Min(1f,(float)b.Value(a.Metric)/a.Target);
  [DataSourceProperty] public string Reward=>Concealed?"Unknown reward":(a.Credits==0&&a.Renown==0&&HasBonus?"":(b.Claimed(a)?"Claimed: ":"Reward: ")+a.BasicRewardText);
  [DataSourceProperty] public bool HasBonus=>!Concealed&&!string.IsNullOrEmpty(a.BonusText);
  [DataSourceProperty] public string Bonus=>HasBonus?(b.Claimed(a)?"Permanent: ":"Bonus: ")+a.BonusText:"";
  [DataSourceProperty] public string Status=>b.Claimed(a)?"CLAIMED":b.Unlocked(a)?"UNLOCKED":"LOCKED";
  [DataSourceProperty] public bool CanClaim=>b.Unlocked(a)&&!b.Claimed(a);
  public void ExecuteClaim(){if(b.Claim(a)){OnPropertyChanged(nameof(Status));OnPropertyChanged(nameof(CanClaim));OnPropertyChanged(nameof(Reward));OnPropertyChanged(nameof(Bonus));}}
 }
}



