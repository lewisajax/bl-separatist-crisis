using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using HarmonyLib;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.SiegeDefence
{
	internal static class BattleFreezeTrace
	{
		public sealed class ActiveCall
		{
			public string Name = "";

			public long Start;

			public bool Reported;
		}

		private static readonly object Gate = new object();

		private static readonly Dictionary<int, ActiveCall> Active = new Dictionary<int, ActiveCall>();

		private static readonly ConditionalWeakTable<object, float[]> EngineAudioNextTick = new ConditionalWeakTable<object, float[]>();

		private static Timer? timer;

		private static FieldInfo? QueuedField;

		private static FieldInfo? ShipsField;

		private static FieldInfo? SpawnAtField;

		private static FieldInfo? TimeField;

		private static float NextAttachAllowed = -1f;

		private static Mission? LastAttachMission;

		private static bool WineDetected;

		private static int MissionExceptionLogs;

		private const int MaxActiveGunships = 6;

		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern IntPtr GetModuleHandle(string lpModuleName);

		[DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true)]
		private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

		private static bool DetectWine()
		{
			try
			{
				if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WINEPREFIX")) || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("PROTON_VERSION")) || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("STEAM_COMPAT_DATA_PATH")))
				{
					return true;
				}
				IntPtr moduleHandle = GetModuleHandle("ntdll.dll");
				if (moduleHandle != IntPtr.Zero && GetProcAddress(moduleHandle, "wine_get_version") != IntPtr.Zero)
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		internal static void Install()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Expected Obj, but got Unknown
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Expected Obj, but got Unknown
			//IL_0248: Expected Obj, but got Unknown
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Expected Obj, but got Unknown
			//IL_0137: Expected Obj, but got Unknown
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Expected Obj, but got Unknown
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Expected Obj, but got Unknown
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_033e: Expected Obj, but got Unknown
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0355: Expected Obj, but got Unknown
			//IL_0365: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Expected Obj, but got Unknown
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0335: Expected Obj, but got Unknown
			WineDetected = DetectWine();
			if (WineDetected)
			{
				Hooks.Log("Wine/Proton environment detected; vehicle audio/IK safety guards active");
			}
			try
			{
				AppDomain.CurrentDomain.FirstChanceException += (object sender, FirstChanceExceptionEventArgs e) =>
				{
					try
					{
						if (MissionExceptionLogs < 12 && Mission.Current != null && e?.Exception != null)
						{
							Exception exception = e.Exception;
							if (exception is NullReferenceException || exception is IndexOutOfRangeException || exception is ArgumentOutOfRangeException || exception is InvalidOperationException)
							{
								string text3 = exception.StackTrace ?? "";
								if (text3.Length != 0 && Interlocked.Increment(ref MissionExceptionLogs) <= 12)
								{
									Hooks.Log("Mission first-chance " + exception.GetType().Name + ": " + exception.Message + Environment.NewLine + text3);
								}
							}
						}
					}
					catch
					{
					}
				};
			}
			catch
			{
			}
			Harmony val = new Harmony("sc.v18.battlefreeze.trace");
			Type type = AccessTools.TypeByName("SeparatistCrisis.GunshipTest.GunshipLogic");
			if (type == null)
			{
				Hooks.Log("Battle freeze trace: gunship type unavailable");
				return;
			}
			QueuedField = AccessTools.Field(type, "queued");
			ShipsField = AccessTools.Field(type, "ships");
			TimeField = AccessTools.Field(type, "time");
			Type nestedType = type.GetNestedType("Ship", BindingFlags.Public | BindingFlags.NonPublic);
			SpawnAtField = ((nestedType == null) ? null : AccessTools.Field(nestedType, "SpawnAt"));
			try
			{
				MethodInfo methodInfo = AccessTools.Method(type, "OnMissionTick", new Type[1] { typeof(float) }, (Type[])null);
				if (methodInfo != null && QueuedField != null)
				{
					val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(BattleFreezeTrace), "StaggerAttachBefore", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(BattleFreezeTrace), "StaggerAttachAfter", (Type[])null));
					Hooks.Log("Gunship attach stagger installed (1 ship per tick)");
				}
				MethodInfo methodInfo2 = AccessTools.Method(type, "Attach", (Type[])null, (Type[])null);
				if (methodInfo2 != null && ShipsField != null && SpawnAtField != null)
				{
					val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(BattleFreezeTrace), "StaggerCrewSpawn", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
					Hooks.Log("Gunship crew spawn stagger installed");
				}
			}
			catch (Exception ex)
			{
				Hooks.Log("Gunship stagger install: " + ex.Message);
			}
			string[] array = new string[3] { "PrepareShutdown", "CleanupStep", "OnEndMission" };
			foreach (string text in array)
			{
				try
				{
					MethodInfo methodInfo3 = AccessTools.Method(type, text, (Type[])null, (Type[])null);
					if (methodInfo3 == null)
					{
						Hooks.Log("Battle freeze trace: missing " + text);
						continue;
					}
					val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(BattleFreezeTrace), "Enter", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(BattleFreezeTrace), "Leave", (Type[])null));
					Hooks.Log("Battle freeze trace: installed " + text);
				}
				catch (Exception ex2)
				{
					Hooks.Log("Battle freeze trace patch " + text + ": " + ex2.Message);
				}
			}
			array = new string[3] { "UpdateShip", "MoveShip", "CarryCockpit" };
			foreach (string text2 in array)
			{
				try
				{
					MethodInfo methodInfo4 = AccessTools.Method(type, text2, (Type[])null, (Type[])null);
					if (!(methodInfo4 == null))
					{
						object obj2;
						switch (text2)
						{
						default:
							obj2 = null;
							break;
						case "MoveShip":
						case "CarryCockpit":
							obj2 = (object)new HarmonyMethod(typeof(BattleFreezeTrace), "SeatTolerance", (Type[])null);
							break;
						case "UpdateShip":
							obj2 = (object)new HarmonyMethod(typeof(BattleFreezeTrace), "PoseRetry", (Type[])null);
							break;
						}
						HarmonyMethod val2 = (HarmonyMethod)obj2;
						HarmonyMethod val3 = new HarmonyMethod(typeof(BattleFreezeTrace), "TimedEnter", (Type[])null);
						HarmonyMethod val4 = new HarmonyMethod(typeof(BattleFreezeTrace), "TimedLeave", (Type[])null);
						val.Patch((MethodBase)methodInfo4, val3, (HarmonyMethod)null, val2, val4);
						Hooks.Log("Battle freeze guard installed: " + text2);
					}
				}
				catch (Exception ex3)
				{
					Hooks.Log("Battle freeze guard failed " + text2 + ": " + ex3);
				}
			}
			timer = new Timer(Check, null, 1000, 1000);
		}

		public static IEnumerable<CodeInstruction> PoseRetry(IEnumerable<CodeInstruction> source)
		{
			List<CodeInstruction> list = new List<CodeInstruction>(source);
			List<int> list2 = new List<int>();
			for (int i = 0; i < list.Count - 6; i++)
			{
				if (list[i].opcode != OpCodes.Ldfld || !(list[i].operand is FieldInfo fieldInfo) || fieldInfo.Name != "NextPoseReset")
				{
					continue;
				}
				for (int j = i + 1; j < Math.Min(i + 9, list.Count - 2); j++)
				{
					if (list[j].opcode == OpCodes.Ldc_R4 && list[j].operand is float num && Math.Abs(num - 0.35f) < 1E-05f && list[j + 1].opcode == OpCodes.Add && list[j + 2].opcode == OpCodes.Stelem_R4)
					{
						list2.Add(j);
					}
				}
			}
			if (list2.Count == 1)
			{
				list[list2[0]].operand = 1f;
				Hooks.Log("Gunship lower-body retry limited to once per second per crew member");
			}
			else
			{
				Hooks.Log("Gunship pose guard pattern mismatch; original preserved");
			}
			return list;
		}

		public static IEnumerable<CodeInstruction> SeatTolerance(IEnumerable<CodeInstruction> source)
		{
			List<CodeInstruction> list = new List<CodeInstruction>(source);
			List<int> list2 = new List<int>();
			for (int i = 1; i < list.Count - 4; i++)
			{
				if (list[i].opcode != OpCodes.Ldc_R4 || !(list[i].operand is float num) || Math.Abs(num - 0.0004f) > 1E-06f || !(list[i - 1].operand is MethodInfo methodInfo) || methodInfo.Name != "get_LengthSquared")
				{
					continue;
				}
				for (int j = i + 1; j < Math.Min(i + 7, list.Count); j++)
				{
					if (list[j].operand is MethodInfo { Name: "TeleportToPosition" })
					{
						list2.Add(i);
						break;
					}
				}
			}
			if (list2.Count == 1)
			{
				list[list2[0]].operand = 0.01f;
				Hooks.Log("Gunship seat micro-teleport threshold now 10 cm");
			}
			else
			{
				Hooks.Log("Gunship seat guard pattern mismatch; original preserved");
			}
			return list;
		}

		public static void TimedEnter(MethodBase __originalMethod, out ActiveCall? __state)
		{
			int managedThreadId = Thread.CurrentThread.ManagedThreadId;
			lock (Gate)
			{
				Active.TryGetValue(managedThreadId, out __state);
				Active[managedThreadId] = new ActiveCall
				{
					Name = __originalMethod.Name,
					Start = Stopwatch.GetTimestamp()
				};
			}
		}

		public static Exception? TimedLeave(Exception? __exception, ActiveCall? __state)
		{
			int managedThreadId = Thread.CurrentThread.ManagedThreadId;
			lock (Gate)
			{
				if (__state == null)
				{
					Active.Remove(managedThreadId);
				}
				else
				{
					Active[managedThreadId] = __state;
				}
			}
			return __exception;
		}

		private static void Check(object? unused)
		{
			try
			{
				List<string> list = new List<string>();
				lock (Gate)
				{
					foreach (ActiveCall value in Active.Values)
					{
						double num = (double)(Stopwatch.GetTimestamp() - value.Start) / (double)Stopwatch.Frequency;
						if (num >= 5.0 && !value.Reported)
						{
							value.Reported = true;
							list.Add(value.Name + " active for " + num.ToString("F1") + " seconds");
						}
					}
				}
				foreach (string item in list)
				{
					Hooks.Log("Battle freeze suspected stall: " + item);
				}
			}
			catch
			{
			}
		}

		public static void Enter(MethodBase __originalMethod, object[] __args, out string __state)
		{
			string text = ((__args.Length != 0 && __args[0] is string text2) ? (" " + text2) : "");
			__state = __originalMethod.Name + text;
			Hooks.Log("Battle freeze trace BEGIN " + __state);
		}

		public static Exception? Leave(Exception? __exception, string __state)
		{
			Hooks.Log("Battle freeze trace END " + __state + ((__exception == null) ? "" : (" exception=" + __exception)));
			return __exception;
		}

		public static void StaggerAttachBefore(object __instance, out List<Agent>? __state)
		{
			__state = null;
			try
			{
				Mission current = Mission.Current;
				if (current != LastAttachMission)
				{
					LastAttachMission = current;
					NextAttachAllowed = -1f;
				}
				if (!(QueuedField?.GetValue(__instance) is List<Agent> { Count: >0 } list))
				{
					return;
				}
				if (((ShipsField?.GetValue(__instance) is IList list2) ? list2.Count : 0) >= 6)
				{
					list.Clear();
					return;
				}
				float num = ((TimeField?.GetValue(__instance) is float num2) ? num2 : (current?.CurrentTime ?? 0f));
				if (num < NextAttachAllowed)
				{
					__state = new List<Agent>(list);
					list.Clear();
					return;
				}
				NextAttachAllowed = num + 0.25f;
				if (list.Count > 1)
				{
					__state = new List<Agent>(list.Count - 1);
					for (int i = 1; i < list.Count; i++)
					{
						__state.Add(list[i]);
					}
					list.RemoveRange(1, list.Count - 1);
				}
			}
			catch
			{
			}
		}

		public static Exception? StaggerAttachAfter(object __instance, Exception? __exception, List<Agent>? __state)
		{
			try
			{
				if (__state != null && __state.Count > 0 && QueuedField?.GetValue(__instance) is List<Agent> list)
				{
					list.AddRange(__state);
				}
			}
			catch
			{
			}
			return __exception;
		}

		public static void StaggerCrewSpawn(object __instance)
		{
			try
			{
				if (ShipsField?.GetValue(__instance) is IList { Count: >1 } list && SpawnAtField != null)
				{
					object obj = list[list.Count - 1];
					if (obj != null && SpawnAtField.GetValue(obj) is float num)
					{
						SpawnAtField.SetValue(obj, num + 0.25f * (float)(list.Count - 1));
					}
				}
			}
			catch
			{
			}
		}

		public static bool ThrottleGunshipAudio(object __instance, float clock)
		{
			if (WineDetected)
			{
				return false;
			}
			try
			{
				float[] value = EngineAudioNextTick.GetValue(__instance, (object _) => new float[1] { -1f });
				if (clock >= 0f && value[0] > 0f && clock < value[0])
				{
					return false;
				}
				value[0] = clock + 0.1f;
			}
			catch
			{
			}
			return true;
		}

		public static bool SkipOnWine()
		{
			return !WineDetected;
		}
	}
}
