using System.Collections.Generic;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.Patches
{
    internal sealed class PlayerIsAtSeaConversationPatch : PatchClass<PlayerIsAtSeaConversationPatch, PlayerIsAtSeaTag>
    {
        protected override IEnumerable<Patch> Prepare() => new Patch[]
        {
            new Prefix(nameof(CanEvaluateNativeTag), nameof(PlayerIsAtSeaTag.IsApplicableTo))
        };

        private static bool CanEvaluateNativeTag(CharacterObject character, ref bool __result)
        {
            var player = Campaign.Current == null ? null : Hero.MainHero;
            var playerParty = GetMobileParty(player);
            var partner = character?.HeroObject;

            if (playerParty != null && playerParty.IsCurrentlyAtSea &&
                partner != null && (!partner.IsPrisoner || partner.PartyBelongedToAsPrisoner != null))
                return true;

            __result = false;
            return false;
        }

        private static MobileParty? GetMobileParty(Hero? hero)
        {
            if (hero == null)
                return null;

            return hero.IsPrisoner ? hero.PartyBelongedToAsPrisoner?.MobileParty : hero.PartyBelongedTo;
        }
    }
}
