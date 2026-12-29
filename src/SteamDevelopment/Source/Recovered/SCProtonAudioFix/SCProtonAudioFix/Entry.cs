using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCProtonAudioFix;

public sealed class Entry : MBSubModuleBase
{
	private sealed class Clock
	{
		public float Dt;
	}

	private sealed class Stats
	{
		public long Begin;

		public long Total;

		public long Max;

		public int Count;
	}

	private sealed class AudioClock
	{
		public float Last = float.NegativeInfinity;
	}

	private const string Id = "sc.proton.audiofix";

	private static readonly HashSet<string> Done = new HashSet<string>();

	private static readonly HashSet<string> Reported = new HashSet<string>();

	private static readonly Dictionary<MethodBase, Stats> Timings = new Dictionary<MethodBase, Stats>();

	private static readonly ConditionalWeakTable<object, Clock> ShipClocks = new ConditionalWeakTable<object, Clock>();

	private static bool started;

	private static bool enabled;

	private static bool profile;

	private static string logPath;

	private static Harmony harmony;

	private static bool barcAudio = true;

	private static bool gunshipAudio = true;

	private static bool walkerAudio = true;

	private static readonly ConditionalWeakTable<object, AudioClock> AudioClocks = new ConditionalWeakTable<object, AudioClock>();

	private static string Root => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(Entry).Assembly.Location), "..", ".."));

	private static void ReadAudioOptions()
	{
		try
		{
			string path = Path.Combine(Root, "sc_proton_vehicle_audio.txt");
			if (File.Exists(path))
			{
				string[] array = File.ReadAllLines(path);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					if (text.StartsWith("#") || text.Length == 0)
					{
						continue;
					}
					string[] array2 = text.Split(new char[1] { '=' });
					if (array2.Length != 2)
					{
						continue;
					}
					string text2 = array2[0].Trim().ToLowerInvariant();
					string text3 = array2[1].Trim();
					if (!(text3 != "0") || !(text3 != "1"))
					{
						bool flag = text3 == "1";
						if (text2 == "barc")
						{
							barcAudio = flag;
						}
						if (text2 == "gunship")
						{
							gunshipAudio = flag;
						}
						if (text2 == "walker")
						{
							walkerAudio = flag;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Note("Audio config read failed: " + ex.Message);
		}
		Note("Native vehicle audio: BARC=" + barcAudio + " LAAT=" + gunshipAudio + " walker=" + walkerAudio + "; DirectWave stays disabled; SWScopedReticle duplicate BARC engine stays disabled; native BARC guard conflict removed at mission start.");
	}

	private static bool AudioRate(object __instance, float __5)
	{
		if (__instance == null || float.IsNaN(__5) || float.IsInfinity(__5))
		{
			return true;
		}
		AudioClock value = AudioClocks.GetValue(__instance, (object x) => new AudioClock());
		if (__5 >= value.Last && __5 - value.Last < 0.09f)
		{
			return false;
		}
		value.Last = __5;
		return true;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern IntPtr GetModuleHandle(string name);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr handle, string name);

	private static bool IsWine()
	{
		try
		{
			IntPtr moduleHandle = GetModuleHandle("ntdll.dll");
			if (moduleHandle != IntPtr.Zero && GetProcAddress(moduleHandle, "wine_get_version") != IntPtr.Zero)
			{
				return true;
			}
		}
		catch
		{
		}
		string[] array = new string[6] { "WINEPREFIX", "STEAM_COMPAT_DATA_PATH", "PROTON_LOG", "WINELOADER", "WINEESYNC", "WINEFSYNC" };
		foreach (string variable in array)
		{
			try
			{
				if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable(variable)))
				{
					return true;
				}
			}
			catch
			{
			}
		}
		return false;
	}

	private static void Note(string text)
	{
		try
		{
			TaleWorlds.Library.Debug.Print("[SC Proton Vehicle v7] " + text);
		}
		catch
		{
		}
		try
		{
			if (logPath != null)
			{
				File.AppendAllText(logPath, DateTime.UtcNow.ToString("O") + " " + text + Environment.NewLine);
			}
		}
		catch
		{
		}
	}

	private static void Once(string key, string text)
	{
		if (Reported.Add(key))
		{
			Note(text);
		}
	}

	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		ReleaseFix.Install();
		Install(final: false);
	}

	protected override void OnBeforeInitialModuleScreenSetAsRoot()
	{
		base.OnBeforeInitialModuleScreenSetAsRoot();
		Install(final: false);
	}

	protected override void OnGameStart(Game game, IGameStarter starter)
	{
		base.OnGameStart(game, starter);
		ReleaseFix.AddCampaign(starter);
		Install(final: false);
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		base.OnMissionBehaviorInitialize(mission);
		ReleaseFix.Install();
		if (started && enabled)
		{
			Timings.Clear();
		}
		Install(final: true);
	}

	private static void Install(bool final)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!started)
		{
			started = true;
			bool flag = false;
			try
			{
				flag = File.Exists(Path.Combine(Root, "sc_proton_vehicle_compat.enabled"));
			}
			catch
			{
			}
			bool flag2 = IsWine();
			enabled = flag | flag2;
			if (!enabled)
			{
				return;
			}
			try
			{
				logPath = Path.Combine(Root, "sc_proton_vehicle_fix.log");
				File.WriteAllText(logPath, "");
			}
			catch
			{
			}
			profile = true;
			try
			{
				profile = Environment.GetEnvironmentVariable("SC_PROTON_VEHICLE_PROFILE") != "0";
			}
			catch
			{
			}
			Note("Activated; force marker=" + flag + " Wine/Proton=" + flag2 + " profiling=" + profile);
			ReadAudioOptions();
			try
			{
				harmony = new Harmony("sc.proton.audiofix");
			}
			catch (Exception ex)
			{
				Note("Harmony initialization failed: " + ex);
			}
		}
		if (!enabled || harmony == null)
		{
			return;
		}
		Patch("Bannerlord.UIExtenderEx.CompiledPrefabs", "Bannerlord.UIExtenderEx.CompiledPrefabs.CompiledPrefabRuntime", "TryServe", 3, "FalseResult", null, final);
		ReleaseFix.InstallAudioTrace();
		Patch("SWScopedReticle", "SWScopedReticle.EngineAudio", "OnMissionTick", 1, "Skip", null, final);
		if (!barcAudio)
		{
			Patch("SeparatistCrisis.BarcAudio", "SeparatistCrisis.BarcAudio.Engines", "UpdateSounds", 0, "Skip", null, final);
		}
		Patch("SWBarc", "SWBarc.BarcFormationAndGrip", "Grip", 2, "Skip", null, final);
		Patch("SWBarc", "SWBarc.BarcFormationAndGrip", "Log", 1, "Skip", null, final);
		Patch("SeparatistCrisis.GunshipTest", "SeparatistCrisis.GunshipTest.EngineAudio", "Tick", 6, gunshipAudio ? "AudioRate" : "Skip", null, final);
		if (!gunshipAudio)
		{
			Patch("SeparatistCrisis.GunshipTest", "SeparatistCrisis.GunshipTest.GunshipLogic", "PlayBubbleSound", 2, "Skip", null, final);
		}
		Patch("SeparatistCrisis.GunshipTest", "SeparatistCrisis.GunshipTest.GunshipLogic", "MoveShip", 2, "ShipRate", null, final);
		if (!walkerAudio)
		{
			Patch("SCWalker", "SWTC.Sound.WalkerRigBehavior", "EngineTick", 3, "Skip", null, final);
		}
		if (!walkerAudio)
		{
			Patch("SCWalker", "SWTC.Sound.WalkerRigBehavior", "OneShot", 2, "Skip", null, final);
		}
		if (profile)
		{
			Patch("SWBarc", "SWBarc.BarcFormationAndGrip", "OnMissionTick", 1, "StartTiming", "EndTiming", final);
			Patch("SeparatistCrisis.GunshipTest", "SeparatistCrisis.GunshipTest.GunshipLogic", "OnMissionTick", 1, "StartTiming", "EndTiming", final);
			Patch("SeparatistCrisis.GunshipTest", "SeparatistCrisis.GunshipTest.GunshipLogic", "OnPreMissionTick", 1, "StartTiming", "EndTiming", final);
			Patch("SCWalker", "SWTC.Sound.WalkerRigBehavior", "OnMissionTick", 1, "StartTiming", "EndTiming", final);
			Patch("SCWalker", "SWTC.Sound.WalkerHullBehavior", "OnMissionTick", 1, "StartTiming", "EndTiming", final);
			Patch("SCWalker", "SWTC.Sound.AtrtGunBehavior", "OnMissionTick", 1, "StartTiming", "EndTiming", final);
		}
		if (final)
		{
			if (barcAudio)
			{
				RestoreBarc();
			}
			Once("summary", "Mission reached; " + Done.Count + " hooks installed. Missing hooks, if any, are listed above.");
		}
	}

	private static void RestoreBarc()
	{
		try
		{
			MethodInfo methodInfo = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.BarcAudio.Engines"), "UpdateSounds", (Type[])null, (Type[])null);
			if (methodInfo == null)
			{
				Once("barc-missing", "ERROR BARC audio method missing");
				return;
			}
			Patches patchInfo = Harmony.GetPatchInfo((MethodBase)methodInfo);
			if (patchInfo != null)
			{
				foreach (Patch prefix in patchInfo.Prefixes)
				{
					if (prefix.owner == "sc.nativeguard.vehicle_audio" && prefix.PatchMethod.Name == "PrefixBarcUpdateSounds")
					{
						harmony.Unpatch((MethodBase)methodInfo, prefix.PatchMethod);
						Note("Removed conflicting unconditional SCNativeGuard BARC mute");
					}
				}
			}
			Patches patchInfo2 = Harmony.GetPatchInfo((MethodBase)methodInfo);
			Once("barc-verified", "BARC remaining prefixes: " + ((patchInfo2 == null) ? "none" : string.Join(",", patchInfo2.Prefixes.Select((Patch p) => p.owner + ":" + p.PatchMethod.Name))));
		}
		catch (Exception ex)
		{
			Once("barc-unpatch-error", "ERROR BARC guard repair: " + ex);
		}
	}

	private static void Patch(string asm, string typeName, string name, int argc, string pre, string post, bool final)
	{
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		string text = asm + ":" + typeName + "." + name;
		if (Done.Contains(text))
		{
			return;
		}
		try
		{
			Type type = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				if (string.Equals(assembly.GetName().Name, asm, StringComparison.OrdinalIgnoreCase))
				{
					type = assembly.GetType(typeName, throwOnError: false);
					if (type != null)
					{
						break;
					}
				}
			}
			MethodInfo methodInfo = null;
			if (type != null)
			{
				MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (MethodInfo methodInfo2 in methods)
				{
					if (!(methodInfo2.Name != name) && methodInfo2.GetParameters().Length == argc)
					{
						if (methodInfo != null)
						{
							throw new AmbiguousMatchException(text);
						}
						methodInfo = methodInfo2;
					}
				}
			}
			if (methodInfo == null)
			{
				if (final)
				{
					Once("missing:" + text, "MISSING " + text);
				}
				return;
			}
			if (pre == "FalseResult" && methodInfo.ReturnType != typeof(bool))
			{
				throw new InvalidOperationException("Unexpected return type");
			}
			switch (pre)
			{
			case "Skip":
			case "ShipRate":
			case "AudioRate":
				if (methodInfo.ReturnType != typeof(void))
				{
					throw new InvalidOperationException("Unexpected return type");
				}
				break;
			}
			if (pre == "ShipRate" && methodInfo.GetParameters()[1].ParameterType != typeof(float))
			{
				throw new InvalidOperationException("Unexpected delta parameter");
			}
			if (pre == "AudioRate" && (methodInfo.IsStatic || methodInfo.GetParameters().Length != 6 || methodInfo.GetParameters()[5].ParameterType != typeof(float)))
			{
				throw new InvalidOperationException("Unexpected audio clock parameter");
			}
			HarmonyMethod val = ((pre == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(Entry).GetMethod(pre, BindingFlags.Static | BindingFlags.NonPublic)));
			HarmonyMethod val2 = ((post == null) ? ((HarmonyMethod)null) : new HarmonyMethod(typeof(Entry).GetMethod(post, BindingFlags.Static | BindingFlags.NonPublic)));
			harmony.Patch((MethodBase)methodInfo, val, val2, (HarmonyMethod)null, (HarmonyMethod)null);
			Done.Add(text);
			Note("OK " + text);
		}
		catch (Exception ex)
		{
			if (final)
			{
				Once("error:" + text, "FAILED " + text + " " + ex);
			}
		}
	}

	private static bool Skip()
	{
		return false;
	}

	private static bool FalseResult(ref bool __result)
	{
		__result = false;
		return false;
	}

	private static bool ShipRate(object __0, ref float __1)
	{
		if (__0 == null || float.IsNaN(__1) || float.IsInfinity(__1) || __1 <= 0f)
		{
			return true;
		}
		try
		{
			Clock value = ShipClocks.GetValue(__0, (object ignored) => new Clock());
			value.Dt += __1;
			if (value.Dt < 0.032f)
			{
				return false;
			}
			__1 = value.Dt;
			value.Dt = 0f;
			return true;
		}
		catch
		{
			return true;
		}
	}

	private static void StartTiming(out long __state)
	{
		__state = Stopwatch.GetTimestamp();
	}

	private static void EndTiming(MethodBase __originalMethod, long __state)
	{
		try
		{
			long timestamp = Stopwatch.GetTimestamp();
			long num = Math.Max(0L, timestamp - __state);
			if (!Timings.TryGetValue(__originalMethod, out var value))
			{
				value = new Stats
				{
					Begin = timestamp
				};
				Timings[__originalMethod] = value;
			}
			value.Count++;
			value.Total += num;
			if (num > value.Max)
			{
				value.Max = num;
			}
			if (timestamp - value.Begin >= 8 * Stopwatch.Frequency)
			{
				double num2 = 1000.0 / (double)Stopwatch.Frequency;
				Note("TIMING " + __originalMethod.DeclaringType.FullName + "." + __originalMethod.Name + " calls=" + value.Count + " mean_ms=" + ((double)value.Total * num2 / (double)Math.Max(1, value.Count)).ToString("F2", CultureInfo.InvariantCulture) + " max_ms=" + ((double)value.Max * num2).ToString("F2", CultureInfo.InvariantCulture));
				value.Begin = timestamp;
				value.Count = 0;
				value.Total = 0L;
				value.Max = 0L;
			}
		}
		catch
		{
		}
	}
}
