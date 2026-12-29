using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Localization;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SCDroidEconomy {
 public sealed class Entry : MBSubModuleBase {
  static readonly HashSet<string> DroidIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
   "sc_b1_fresh_recruit","sc_guard_separatist","sc_separatist_militia_melee","sc_separatist_militia_ranged","sc_separatist_militia_elite_melee","sc_separatist_militia_elite_ranged","kalani","separatist_droideka_test","sw_bx_commando_droid","sw_magnaguard",
   "swsc_b2_damaged","swsc_b2_standard","swsc_b2_super_battle_droid"
  };
    static MBObjectManager raceManager;
  static HashSet<int> droidRaces = new HashSet<int>();
  static bool DroidRace(CharacterObject c) {
   var mgr=MBObjectManager.Instance;
   if(mgr==null)return false;
   if(raceManager!=mgr || droidRaces.Count==0) {
    droidRaces.Clear(); raceManager=mgr;
    foreach(var id in new[]{"sc_b1_fresh_recruit","swsc_b2_standard","sw_bx_commando_droid","sw_magnaguard","separatist_droideka_test"}) {
     var troop=mgr.GetObject<CharacterObject>(id);
     if(troop!=null && troop.Race>0)droidRaces.Add(troop.Race);
    }
   }
   return droidRaces.Contains(c.Race);
  }
  static bool Droid(CharacterObject c) {
   if(c==null || string.IsNullOrEmpty(c.StringId)) return false;
   string id=c.StringId;
   return DroidIds.Contains(id) || id.StartsWith("separatist_b1_",StringComparison.OrdinalIgnoreCase) || id.StartsWith("separatist_b1a_",StringComparison.OrdinalIgnoreCase) || DroidRace(c);
  }
  static int Count(TroopRoster roster) {
   int count=0; if(roster==null)return 0;
   for(int i=0;i<roster.Count;i++) if(Droid(roster.GetCharacterAtIndex(i)))count+=roster.GetElementNumber(i);
   return count;
  }
  static bool GetOrganic(MobileParty party, out int organicMembers, out int organicPrisoners) {
   organicMembers=0; organicPrisoners=0;
   if(party==null || party.Party==null)return false;
   int d=Count(party.MemberRoster), p=Count(party.PrisonRoster);
   if(d+p==0)return false;
   organicMembers=Math.Max(0,party.Party.NumberOfAllMembers-d);
   organicPrisoners=Math.Max(0,party.Party.NumberOfPrisoners-p);
   return true;
  }
  protected override void OnSubModuleLoad() {
   base.OnSubModuleLoad();
   var h=new Harmony("sc.droid.economy");
   try {
    h.Patch(AccessTools.Method(typeof(DefaultMobilePartyFoodConsumptionModel),"CalculateDailyBaseFoodConsumptionf"),postfix:new HarmonyMethod(typeof(Entry),nameof(BaseFood)));
    h.Patch(AccessTools.Method(typeof(DefaultMobilePartyFoodConsumptionModel),"CalculateDailyFoodConsumptionf"),prefix:new HarmonyMethod(typeof(Entry),nameof(FinalFood)));
    h.Patch(AccessTools.Method(typeof(DefaultMobilePartyFoodConsumptionModel),"DoesPartyConsumeFood"),postfix:new HarmonyMethod(typeof(Entry),nameof(ConsumesFood)));
    h.Patch(AccessTools.Method(typeof(DefaultPartyWageModel),"GetCharacterWage"),postfix:new HarmonyMethod(typeof(Entry),nameof(Wage)));
    h.Patch(AccessTools.PropertyGetter(typeof(CharacterObject),"TroopWage"),postfix:new HarmonyMethod(typeof(Entry),nameof(HeroWage)));
    Debug.Print("[SC Droid Economy] Installed droid food exemption and 50% wage premium");
   } catch(Exception e) { h.UnpatchAll(h.Id); Debug.Print("[SC Droid Economy] Installation rolled back: "+e); }
  }
  static void BaseFood(DefaultMobilePartyFoodConsumptionModel __instance, MobileParty party, ref ExplainedNumber __result) {
   int m,p; if(!GetOrganic(party,out m,out p))return;
   float target=m+p==0?0f:-(float)Math.Max(1,m+p/2)/__instance.NumberOfMenOnMapToEatOneFood;
   __result.Add(target-__result.ResultNumber,new TextObject("Droid food exemption"));
  }
  static bool FinalFood(MobileParty party, ExplainedNumber baseConsumption, ref ExplainedNumber __result) {
   int m,p; if(!GetOrganic(party,out m,out p)||m+p!=0)return true;
   __result=baseConsumption;
   return false;
  }
  static void ConsumesFood(MobileParty mobileParty,ref bool __result) {
   int m,p; if(__result&&GetOrganic(mobileParty,out m,out p)&&m+p==0)__result=false;
  }
  static void HeroWage(CharacterObject __instance,ref int __result) { if(__instance.IsHero) Wage(__instance,ref __result); }
  static void Wage(CharacterObject character,ref int __result) {
   if(Droid(character)&&__result>0)__result=(int)Math.Round(__result*1.5,MidpointRounding.AwayFromZero);
  }
 }
}