using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest;

public static class CrewRestraints
{
	private static readonly Harmony HarmonyInstance;

	private static readonly HashSet<MethodBase> Patched;

	public static bool NoDisplacement(Agent victimAgent, ref bool __result)
	{
		if (victimAgent == null)
		{
			return true;
		}
		GunnerInput component = victimAgent.GetComponent<GunnerInput>();
		if (component == null || !component.Restrained)
		{
			return true;
		}
		__result = false;
		return false;
	}

	public static bool GuardShot(Mission __instance, Agent shooterAgent, ref Vec3 position, ref Vec3 velocity, ref Mat3 orientation)
	{
		if (shooterAgent == null)
		{
			return true;
		}
		GunnerInput component = shooterAgent.GetComponent<GunnerInput>();
		if (component == null || !component.Restrained)
		{
			return true;
		}
		Agent target = component.Target;
		if (target == null || !target.IsActive())
		{
			return false;
		}
		if (component.Bubble)
		{
			if (!component.BubbleReady)
			{
				return false;
			}
			position = component.BubbleMuzzle;
		}
		Vec3 chestGlobalPosition = target.GetChestGlobalPosition();
		Vec3 vec = chestGlobalPosition - position;
		float length = vec.Length;
		if (length < 0.3f || velocity.LengthSquared < 1f)
		{
			return false;
		}
		vec.Normalize();
		BodyFlags excludeBodyFlags = BodyFlags.CommonCollisionExcludeFlagsForMissile;
		if (__instance.Scene.RayCastForClosestEntityOrTerrain(position, chestGlobalPosition, out float collisionDistance, out WeakGameEntity _, 0.015f, excludeBodyFlags) && collisionDistance < length - 0.08f)
		{
			return false;
		}
		Agent agent = __instance.RayCastForClosestAgent(position, chestGlobalPosition, shooterAgent.Index, 0.04f, out var _);
		if (agent != null && agent != target && (agent.Team == null || shooterAgent.Team == null || !shooterAgent.Team.IsEnemyOf(agent.Team)))
		{
			return false;
		}
		Vec3 vec2 = velocity.NormalizedCopy();
		float num = Vec3.DotProduct(vec2, vec);
		if (component.Bubble && Vec3.DotProduct(component.BubbleForward, vec) < 0.995f)
		{
			return false;
		}
		if (num < 0.7f)
		{
			return false;
		}
		Vec3 v = Vec3.CrossProduct(vec2, vec);
		if (v.LengthSquared > 1E-06f)
		{
			v.Normalize();
			orientation.RotateAboutAnArbitraryVector(in v, (float)Math.Acos(Math.Max(-1f, Math.Min(1f, num))));
		}
		velocity = vec * velocity.Length;
		return true;
	}

	public static void Install()
	{
		MissionGameModels current = MissionGameModels.Current;
		if (current == null || current.AgentApplyDamageModel == null)
		{
			throw new InvalidOperationException("No mission damage model");
		}
		Type type = current.AgentApplyDamageModel.GetType();
		MethodInfo methodInfo = AccessTools.Method(typeof(Mission), "OnAgentShootMissile");
		if (methodInfo != null && !Patched.Contains(methodInfo))
		{
			HarmonyInstance.Patch(methodInfo, new HarmonyMethod(typeof(CrewRestraints).GetMethod("GuardShot")));
			Patched.Add(methodInfo);
		}
		string[] array = new string[3] { "DecideAgentKnockedBackByBlow", "DecideAgentKnockedDownByBlow", "DecideAgentDismountedByBlow" };
		foreach (string text in array)
		{
			MethodInfo methodInfo2 = AccessTools.Method(type, text);
			if (methodInfo2 == null || methodInfo2.IsAbstract)
			{
				throw new InvalidOperationException("Missing restraint hook " + text);
			}
			if (!Patched.Contains(methodInfo2))
			{
				HarmonyInstance.Patch(methodInfo2, new HarmonyMethod(typeof(CrewRestraints).GetMethod("NoDisplacement")));
				Patched.Add(methodInfo2);
				Debug.Print("[Gunships V11.7 Radio] scoped restraint hook " + methodInfo2.DeclaringType.FullName + "." + text);
			}
		}
	}

	static CrewRestraints()
	{
		HarmonyInstance = new Harmony("SeparatistCrisis.LAAT.CrewRestraints");
		Patched = new HashSet<MethodBase>();
	}
}
