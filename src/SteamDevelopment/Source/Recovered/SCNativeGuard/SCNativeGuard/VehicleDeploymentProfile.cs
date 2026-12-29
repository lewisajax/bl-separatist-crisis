using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCNativeGuard;

public static class VehicleDeploymentProfile
{
	private sealed class Metric
	{
		public string Name;

		public long Calls;

		public long Total;

		public long Max;

		public long ActiveStart;

		public int Active;

		public Metric(string name)
		{
			Name = name;
		}
	}

	public struct Sample
	{
		internal object Metric;

		internal long Start;
	}

	private static readonly ConcurrentDictionary<MethodBase, Metric> Metrics = new ConcurrentDictionary<MethodBase, Metric>();

	private static readonly Harmony H = new Harmony("sc.vehicle.deployment.profile");

	private static readonly Metric FrameGap = new Metric("MissionScreen.frame-gap");

	private static long lastFrame;

	private static long lastDescribe;

	private static volatile bool enabled;

	private static volatile bool recording;

	private static volatile string context = "";

	private static System.Threading.Timer writer;

	private static string path;

	private static int writing;

	private static bool installed;

	private static int patchCount;

	private static int failures;

	private static long noMissionAt;

	public static void Install()
	{
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected Obj, but got Unknown
		if (installed)
		{
			return;
		}
		installed = true;
		try
		{
			path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SeparatistCrisis", "vehicle-deployment-profile.log");
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			if (File.Exists(path))
			{
				File.Copy(path, path + ".previous", overwrite: true);
			}
			File.WriteAllText(path, "SC Vehicle Deployment profile v1 " + DateTime.UtcNow.ToString("O") + Environment.NewLine + "Wall-clock timings; nested methods overlap. elapsed max and outstanding durations in milliseconds." + Environment.NewLine);
			Add(typeof(Mission), "OnTick", "Tick", "IdleTick", "TickAgentsAndTeams", "TickAgentsAndTeamsAsync", "TickAgentsAndTeamsImp", "WaitTickCompletion", "SetFormationPositioningFromDeploymentPlan", "OnDeploymentFinished", "OnAfterDeploymentFinished");
			AddType("TaleWorlds.MountAndBlade.View.Screens.MissionScreen", "OnFrameTick", "CameraTick", "AfterMissionTick");
			AddType("TaleWorlds.MountAndBlade.ViewModelCollection.Order.MissionOrderDeploymentControllerVM", "ExecuteBeginMission", "ExecuteAutoDeploy", "ExecuteDeployPlayerSide");
			AddType("TaleWorlds.MountAndBlade.DeploymentMissionController", "OnMissionTick", "FinishDeployment");
			Add(typeof(Formation), "SetPositioning");
			AddType("SeparatistCrisis.GunshipTest.GunshipLogic", "OnMissionTick", "OnPreMissionTick", "Attach", "UpdateShip", "MoveShip");
			AddType("SeparatistCrisis.GunshipTest.EngineAudio", "Tick");
			AddType("SWBarc.BarcFormationAndGrip", "OnMissionTick", "Grip", "Space");
			AddType("SeparatistCrisis.BarcAudio.Engines", "OnMissionTick", "UpdateSounds");
			AddType("SWTC.Sound.WalkerRigBehavior", "OnMissionTick", "OnAgentBuild", "Build", "Tick", "EngineLoop");
			AddType("SWTC.Sound.WalkerHullBehavior", "OnMissionTick");
			AddType("SWTC.Sound.AtrtGunBehavior", "OnMissionTick");
			AddType("SeparatistCrisis.Behaviors.BlasterMissileLogic", "OnMissionTick");
			MethodInfo methodInfo = AccessTools.Method(typeof(Mission), "OnTick", (Type[])null, (Type[])null);
			if (methodInfo != null)
			{
				H.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(VehicleDeploymentProfile), "ObserveMission", (Type[])null)
				{
					priority = 800
				}, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			enabled = true;
			File.AppendAllText(path, "Installed timing hooks=" + patchCount + " unavailable=" + failures + Environment.NewLine);
			writer = new System.Threading.Timer(Flush, null, 2000, 2000);
			TaleWorlds.Library.Debug.Print("[SC Vehicle Profile] " + path);
		}
		catch (Exception ex)
		{
			TaleWorlds.Library.Debug.Print("[SC Vehicle Profile] unable to start: " + ex.Message);
		}
	}

	private static void AddType(string name, params string[] methods)
	{
		Type type = AccessTools.TypeByName(name);
		if (type == null)
		{
			failures++;
		}
		else
		{
			Add(type, methods);
		}
	}

	private static void Add(Type type, params string[] methods)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00cd: Expected Obj, but got Unknown
		foreach (string name in methods)
		{
			MethodInfo[] array = (from m in AccessTools.GetDeclaredMethods(type)
				where m.Name == name && !m.IsAbstract && !m.ContainsGenericParameters
				select m).ToArray();
			if (array.Length == 0)
			{
				failures++;
				continue;
			}
			MethodInfo[] array2 = array;
			foreach (MethodInfo methodInfo in array2)
			{
				try
				{
					Metrics[methodInfo] = new Metric(type.Name + "." + name);
					H.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(VehicleDeploymentProfile), "Enter", (Type[])null)
					{
						priority = 800
					}, (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(VehicleDeploymentProfile), "Leave", (Type[])null)
					{
						priority = 0
					});
					patchCount++;
				}
				catch
				{
					failures++;
					Metrics.TryRemove(methodInfo, out var _);
				}
			}
		}
	}

	public static void ObserveMission(Mission __instance)
	{
		if (!enabled)
		{
			return;
		}
		MissionMode mode = __instance.Mode;
		recording = mode == MissionMode.Deployment || mode == MissionMode.Battle;
		if (!recording)
		{
			return;
		}
		long timestamp = Stopwatch.GetTimestamp();
		if (timestamp - lastDescribe < Stopwatch.Frequency * 2)
		{
			return;
		}
		lastDescribe = timestamp;
		try
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			foreach (Agent agent in __instance.Agents)
			{
				if (agent != null && agent.IsMount)
				{
					num++;
					string text = agent.Monster?.StringId ?? "";
					if (text.IndexOf("laat", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("gunship", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						num2++;
					}
					else if (text.IndexOf("barc", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						num3++;
					}
					else if (text.IndexOf("atst", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("atrt", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						num4++;
					}
					else
					{
						num5++;
					}
				}
			}
			context = "mode=" + mode.ToString() + " scene=" + __instance.SceneName + " agents=" + __instance.Agents.Count + " mounts=" + num + " gunship=" + num2 + " barc=" + num3 + " walker=" + num4 + " otherMount=" + num5;
			Interlocked.Exchange(ref noMissionAt, timestamp);
		}
		catch
		{
		}
	}

	public static void Enter(MethodBase __originalMethod, out Sample __state)
	{
		__state = default;
		if (enabled && __originalMethod.Name == "OnFrameTick" && Mission.Current != null)
		{
			ObserveMission(Mission.Current);
		}
		if (!enabled || !recording || !Metrics.TryGetValue(__originalMethod, out var value))
		{
			return;
		}
		long num = (__state.Start = Stopwatch.GetTimestamp());
		__state.Metric = value;
		if (Interlocked.Increment(ref value.Active) == 1)
		{
			Interlocked.Exchange(ref value.ActiveStart, num);
		}
		if (value.Name == "MissionScreen.OnFrameTick")
		{
			long num2 = Interlocked.Exchange(ref lastFrame, num);
			if (num2 > 0 && num - num2 < Stopwatch.Frequency * 60)
			{
				AddDuration(FrameGap, num - num2);
			}
		}
	}

	public static Exception Leave(Exception __exception, Sample __state)
	{
		if (__state.Metric is Metric metric)
		{
			AddDuration(metric, Stopwatch.GetTimestamp() - __state.Start);
			Interlocked.Decrement(ref metric.Active);
		}
		return __exception;
	}

	private static void AddDuration(Metric m, long elapsed)
	{
		Interlocked.Increment(ref m.Calls);
		Interlocked.Add(ref m.Total, elapsed);
		long num;
		while (elapsed > (num = Interlocked.Read(ref m.Max)) && Interlocked.CompareExchange(ref m.Max, elapsed, num) != num)
		{
		}
	}

	private static double Ms(long ticks)
	{
		return 1000.0 * (double)ticks / (double)Stopwatch.Frequency;
	}

	private static void Flush(object state)
	{
		if (!enabled || !recording || Interlocked.Exchange(ref writing, 1) != 0)
		{
			return;
		}
		try
		{
			if (new FileInfo(path).Length > 2097152)
			{
				enabled = false;
				return;
			}
			long now = Stopwatch.GetTimestamp();
			string[] array = (from s in Metrics.Values.Concat(new Metric[1] { FrameGap }).Select((Metric m) =>
				{
					long num = Interlocked.Exchange(ref m.Calls, 0L);
					long ticks = Interlocked.Exchange(ref m.Total, 0L);
					long ticks2 = Interlocked.Exchange(ref m.Max, 0L);
					int num2 = Volatile.Read(ref m.Active);
					long num3 = Interlocked.Read(ref m.ActiveStart);
					double num4 = ((num2 > 0 && num3 > 0) ? Ms(now - num3) : 0.0);
					return (num == 0L && num4 < 100.0) ? null : (m.Name + " calls=" + num + " total=" + Ms(ticks).ToString("F1") + " max=" + Ms(ticks2).ToString("F1") + " outstanding=" + num2 + " activeMs=" + num4.ToString("F1"));
				})
				where s != null
				select s).ToArray();
			if (array.Length != 0)
			{
				File.AppendAllText(path, DateTime.UtcNow.ToString("O") + " " + context + Environment.NewLine + string.Join(Environment.NewLine, array) + Environment.NewLine);
			}
		}
		catch
		{
		}
		finally
		{
			Interlocked.Exchange(ref writing, 0);
		}
	}

	static VehicleDeploymentProfile()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
	}
}
