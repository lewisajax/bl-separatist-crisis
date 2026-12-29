using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace SCNativeGuard;

public static class BlasterAudioOwnership
{
	private static bool installed;

	private static int flybyId = -1;

	private static readonly Harmony H = new Harmony("sc.blaster.audio.ownership");

	public static void Install()
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected Obj, but got Unknown
		if (installed)
		{
			return;
		}
		MethodInfo methodInfo = AccessTools.Method(typeof(Mission), "AddMissileSingleUsageAux", (Type[])null, (Type[])null);
		MethodInfo methodInfo2 = AccessTools.Method(typeof(Mission), "AddMissileAux", (Type[])null, (Type[])null);
		Type type = AccessTools.TypeByName("SeparatistCrisis.BlasterCooldownFx.BlasterCooldownSoundOnly");
		MethodInfo methodInfo3 = ((type == null) ? null : AccessTools.Method(type, "IsReload", (Type[])null, (Type[])null));
		Type type2 = AccessTools.TypeByName("SWScopedReticle.DonorAudio");
		Type type3 = AccessTools.TypeByName("SCCombatFix.Reload");
		if (methodInfo == null || methodInfo2 == null)
		{
			throw new InvalidOperationException("Missile audio ownership API changed.");
		}
		MethodInfo[] array = new MethodInfo[2] { methodInfo, methodInfo2 };
		foreach (MethodInfo methodInfo4 in array)
		{
			ParameterInfo[] parameters = methodInfo4.GetParameters();
			if (parameters.Length < 4 || parameters[2].ParameterType != typeof(Agent) || parameters[3].ParameterType != typeof(WeaponData).MakeByRefType())
			{
				throw new InvalidOperationException("Unexpected missile signature: " + methodInfo4.Name);
			}
		}
		HarmonyMethod val = new HarmonyMethod(typeof(BlasterAudioOwnership), "ExcludeOwnFlyby", (Type[])null);
		H.Patch((MethodBase)methodInfo, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		H.Patch((MethodBase)methodInfo2, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		if (methodInfo3 != null && type2 != null && type3 != null)
		{
			H.Patch((MethodBase)methodInfo3, (HarmonyMethod)null, new HarmonyMethod(typeof(BlasterAudioOwnership), "ExcludeDuplicateReload", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		}
		installed = true;
	}

	public static void ExcludeOwnFlyby(Agent __2, ref WeaponData __3)
	{
		if (__2 != null && __2.IsMainAgent && !GameNetwork.IsMultiplayer)
		{
			if (flybyId < 0)
			{
				flybyId = SoundManager.GetEventGlobalIndex("swsc/blaster/bolt_flyby");
			}
			if (flybyId >= 0 && __3.PassbySoundCode == flybyId)
			{
				__3.PassbySoundCode = -1;
			}
		}
	}

	public static void ExcludeDuplicateReload(Agent agent, ref bool __result)
	{
		if (__result && agent != null && agent.IsMainAgent && !GameNetwork.IsMultiplayer && agent.WieldedWeapon.Item?.StringId == "swsc_worn_galactic_blaster")
		{
			__result = false;
		}
	}

	static BlasterAudioOwnership()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
	}
}
