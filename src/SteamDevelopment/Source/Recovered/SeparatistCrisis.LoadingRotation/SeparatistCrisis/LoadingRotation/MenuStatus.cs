using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.LoadingRotation;

internal static class MenuStatus
{
	private static bool checking;

	private static bool cleared;

	private static HarmonyMethod Hook(string name)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		return new HarmonyMethod(typeof(MenuStatus), name, (Type[])null);
	}

	internal static void Install(Harmony harmony)
	{
		Type type = AccessTools.TypeByName("SeparatistCrisis.ShaderSync.ShaderStatusVM");
		Type type2 = AccessTools.TypeByName("SeparatistCrisis.ShaderSync.Entry");
		if (type == null || type2 == null)
		{
			throw new TypeLoadException("ShaderSync status types");
		}
		harmony.Patch((MethodBase)AccessTools.Constructor(type, Type.EmptyTypes, false), (HarmonyMethod)null, Hook("Blank"), (HarmonyMethod)null, (HarmonyMethod)null);
		harmony.Patch((MethodBase)AccessTools.PropertySetter(type, "Status"), Hook("AllowStatus"), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		harmony.Patch((MethodBase)AccessTools.DeclaredMethod(type2, "CheckBarc", (Type[])null, (Type[])null), Hook("Begin"), (HarmonyMethod)null, (HarmonyMethod)null, Hook("End"));
		harmony.Patch((MethodBase)AccessTools.DeclaredMethod(type2, "OnApplicationTick", (Type[])null, (Type[])null), Hook("Initial"), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		harmony.Patch((MethodBase)AccessTools.DeclaredMethod(typeof(TaleWorlds.MountAndBlade.Module), "AddInitialStateOption", (Type[])null, (Type[])null), Hook("Button"), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
	}

	private static bool AllowStatus(string value)
	{
		if (!checking)
		{
			return string.IsNullOrEmpty(value);
		}
		return true;
	}

	private static void Blank(object __instance)
	{
		try
		{
			__instance.GetType().GetProperty("Status").SetValue(__instance, "", null);
		}
		catch
		{
		}
	}

	private static void Initial(object __instance)
	{
		if (cleared)
		{
			return;
		}
		cleared = true;
		try
		{
			object value = AccessTools.Field(__instance.GetType(), "_vm").GetValue(__instance);
			if (value != null)
			{
				Blank(value);
			}
		}
		catch
		{
		}
	}

	private static void Begin()
	{
		checking = true;
	}

	private static Exception End(Exception __exception)
	{
		checking = false;
		return __exception;
	}

	private static bool Button(object __0)
	{
		if (__0 != null)
		{
			return (string)AccessTools.Property(__0.GetType(), "Id").GetValue(__0, null) != "sc_shader_status";
		}
		return true;
	}
}
