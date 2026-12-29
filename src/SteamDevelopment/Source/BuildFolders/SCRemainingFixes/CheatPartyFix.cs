using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;
using Helpers;

namespace SCRemainingFixes {
 internal static class CheatPartyFix {
  internal static void Install(Harmony harmony) {
   var target=AccessTools.Method(typeof(PartyScreenHelper),"GetRosterWithAllGameTroops",Type.EmptyTypes);
   if (target==null || target.ReturnType!=typeof(TroopRoster)) {
    Debug.Print("[SC Cheat Party] Expected cheat roster helper not found; patch skipped.");
    return;
   }
   try {
    harmony.Patch(target,postfix:new HarmonyMethod(typeof(CheatPartyFix),nameof(FilterCheatRoster)));
    Debug.Print("[SC Cheat Party] Installed incomplete troop portrait data filter.");
   } catch(Exception e) { Debug.Print("[SC Cheat Party] Patch failed: "+e); }
  }
  private static bool HasPortraitData(CharacterObject c) {
   return c!=null && !string.IsNullOrEmpty(c.StringId) &&
          (c.IsHero ? c.HeroObject!=null : c.BodyPropertyRange!=null);
  }
  public static void FilterCheatRoster(TroopRoster __result) {
   if (__result==null) return;
   int excluded=0;
   // This is the temporary, generated cheat catalog only; never touch player or AI rosters.
   for(int i=__result.Count-1;i>=0;i--) {
    var entry=__result.GetElementCopyAtIndex(i);
    var c=entry.Character;
    bool valid=HasPortraitData(c);
    if(valid && c.UpgradeTargets!=null) {
     foreach(var upgrade in c.UpgradeTargets) {
      if(!HasPortraitData(upgrade)) { valid=false; break; }
     }
    }
    if(valid) continue;
    Debug.Print("[SC Cheat Party] Excluded incomplete portrait record: "+(c?.StringId??"<null>"));
    __result.AddToCountsAtIndex(i,-entry.Number,-entry.WoundedNumber,-entry.Xp);
    excluded++;
   }
   if(excluded>0) Debug.Print("[SC Cheat Party] Excluded "+excluded+" invalid cheat catalog entries.");
  }
 }
}
