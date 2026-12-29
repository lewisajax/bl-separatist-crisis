using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SCBountyScore;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCAIBountyBoard {
 public sealed class Entry : MBSubModuleBase {
  protected override void OnSubModuleLoad(){
   base.OnSubModuleLoad();
   var h=new Harmony("sc.ai.wanted.board");
   try{
    Board.ListField=AccessTools.Field(typeof(BountyHunterBehavior),"_activeBounties");
    var set=AccessTools.Method(typeof(ScoreBehavior),"SetScore",new[]{typeof(Hero),typeof(int)});
    var turn=AccessTools.Method(typeof(BountyHunterBehavior),"TurnInBounty",new[]{typeof(BountyTarget)});
    var active=AccessTools.Method(typeof(BountyHunterBehavior),"GetActiveBounties");
    if(Board.ListField==null||set==null||turn==null||active==null)throw new MissingMethodException("AI bounty integration targets");
    h.Patch(set,postfix:new HarmonyMethod(typeof(Board),nameof(Board.ScoreChanged)));
    h.Patch(turn,prefix:new HarmonyMethod(typeof(Board),nameof(Board.BeforeTurnIn)),postfix:new HarmonyMethod(typeof(Board),nameof(Board.TurnedIn)));
    h.Patch(active,prefix:new HarmonyMethod(typeof(Board),nameof(Board.Refresh)));
    BountyRepair.Install();
    Debug.Print("[SC AI Bounty] Live AI score board hooks installed.");
   }catch(Exception ex){h.UnpatchAll(h.Id);Debug.Print("[SC AI Bounty] Installation rolled back: "+ex);}
  }
  protected override void OnGameStart(Game game,IGameStarter starter){
   base.OnGameStart(game,starter);
   var s=starter as CampaignGameStarter;if(s!=null)s.AddBehavior(new Board());
  }
 }
 public sealed class Board : CampaignBehaviorBase {
  internal static FieldInfo ListField;
  const string Tag="sc_ai_wanted_";
  List<string> collected=new List<string>();
  double lastRefresh=-1000000;
  bool syncing;
  bool loggedError; bool rewardV2;
  public override void SyncData(IDataStore store){
   store.SyncData("sc_ai_wanted_claimed_v1",ref collected); store.SyncData("sc_ai_wanted_reward_v2",ref rewardV2);
   if(collected==null)collected=new List<string>();
  }
  public override void RegisterEvents(){
   CampaignEvents.DailyTickEvent.AddNonSerializedListener(this,Daily);
  }
  static Board Current=>Campaign.Current?.GetCampaignBehavior<Board>();
  static ScoreBehavior Scores=>Campaign.Current?.GetCampaignBehavior<ScoreBehavior>();
  static BountyHunterBehavior NativeBoard=>Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
  static List<BountyTarget> List(BountyHunterBehavior board)=>ListField?.GetValue(board) as List<BountyTarget>;
  static bool Ours(BountyTarget x)=>x!=null&&!string.IsNullOrEmpty(x.TrackerId)&&x.TrackerId.StartsWith(Tag,StringComparison.Ordinal);
  static int Tier(int score)=>score>=1000?2:score>=500?1:0;
  static int Reward(int tier)=>tier==2?12000:6000;
  static bool Eligible(Hero h)=>h!=null&&h.IsAlive&&h.Age>=18f&&h!=Hero.MainHero&&h.Clan!=Clan.PlayerClan&&!h.IsPrisoner&&h.PartyBelongedTo!=null&&h.PartyBelongedTo.IsActive&&h.PartyBelongedTo.LeaderHero==h;
  int CollectedTier(Hero h){
   if(h==null)return 0;
   string key=h.StringId+"|";
   return collected.Contains(key+"2")?2:collected.Contains(key+"1")?1:0;
  }
  void ResetClaim(Hero h){
   string key=h.StringId+"|";collected.RemoveAll(x=>x!=null&&x.StartsWith(key,StringComparison.Ordinal));
  }
  void RecordClaim(Hero h,int tier){
   if(h==null||tier<=0)return;
   int best=Math.Max(tier,CollectedTier(h));
   ResetClaim(h);collected.Add(h.StringId+"|"+best);
  }
  void Daily(){Reconcile(NativeBoard,true);}
  public static void Refresh(BountyHunterBehavior __instance){Current?.Reconcile(__instance,false);}
  public static void ScoreChanged(Hero hero,int value){
   var self=Current;
   if(self==null||hero==null||hero==Hero.MainHero||self.syncing)return;
   try{var board=NativeBoard;if(board!=null){self.MigrateRewards(board);self.Update(board,hero,value);}}
   catch(Exception ex){self.Error(ex);}
  }
  public static void BeforeTurnIn(BountyHunterBehavior __instance){
   var self=Current;if(self==null)return;
   try{self.MigrateRewards(__instance);}catch(Exception ex){self.Error(ex);}
  }
  void MigrateRewards(BountyHunterBehavior board){
   if(rewardV2)return;
   var list=List(board);if(list==null)return;
   foreach(var b in list){
    if(Ours(b)&&(b.Status==BountyStatus.Active||b.Status==BountyStatus.Captured)){
     if(b.BountyValue==3000)b.BountyValue=6000;
     else if(b.BountyValue==6000)b.BountyValue=12000;
    }
   }
   rewardV2=true;
  }
  public static void TurnedIn(BountyHunterBehavior __instance,BountyTarget bounty){
   var self=Current;if(self==null||!Ours(bounty)||bounty.TargetHero==null)return;
   try{
    var list=List(__instance);
    if(list!=null&&!list.Contains(bounty)){
     self.RecordClaim(bounty.TargetHero,bounty.BountyValue>=12000?2:1);
    }
   }catch(Exception ex){self.Error(ex);}
  }
  void Error(Exception ex){if(!loggedError){loggedError=true;Debug.Print("[SC AI Bounty] Sync failure: "+ex);}}
  void Reconcile(BountyHunterBehavior board,bool force){
   if(board==null||Scores==null||syncing)return;
   double now=CampaignTime.Now.ToHours;
   if(!force&&now>=lastRefresh&&now-lastRefresh<1)return;
   lastRefresh=now;
   syncing=true;
   try{
    var list=List(board);if(list==null)return;
    MigrateRewards(board);
    foreach(var b in list.ToArray()){
     if(!Ours(b)||(b.Status!=BountyStatus.Active&&b.Status!=BountyStatus.Captured))continue;
     var h=b.TargetHero;
     if(h==null||!h.IsAlive||h.Clan==Clan.PlayerClan){Expire(board,b);continue;}
     if(b.Status==BountyStatus.Captured){ if(MobileParty.MainParty!=null&&MobileParty.MainParty.PrisonRoster.GetTroopCount(h.CharacterObject)>0)continue; Expire(board,b); continue; }
     int score=Scores.GetScore(h);
     if(Tier(score)==0){ResetClaim(h);Expire(board,b);}
    }
    foreach(var hero in Hero.AllAliveHeroes.ToList()){
     if(hero==null||hero==Hero.MainHero)continue;
     int score=Scores.GetScore(hero);
     if(Tier(score)>0||CollectedTier(hero)>0)Update(board,hero,score);
    }
   }catch(Exception ex){Error(ex);}finally{syncing=false;}
  }
  void Expire(BountyHunterBehavior board,BountyTarget bounty){
   bounty.Status=BountyStatus.Expired;
   if(bounty.IsTracked)board.UntrackBounty(bounty);
   bounty.AssociatedQuest?.CompleteBountyQuest(false);
  }
  void Update(BountyHunterBehavior board,Hero hero,int score){
   var list=List(board);if(list==null)return;
   int tier=Tier(score);
   var open=list.FirstOrDefault(b=>b!=null&&b.TargetHero==hero&&!b.IsPlayerBounty&&(b.Status==BountyStatus.Active||b.Status==BountyStatus.Captured));
   if(tier==0){
    ResetClaim(hero);
    if(Ours(open)&&open.Status==BountyStatus.Active)Expire(board,open);
    return;
   }
   if(open!=null){
    if(Ours(open)&&open.Status==BountyStatus.Active){
     open.BountyValue=Reward(tier);
     open.Description=Describe(score);
     if(open.IsExpired){Expire(board,open);return;}
    }
    return;
   }
   if(tier<=CollectedTier(hero)||!Eligible(hero))return;
   int guards=Math.Max(0,hero.PartyBelongedTo.MemberRoster.TotalManCount-1);
   var target=new BountyTarget(hero,Reward(tier),guards,30,false){
    TrackerId=Tag+Guid.NewGuid().ToString("N"),
    Description=Describe(score),
    FactionId=null,
    TargetFactionId=hero.MapFaction?.StringId
   };
   hero.IsKnownToPlayer=true;
   list.Add(target);
   Debug.Print("[SC AI Bounty] Posted "+hero.StringId+" at "+score+" for "+target.BountyValue+" credits; no party spawned.");
  }
  static string Describe(int score)=>"Galactic wanted notice. This commander has accumulated a bounty score of "+score+"/1000. Locate their existing party, defeat it and bring the commander in alive.";
 }
}