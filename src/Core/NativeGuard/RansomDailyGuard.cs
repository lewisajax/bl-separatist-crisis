using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace SeparatistCrisis.NativeGuard
{
    internal static class RansomDailyGuard
    {
        internal static void Install()
        {
            try
            {
                MethodInfo target = AccessTools.Method(typeof(RansomOfferCampaignBehavior), "ConsiderRansomPrisoner", new Type[] { typeof(Hero) });
                if (target == null) { Debug.Print("[SC Ransom Guard] Target method unavailable."); return; }
                var harmony = new Harmony("sc.nativeguard.ransomdaily");
                harmony.Patch(target, prefix: new HarmonyMethod(typeof(RansomDailyGuard), nameof(BeforeRansom)));
                Debug.Print("[SC Ransom Guard] Daily ransom validation installed.");
            }
            catch (Exception ex) { Debug.Print("[SC Ransom Guard] Installation failed: " + ex.Message); }
        }

        private static bool Skip(Hero hero, string reason)
        {
            Debug.Print("[SC Ransom Guard] Deferred invalid daily ransom for " +
                (hero == null ? "(null)" : hero.StringId) + ": " + reason);
            return false;
        }

        // Mirrors native captor-clan resolution, with explicit null checks and no mutation.
        private static Clan ResolveCaptor(PartyBase party)
        {
            if (party == null) return null;
            if (!party.IsMobile) return party.Settlement == null ? null : party.Settlement.OwnerClan;
            MobileParty mobile = party.MobileParty;
            if (mobile == null) return null;
            if ((mobile.IsMilitia || mobile.IsGarrison || mobile.IsCaravan || mobile.IsVillager) && party.Owner != null)
            {
                Hero owner = party.Owner;
                if (owner.IsNotable) return owner.CurrentSettlement == null ? null : owner.CurrentSettlement.OwnerClan;
                return owner.Clan;
            }
            if (mobile.IsPatrolParty) return mobile.HomeSettlement == null ? null : mobile.HomeSettlement.OwnerClan;
            return mobile.ActualClan;
        }

        // Only skip a single invalid ransom consideration, not the daily hero event.
        // Valid cases execute the unmodified native method including its random chance and events.
        private static bool BeforeRansom(Hero __0)
        {
            Hero hero = __0;
            if (hero == null || !hero.IsAlive || !hero.IsPrisoner) return Skip(hero, "invalid captive");
            Clan captiveClan = hero.Clan;
            if (captiveClan == null || captiveClan.Leader == null || !captiveClan.Leader.IsAlive)
                return Skip(hero, "missing or inactive captive clan leader");
            PartyBase party = hero.PartyBelongedToAsPrisoner;
            if (party == null) return Skip(hero, "missing captor party");
            Clan captorClan = ResolveCaptor(party);
            if (captorClan == null) return Skip(hero, "missing captor clan or settlement");
            if (captorClan.Leader == null || !captorClan.Leader.IsAlive) return Skip(hero, "missing or inactive captor clan leader");

            if (captiveClan.Leader == hero)
            {
                var lords = captiveClan.AliveLords;
                if (lords == null) return Skip(hero, "missing potential payer list");
                int alternatives = 0;
                for (int i = 0; i < lords.Count; i++)
                {
                    Hero lord = lords[i];
                    if (lord == null) return Skip(hero, "null potential ransom payer");
                    if (lord != hero)
                    {
                        if (!lord.IsAlive) return Skip(hero, "invalid potential ransom payer");
                        alternatives++;
                    }
                }
                if (alternatives == 0) return Skip(hero, "no alternate payer");
            }
            if ((captorClan == Clan.PlayerClan || captiveClan == Clan.PlayerClan) && MobileParty.MainParty == null)
                return Skip(hero, "player party unavailable");
            return true;
        }
    }
}
