using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCSiegeDefence;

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
        try
        {
            var method = AccessTools.Method(typeof(Scene), "CreateBurstParticle", new Type[] { typeof(int), typeof(MatrixFrame) });
            if (method == null) throw new MissingMethodException("Scene.CreateBurstParticle");
            new Harmony("separatistcrisis.v16.lightninglifetime").Patch(method, new HarmonyMethod(typeof(ForceLightningLifetime), "BeforeBurst"));
        }
        catch (Exception ex) { Hooks.Log("Lightning lifetime hook unavailable: " + ex); }
    }

    public static bool BeforeBurst(Scene __instance, int __0, MatrixFrame __1)
    {
        if (__0 < 0 || __0 != ParticleSystemManager.GetRuntimeIdByName(ParticleName)) return true;
        Mission current = Mission.Current;
        if (current == null || current.Scene != __instance || current.MissionEnded) return false;
        var behavior = current.GetMissionBehavior<ForceLightningLifetime>();
        if (behavior == null || behavior.effects.Count >= 96) return false;
        Effect effect = new Effect();
        try
        {
            effect.Entity = GameEntity.CreateEmptyDynamic(__instance, isModifiableFromEditor: false);
            effect.Weak = effect.Entity.WeakEntity;
            effect.Entity.SetGlobalFrame(in __1);
            MatrixFrame local = MatrixFrame.Identity;
            effect.Particle = ParticleSystem.CreateParticleSystemAttachedToEntity(__0, effect.Entity, ref local);
            effect.Particle.SetDontRemoveFromEntity(false);
            effect.Particle.SetEnable(true);
            effect.Expires = current.CurrentTime + 0.8f;
            behavior.effects.Add(effect);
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
        if (effect.Entity == null || !effect.Weak.IsValid) return;
        try { effect.Particle?.SetEnable(false); } catch (Exception) { }
        try { effect.Entity.SetVisibilityExcludeParents(false); } catch (Exception) { }
        try { effect.Entity.RemoveAllParticleSystems(); } catch (Exception) { }
        try { effect.Entity.Remove(0); } catch (Exception ex) { Hooks.Log("Lightning cleanup: " + ex); }
    }

    public override void OnMissionTick(float dt)
    {
        for (int i = effects.Count - 1; i >= 0; i--)
        {
            if (Mission.CurrentTime < effects[i].Expires) continue;
            var effect = effects[i];
            effects.RemoveAt(i);
            Stop(effect);
        }
    }

    protected override void OnEndMission()
    {
        foreach (var effect in effects) Stop(effect);
        effects.Clear();
        base.OnEndMission();
    }
}