using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.GunshipTest;

internal static class PlayerEncyclopedia
{
	private static bool installed;

	private static readonly FieldInfo HeroField = AccessTools.Field(typeof(EncyclopediaHeroPageVM), "_hero");

	internal static void Install()
	{
		if (!installed)
		{
			Harmony harmony = new Harmony("separatistcrisis.playerencyclopedia");
			MethodInfo methodInfo = AccessTools.Method(typeof(EncyclopediaHeroPageVM), "UpdateInformationText");
			MethodInfo methodInfo2 = AccessTools.Method(typeof(CampaignUIHelper), "IsHeroInformationHidden");
			if (methodInfo == null || methodInfo2 == null || HeroField == null)
			{
				throw new MissingMethodException("Native encyclopedia biography/restriction methods unavailable.");
			}
			harmony.Patch(methodInfo, null, new HarmonyMethod(typeof(PlayerEncyclopedia), "Biography"));
			harmony.Patch(methodInfo2, null, new HarmonyMethod(typeof(PlayerEncyclopedia), "OwnInformationVisible"));
			installed = true;
		}
	}

	public static void OwnInformationVisible(Hero hero, ref TextObject disableReason, ref bool __result)
	{
		if (hero != null && hero == Hero.MainHero)
		{
			__result = false;
			disableReason = TextObject.GetEmpty();
		}
	}

	public static void Biography(EncyclopediaHeroPageVM __instance)
	{
		try
		{
			if (HeroField.GetValue(__instance) is Hero hero && hero == Hero.MainHero && string.IsNullOrWhiteSpace(__instance.InformationText))
			{
				Clan clan = hero.Clan;
				Kingdom kingdom = clan?.Kingdom;
				string text = hero.Name.ToString();
				string text2 = hero.Culture?.Name?.ToString();
				string text3 = (string.IsNullOrWhiteSpace(text2) ? (text + " is the player character.") : (text + " is a leader of " + text2 + " origin."));
				if (clan != null)
				{
					text3 = text3 + " " + ((clan.Leader == hero) ? "Leads " : "Belongs to ") + clan.Name?.ToString() + ".";
					text3 = ((kingdom == null) ? (text3 + " Currently independent of any major faction.") : (text3 + " " + ((kingdom.RulingClan == clan && clan.Leader == hero) ? "Rules " : (clan.IsUnderMercenaryService ? "Serves as a mercenary for " : "Sworn to ")) + kingdom.Name?.ToString() + "."));
				}
				__instance.InformationText = text3;
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Encyclopedia] " + ex.Message);
		}
	}
}
