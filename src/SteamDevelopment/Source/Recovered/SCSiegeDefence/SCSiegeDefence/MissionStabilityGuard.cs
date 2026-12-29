using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HarmonyLib;
using TaleWorlds.ObjectSystem;

namespace SCSiegeDefence;

internal static class MissionStabilityGuard
{
	private sealed class AudioThrottle
	{
		public float NextTime;
	}

	private static readonly ConditionalWeakTable<object, AudioThrottle> GunshipAudioThrottle = new ConditionalWeakTable<object, AudioThrottle>();

	private static MethodInfo? _getBlasterListMethod;

	private static bool _vehicleAudioDisabled;

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern IntPtr GetModuleHandleA(string lpModuleName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

	private static bool IsWineOrProton()
	{
		try
		{
			if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WINEPREFIX")) || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("PROTON_VERSION")) || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("STEAM_COMPAT_DATA_PATH")) || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("STEAM_COMPAT_CLIENT_INSTALL_PATH")))
			{
				return true;
			}
			IntPtr moduleHandleA = GetModuleHandleA("ntdll.dll");
			if (moduleHandleA != IntPtr.Zero && GetProcAddress(moduleHandleA, "wine_get_version") != IntPtr.Zero)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool HasDisableVehicleAudioFlag()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(typeof(Entry).Assembly.Location);
			if (string.IsNullOrEmpty(directoryName))
			{
				return false;
			}
			return File.Exists(Path.Combine(Path.GetFullPath(Path.Combine(directoryName, "..", "..")), "sc_disable_vehicle_audio.txt"));
		}
		catch
		{
			return false;
		}
	}

	internal static void Install()
	{
		Harmony harmony = new Harmony("sc.v18.mission.stability.guard");
		_vehicleAudioDisabled = IsWineOrProton() || HasDisableVehicleAudioFlag();
		if (_vehicleAudioDisabled)
		{
			Hooks.Log("Mission stability guard: Wine/Proton or sc_disable_vehicle_audio.txt detected; looping vehicle FMOD audio bypassed.");
		}
		try
		{
			Type type = AccessTools.TypeByName("SeparatistCrisis.ObjectTypes.Blaster");
			MethodInfo method = typeof(MBObjectManager).GetMethod("GetObjectTypeList");
			if (type != null && method != null)
			{
				_getBlasterListMethod = method.MakeGenericMethod(type);
			}
			Type type2 = AccessTools.TypeByName("SeparatistCrisis.Behaviors.BlasterMissileLogic");
			MethodInfo methodInfo = ((type2 == null) ? null : AccessTools.Method(type2, "OnMissionTick", new Type[1] { typeof(float) }));
			if (methodInfo != null)
			{
				harmony.Patch(methodInfo, new HarmonyMethod(typeof(MissionStabilityGuard), "BeforeBlasterMissileTick"), null, null, new HarmonyMethod(typeof(MissionStabilityGuard), "SwallowMissionTickException"));
				Hooks.Log("Mission stability guard: BlasterMissileLogic.OnMissionTick guarded.");
			}
		}
		catch (Exception ex)
		{
			Hooks.Log("Mission stability guard (BlasterMissileLogic): " + ex.Message);
		}
		try
		{
			Type type3 = AccessTools.TypeByName("SeparatistCrisis.GunshipTest.EngineAudio");
			MethodInfo methodInfo2 = ((type3 == null) ? null : AccessTools.Method(type3, "Tick"));
			if (methodInfo2 != null)
			{
				harmony.Patch(methodInfo2, new HarmonyMethod(typeof(MissionStabilityGuard), "BeforeGunshipAudioTick"), null, null, new HarmonyMethod(typeof(MissionStabilityGuard), "SwallowMissionTickException"));
				Hooks.Log("Mission stability guard: GunshipTest.EngineAudio.Tick guarded.");
			}
		}
		catch (Exception ex2)
		{
			Hooks.Log("Mission stability guard (GunshipEngineAudio): " + ex2.Message);
		}
		try
		{
			Type type4 = AccessTools.TypeByName("SeparatistCrisis.BarcAudio.Engines");
			MethodInfo methodInfo3 = ((type4 == null) ? null : AccessTools.Method(type4, "OnMissionTick", new Type[1] { typeof(float) }));
			if (methodInfo3 != null)
			{
				harmony.Patch(methodInfo3, new HarmonyMethod(typeof(MissionStabilityGuard), "BeforeBarcAudioUpdate"), null, null, new HarmonyMethod(typeof(MissionStabilityGuard), "SwallowMissionTickException"));
				Hooks.Log("Mission stability guard: BarcAudio.Engines.OnMissionTick guarded.");
			}
		}
		catch (Exception ex3)
		{
			Hooks.Log("Mission stability guard (BarcAudio): " + ex3.Message);
		}
		try
		{
			Type type5 = AccessTools.TypeByName("SWBarc.BarcFormationAndGrip");
			MethodInfo methodInfo4 = ((type5 == null) ? null : AccessTools.Method(type5, "OnMissionTick", new Type[1] { typeof(float) }));
			if (methodInfo4 != null)
			{
				harmony.Patch(methodInfo4, new HarmonyMethod(typeof(MissionStabilityGuard), "BeforeBarcGripTick"), null, null, new HarmonyMethod(typeof(MissionStabilityGuard), "SwallowMissionTickException"));
				Hooks.Log("Mission stability guard: SWBarc.BarcFormationAndGrip guarded.");
			}
		}
		catch (Exception ex4)
		{
			Hooks.Log("Mission stability guard (BarcGrip): " + ex4.Message);
		}
	}

	public static bool BeforeBlasterMissileTick()
	{
		try
		{
			if (_getBlasterListMethod == null || MBObjectManager.Instance == null)
			{
				return false;
			}
			if (!(_getBlasterListMethod.Invoke(MBObjectManager.Instance, null) is ICollection { Count: not 0 }))
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	public static bool BeforeGunshipAudioTick(object __instance, float clock)
	{
		if (_vehicleAudioDisabled)
		{
			return false;
		}
		AudioThrottle orCreateValue = GunshipAudioThrottle.GetOrCreateValue(__instance);
		if (clock < orCreateValue.NextTime)
		{
			return false;
		}
		orCreateValue.NextTime = clock + 0.1f;
		return true;
	}

	public static bool BeforeBarcAudioUpdate()
	{
		return !_vehicleAudioDisabled;
	}

	public static bool BeforeBarcGripTick()
	{
		return !_vehicleAudioDisabled;
	}

	public static Exception? SwallowMissionTickException(Exception? __exception)
	{
		if (__exception != null)
		{
			Hooks.Log("Mission stability guard caught exception: " + __exception.GetType().Name + ": " + __exception.Message);
		}
		return null;
	}
}
