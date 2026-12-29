using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SCBountyScore;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;
namespace SCAIBountyBoard {
 internal static class BountyRepair {
  static readonly Type BT=typeof(BountyHunterBehavior);
  static List<BountyTarget> Entries(BountyHunterBehavior b)=>Board.ListField.GetValue(b) as List<BountyTarget>;
  static BountyHunterBehavior BoardNow=>Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
  static bool Open(BountyTarget b)=>b!=null&&!b.IsPlayerBounty&&(b.Status==BountyStatus.Active||b.Status==BountyStatus.Captured);
  static string Name(Hero h)=>h?.Name?.ToString()??"";
  static MobileParty Party(BountyTarget b)=>MobileParty.All.FirstOrDefault(p=>p.StringId==b.GangPartyId);
  static bool Installed;
  internal static void Install(){
   if(Installed)return;
   var h=new Harmony("sc.v16.bounty.integrity");
   try{
    Patch(h,BT,"ResolveDefinition",nameof(Unique),null);
    Patch(h,BT,"ResolveHideoutBossBountyAt",nameof(ChooseHideout),null);
    Patch(h,BT,"OnHideoutDeactivated",nameof(NoFreeCapture),null);
    Patch(h,BT,"ResolveHideoutBountyOutcome",nameof(PlayerRaidOnly),null);
    Patch(h,BT,"OnHourlyTick",nameof(Repair),null);
    Patch(h,BT,"ResolvePatrolParty",null,nameof(Repair));
    Patch(h,BT,"EnsurePatrolPartyFed",nameof(FeedPatrol),null);
    Patch(h,BT,"EnsureBountyQuestCreated",null,nameof(CleanQuestMarker));
    Patch(h,typeof(BountyQuest),"TrackBountyLocation",nameof(TrackQuest),null);
    Patch(h,typeof(ScoreBehavior),"Spawn",null,nameof(HunterSpawn));
    Patch(h,typeof(ScoreBehavior),"Tick",nameof(HunterTick),null);
    Installed=true;
   }catch(Exception e){h.UnpatchAll(h.Id);Debug.Print("[SC Bounty] Integrity patch failed: "+e.Message);}
  }
  static void Patch(Harmony h,Type t,string method,string pre,string post){
   var m=AccessTools.Method(t,method);if(m==null)throw new MissingMethodException(t.FullName,method);
   h.Patch(m,prefix:pre==null?null:new HarmonyMethod(typeof(BountyRepair),pre),postfix:post==null?null:new HarmonyMethod(typeof(BountyRepair),post));
  }
  public static bool Unique(BountyHunterBehavior __instance,BountyDefinition definition){
   if(definition==null)return false;
   var name=definition.Template?.NameText;
   return !Entries(__instance).Any(b=>Open(b)&&((!string.IsNullOrEmpty(name)&&Name(b.TargetHero).Equals(name,StringComparison.OrdinalIgnoreCase))||(!string.IsNullOrEmpty(definition.ExistingLordId)&&b.TargetHero?.StringId==definition.ExistingLordId)));
  }
  static bool Ready(Hideout h)=>h?.Settlement!=null&&h.IsInfested&&h.Settlement.Parties.Any(p=>p.IsBandit&&p.MemberRoster.TotalManCount>0);
  public static bool ChooseHideout(BountyHunterBehavior __instance,BountyDefinition definition,ref CampaignVec2 referencePosition){
   if(!Unique(__instance,definition))return false;
   var pos=referencePosition;
   var used=new HashSet<string>(Entries(__instance).Where(b=>Open(b)&&b.IsHideoutBounty).Select(b=>b.TargetSettlementId));
   var h=Hideout.All.Where(x=>Ready(x)&&!used.Contains(x.Settlement.StringId)).OrderBy(x=>x.Settlement.Position.Distance(pos)).FirstOrDefault();
   if(h==null)return false;
   referencePosition=h.Settlement.Position;return true;
  }
  public static bool NoFreeCapture()=>false;
  public static bool PlayerRaidOnly(MapEvent mapEvent)=>mapEvent!=null&&mapEvent.IsHideoutBattle&&mapEvent.IsPlayerMapEvent;
  public static bool TrackQuest(BountyQuest __instance){
   var b=AccessTools.Field(typeof(BountyQuest),"_bounty").GetValue(__instance) as BountyTarget;
   return b==null||!b.IsHideoutBounty;
  }
  public static void CleanQuestMarker(BountyTarget bounty){
   if(bounty?.IsHideoutBounty!=true||bounty.AssociatedQuest?.IsOngoing!=true)return;
   var st=Settlement.All.FirstOrDefault(s=>s.StringId==bounty.TargetSettlementId);
   if(st!=null&&bounty.AssociatedQuest.IsTracked(st))bounty.AssociatedQuest.RemoveTrackedObject(st);
  }
  static void Feed(MobileParty p){
   if(p==null||!p.IsActive||p.Food>=Math.Max(20,p.MemberRoster.TotalManCount/2f))return;
   var food=MBObjectManager.Instance.GetObject<ItemObject>("grain");
   if(food==null||!food.IsFood)food=MBObjectManager.Instance.GetObjectTypeList<ItemObject>().FirstOrDefault(i=>i.IsFood&&!i.NotMerchandise)??MBObjectManager.Instance.GetObjectTypeList<ItemObject>().FirstOrDefault(i=>i.IsFood);
   if(food!=null)p.ItemRoster.AddToCounts(food,Math.Max(30,p.MemberRoster.TotalManCount));
  }
  public static bool FeedPatrol(MobileParty party){Feed(party);return false;}
  public static void HunterSpawn(MobileParty __result){Feed(__result);}
  public static void HunterTick(ScoreBehavior __instance){
   var ids=AccessTools.Field(typeof(ScoreBehavior),"HunterIds").GetValue(__instance) as List<string>;
   if(ids==null)return;
   foreach(var p in MobileParty.All.Where(p=>ids.Contains(p.StringId)))Feed(p);
  }
  static bool errorReported;
  public static void Repair(BountyHunterBehavior __instance){try{RepairCore(__instance);}catch(Exception e){if(!errorReported){errorReported=true;Debug.Print("[SC Bounty] Repair error: "+e.Message);}}}
  static void RepairCore(BountyHunterBehavior __instance){
   var list=Entries(__instance);
   if(list==null)return;
   foreach(var group in list.Where(b=>Open(b)&&!string.IsNullOrEmpty(Name(b.TargetHero))&&(b.IsPatrolBounty||b.IsTavernBounty||b.IsHideoutBounty||b.IsInSettlementBounty||b.IsAlleyBounty)).GroupBy(b=>Name(b.TargetHero),StringComparer.OrdinalIgnoreCase).Where(g=>g.Count()>1).ToList()){
    var keeper=group.OrderByDescending(b=>b.Status==BountyStatus.Captured).ThenByDescending(b=>b.AssociatedQuest?.IsOngoing==true).ThenByDescending(b=>b.IsTracked).First();
    foreach(var b in group.Where(b=>b!=keeper&&b.Status==BountyStatus.Active).ToList()){
     var p=Party(b);if(p?.MapEvent!=null||b.TargetHero?.IsPrisoner==true)continue;
     b.Status=BountyStatus.Expired;
     if(b.IsTracked)__instance.UntrackBounty(b);
     if(b.AssociatedQuest?.IsOngoing==true)b.AssociatedQuest.CompleteBountyQuest(false);
     if(b.IsPatrolBounty&&p!=null&&p.LeaderHero==b.TargetHero&&p!=Party(keeper)&&p.IsActive)DestroyPartyAction.Apply(null,p);
    }
   }
   foreach(var b in list.Where(b=>Open(b)&&b.Status==BountyStatus.Active).ToList()){
    if(b.IsHideoutBounty){
     CleanQuestMarker(b);
     var old=Hideout.All.FirstOrDefault(x=>x.Settlement.StringId==b.TargetSettlementId);
     if(old!=null&&!Ready(old)&&MobileParty.MainParty?.MapEvent==null&&MobileParty.MainParty?.CurrentSettlement!=old.Settlement){
      var used=new HashSet<string>(list.Where(x=>x!=b&&Open(x)&&x.IsHideoutBounty).Select(x=>x.TargetSettlementId));
      var next=Hideout.All.Where(x=>Ready(x)&&!used.Contains(x.Settlement.StringId)).OrderBy(x=>x.Settlement.Position.Distance(old.Settlement.Position)).FirstOrDefault();
      if(next!=null){b.TargetSettlementId=next.Settlement.StringId;next.Settlement.IsVisible=true;}
     }
    }
    if(b.IsPatrolBounty){
     var p=Party(b);if(p==null||!p.IsActive||p.MapEvent!=null||p.LeaderHero!=b.TargetHero)continue;
     Feed(p);
     if(p.ActualClan!=null&&!p.ActualClan.IsBanditFaction&&Name(b.TargetHero).Equals("Tor Vizsla's Enforcer",StringComparison.OrdinalIgnoreCase)){
      var clan=Clan.BanditFactions.FirstOrDefault(c=>c.Culture==p.ActualClan.Culture)??Clan.BanditFactions.FirstOrDefault();
      if(clan!=null){b.TargetHero.Clan=clan;p.ActualClan=clan;}
     }
    }
   }
  }
 }
}
