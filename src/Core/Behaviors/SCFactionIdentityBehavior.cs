using System;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SeparatistCrisis.Behaviors
{
    // Saved campaigns keep faction colours and banners. Reconcile those objects
    // after loading instead of relying on XML to overwrite serialized state.
    public sealed class SCFactionIdentityBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
            CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, OnClanChangedKingdom);
        }
        public override void SyncData(IDataStore dataStore) { }
        private void OnSessionLaunched(CampaignGameStarter starter)
        {
            SeparatistCrisis.GUI.SCBannerCatalog.EnsureLoaded(BannerManager.Instance);
            foreach (Kingdom kingdom in Kingdom.All) ApplyKingdom(kingdom);
            foreach (Clan clan in Clan.All)
                if (clan.Kingdom == null) ApplyClanIdentity(clan, Clan.PlayerClan, clan.Culture);
        }
        private void OnClanChangedKingdom(Clan clan, Kingdom oldKingdom, Kingdom newKingdom,
            ChangeKingdomAction.ChangeKingdomActionDetail detail, bool showNotification)
        {
            if (newKingdom != null) ApplyKingdom(newKingdom);
            else ApplyClanIdentity(clan, Clan.PlayerClan, clan.Culture);
        }
        internal static bool TryGetIdentity(string culture, out uint color, out int palette, out int icon)
        {
            switch (culture)
            {
                case "jedi": case "212_battalion": case "104_battalion": case "501_legion":
                case "327_star": case "21_nova": case "9_assault": case "91_recon":
                case "kamino": case "naboo":
                case "republic": color = 0xFF2878C7; palette = 9001; icon = 9101; return true;
                case "geonosis": case "zygerria":
                case "nimbus":
                case "separatist": color = 0xFF861F32; palette = 9002; icon = 9102; return true;
                case "neutral_systems": case "death_watch":
                case "new_mandalorians": color = 0xFF854DB8; palette = 9003; icon = 9103; return true;
                case "hutt": color = 0xFFE6A52A; palette = 9004; icon = 9104; return true;
                default: color = 0; palette = 0; icon = 0; return false;
            }
        }
        internal static string BannerCode(int palette, int icon)
            => $"11.{palette}.{palette}.4345.4345.764.764.1.0.0.{icon}.9005.9005.512.512.764.764.1.0.0";
        internal static bool TryGetCultureAppearance(CultureObject culture, out uint color, out uint color2, out string code)
        {
            color = color2 = 0; code = null;
            if (culture == null) return false;
            if (TryGetIdentity(culture.StringId, out color, out int palette, out int icon))
            {
                if (!SeparatistCrisis.GUI.SCBannerCatalog.IsRegistered(BannerManager.Instance)) return false;
                color2 = 0xFFF4F4F4; code = BannerCode(palette, icon); return true;
            }
            // Cultures without one of the four supplied logos share their own
            // authored culture emblem rather than a random individual-clan design.
            switch (culture.StringId)
            {
                case "looters": case "weequay_pirates":
                case "zygerrian_slavers": case "trandoshan_slavers": case "commerce_raiders":
                case "quarren_raiders": case "rogue_navy": case "revenants":
                    if (culture.Banner == null) return false;
                    color = culture.Color; color2 = culture.Color2;
                    code = culture.Banner.Serialize(); return true;
                default: return false;
            }
        }
        private static void Set(object owner, string property, object value)
        {
            // The installed game exposes several faction setters non-publicly.
            PropertyInfo info = owner.GetType().GetProperty(property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (info?.GetSetMethod(true) == null) throw new MissingMemberException(owner.GetType().FullName, property);
            info.SetValue(owner, value, null);
        }
        internal static void ApplyKingdom(Kingdom kingdom)
            => ApplyIdentity(kingdom, Clan.PlayerClan);
        internal static void ApplyIdentity(Kingdom kingdom, Clan playerClan)
        {
            if (kingdom == null || (playerClan != null && kingdom.RulingClan == playerClan) ||
                !TryGetCultureAppearance(kingdom.Culture, out uint color, out uint color2, out string code)) return;
            Set(kingdom, "Color", color); Set(kingdom, "Color2", color2);
            Set(kingdom, "PrimaryBannerColor", color); Set(kingdom, "SecondaryBannerColor", color2);
            Set(kingdom, "Banner", new Banner(code));
            foreach (Clan clan in kingdom.Clans)
                ApplyClanIdentity(clan, playerClan, kingdom.Culture);
        }
        internal static void ApplyClanIdentity(Clan clan, Clan playerClan, CultureObject hostCulture)
        {
            if (clan == null || clan == playerClan ||
                !TryGetCultureAppearance(hostCulture, out uint color, out uint color2, out string code)) return;
            Set(clan, "Color", color); Set(clan, "Color2", color2);
            clan.UpdateBannerColor(color, color2);
            // Set the private clan banner too: a ruler's public getter returns
            // Kingdom.Banner, which otherwise hides the stale private design.
            Set(clan, "Banner", new Banner(code));
            foreach (var warParty in clan.WarPartyComponents) warParty.Party.SetVisualAsDirty();
        }
    }
}
