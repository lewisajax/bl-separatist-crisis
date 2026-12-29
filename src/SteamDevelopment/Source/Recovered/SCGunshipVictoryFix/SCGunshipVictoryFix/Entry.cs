using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCGunshipVictoryFix;

public sealed class Entry : MBSubModuleBase
{
	private static bool _patched;

	private static Type _gunshipLogicType;

	private static MethodInfo _prepareShutdown;

	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		TryInstall();
	}

	protected override void OnBeforeInitialModuleScreenSetAsRoot()
	{
		base.OnBeforeInitialModuleScreenSetAsRoot();
		TryInstall();
	}

	private static void TryInstall()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		if (_patched)
		{
			return;
		}
		try
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(Mission), "set_MissionEnded", new Type[1] { typeof(bool) }, (Type[])null);
			if (methodInfo == null)
			{
				Debug.Print("[SC GunshipVictoryFix] Mission.set_MissionEnded (before native mission-object cleanup) not found.");
				return;
			}
			Harmony val = new Harmony("sc.gunship.victoryfix");
			val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(Entry), "PrefixMissionEnded", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			_patched = true;
			Debug.Print("[SC GunshipVictoryFix] Installed early GunshipLogic.PrepareShutdown hook on Mission.set_MissionEnded (before native mission-object cleanup).");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC GunshipVictoryFix] Install failed: " + ex.Message);
		}
	}

	private static void ShutdownGunshipsEarly(Mission mission)
	{
		if (mission == null || mission.MissionBehaviors == null)
		{
			return;
		}
		try
		{
			if (_gunshipLogicType == null)
			{
				_gunshipLogicType = AccessTools.TypeByName("SeparatistCrisis.GunshipTest.GunshipLogic");
			}
			if (_gunshipLogicType == null)
			{
				return;
			}
			if (_prepareShutdown == null)
			{
				_prepareShutdown = AccessTools.Method(_gunshipLogicType, "PrepareShutdown", (Type[])null, (Type[])null);
			}
			if (_prepareShutdown == null)
			{
				return;
			}
			foreach (MissionBehavior missionBehavior in mission.MissionBehaviors)
			{
				if (missionBehavior != null && _gunshipLogicType.IsInstanceOfType(missionBehavior))
				{
					Debug.Print("[SC GunshipVictoryFix] Running GunshipLogic.PrepareShutdown() before native MissionEnded setter.");
					_prepareShutdown.Invoke(missionBehavior, null);
					Debug.Print("[SC GunshipVictoryFix] Early GunshipLogic.PrepareShutdown() complete.");
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC GunshipVictoryFix] Early PrepareShutdown error: " + ex);
		}
	}

	private static bool PrefixMissionEnded(Mission __instance, bool __0)
	{
		if (__0 && __instance != null && !__instance.MissionEnded)
		{
			ShutdownGunshipsEarly(__instance);
		}
		return true;
	}
}
