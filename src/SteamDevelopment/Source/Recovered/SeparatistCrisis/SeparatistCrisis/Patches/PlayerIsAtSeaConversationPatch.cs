using System.Collections.Generic;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation.Tags;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.Patches;

internal sealed class PlayerIsAtSeaConversationPatch : PatchClass<PlayerIsAtSeaConversationPatch, PlayerIsAtSeaTag>
{
	protected override IEnumerable<Patch> Prepare()
	{
		return new Patch[1]
		{
			new PatchClass<PlayerIsAtSeaConversationPatch, PlayerIsAtSeaTag>.Prefix("CanEvaluateNativeTag", "IsApplicableTo")
		};
	}

	private static bool CanEvaluateNativeTag(CharacterObject character, ref bool __result)
	{
		Hero hero = ((Campaign.Current == null) ? null : Hero.MainHero);
		MobileParty mobileParty = GetMobileParty(hero);
		Hero hero2 = character?.HeroObject;
		if (mobileParty != null && mobileParty.IsCurrentlyAtSea && hero2 != null && (!hero2.IsPrisoner || hero2.PartyBelongedToAsPrisoner != null))
		{
			return true;
		}
		__result = false;
		return false;
	}

	private static MobileParty? GetMobileParty(Hero? hero)
	{
		if (hero == null)
		{
			return null;
		}
		if (!hero.IsPrisoner)
		{
			return hero.PartyBelongedTo;
		}
		return hero.PartyBelongedToAsPrisoner?.MobileParty;
	}
}
