using System;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;
using SeparatistCrisis.Entities;
using SeparatistCrisis.ObjectTypes;

namespace SeparatistCrisis.Abilities
{
    // Resolve effects on the mission thread. No scene scripts or delayed Agent references.
    public abstract class ForcePulse : BaseAbility
    {
        private float ready, next;
        protected ForcePulse(AbilityAgent agent, Ability options) : base(agent, options) { }

        internal static bool Live(Mission m, Agent? a)
        {
            return m != null && Mission.Current == m && !m.MissionEnded && !m.IsMissionEnding &&
                !m.MissionIsEnding && a != null && a.Index >= 0 &&
                ReferenceEquals(m.FindAgentWithIndex(a.Index), a) && a.IsHuman &&
                a.IsActive() && a.Health >= 1f && !a.IsFadingOut();
        }

        public override void OnTick(float dt)
        {
            var m = Mission.Current;
            var caster = AbilityAgent?.Agent;
            if (caster == null || !Live(m, caster) || m.InputManager == null || dt <= 0f) return;
            bool push = this is ForcePushAbility;
            bool choke = this is ForceChokeAbility;
            float now = m.CurrentTime;
            bool held = m.InputManager.IsKeyDown(InputKey.B);
            if (!push && !held)
            {
                if (IsActive) ready = now + 4f;
                IsActive = false;
                return;
            }
            if (now < ready || now < next || (push && !m.InputManager.IsKeyReleased(InputKey.B))) return;
            if (!IsActive) InformationManager.DisplayMessage(new InformationMessage(Options.Name));
            IsActive = !push;
            if (push) ready = now + 4f;
            next = now + .8f;
            float range = push ? 15f : 8f;
            var start = caster.GetChestGlobalPosition();
            var forward = caster.LookDirection;
            if (forward.Normalize() < .001f) return;
            var nearby = m.GetNearbyAgents(start.AsVec2, range, new MBList<Agent>());
            var candidates = nearby.Where(a => a != caster && Live(m,a) && a.Team != null &&
                caster.Team != null && caster.IsEnemyOf(a)).Distinct()
                .OrderBy(a => a.Position.DistanceSquared(start)).ToArray();
            int hits = 0;
            foreach (var a in candidates)
            {
                if (!Live(m, caster)) break;
                if (!Live(m, a) || !caster.IsEnemyOf(a)) continue;
                var end = a.GetChestGlobalPosition();
                var dir = end - start;
                float dist = dir.Normalize();
                if (dist < .01f || dist > range) continue;
                float dot = Vec3.DotProduct(forward, dir);
                if (dot < (push ? .86f : .6f) || (!push && dist*dist*(1f-dot*dot) > 1f)) continue;
                if (m.Scene.RayCastForClosestEntityOrTerrainFixedPhysics(start, end, out float obstacle) &&
                    obstacle < dist - .1f) continue;
                if (!choke && hits == 0)
                {
                    int fx = ParticleSystemManager.GetRuntimeIdByName(push ? "psys_sc_force_push_a" : "psys_sc_force_lightning_a");
                    if (fx >= 0) m.Scene.CreateBurstParticle(fx, new MatrixFrame(caster.LookRotation, start + forward * .45f));
                }
                Apply(caster, a, end, dir, push, choke);
                if (++hits >= (choke ? 1 : push ? 8 : 4)) break;
            }
            Debug.Print("[SC Force] " + GetType().Name + " targets=" + hits);
        }

        private static void Apply(Agent caster, Agent target, Vec3 end, Vec3 dir, bool push, bool choke)
        {
            var bone = target.Monster.PelvisBoneIndex;
            if (bone < 0 || caster.Monster.MainHandItemBoneIndex < 0) return;
            var hit = new Blow(caster.Index)
            {
                AttackType = AgentAttackType.Standard,
                DamageType = DamageTypes.Blunt, StrikeType = StrikeType.Thrust,
                BlowFlag = push && !target.HasMount ? BlowFlags.KnockDown : BlowFlags.None,
                BoneIndex = bone, VictimBodyPart = BoneBodyPartType.Abdomen,
                GlobalPosition = end, Direction = dir, SwingDirection = dir,
                BaseMagnitude = push ? 30f : 12f, InflictedDamage = push ? 10 : choke ? 2 : 25,
                DamageCalculated = true
            };
            hit.WeaponRecord.FillAsMeleeBlow(null, null, -1, -1);
            var collision = AttackCollisionData.GetAttackCollisionDataForDebugPurpose(
                false,false,false,true,false,false,false,false,false,false,false,false,
                CombatCollisionResult.StrikeAgent,-1,(int)hit.StrikeType,(int)hit.DamageType,
                bone,hit.VictimBodyPart,caster.Monster.MainHandItemBoneIndex,Agent.UsageDirection.AttackUp,
                -1,CombatHitResultFlags.NormalHit,1f,0f,0f,choke ? .85f : .25f,0f,0f,0f,0f,
                Vec3.Up,dir,end,Vec3.Zero,Vec3.Zero,target.Velocity,Vec3.Up);
            target.RegisterBlow(hit, collision);
        }
    }
}