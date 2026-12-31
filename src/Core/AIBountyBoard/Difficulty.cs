using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.BountyHunting;
using SeparatistCrisis.BountyHunting.UI;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace SeparatistCrisis.AIBountyBoard
{
internal static class Difficulty
{
    internal static void Install()
    {
        var harmony = new Harmony("sc.bounty.difficulty");
        try
        {
            var row = AccessTools.Method(typeof(BountyItemVM), "RefreshValues");
            var select = AccessTools.Method(typeof(BountyBoardVM), "SelectBounty");
            if (row == null || select == null) return;
            harmony.Patch(row, postfix: new HarmonyMethod(typeof(Difficulty), nameof(Row)));
            harmony.Patch(select, postfix: new HarmonyMethod(typeof(Difficulty), nameof(Selected)));
        }
        catch { harmony.UnpatchAll(harmony.Id); }
    }

    private static void Tally(MobileParty party, ref int count, ref float strength)
    {
        if (party == null || !party.IsActive) return;
        foreach (var entry in party.MemberRoster.GetTroopRoster())
        {
            int n = Math.Max(0, entry.Number - entry.WoundedNumber);
            count += n;
            strength += n * (1f + Math.Max(0, (entry.Character?.Tier ?? 1) - 2) * 0.12f);
        }
    }
    private static string Describe(BountyTarget b)
    {
        if (b == null) return "Threat unknown";
        if (b.Status == BountyStatus.Captured) return "Captured";
        int count = 0;
        float strength = 0;
        bool known = false, army = false, estimate = false;
        if (b.IsHideoutBounty)
        {
            var settlement = Settlement.All.FirstOrDefault(x => x.StringId == b.TargetSettlementId);
            if (settlement != null)
            {
                foreach (var p in settlement.Parties.Where(p => p.IsBandit)) Tally(p, ref count, ref strength);
                known = count > 0;
            }
        }
        else
        {
            var p = b.TargetHero?.PartyBelongedTo;
            if ((p == null || !p.IsActive) && !string.IsNullOrEmpty(b.GangPartyId))
                p = MobileParty.All.FirstOrDefault(x => x.StringId == b.GangPartyId);
            if (p != null && p.IsActive && p != MobileParty.MainParty && p.MemberRoster.TotalManCount > 0)
            {
                if (p.Army != null)
                {
                    foreach (var member in p.Army.Parties.Distinct()) Tally(member, ref count, ref strength);
                    army = true;
                }
                else Tally(p, ref count, ref strength);
                known = count > 0;
            }
        }
        if (!known && b.GuardPartySize > 0) { count = b.GuardPartySize + 1; strength = count; known = true; estimate = true; }
        if (!known && (b.IsTavernBounty || b.IsInSettlementBounty || b.IsAlleyBounty))
        { count = 1 + (b.ThugCharacterIds?.Count ?? 0); strength = count; known = true; estimate = true; }
        if (!known) return "[-----] Unknown";
        int level = strength <= 10 ? 1 : strength <= 25 ? 2 : strength <= 50 ? 3 : strength <= 90 ? 4 : 5;
        string label = new[] { "Easy", "Moderate", "Challenging", "Hard", "Extreme" }[level - 1];
        return "[" + new string('#', level) + new string('-', 5 - level) + "] " + label + " | " + (estimate ? "~" : "") + count + (army ? " army" : " troops");
    }
    public static void Row(BountyItemVM __instance)
    {
        try
        {
            if (__instance.Bounty == null || __instance.IsCaptured) return;
            __instance.StatusText = Describe(__instance.Bounty) + " | " + Math.Max(0, (int)Math.Ceiling(__instance.Bounty.ExpiryDate.RemainingDaysFromNow)) + "d";
        }
        catch { }
    }
    public static void Selected(BountyBoardVM __instance, BountyItemVM item)
    {
        try
        {
            if (item?.Bounty == null || item.IsCaptured) return;
            Row(item);
            __instance.DetailDescriptionText = "Threat: " + Describe(item.Bounty) + "\n\n" + __instance.DetailDescriptionText;
        }
        catch { }
    }
}
}
