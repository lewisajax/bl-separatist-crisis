using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Patches;

internal static class SCSkillPresentation
{
	private static bool installed;

	internal static void Install()
	{
		if (!installed)
		{
			Harmony harmony = new Harmony("separatistcrisis.skill.presentation");
			harmony.Patch(AccessTools.PropertyGetter(typeof(PropertyObject), "Name"), null, new HarmonyMethod(typeof(SCSkillPresentation), "Name"));
			harmony.Patch(AccessTools.Method(typeof(PropertyObject), "GetName"), null, new HarmonyMethod(typeof(SCSkillPresentation), "Name"));
			harmony.Patch(AccessTools.PropertyGetter(typeof(PropertyObject), "Description"), null, new HarmonyMethod(typeof(SCSkillPresentation), "Description"));
			installed = true;
		}
	}

	private static void Name(PropertyObject __instance, ref TextObject __result)
	{
		if (__instance is SkillObject)
		{
			if (__instance.StringId == "Crossbow")
			{
				__result = new TextObject("Blasters");
			}
			else if (__instance.StringId == "Bow")
			{
				__result = new TextObject("Force Powers");
			}
		}
	}

	private static void Description(PropertyObject __instance, ref TextObject __result)
	{
		if (__instance is SkillObject)
		{
			if (__instance.StringId == "Crossbow")
			{
				__result = new TextObject("Accuracy and handling with blaster pistols, carbines, rifles and heavy blasters.");
			}
			else if (__instance.StringId == "Bow")
			{
				__result = new TextObject("Discipline and control of the Force, including telekinesis and offensive Force abilities.");
			}
		}
	}
}
