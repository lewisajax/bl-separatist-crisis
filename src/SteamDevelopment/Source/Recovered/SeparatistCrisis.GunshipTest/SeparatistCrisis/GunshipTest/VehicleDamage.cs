using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest;

public static class VehicleDamage
{
	private static bool installed;

	public static void Install()
	{
		if (installed)
		{
			return;
		}
		try
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(Mission), "MissileHitCallback");
			if (methodInfo == null)
			{
				throw new InvalidOperationException("Missile callback unavailable");
			}
			new Harmony("SeparatistCrisis.LAAT.HullDamage").Patch(methodInfo, null, new HarmonyMethod(typeof(VehicleDamage).GetMethod("Hit")));
			installed = true;
		}
		catch (Exception ex)
		{
			Debug.Print("[Gunships V11.7 Radio] hull damage hook unavailable: " + ex.Message);
		}
	}

	public static void Hit(Mission __instance, Agent attacker, Agent victim, GameEntity hitEntity, ref AttackCollisionData collisionData)
	{
		if (attacker == null || victim != null || hitEntity == null)
		{
			return;
		}
		try
		{
			__instance.GetMissionBehavior<GunshipLogic>()?.DamageHull(attacker, hitEntity, collisionData.MissileTotalDamage);
		}
		catch (Exception ex)
		{
			Debug.Print("[Gunships V11.7 Radio] hull damage: " + ex.Message);
		}
	}
}
