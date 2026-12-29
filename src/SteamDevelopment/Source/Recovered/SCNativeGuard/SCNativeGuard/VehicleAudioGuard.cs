using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCNativeGuard;

public static class VehicleAudioGuard
{
	private const float GunshipTickInterval = 0.5f;

	private const float WalkerTickInterval = 0.5f;

	private static bool _installed;

	private static bool _disabledByFile;

	private static readonly Dictionary<int, float> _lastGunshipTick = new Dictionary<int, float>();

	private static readonly Dictionary<int, float> _lastWalkerTick = new Dictionary<int, float>();

	public static void Install()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		if (_installed)
		{
			return;
		}
		try
		{
			_disabledByFile = File.Exists(Path.Combine(Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(Entry).Assembly.Location), "..", "..")), "ModuleData", "sc_disable_vehicle_audio.txt"));
			Harmony val = new Harmony("sc.nativeguard.vehicle_audio");
			int num = 0;
			Type type = AccessTools.TypeByName("SeparatistCrisis.BarcAudio.Engines");
			if (type != null)
			{
				MethodInfo methodInfo = AccessTools.Method(type, "UpdateSounds", (Type[])null, (Type[])null);
				if (methodInfo != null)
				{
					val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(VehicleAudioGuard), "PrefixBarcUpdateSounds", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					num++;
				}
			}
			Type type2 = AccessTools.TypeByName("SeparatistCrisis.GunshipTest.EngineAudio");
			if (type2 != null)
			{
				MethodInfo methodInfo2 = AccessTools.Method(type2, "Tick", (Type[])null, (Type[])null);
				if (methodInfo2 != null)
				{
					val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(VehicleAudioGuard), "PrefixGunshipAudioTick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					num++;
				}
			}
			Type type3 = AccessTools.TypeByName("SWTC.Sound.WalkerRigBehavior");
			if (type3 != null)
			{
				MethodInfo methodInfo3 = AccessTools.Method(type3, "EngineLoop", (Type[])null, (Type[])null);
				if (methodInfo3 != null)
				{
					val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(VehicleAudioGuard), "PrefixWalkerEngineLoop", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					num++;
				}
			}
			_installed = true;
			Debug.Print($"[SC Native Guard] VehicleAudioGuard installed (patched={num}, disabled={_disabledByFile}).");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Native Guard] VehicleAudioGuard failed: " + ex);
		}
	}

	public static bool PrefixBarcUpdateSounds()
	{
		return false;
	}

	public static bool PrefixGunshipAudioTick(object __instance, float clock)
	{
		if (_disabledByFile)
		{
			return false;
		}
		try
		{
			int hashCode = __instance.GetHashCode();
			if (_lastGunshipTick.TryGetValue(hashCode, out var value))
			{
				if (clock < value)
				{
					_lastGunshipTick.Clear();
				}
				else if (clock - value < 0.5f)
				{
					return false;
				}
			}
			if (_lastGunshipTick.Count > 64)
			{
				_lastGunshipTick.Clear();
			}
			_lastGunshipTick[hashCode] = clock;
		}
		catch
		{
		}
		return true;
	}

	public static bool PrefixWalkerEngineLoop(object r)
	{
		if (_disabledByFile)
		{
			return false;
		}
		try
		{
			float num = Mission.Current?.CurrentTime ?? 0f;
			int key = r?.GetHashCode() ?? 0;
			if (_lastWalkerTick.TryGetValue(key, out var value))
			{
				if (num < value)
				{
					_lastWalkerTick.Clear();
				}
				else if (num - value < 0.5f)
				{
					return false;
				}
			}
			if (_lastWalkerTick.Count > 64)
			{
				_lastWalkerTick.Clear();
			}
			_lastWalkerTick[key] = num;
		}
		catch
		{
		}
		return true;
	}
}
