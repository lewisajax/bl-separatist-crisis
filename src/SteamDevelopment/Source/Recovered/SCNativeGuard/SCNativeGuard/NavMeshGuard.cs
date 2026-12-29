using System;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SCNativeGuard;

public static class NavMeshGuard
{
	private static bool _installed;

	private static int _caughtCount;

	public static void Install()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected Obj, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected Obj, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected Obj, but got Unknown
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected Obj, but got Unknown
		if (_installed)
		{
			return;
		}
		try
		{
			Harmony val = new Harmony("sc.nativeguard.navmesh");
			Type typeFromHandle = typeof(Scene);
			int num = 0;
			MethodInfo methodInfo = AccessTools.Method(typeFromHandle, "GetPathDistanceBetweenAIFaces", new Type[10]
			{
				typeof(int),
				typeof(int),
				typeof(Vec2),
				typeof(Vec2),
				typeof(float),
				typeof(float),
				typeof(float).MakeByRefType(),
				typeof(int[]),
				typeof(int),
				typeof(int)
			}, (Type[])null);
			if (methodInfo != null)
			{
				val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(NavMeshGuard), "PrefixGetPathDistance", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				num++;
			}
			HarmonyMethod val2 = new HarmonyMethod(typeof(NavMeshGuard), "PrefixGetPathBetweenFaces", (Type[])null);
			MethodInfo[] methods = typeFromHandle.GetMethods(BindingFlags.Instance | BindingFlags.Public);
			foreach (MethodInfo methodInfo2 in methods)
			{
				if (!(methodInfo2.Name != "GetPathBetweenAIFaces"))
				{
					ParameterInfo[] parameters = methodInfo2.GetParameters();
					if (parameters.Length >= 6 && parameters[0].ParameterType == typeof(int) && parameters[1].ParameterType == typeof(int))
					{
						val.Patch((MethodBase)methodInfo2, val2, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
						num++;
					}
				}
			}
			MethodInfo methodInfo3 = AccessTools.Method(typeFromHandle, "DoesPathExistBetweenFaces", new Type[3]
			{
				typeof(int),
				typeof(int),
				typeof(bool)
			}, (Type[])null);
			if (methodInfo3 != null)
			{
				val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(NavMeshGuard), "PrefixDoesPathExist", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				num++;
			}
			MethodInfo methodInfo4 = AccessTools.Method(typeFromHandle, "IsLineToPointClear", new Type[4]
			{
				typeof(int),
				typeof(Vec2),
				typeof(Vec2),
				typeof(float)
			}, (Type[])null);
			if (methodInfo4 != null)
			{
				val.Patch((MethodBase)methodInfo4, new HarmonyMethod(typeof(NavMeshGuard), "PrefixIsLineClear", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				num++;
			}
			MethodInfo methodInfo5 = AccessTools.Method(typeFromHandle, "GetLastPointOnNavigationMeshFromPositionToDestination", new Type[4]
			{
				typeof(int),
				typeof(Vec2),
				typeof(Vec2),
				typeof(int[])
			}, (Type[])null);
			if (methodInfo5 != null)
			{
				val.Patch((MethodBase)methodInfo5, new HarmonyMethod(typeof(NavMeshGuard), "PrefixLastPoint", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				num++;
			}
			_installed = true;
			Debug.Print("[SC Native Guard] NavMeshGuard installed (" + num + " Scene methods guarded).");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Native Guard] NavMeshGuard installation failed: " + ex);
		}
	}

	private static void LogCatch(string method, int f1, int f2)
	{
		int num = Interlocked.Increment(ref _caughtCount);
		if (num <= 10 || num % 250 == 0)
		{
			Debug.Print("[SC Native Guard] Blocked invalid navmesh face in " + method + " (faces=" + f1 + "," + f2 + ", total=" + num + ").");
		}
	}

	public static bool PrefixGetPathDistance(int startingAiFace, int endingAiFace, ref float distance, ref bool __result)
	{
		if (startingAiFace < 0 || endingAiFace < 0)
		{
			distance = float.MaxValue;
			__result = false;
			LogCatch("GetPathDistanceBetweenAIFaces", startingAiFace, endingAiFace);
			return false;
		}
		return true;
	}

	public static bool PrefixGetPathBetweenFaces(int startingFace, int endingFace, NavigationPath path, ref bool __result)
	{
		if (startingFace < 0 || endingFace < 0)
		{
			if (path != null)
			{
				path.Size = 0;
			}
			__result = false;
			LogCatch("GetPathBetweenAIFaces", startingFace, endingFace);
			return false;
		}
		return true;
	}

	public static bool PrefixDoesPathExist(int firstNavMeshFace, int secondNavMeshFace, ref bool __result)
	{
		if (firstNavMeshFace < 0 || secondNavMeshFace < 0)
		{
			__result = false;
			LogCatch("DoesPathExistBetweenFaces", firstNavMeshFace, secondNavMeshFace);
			return false;
		}
		return true;
	}

	public static bool PrefixIsLineClear(int startingFace, ref bool __result)
	{
		if (startingFace < 0)
		{
			__result = false;
			LogCatch("IsLineToPointClear", startingFace, -1);
			return false;
		}
		return true;
	}

	public static bool PrefixLastPoint(int startingFace, Vec2 position, ref Vec2 __result)
	{
		if (startingFace < 0)
		{
			__result = position;
			LogCatch("GetLastPointOnNavigationMeshFromPositionToDestination", startingFace, -1);
			return false;
		}
		return true;
	}
}
