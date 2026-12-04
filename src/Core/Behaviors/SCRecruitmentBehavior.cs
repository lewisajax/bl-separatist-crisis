using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Behaviors
{
    internal static class SCRecruitmentPools
    {
        internal static readonly string[] Clones = { "republic_clone_recruit", "republic_clone_trooper", "republic_clone_corporal", "republic_clone_sergeant", "republic_clone_veteran" };
        internal static readonly string[] Defence = { "sc_republic_defence_volunteer", "sc_republic_defence_trooper", "sc_republic_defence_corporal", "sc_republic_defence_sergeant", "sc_republic_defence_veteran", "sc_republic_defence_officer" };
        internal static readonly string[] Droids = { "separatist_b1_battle_droid", "separatist_b1_battle_droid_veteran", "separatist_b1_security_droid", "separatist_b1_security_droid_veteran", "separatist_b1_droid_commander" };
        internal static string SelectId(string culture, int slot, int tier)
        {
            string[] pool = culture == "republic" ? (slot % 3 == 1 ? Defence : Clones) : culture == "separatist" ? Droids : null;
            return pool == null ? null : pool[Math.Max(0, Math.Min(pool.Length - 1, tier - 1))];
        }
        internal static bool IsManaged(CharacterObject troop)
        {
            if (troop == null || troop.IsHero) return false;
            string id = troop.StringId;
            foreach (var pool in new[] { Clones, Defence, Droids })
                if (Array.IndexOf(pool, id) >= 0) return true;
            switch (troop.Culture?.StringId)
            {
                case "empire": case "vlandia": case "sturgia": case "battania": case "khuzait": case "aserai": case "nord": return troop.Occupation == Occupation.Soldier;
                default: return false;
            }
        }
        internal static void RefreshSlots(string culture, int notableIndex, CharacterObject[] volunteers, Func<string, CharacterObject> lookup, Func<CharacterObject, int> tierOf)
        {
            if (volunteers == null || (culture != "republic" && culture != "separatist")) return;
            for (int slot = 0; slot < volunteers.Length; slot++)
            {
                CharacterObject existing = volunteers[slot];
                if (!IsManaged(existing)) continue;
                CharacterObject replacement = lookup(SelectId(culture, slot + notableIndex, tierOf(existing)));
                if (replacement != null) volunteers[slot] = replacement;
            }
        }
        internal static CharacterObject Find(string id) => id == null ? null : MBObjectManager.Instance.GetObject<CharacterObject>(id);
        internal static int NotableIndex(Hero notable, Settlement settlement)
        {
            int index = settlement?.Notables?.IndexOf(notable) ?? 0;
            return Math.Max(0, index);
        }
    }
    internal sealed class SCVolunteerModel : DefaultVolunteerModel
    {
        public override CharacterObject GetBasicVolunteer(Hero sellerHero)
        {
            Settlement settlement = sellerHero?.CurrentSettlement;
            string culture = SCMarketStockBehavior.MarketCulture(settlement);
            int index = SCRecruitmentPools.NotableIndex(sellerHero, settlement);
            string id = SCRecruitmentPools.SelectId(culture, index, 1);
            if (sellerHero?.IsRuralNotable == true && settlement?.Village?.Bound?.IsCastle == true && index % 3 != 1)
                id = culture == "republic" ? "republic_clone_arc_recruit" : culture == "separatist" ? "separatist_b1_battle_droid_enforcer" : id;
            return SCRecruitmentPools.Find(id) ?? base.GetBasicVolunteer(sellerHero);
        }
    }
    internal sealed class SCRecruitmentBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
            CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, Refresh);
            CampaignEvents.BeforeSettlementEnteredEvent.AddNonSerializedListener(this, BeforeSettlementEntered);
        }
        public override void SyncData(IDataStore dataStore) { }
        private void OnSessionLaunched(CampaignGameStarter starter)
        {
            foreach (Settlement settlement in Settlement.All) Refresh(settlement);
        }
        private void BeforeSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
        {
            if (party == MobileParty.MainParty) Refresh(settlement);
        }
        private void Refresh(Settlement settlement)
        {
            if (settlement == null || (!settlement.IsTown && !settlement.IsVillage)) return;
            string culture = SCMarketStockBehavior.MarketCulture(settlement);
            if (culture != "republic" && culture != "separatist") return;
            int notableIndex = 0;
            foreach (Hero notable in settlement.Notables)
            {
                // Native owns slot availability, price, access and production.
                SCRecruitmentPools.RefreshSlots(culture, notableIndex, notable.VolunteerTypes, SCRecruitmentPools.Find, troop => troop.Tier);
                notableIndex++;
            }
        }
    }
}
