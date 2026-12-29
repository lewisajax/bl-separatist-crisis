using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace SCCity;

public static class MapUiRepair
{
	public static void Install()
	{
		Harmony harmony = new Harmony("sc.city.ui.lifecycle");
		MethodInfo methodInfo = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Map.SCMapBarGlobalLayer"), "OnTick");
		if (methodInfo != null)
		{
			harmony.Patch(methodInfo, new HarmonyMethod(typeof(MapUiRepair), "BeforeTick"));
		}
		MethodInfo methodInfo2 = AccessTools.Method(typeof(ScreenManager), "AddGlobalLayer", new Type[2]
		{
			typeof(GlobalLayer),
			typeof(bool)
		});
		if (methodInfo2 != null)
		{
			harmony.Patch(methodInfo2, new HarmonyMethod(typeof(MapUiRepair), "LogAdd"), new HarmonyMethod(typeof(MapUiRepair), "LogAdded"));
		}
		Debug.Print("[SC UI] Bounty overlay isolation and global layer diagnostics installed.");
	}

	public static bool BeforeTick(object __instance)
	{
		ScreenBase topScreen = ScreenManager.TopScreen;
		if (topScreen == null || (topScreen.GetType().Name != "BountiesOnPlayerScreen" && topScreen.GetType().Name != "GalacticAchievementScreen"))
		{
			return true;
		}
		object obj = AccessTools.Field(__instance.GetType(), "_dataSource")?.GetValue(__instance);
		if (obj != null)
		{
			AccessTools.Property(obj.GetType(), "IsEnabled")?.SetValue(obj, false);
		}
		(AccessTools.Field(__instance.GetType(), "_gauntletLayer")?.GetValue(__instance) as ScreenLayer)?.InputRestrictions.ResetInputRestrictions();
		return false;
	}

	public static void LogAdd(object __0)
	{
		Debug.Print("[SC UI] AddGlobalLayer begin: " + (__0?.GetType().FullName ?? "null"));
	}

	public static void LogAdded(object __0)
	{
		Debug.Print("[SC UI] AddGlobalLayer complete: " + (__0?.GetType().FullName ?? "null"));
	}
}
