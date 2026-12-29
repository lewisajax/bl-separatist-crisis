using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCNativeGuard;

public static class VehicleDeploymentLifecycle
{
	private static bool installed;

	private static int phaseHooks;

	private static readonly Harmony H = new Harmony("sc.vehicle.deployment.lifecycle");

	public static void Install()
	{
		if (!installed)
		{
			installed = true;
			Gate("SWBarc.BarcFormationAndGrip", "OnMissionTick");
			Gate("SWTC.Sound.AtrtGunBehavior", "OnMissionTick");
			Gate("SWTC.Sound.WalkerRigBehavior", "EngineLoop");
			Gate("SeparatistCrisis.GunshipTest.GunshipLogic", "OnMissionTick");
			Debug.Print("[SC Vehicle Deployment] phase hooks=" + phaseHooks);
		}
	}

	private static void Gate(string typeName, string method)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		try
		{
			Type type = AccessTools.TypeByName(typeName);
			MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, method, (Type[])null, (Type[])null));
			if (methodInfo == null)
			{
				Debug.Print("[SC Vehicle Deployment] missing " + typeName + "." + method);
				return;
			}
			H.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(VehicleDeploymentLifecycle), "Allow", (Type[])null)
			{
				priority = 800
			}, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			phaseHooks++;
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Vehicle Deployment] hook failed: " + typeName + "." + method + " " + ex.Message);
		}
	}

	public static bool Allow()
	{
		Mission current = Mission.Current;
		if (current != null)
		{
			return current.Mode != MissionMode.Deployment;
		}
		return true;
	}

	static VehicleDeploymentLifecycle()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
	}
}
