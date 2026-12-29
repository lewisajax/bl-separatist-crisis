using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SCRegionalClones {
 public sealed class BountyEncounterBehavior : CampaignBehaviorBase {
  string pending="";
  public override void SyncData(IDataStore d){}
  public override void RegisterEvents(){
   CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,Start);
   CampaignEvents.TickEvent.AddNonSerializedListener(this,Tick); CampaignEvents.HeroKilledEvent.AddNonSerializedListener(this,OnWarrantTargetKilled); CampaignEvents.DailyTickEvent.AddNonSerializedListener(this,ReconcileDeadWarrants); CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this,HunterSupplyIntegrity.Reconcile);
  }
  void OnWarrantTargetKilled(Hero victim,Hero killer,KillCharacterAction.KillCharacterActionDetail detail,bool showNotification){ExecutionIntegrity.CloseDeadBounties(victim);}    void ReconcileDeadWarrants(){ExecutionIntegrity.CloseDeadBounties();}    static BountyTarget ConversationTarget(){
   var target=BountyAndServiceFix.Accepted(Hero.OneToOneConversationHero);
   if(target==null)return null;
   var party=MobileParty.All.FirstOrDefault(p=>p.StringId==target.GangPartyId);
   if(party==null||!party.IsActive||party.MapEvent!=null)return null;
   return (PlayerEncounter.EncounteredMobileParty==party||MobileParty.ConversationParty==party)?target:null;
  }
  void Start(CampaignGameStarter c){
   c.AddDialogLine("sc_bounty_warrant_start","start","sc_bounty_warrant_options","So, someone sent a bounty hunter after me. I will not go quietly.",()=>ConversationTarget()!=null,null,250);
   c.AddPlayerLine("sc_bounty_warrant_attack","sc_bounty_warrant_options","close_window","You're wanted. Prepare to be taken into custody.",()=>ConversationTarget()!=null,Queue,250);
   c.AddPlayerLine("sc_bounty_warrant_leave","sc_bounty_warrant_options","close_window","I'll return for you.",null,null,100);
   c.AddPlayerLine("sc_bounty_warrant_fallback","hero_main_options","close_window","I'm here to collect your bounty. Surrender or fight.",()=>ConversationTarget()!=null,Queue,250);
  }
  void Queue(){var b=ConversationTarget();if(b!=null)pending=b.TrackerId;}
  void Tick(float dt){
   if(string.IsNullOrEmpty(pending)||!(Game.Current?.GameStateManager?.ActiveState is MapState m)||m.MapConversationActive)return;
   string id=pending;pending="";
   var b=BountyAndServiceFix.Bounties?.FindBountyByTrackerId(id);
   if(b==null||BountyAndServiceFix.Accepted(b.TargetHero)!=b||Hero.MainHero.IsPrisoner||Hero.MainHero.IsWounded)return;
   var p=MobileParty.All.FirstOrDefault(x=>x.StringId==b.GangPartyId);
   var main=MobileParty.MainParty;
   if(p==null||!p.IsActive||p.MapEvent!=null||main?.MapEvent!=null||main.CurrentSettlement!=null||p.CurrentSettlement!=null)return;
   if(PlayerEncounter.EncounteredMobileParty!=p&&main.GetPosition2D.Distance(p.GetPosition2D)>3f)return;
   // A field battle against the identified bounty party, not a declaration of war or village raid.
   PlayerEncounter.RestartPlayerEncounter(p.Party,main.Party,true,false);
   var battle=PlayerEncounter.StartBattle();
   if(battle!=null&&battle.IsPlayerMapEvent)GameMenu.ActivateGameMenu("encounter");
  }
 }
 internal static class BountyAndServiceFix {
  internal static BountyHunterBehavior Bounties=>Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
  static CampaignLifeBehavior Service=>Campaign.Current?.GetCampaignBehavior<CampaignLifeBehavior>();
  static bool Spawned(BountyTarget b)=>b!=null&&!b.IsPlayerBounty&&!string.IsNullOrEmpty(b.GangPartyId)&&!b.IsHideoutBounty&&!b.IsAlleyBounty&&!b.IsInSettlementBounty&&!b.IsTavernBounty;
  internal static BountyTarget Accepted(Hero h)=>h==null?null:Bounties?.GetActiveBounties().FirstOrDefault(b=>Spawned(b)&&b.TargetHero==h&&b.AssociatedQuest!=null&&!b.IsExpired);
  static BountyTarget AcceptedParty(PartyBase p)=>p?.MobileParty==null?null:Bounties?.GetActiveBounties().FirstOrDefault(b=>Spawned(b)&&b.GangPartyId==p.MobileParty.StringId&&b.AssociatedQuest!=null&&!b.IsExpired);
  internal static void Install(){
   HunterSupplyIntegrity.Install(); var h=new Harmony("sc.bounty.service.capture.20261226");
   Patch(h,typeof(BeHostileAction),"ApplyEncounterHostileAction",nameof(NoFactionWar));
   Patch(h,typeof(Helpers.MenuHelper),"CheckEnemyAttackableHonorably",nameof(AllowWarrant));
   Patch(h,typeof(BountyHunterBehavior),"ProcessGangBountyOutcome",nameof(GangOutcome));
   Patch(h,typeof(BountyHunterBehavior),"HandleBountyTargetCapturedInBattle",nameof(CaptureDialogue));
   Patch(h,typeof(PlayerEncounter),"DoLootInventory",nameof(LimitedLoot));
   Patch(h,typeof(PlayerEncounter),"DoLootMembersAndPrisonersOfParty",nameof(NoRegularRecruitLoot));
  }
  static void Patch(Harmony h,Type t,string target,string prefix){
   var method=AccessTools.Method(t,target);
   if(method!=null)h.Patch(method,prefix:new HarmonyMethod(typeof(BountyAndServiceFix),prefix));
  }
  static bool IsWarrantBattle(PartyBase target){
   var e=MapEvent.PlayerMapEvent;
   return e!=null&&e.IsFieldBattle&&AcceptedParty(target)!=null&&e.InvolvedParties.Contains(target)&&target.Side==PartyBase.MainParty.OpponentSide;
  }
  public static bool NoFactionWar(PartyBase attackerParty,PartyBase defenderParty)=>attackerParty!=PartyBase.MainParty||(!IsWarrantBattle(defenderParty)&&Service?.IsServiceBattle(PlayerEncounter.Battle)!=true);
  public static bool AllowWarrant()=>!IsWarrantBattle(PlayerEncounter.EncounteredParty)&&Service?.IsServiceBattle(PlayerEncounter.Battle)!=true;
  static bool PlayerWon(MapEvent e)=>e!=null&&e.WinningSide!=BattleSideEnum.None&&e.PartiesOnSide(e.WinningSide).Any(p=>p.Party==PartyBase.MainParty);
  static bool Capture(BountyHunterBehavior behavior,BountyTarget b){
   var hero=b.TargetHero;
   if(hero==null||hero==Hero.MainHero||hero.IsDead||hero.PartyBelongedTo==MobileParty.MainParty)return false;
   var prison=MobileParty.MainParty.PrisonRoster;
   if(prison.GetTroopCount(hero.CharacterObject)<=0){
    if(hero.IsPrisoner)return false; // never steal a captive from another party
    TakePrisonerAction.Apply(PartyBase.MainParty,hero);
   }
   if(!hero.IsPrisoner||prison.GetTroopCount(hero.CharacterObject)<=0)return false;
   if(b.Status!=BountyStatus.Captured){
    b.Status=BountyStatus.Captured;
    behavior.UntrackBounty(b);
    b.AssociatedQuest?.NotifyBountyCaptured();
    InformationManager.DisplayMessage(new InformationMessage("Bounty captured: "+hero.Name+". Return to the bounty board."));
   }
   return true;
  }
  public static bool GangOutcome(BountyHunterBehavior __instance,MapEvent mapEvent){
   if(!PlayerWon(mapEvent)||mapEvent.DefeatedSide==BattleSideEnum.None)return false;
   var defeated=new HashSet<string>(mapEvent.PartiesOnSide(mapEvent.DefeatedSide).Select(x=>x.Party?.MobileParty?.StringId).Where(x=>!string.IsNullOrEmpty(x)));
   foreach(var b in __instance.GetActiveBounties().Where(x=>Spawned(x)&&defeated.Contains(x.GangPartyId)).ToList()){
    try{Capture(__instance,b);}catch(Exception){/* leave active, never mark a failed capture as complete */}
   }
   return false;
  }
  public static bool CaptureDialogue(BountyHunterBehavior __instance,Hero hero){
   var b=Accepted(hero);var e=MapEvent.PlayerMapEvent;
   if(b==null||!PlayerWon(e)||e.DefeatedSide==BattleSideEnum.None||!e.PartiesOnSide(e.DefeatedSide).Any(x=>x.Party?.MobileParty?.StringId==b.GangPartyId))return true;
   try{if(Capture(__instance,b))return false;}catch(Exception){}
   return true;
  }
  public static void LimitedLoot(PlayerEncounter __instance){
   if(Service?.IsServiceBattle(PlayerEncounter.Battle)!=true)return;
   var roster=__instance.RosterToReceiveLootItems;
   // Cap actual native loot, not the player's own inventory.
   var rows=Enumerable.Range(0,roster.Count).Select(i=>roster.GetElementCopyAtIndex(i)).OrderBy(x=>x.EquipmentElement.Item?.Value??int.MaxValue).ToList();
   int remaining=3;
   foreach(var r in rows){int allowed=Math.Min(remaining,r.Amount);remaining-=allowed;if(r.Amount>allowed)roster.AddToCounts(r.EquipmentElement,allowed-r.Amount);}
   if(roster.Count==0){
    var evt=PlayerEncounter.Battle;
    if(PlayerWon(evt)&&evt.DefeatedSide!=BattleSideEnum.None){
     var casualties=evt.PartiesOnSide(evt.DefeatedSide).SelectMany(p=>p.DiedInBattle.GetTroopRoster().Concat(p.WoundedInBattle.GetTroopRoster())).Where(x=>x.Character!=null&&!x.Character.IsHero&&x.Number>0).ToList();
     foreach(var c in casualties.Take(5)){
      var loot=Campaign.Current.Models.BattleRewardModel.GetLootedItemFromTroop(c.Character,350f);
      if(loot.Item!=null&&loot.Item.Value<=700){roster.AddToCounts(loot,1);break;}
     }
    }
   }
  }
  public static void NoRegularRecruitLoot(PlayerEncounter __instance){
   if(Service?.HasServiceContract!=true)return;
   var r=__instance.RosterToReceiveLootMembers;
   foreach(var e in r.GetTroopRoster().Where(x=>x.Character!=null&&!x.Character.IsHero&&x.Number>0).ToList())
    r.AddToCounts(e.Character,-e.Number,false,-e.WoundedNumber,-e.Xp);
  }
 }
}
