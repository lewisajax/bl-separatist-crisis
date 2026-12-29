using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Force;

public static class CompanionDialogFix
{
	private static readonly FieldInfo PrevTemplatesField = AccessTools.Field(typeof(LordConversationsCampaignBehavior), "_previouslyMetWandererTemplates");

	private static bool IsWandererConversation()
	{
		CharacterObject oneToOneConversationCharacter = CharacterObject.OneToOneConversationCharacter;
		if (Hero.OneToOneConversationHero != null && oneToOneConversationCharacter != null && oneToOneConversationCharacter.IsHero)
		{
			return oneToOneConversationCharacter.Occupation == Occupation.Wanderer;
		}
		return false;
	}

	private static TextObject SafeText(string id, string variation, string fallback)
	{
		if (!string.IsNullOrEmpty(variation) && GameTexts.TryGetText(id, out var textObject, variation) && textObject != null)
		{
			return textObject;
		}
		if (GameTexts.TryGetText(id, out var textObject2) && textObject2 != null)
		{
			return textObject2;
		}
		return new TextObject("{=!}" + fallback);
	}

	public static bool PreIntroductionPrefix(LordConversationsCampaignBehavior __instance, ref bool __result)
	{
		try
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			string variation = oneToOneConversationHero?.Template?.StringId ?? string.Empty;
			TextObject text = SafeText("prebackstory", variation, "I don't mind telling you a bit about myself.");
			MBTextManager.SetTextVariable("WANDERER_PREBACKSTORY", text);
			if (oneToOneConversationHero?.Template != null && PrevTemplatesField?.GetValue(__instance) is Dictionary<CharacterObject, CharacterObject> dictionary && dictionary.TryGetValue(oneToOneConversationHero.Template, out var value) && value != null && value != oneToOneConversationHero.CharacterObject)
			{
				TextObject text2 = SafeText("generic_backstory", variation, "It is enough to say that I am looking for a new employer, and I will serve loyally so long as I am treated well and paid well.");
				MBTextManager.SetTextVariable("WANDERER_GENERIC_BACKSTORY", text2);
			}
			__result = true;
			return false;
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Force v2.3] Companion pre-intro guard caught: " + ex);
			MBTextManager.SetTextVariable("WANDERER_PREBACKSTORY", new TextObject("{=!}I don't mind talking about it."));
			__result = true;
			return false;
		}
	}

	public static bool IntroductionPrefix(LordConversationsCampaignBehavior __instance, ref bool __result)
	{
		try
		{
			if (!IsWandererConversation())
			{
				__result = false;
				return false;
			}
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			StringHelpers.SetCharacterProperties("CONVERSATION_CHARACTER", oneToOneConversationHero.CharacterObject);
			string variation = oneToOneConversationHero.Template?.StringId ?? string.Empty;
			CharacterObject value = null;
			Dictionary<CharacterObject, CharacterObject> dictionary = PrevTemplatesField?.GetValue(__instance) as Dictionary<CharacterObject, CharacterObject>;
			if (oneToOneConversationHero.Template != null)
			{
				dictionary?.TryGetValue(oneToOneConversationHero.Template, out value);
			}
			if (value != null && value != oneToOneConversationHero.CharacterObject)
			{
				__result = false;
				return false;
			}
			if (oneToOneConversationHero.Template != null && dictionary != null && value == null)
			{
				dictionary[oneToOneConversationHero.Template] = oneToOneConversationHero.CharacterObject;
			}
			Settlement settlement = Settlement.FindFirst((Settlement x) => x.StringId == "town_ES4") ?? Settlement.FindFirst((Settlement x) => x.IsTown);
			MBTextManager.SetTextVariable("IMPERIALCAPITAL", (settlement != null) ? settlement.Name : new TextObject("{=!}Coruscant"));
			MBTextManager.SetTextVariable("WANDERER_BACKSTORY_A", SafeText("backstory_a", variation, "I've spent the last few years drifting between cantinas and taking odd jobs across the sector."));
			MBTextManager.SetTextVariable("WANDERER_BACKSTORY_B", SafeText("backstory_b", variation, "Between the Republic, the Separatists, and the cartels, there's always work for someone who can handle themselves."));
			MBTextManager.SetTextVariable("WANDERER_BACKSTORY_C", SafeText("backstory_c", variation, "My last crew fell apart after a bad contract, so I'm looking for a capable commander."));
			MBTextManager.SetTextVariable("BACKSTORY_RESPONSE_1", SafeText("response_1", variation, "Sounds like you've got the experience I need."));
			MBTextManager.SetTextVariable("BACKSTORY_RESPONSE_2", SafeText("response_2", variation, "Interesting story. Let's see what you can do."));
			MBTextManager.SetTextVariable("WANDERER_BACKSTORY_D", SafeText("backstory_d", variation, "Give me a fair wage and a spot in your company, and I'll have your back."));
			StringHelpers.SetCharacterProperties("MET_WANDERER", oneToOneConversationHero.CharacterObject);
			if (CampaignMission.Current?.Location != null && CampaignMission.Current.Location.StringId != "tavern")
			{
				MBTextManager.SetTextVariable("WANDERER_PREBACKSTORY", SafeText("spc_prebackstory_generic", null, "I don't mind talking about it."));
			}
			__result = true;
			return false;
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Force v2.3] Companion intro guard caught: " + ex);
			__result = false;
			return false;
		}
	}
}
