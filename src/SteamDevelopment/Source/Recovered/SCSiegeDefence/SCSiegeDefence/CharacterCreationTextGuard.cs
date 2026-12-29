using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace SCSiegeDefence;

public static class CharacterCreationTextGuard
{
	private static FieldInfo manager;

	public static void Install()
	{
		try
		{
			manager = AccessTools.Field(typeof(GameTexts), "_gameTextManager");
			MethodInfo methodInfo = AccessTools.Method(typeof(GameTexts), "FindText", new Type[2]
			{
				typeof(string),
				typeof(string)
			});
			if (manager == null || methodInfo == null)
			{
				throw new MissingMethodException("GameTexts lookup changed");
			}
			new Harmony("sc.charactercreation.text.v18").Patch(methodInfo, new HarmonyMethod(typeof(CharacterCreationTextGuard), "BeforeFindText")
			{
				priority = 800
			});
		}
		catch (Exception ex)
		{
			Hooks.Log("Character creation text guard install failed: " + ex.Message);
		}
	}

	public static bool BeforeFindText(string id, string variation, ref TextObject __result)
	{
		if (id != "str_party_morale" || variation != null || manager == null || manager.GetValue(null) != null)
		{
			return true;
		}
		__result = new TextObject("{=alMmQrhK}Party Morale");
		return false;
	}
}
