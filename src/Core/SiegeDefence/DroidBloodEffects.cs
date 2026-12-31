using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.SiegeDefence
{
	internal static class DroidBloodEffects
	{
		internal const string PatchId = "separatistcrisis.droid.blackblood";

		private static bool _attempted;

		private static bool _ready;

		private static int _enter;

		private static int _inside;

		private static int _exit;

		internal static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected Obj, but got Unknown
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Expected Obj, but got Unknown
			Harmony val = new Harmony("separatistcrisis.droid.blackblood");
			try
			{
				Type typeFromHandle = typeof(DefaultDamageParticleModel);
				MethodInfo methodInfo = AccessTools.DeclaredMethod(typeFromHandle, "GetMeleeAttackBloodParticles", (Type[])null, (Type[])null);
				MethodInfo methodInfo2 = AccessTools.DeclaredMethod(typeFromHandle, "GetMissileAttackParticle", (Type[])null, (Type[])null);
				if (methodInfo == null || methodInfo2 == null)
				{
					throw new MissingMethodException("Default damage particle model");
				}
				val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(DroidBloodEffects), "Melee", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(DroidBloodEffects), "Missile", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				MethodInfo methodInfo3 = AccessTools.Method(typeof(Agent), "CreateBloodBurstAtLimb", new Type[2]
				{
					typeof(sbyte),
					typeof(float)
				}, (Type[])null);
				if (methodInfo3 != null)
				{
					val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(DroidBloodEffects), "SuppressDroidLimbBlood", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			catch (Exception)
			{
				try
				{
					val.UnpatchAll("separatistcrisis.droid.blackblood");
				}
				catch
				{
				}
			}
		}

		internal static void Reset()
		{
			_attempted = false;
			_ready = false;
		}

		internal static bool IsDroidName(string race)
		{
			switch (race)
			{
			case "b1_droid":
			case "b2_droid":
			case "bx_droid":
			case "mg_droid":
			case "dka_droideka":
				return true;
			default:
				return false;
			}
		}

		internal static bool IsDroid(Agent victim)
		{
			if (victim == null || victim.Character == null)
			{
				return false;
			}
			string[] raceNames = TaleWorlds.Core.FaceGen.GetRaceNames();
			int race = victim.Character.Race;
			if (raceNames != null && race >= 0 && race < raceNames.Length)
			{
				return IsDroidName(raceNames[race]);
			}
			return false;
		}

		internal static bool TryGetParticles()
		{
			if (_attempted)
			{
				return _ready;
			}
			_attempted = true;
			try
			{
				_enter = ParticleSystemManager.GetRuntimeIdByName("sc_droid_black_blood_enter");
				_inside = ParticleSystemManager.GetRuntimeIdByName("sc_droid_black_blood_inside");
				_exit = ParticleSystemManager.GetRuntimeIdByName("sc_droid_black_blood_exit");
				int runtimeIdByName = ParticleSystemManager.GetRuntimeIdByName("psys_game_blood_sword_enter");
				int runtimeIdByName2 = ParticleSystemManager.GetRuntimeIdByName("psys_game_blood_sword_inside");
				int runtimeIdByName3 = ParticleSystemManager.GetRuntimeIdByName("psys_game_blood_sword_exit");
				_ready = ValidIds(_enter, _inside, _exit, runtimeIdByName, runtimeIdByName2, runtimeIdByName3);
			}
			catch
			{
				_ready = false;
			}
			return _ready;
		}

		internal static bool ValidIds(int a, int b, int c, int na, int nb, int nc)
		{
			if (a >= 0 && b >= 0 && c >= 0 && a != b && a != c && b != c && a != na && a != nb && a != nc && b != na && b != nb && b != nc && c != na && c != nb)
			{
				return c != nc;
			}
			return false;
		}

		public static void Melee(Agent victim, ref HitParticleResultData particleResultData)
		{
			if (IsDroid(victim) && TryGetParticles())
			{
				particleResultData.StartHitParticleIndex = _enter;
				particleResultData.ContinueHitParticleIndex = _inside;
				particleResultData.EndHitParticleIndex = _exit;
			}
		}

		public static void Missile(Agent victim, ref int __result)
		{
			if (IsDroid(victim) && TryGetParticles())
			{
				__result = _enter;
			}
		}

		public static bool SuppressDroidLimbBlood(Agent __instance)
		{
			return !IsDroid(__instance);
		}
	}
}
