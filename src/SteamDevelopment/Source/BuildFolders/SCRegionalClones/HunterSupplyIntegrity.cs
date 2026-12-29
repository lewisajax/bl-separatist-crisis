using System;
using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SCRegionalClones {
 internal static class HunterSupplyIntegrity {
  internal static void Install() {
   var h=new Harmony("sc.bounty.hunter.readiness");
   h.Patch(AccessTools.Method(typeof(EncounterManager),"StartPartyEncounter",new[]{typeof(PartyBase),typeof(PartyBase)}),
       prefix:new HarmonyMethod(typeof(HunterSupplyIntegrity),nameof(ReadyToInitiate)));
  }
  static bool CustomQuestParty(MobileParty p) => p!=null && p.IsActive && p!=MobileParty.MainParty &&
     p.IsCurrentlyUsedByAQuest && p.PartyComponent is CustomPartyComponent;
  static bool Legacy(MobileParty p) {
   if(!CustomQuestParty(p))return false;
   var name=p.Name?.ToString();
   return name!=null && name.StartsWith("Bounty Hunters (",StringComparison.Ordinal) &&
       name.EndsWith(" Contract)",StringComparison.Ordinal);
  }
  static bool CurrentHunter(MobileParty p) {
   if(!CustomQuestParty(p))return false;
   var name=p.Name?.ToString();
   return name=="Mandalorian Bounty Hunters" || (name!=null && name.StartsWith("Mandalorian Elite Hunters ",StringComparison.Ordinal));
  }
  static void Feed(MobileParty p) {
   if(p==null || p.MapEvent!=null || p.MemberRoster.TotalManCount<=0)return;
   float daily=Math.Max(0f,-p.FoodChange);
   float reserve=Math.Max(25f,Math.Max(p.MemberRoster.TotalManCount, daily*3f));
   if(p.Food>=reserve*.5f)return;
   var food=MBObjectManager.Instance.GetObject<ItemObject>("sc_bandit_dry_rations");
   if(food==null || !food.IsFood)food=MBObjectManager.Instance.GetObject<ItemObject>("grain");
   if(food==null || !food.IsFood)food=MBObjectManager.Instance.GetObjectTypeList<ItemObject>().FirstOrDefault(i=>i.IsFood);
   if(food!=null)p.ItemRoster.AddToCounts(food,Math.Max(1,Math.Min(500,(int)Math.Ceiling(reserve-p.Food))));
  }
  internal static void Reconcile() {
   if(Campaign.Current==null || MobileParty.MainParty==null)return;
   foreach(var p in MobileParty.All.Where(p=>Legacy(p)||CurrentHunter(p)).ToList()) {
    if(p.MapEvent!=null || p==PlayerEncounter.EncounteredMobileParty)continue;
    // The legacy contract spawner is retired. Do not leave its completely incapacitated quest parties on old saves.
    if(Legacy(p) && p.MemberRoster.TotalHealthyCount==0 && p.PrisonRoster.TotalManCount==0) {
     DestroyPartyAction.Apply(null,p);
     continue;
    }
    Feed(p);
   }
  }
  public static bool ReadyToInitiate(PartyBase __0,PartyBase __1) {
   var p=__0?.MobileParty;
   // Only the hunter initiating a player encounter is gated, not player attacks, sieges or normal field battles.
   if(__1!=PartyBase.MainParty || (!CurrentHunter(p) && !Legacy(p)) || p.MapEvent!=null)return true;
   Feed(p);
   if(p.MemberRoster.TotalHealthyCount>=Math.Max(1,(int)Math.Ceiling(p.MemberRoster.TotalManCount*.5f)))return true;
   p.SetMoveModeHold();
   return false;
  }
 }
}