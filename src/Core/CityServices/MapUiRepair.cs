using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.CityServices
{
	public static class MapUiRepair
	{
		public static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected Obj, but got Unknown
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Expected Obj, but got Unknown
			//IL_00bd: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.city.ui.lifecycle");
			MethodInfo methodInfo = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.Map.SCMapBarGlobalLayer"), "OnTick", (Type[])null, (Type[])null);
			if (methodInfo != null)
			{
				val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(MapUiRepair), "BeforeTick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo2 = AccessTools.Method(typeof(ScreenManager), "AddGlobalLayer", new Type[2]
			{
				typeof(GlobalLayer),
				typeof(bool)
			}, (Type[])null);
			if (methodInfo2 != null)
			{
				val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(MapUiRepair), "LogAdd", (Type[])null), new HarmonyMethod(typeof(MapUiRepair), "LogAdded", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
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
}
