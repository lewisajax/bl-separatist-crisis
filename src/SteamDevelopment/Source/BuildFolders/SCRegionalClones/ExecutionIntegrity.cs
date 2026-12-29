using System;
using System.Linq;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;

namespace SCRegionalClones {
 internal static class ExecutionIntegrity {
  internal static void Install() {
   var h=new Harmony("sc.execution.feud.integrity");
   h.Patch(AccessTools.Method(typeof(ExecutionCampaignBehavior),"OnPlayerExecutedHero",new[]{typeof(Hero)}),prefix:new HarmonyMethod(typeof(ExecutionIntegrity),nameof(AllowPoliticalFeud)));
   h.Patch(AccessTools.Method(typeof(ChangeRelationAction),"ApplyInternalBySet"),prefix:new HarmonyMethod(typeof(ExecutionIntegrity),nameof(ValidSetRelation)));
  }
  // Bandit warrants do not start political blood feuds. Keep normal clan executions native.
  public static bool AllowPoliticalFeud(Hero __0) {
   var clan=__0?.Clan;
   return clan!=null && !clan.IsBanditFaction && !clan.IsEliminated && clan.Leader!=null && Clan.PlayerClan?.Leader!=null;
  }
  public static bool ValidSetRelation(Hero __0,Hero __1) {
   if(__0==null || __1==null)return false;
   var model=Campaign.Current?.Models?.DiplomacyModel;
   if(model==null)return false;
   model.GetHeroesForEffectiveRelation(__0,__1,out var a,out var b);
   return a!=null && b!=null;
  }
  // The existing board is capture-alive; death closes the warrant without issuing payment.
  internal static void CloseDeadBounties(Hero victim=null) {
   var board=Campaign.Current?.GetCampaignBehavior<BountyHunterBehavior>();
   if(board==null)return;
   var fail=AccessTools.Method(typeof(BountyHunterBehavior),"FailLostCapturedBounty",new[]{typeof(BountyTarget)});
   foreach(var b in board.GetCapturedAwaitingTurnIn().ToList()) {
    if(b.TargetHero!=null && (victim!=null?b.TargetHero==victim:b.TargetHero.IsDead))
     fail.Invoke(board,new object[]{b});
   }
   foreach(var b in board.GetActiveBounties().ToList()) {
    if(b==null||b.IsPlayerBounty||b.TargetHero==null||b.TargetHero==Hero.MainHero)continue;
    if(victim!=null?b.TargetHero!=victim:!b.TargetHero.IsDead)continue;
    board.MarkKilled(b);
    b.AssociatedQuest?.CompleteBountyQuest(false);
   }
  }
 }
}