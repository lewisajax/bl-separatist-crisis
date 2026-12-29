using System;
using System.Reflection;
using System.Collections.Generic;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using SeparatistCrisis.PartyVisuals;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Engine;
using TaleWorlds.Localization;

namespace SCRegionalClones {
internal static class Issue105Repairs {
    internal static void Install() {
        var h = new Harmony("sc.regionalclones.issue105");
        Patch(h, AccessTools.Method(typeof(EndCaptivityAction), "ApplyByPeace"), nameof(PreserveWarrant), true);
        Patch(h, AccessTools.Method(typeof(EndCaptivityAction), "ApplyByEscape"), nameof(PreserveWarrant), true);
        Patch(h, AccessTools.Method(typeof(SCMobilePartyVisual), "Tick"), nameof(MapTick), false);
        Patch(h, AccessTools.Constructor(typeof(TextObject), new Type[]{typeof(string),typeof(Dictionary<string,object>)}), nameof(TranslateConstructor), true);
        Patch(h, AccessTools.Method(typeof(TextObject), "ToString", Type.EmptyTypes), nameof(TranslateRendered), false);
    }
    static void Patch(Harmony h, MethodBase method, string name, bool prefix) {
        if (method == null) return;
        var hook = new HarmonyMethod(typeof(Issue105Repairs),name);
        try { if(prefix) h.Patch(method,prefix:hook);
        else h.Patch(method,postfix:hook); } catch(Exception ex) { TaleWorlds.Library.Debug.Print("[SC A1.0.5] "+name+": "+ex.Message); }
    }
    static bool PreserveWarrant(Hero __0) {
        if (__0 == null || __0 == Hero.MainHero || Campaign.Current == null || !__0.IsPrisoner ||
            __0.PartyBelongedToAsPrisoner != PartyBase.MainParty ||
            MobileParty.MainParty.PrisonRoster.GetTroopCount(__0.CharacterObject) <= 0) return true;
        var b=Campaign.Current.GetCampaignBehavior<BountyHunterBehavior>();
        if(b==null) return true;
        foreach(var target in b.GetCapturedAwaitingTurnIn())
            if(target != null && target.TargetHero == __0 && !target.IsPlayerBounty && 
                (target.AssociatedQuest == null || target.AssociatedQuest.IsOngoing)) return false;
        return true;
    }
    static void MapTick(SCMobilePartyVisual __instance) {
        var ship=__instance.ShipVisuals;
        if(ship==null) return;
        var party=__instance.MapEntity;
        if(party==null || party.MobileParty==null) return;
        if(party.MobileParty.CurrentSettlement!=null) {
            if(ship.GetVisibilityExcludeParents()) ship.SetVisibilityExcludeParents(false);
        } else if (party.IsVisible && !party.MobileParty.IsTransitionInProgress &&
                   !ship.GetVisibilityExcludeParents()) ship.SetVisibilityExcludeParents(true);
    }
    static bool BlasterId(string raw) {
        if(string.IsNullOrEmpty(raw)||!raw.StartsWith("{=",StringComparison.Ordinal))return false;
        int end=raw.IndexOf('}');
        if(end<3)return false;
        const string ids="|VqpmXU1m|3cBX5x0x|8ieLwTyG|97nYJcKO|aA8T7AsY|aIyRxlCf|BbaidhT4|bVUQyN8t|cD8a5zbZ|HB2wwuj6|j3J0Hbax|Jtx8Czql|JwWnpD40|KhCU9FZU|laWxqjBP|LCsu8rXa|Stykk4VR|sUFw8cDt|UZHvbYTr|VY7WQSgu|W0Zu4iDz|W7PaF7Lr|wFWdhNCN|WUaSub02|wUov3khT|Y9Af8mOd|YHjdf1uO|yz8xogMc|ZTt5Es7q|";
        return ids.Contains("|"+raw.Substring(2,end-2)+"|");
    }
    static string ReplaceBlaster(string text) {
        if(text==null)return null;
        return text.Replace("Crossbowman","Blaster Trooper").Replace("crossbowmen","blaster troops")
            .Replace("Crossbows","Blasters").Replace("crossbows","blasters")
            .Replace("Crossbow","Blaster").Replace("crossbow","blaster");
    }
    static void TranslateConstructor(ref string __0) {
        if(BlasterId(__0))__0=ReplaceBlaster(__0);
    }
    static void TranslateRendered(TextObject __instance, ref string __result) {
        if(BlasterId(__instance.Value))__result=ReplaceBlaster(__result);
    }
}
}