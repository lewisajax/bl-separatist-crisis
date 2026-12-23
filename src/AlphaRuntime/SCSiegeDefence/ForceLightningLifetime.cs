using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
namespace SCSiegeDefence {
  public sealed class ForceLightningLifetime : MissionLogic {
    private readonly List<Effect> effects = new List<Effect>();
    private sealed class Effect { public GameEntity Entity=null!; public WeakGameEntity Weak; public float Expires; }
    private const string Particle="psys_sc_force_lightning_a";
    private const float Lifetime=0.8f; private const int MaxSimultaneousEffects=96;
    internal static void Install() {
      try {
        var method=AccessTools.Method(typeof(Scene),"CreateBurstParticle",new[]{typeof(int),typeof(MatrixFrame)});
        if(method==null) throw new MissingMethodException("Scene.CreateBurstParticle");
        new Harmony("separatistcrisis.v16.lightninglifetime").Patch(method,prefix:new HarmonyMethod(typeof(ForceLightningLifetime),nameof(BeforeBurst)));
      } catch(Exception e) { Hooks.Log("Lightning lifetime hook unavailable: "+e); }
    }
    public static bool BeforeBurst(Scene __instance,int particleId,MatrixFrame frame) {
      var mission=Mission.Current;
      if(mission==null||mission.Scene!=__instance||mission.MissionEnded) return true;
      var behavior=mission.GetMissionBehavior<ForceLightningLifetime>();
      if(behavior==null||particleId<0||particleId!=ParticleSystemManager.GetRuntimeIdByName(Particle)) return true;
      if(behavior.effects.Count>=MaxSimultaneousEffects)return false; // Visual-only cap; power damage is unaffected.
      GameEntity? entity=null;
      try {
        entity=GameEntity.CreateEmptyDynamic(__instance,false);
        entity.SetGlobalFrame(in frame);
        entity.AddParticleSystemComponent(Particle);
        behavior.effects.Add(new Effect{Entity=entity,Weak=entity.WeakEntity,Expires=mission.CurrentTime+Lifetime});
        return false;
      } catch(Exception e) {
        if(entity!=null) { try {entity.Remove(0);}catch{} }
        Hooks.Log("Lightning creation failed: "+e);
        return true;
      }
    }
    public override void OnMissionTick(float dt) {
      for(int i=effects.Count-1;i>=0;i--) {
        if(Mission.CurrentTime<effects[i].Expires)continue;
        var e=effects[i];effects.RemoveAt(i);
        try{if(e.Weak.IsValid)e.Entity.Remove(0);}catch(Exception ex){Hooks.Log("Lightning cleanup: "+ex);}
      }
    }
    protected override void OnEndMission() {effects.Clear();base.OnEndMission();}
  }
}