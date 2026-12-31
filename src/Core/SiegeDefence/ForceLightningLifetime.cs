using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.SiegeDefence
{
	public sealed class ForceLightningLifetime : MissionLogic
	{
		private sealed class Effect
		{
			public GameEntity Entity;

			public WeakGameEntity Weak;

			public ParticleSystem Particle;

			public float Expires;
		}

		private readonly List<Effect> effects = new List<Effect>();

		private const string ParticleName = "psys_sc_force_lightning_a";

		internal static void Install()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected Obj, but got Unknown
			try
			{
				MethodInfo methodInfo = AccessTools.Method(typeof(Scene), "CreateBurstParticle", new Type[2]
				{
					typeof(int),
					typeof(MatrixFrame)
				}, (Type[])null);
				if (methodInfo == null)
				{
					throw new MissingMethodException("Scene.CreateBurstParticle");
				}
				new Harmony("separatistcrisis.v16.lightninglifetime").Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(ForceLightningLifetime), "BeforeBurst", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch (Exception ex)
			{
				Hooks.Log("Lightning lifetime hook unavailable: " + ex);
			}
		}

		public static bool BeforeBurst(Scene __instance, int __0, MatrixFrame __1)
		{
			if (__0 < 0 || __0 != ParticleSystemManager.GetRuntimeIdByName("psys_sc_force_lightning_a"))
			{
				return true;
			}
			Mission current = Mission.Current;
			if (current == null || current.Scene != __instance || current.MissionEnded)
			{
				return false;
			}
			ForceLightningLifetime missionBehavior = current.GetMissionBehavior<ForceLightningLifetime>();
			if (missionBehavior == null || missionBehavior.effects.Count >= 96)
			{
				return false;
			}
			Effect effect = new Effect();
			try
			{
				effect.Entity = GameEntity.CreateEmptyDynamic(__instance, isModifiableFromEditor: false);
				effect.Weak = effect.Entity.WeakEntity;
				effect.Entity.SetGlobalFrame(in __1);
				MatrixFrame boneLocalFrame = MatrixFrame.Identity;
				effect.Particle = ParticleSystem.CreateParticleSystemAttachedToEntity(__0, effect.Entity, ref boneLocalFrame);
				effect.Particle.SetDontRemoveFromEntity(value: false);
				effect.Particle.SetEnable(enable: true);
				effect.Expires = current.CurrentTime + 0.8f;
				missionBehavior.effects.Add(effect);
			}
			catch (Exception ex)
			{
				Stop(effect);
				Hooks.Log("Lightning creation failed: " + ex);
			}
			return false;
		}

		private static void Stop(Effect effect)
		{
			if (effect.Entity == null || !effect.Weak.IsValid)
			{
				return;
			}
			try
			{
				effect.Particle?.SetEnable(enable: false);
			}
			catch (Exception)
			{
			}
			try
			{
				effect.Entity.SetVisibilityExcludeParents(visible: false);
			}
			catch (Exception)
			{
			}
			try
			{
				effect.Entity.RemoveAllParticleSystems();
			}
			catch (Exception)
			{
			}
			try
			{
				effect.Entity.Remove(0);
			}
			catch (Exception ex4)
			{
				Hooks.Log("Lightning cleanup: " + ex4);
			}
		}

		public override void OnMissionTick(float dt)
		{
			for (int num = effects.Count - 1; num >= 0; num--)
			{
				if (!(Mission.CurrentTime < effects[num].Expires))
				{
					Effect effect = effects[num];
					effects.RemoveAt(num);
					Stop(effect);
				}
			}
		}

		protected override void OnEndMission()
		{
			foreach (Effect effect in effects)
			{
				Stop(effect);
			}
			effects.Clear();
			base.OnEndMission();
		}
	}
}
