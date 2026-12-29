using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Patches;

internal static class SCCultureRegistration
{
	internal static readonly string[] CultureIds = new string[4] { "republic", "separatist", "new_mandalorians", "hutt" };

	private static Harmony _harmony;

	internal static void Install()
	{
		if (_harmony != null)
		{
			return;
		}
		Harmony harmony = new Harmony("bannerlord.separatistcrisis.culture-registration");
		Type type = AccessTools.TypeByName("TaleWorlds.CampaignSystem.CampaignBehaviors.CharacterCreationCampaignBehavior");
		if (type == null)
		{
			type = AccessTools.TypeByName("TaleWorlds.CampaignSystem.CharacterCreationCampaignBehavior");
		}
		MethodInfo methodInfo = type?.GetMethod("InitializeCharacterCreationCultures", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (methodInfo != null && methodInfo.GetParameters().Length == 1)
		{
			MethodInfo method = typeof(SCCultureRegistration).GetMethod("RegisterModernCultures", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			harmony.Patch(methodInfo, new HarmonyMethod(method));
			Console.WriteLine("[SC Cultures] 1.3+ character-creation registration enabled.");
		}
		else
		{
			Type type2 = AccessTools.TypeByName("TaleWorlds.CampaignSystem.CharacterCreationContent.CharacterCreationContentBase");
			MethodInfo methodInfo2 = ((type2 == null) ? null : AccessTools.Method(type2, "GetCultures"));
			if (methodInfo2 == null)
			{
				Console.WriteLine("[SC Cultures] WARNING: no supported culture registration hook was found.");
				return;
			}
			MethodInfo method2 = typeof(SCCultureRegistration).GetMethod("RegisterLegacyCultures", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			harmony.Patch(methodInfo2, new HarmonyMethod(method2));
			Console.WriteLine("[SC Cultures] pre-1.3 culture enumeration enabled.");
		}
		MethodInfo methodInfo3 = AccessTools.TypeByName("TaleWorlds.CampaignSystem.ViewModelCollection.CharacterCreation.CharacterCreationCultureStageVM")?.GetMethod("SortCultureList", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (methodInfo3 != null)
		{
			MethodInfo method3 = typeof(SCCultureRegistration).GetMethod("BypassVanillaCultureSorter", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			harmony.Patch(methodInfo3, new HarmonyMethod(method3));
		}
		_harmony = harmony;
	}

	private static List<CultureObject> FindCultures()
	{
		MBReadOnlyList<CultureObject> all = MBObjectManager.Instance.GetObjectTypeList<CultureObject>();
		List<CultureObject> list = CultureIds.Select((string id) => all.FirstOrDefault((CultureObject c) => c.StringId == id)).ToList();
		if (list.Any((CultureObject c) => c == null))
		{
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num] == null)
				{
					Console.WriteLine("[SC Cultures] Missing CultureObject: " + CultureIds[num]);
				}
			}
			return null;
		}
		return list;
	}

	private static bool RegisterModernCultures(object __0)
	{
		List<CultureObject> list = FindCultures();
		if (list == null || __0 == null)
		{
			return true;
		}
		object obj = __0.GetType().GetProperty("CharacterCreationContent", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(__0, null);
		if (obj == null)
		{
			return true;
		}
		MethodInfo methodInfo = obj.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault((MethodInfo m) => m.Name == "AddCharacterCreationCulture" && m.GetParameters().Length == 3 && m.GetParameters()[0].ParameterType.IsAssignableFrom(typeof(CultureObject)) && m.GetParameters()[1].ParameterType == typeof(int) && m.GetParameters()[2].ParameterType == typeof(int));
		if (methodInfo == null)
		{
			Console.WriteLine("[SC Cultures] WARNING: AddCharacterCreationCulture API not found; using Native fallback.");
			return true;
		}
		foreach (CultureObject item in list)
		{
			methodInfo.Invoke(obj, new object[3] { item, 1, 10 });
		}
		Console.WriteLine("[SC Cultures] Registered Republic, Separatists, Mandalorians and Hutt Cartel.");
		return false;
	}

	private static bool RegisterLegacyCultures(ref IEnumerable<CultureObject> __result)
	{
		List<CultureObject> list = FindCultures();
		if (list == null)
		{
			return true;
		}
		__result = list;
		return false;
	}

	private static bool BypassVanillaCultureSorter()
	{
		return false;
	}
}
