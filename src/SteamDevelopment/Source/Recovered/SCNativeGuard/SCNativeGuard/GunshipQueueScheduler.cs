using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCNativeGuard;

public static class GunshipQueueScheduler
{
	private sealed class QueueState
	{
		public float Next = -1f;
	}

	private static readonly Harmony H = new Harmony("sc.vehicle.gunship.queue");

	private static readonly ConditionalWeakTable<object, QueueState> States = new ConditionalWeakTable<object, QueueState>();

	private static bool installed;

	private static FieldInfo queued;

	public static void Install()
	{
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Expected Obj, but got Unknown
		//IL_022b: Expected Obj, but got Unknown
		if (installed)
		{
			return;
		}
		try
		{
			Type type = AccessTools.TypeByName("SeparatistCrisis.GunshipTest.GunshipLogic");
			if (type == null)
			{
				return;
			}
			MethodInfo methodInfo = AccessTools.Method(type, "OnMissionTick", new Type[1] { typeof(float) }, (Type[])null);
			queued = AccessTools.Field(type, "queued");
			if (methodInfo == null || queued == null)
			{
				throw new InvalidOperationException("Gunship queue members unavailable");
			}
			Patches patchInfo = Harmony.GetPatchInfo((MethodBase)methodInfo);
			int num = 0;
			if (patchInfo != null)
			{
				foreach (Patch prefix in patchInfo.Prefixes)
				{
					if (prefix.owner == "sc.v18.battlefreeze.trace" && prefix.PatchMethod.Name == "StaggerAttachBefore")
					{
						H.Unpatch((MethodBase)methodInfo, prefix.PatchMethod);
						num++;
					}
				}
				foreach (Patch finalizer in patchInfo.Finalizers)
				{
					if (finalizer.owner == "sc.v18.battlefreeze.trace" && finalizer.PatchMethod.Name == "StaggerAttachAfter")
					{
						H.Unpatch((MethodBase)methodInfo, finalizer.PatchMethod);
						num++;
					}
				}
			}
			MethodInfo methodInfo2 = AccessTools.Method(type, "Attach", new Type[1] { typeof(Agent) }, (Type[])null);
			if (methodInfo2 != null)
			{
				Patches patchInfo2 = Harmony.GetPatchInfo((MethodBase)methodInfo2);
				if (patchInfo2 != null)
				{
					foreach (Patch prefix2 in patchInfo2.Prefixes)
					{
						if (prefix2.owner == "sc.nativeguard.gunship_cap")
						{
							H.Unpatch((MethodBase)methodInfo2, prefix2.PatchMethod);
							num++;
						}
					}
				}
			}
			H.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(GunshipQueueScheduler), "Before", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(GunshipQueueScheduler), "After", (Type[])null));
			installed = true;
			Debug.Print("[SC Gunship] Unlimited pilot queue installed; retired legacy cap hooks=" + num);
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Gunship] Unlimited queue installation failed: " + ex);
		}
	}

	public static void Before(object __instance, out List<Agent> __state)
	{
		__state = null;
		Mission current = Mission.Current;
		if (current != null && current.Mode == MissionMode.Battle && queued.GetValue(__instance) is List<Agent> { Count: not 0 } list)
		{
			QueueState orCreateValue = States.GetOrCreateValue(__instance);
			float currentTime = current.CurrentTime;
			int num = ((!(currentTime < orCreateValue.Next)) ? 1 : 0);
			if (num == 1)
			{
				orCreateValue.Next = currentTime + 0.25f;
			}
			if (list.Count > num)
			{
				__state = list.GetRange(num, list.Count - num);
				list.RemoveRange(num, list.Count - num);
			}
		}
	}

	public static Exception After(object __instance, Exception __exception, List<Agent> __state)
	{
		if (__state != null && __state.Count > 0 && queued.GetValue(__instance) is List<Agent> list)
		{
			list.InsertRange(0, __state);
		}
		return __exception;
	}

	static GunshipQueueScheduler()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
	}
}
