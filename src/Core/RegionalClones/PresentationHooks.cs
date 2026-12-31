using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.RegionalClones
{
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
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Expected Obj, but got Unknown
			try
			{
				Type type = typeof(SeparatistCrisis.Force.ForceHud);
				finalizeForce = ((type == null) ? null : AccessTools.Method(type, "FinalizeScreen", (Type[])null, (Type[])null));
				MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "ScreenTick", (Type[])null, (Type[])null));
				if (methodInfo != null && finalizeForce != null)
				{
					new Harmony("sc.reference.presentation.v18").Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(PresentationHooks), "ForcePrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			catch
			{
			}
		}

		public static void InstallAchievementAndMessages()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Expected Obj, but got Unknown
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Expected Obj, but got Unknown
			//IL_0093: Expected Obj, but got Unknown
			//IL_0093: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.reference.presentation.v18");
			try
			{
				Type type = typeof(SeparatistCrisis.CityServices.GalacticAchievements);
				MethodInfo methodInfo = ((type == null) ? null : AccessTools.DeclaredMethod(type, "Check", new Type[1] { typeof(string) }, (Type[])null));
				if (methodInfo != null)
				{
					val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(AchievementToast), "BeforeCheck", (Type[])null), new HarmonyMethod(typeof(AchievementToast), "AfterCheck", (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(AchievementToast), "CheckFinalizer", (Type[])null));
					achievementHook = true;
				}
			}
			catch
			{
			}
			try
			{
				MethodInfo methodInfo2 = AccessTools.Method(typeof(InformationManager), "DisplayMessage", new Type[1] { typeof(InformationMessage) }, (Type[])null);
				if (methodInfo2 != null)
				{
					val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(PresentationHooks), "MessagePrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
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
}
