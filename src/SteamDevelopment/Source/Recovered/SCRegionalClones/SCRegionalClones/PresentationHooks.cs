using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCRegionalClones;

public static class PresentationHooks
{
	private static MethodInfo finalizeForce;

	private static bool achievementHook;

	public static void Install()
	{
		InstallAchievementAndMessages();
		InstallForce();
	}

	public static void InstallForce()
	{
		try
		{
			Type type = Type.GetType("SeparatistCrisis.Force.ForceHud, SeparatistCrisis.Force", throwOnError: false);
			finalizeForce = ((type == null) ? null : AccessTools.Method(type, "FinalizeScreen"));
			MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "ScreenTick"));
			if (methodInfo != null && finalizeForce != null)
			{
				new Harmony("sc.reference.presentation.v18").Patch(methodInfo, new HarmonyMethod(typeof(PresentationHooks), "ForcePrefix"));
			}
		}
		catch
		{
		}
	}

	public static void InstallAchievementAndMessages()
	{
		Harmony harmony = new Harmony("sc.reference.presentation.v18");
		try
		{
			Type type = Type.GetType("SCCity.GalacticAchievements, SCCityServices", throwOnError: false);
			MethodInfo methodInfo = ((type == null) ? null : AccessTools.DeclaredMethod(type, "Check", new Type[1] { typeof(string) }));
			if (methodInfo != null)
			{
				harmony.Patch(methodInfo, new HarmonyMethod(typeof(AchievementToast), "BeforeCheck"), new HarmonyMethod(typeof(AchievementToast), "AfterCheck"), null, new HarmonyMethod(typeof(AchievementToast), "CheckFinalizer"));
				achievementHook = true;
			}
		}
		catch
		{
		}
		try
		{
			MethodInfo methodInfo2 = AccessTools.Method(typeof(InformationManager), "DisplayMessage", new Type[1] { typeof(InformationMessage) });
			if (methodInfo2 != null)
			{
				harmony.Patch(methodInfo2, new HarmonyMethod(typeof(PresentationHooks), "MessagePrefix"));
			}
		}
		catch
		{
		}
	}

	public static bool ForcePrefix(object __0)
	{
		try
		{
			Mission current = Mission.Current;
			if (current != null && current.GetMissionBehavior<CultureHudBehavior>()?.IsReady == true)
			{
				finalizeForce.Invoke(null, new object[1] { __0 });
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	internal static int FireNoticeKind(string text)
	{
		switch (text)
		{
		case "Rapid fire: ON":
		case "Rapid fire: OFF":
			return 2;
		case "Rapid fire is available on eligible blasters.":
			return 1;
		default:
			return 0;
		}
	}

	public static bool MessagePrefix(InformationMessage message)
	{
		if (message == null)
		{
			return true;
		}
		int num = FireNoticeKind(message.Information);
		if (num > 0)
		{
			if (num == 2)
			{
				try
				{
					SoundEvent.PlaySound2D("event:/ui/panels/siege/engine_click");
				}
				catch
				{
				}
			}
			return false;
		}
		if (achievementHook && AchievementToast.Capturing && message.Information != null && message.Information.StartsWith("Achievement unlocked: ", StringComparison.Ordinal))
		{
			return false;
		}
		return true;
	}
}
