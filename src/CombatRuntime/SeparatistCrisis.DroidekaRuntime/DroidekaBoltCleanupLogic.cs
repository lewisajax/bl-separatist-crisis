using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.DroidekaRuntime
{
    // Converts only this droid's bolts to the engine's existing non-dropping impact reaction.
    internal sealed class DroidekaBoltCleanupLogic : MissionLogic
    {
        private sealed class Shot
        {
            internal Mission.Missile Missile;
            internal float Expires;
            internal float Launched;
            internal Vec3 Origin;
            internal Vec3 Velocity;
            internal bool Straight;
            internal bool Diagnosed;
        }
        private readonly Dictionary<int, Shot> _shots = new Dictionary<int, Shot>();
        private readonly HashSet<int> _impacts = new HashSet<int>();
        private readonly HashSet<Mission.Missile> _live = new HashSet<Mission.Missile>();
        private readonly List<int> _expired = new List<int>();
        private Harmony _patch;
        private float _nextSweep;
        private int _logs;
        private int _flightLogs;
        private const float Lifetime = 3f;
        internal static bool IsBolt(Mission.Missile missile)
        {
            if (missile == null || missile.ShooterAgent == null ||
                missile.ShooterAgent.Monster == null || missile.ShooterAgent.Monster.StringId != "droideka") return false;
            var item = missile.Weapon.Item;
            return item != null && (item.StringId == "droideka_runtime_red_bolt" || item.StringId == "droideka_test_bolts");
        }
        public override void EarlyStart()
        {
            base.EarlyStart();
            var method = AccessTools.Method(typeof(Mission), "HandleMissileCollisionReaction");
            if (method == null || method.GetParameters().Length != 12)
                throw new InvalidOperationException("Expected installed missile collision API.");
            _patch = new Harmony("SeparatistCrisis.DroidekaBoltCleanup");
            _patch.Patch(method, prefix: new HarmonyMethod(typeof(DroidekaBoltCleanupLogic), nameof(CollisionPrefix)));
            Mission.OnMissileRemovedEvent += Removed;
            RuntimeLog.Write("BOLT-CLEANUP-READY", "impact=BecomeInvisible lifetime=3s sweep=0.05s launchLine=straight frameCorrection=publicVelocity droid-only");
        }
        private static void CollisionPrefix(Mission __instance, int missileIndex,
            ref Mission.MissileCollisionReaction collisionReaction,
            Dictionary<int, Mission.Missile> ____missilesDictionary)
        {
            Mission.Missile missile;
            if (!____missilesDictionary.TryGetValue(missileIndex, out missile) || !IsBolt(missile)) return;
            var logic = __instance.GetMissionBehavior<DroidekaBoltCleanupLogic>();
            if (logic == null) return;
            logic._impacts.Add(missileIndex);
            // Damage has already been registered. Do not create an attached arrow or dropped weapon.
            // Keep PassThrough until native collision processing ends; retire it next mission sweep.
            if (collisionReaction == Mission.MissileCollisionReaction.Stick ||
                collisionReaction == Mission.MissileCollisionReaction.BounceBack)
                collisionReaction = Mission.MissileCollisionReaction.BecomeInvisible;
            if (logic._logs++ < 12)
                RuntimeLog.Write("BOLT-CLEANUP-IMPACT", "missile=" + missileIndex + " reaction=" + collisionReaction);
        }
        internal void RegisterStraightShot(Mission.Missile missile, Vec3 origin, Vec3 velocity)
        {
            if (!IsBolt(missile)) return;
            float now = Mission.CurrentTime;
            _shots[missile.Index] = new Shot { Missile = missile, Expires = now + Lifetime,
                Launched = now, Origin = origin, Velocity = velocity, Straight = true };
        }
        private void CorrectFlight(float now, float dt)
        {
            if (dt <= 0f || dt > 0.1f) return; // Let the next normal frame correct a hitch.
            foreach (var pair in _shots)
            {
                var shot = pair.Value;
                if (!shot.Straight || shot.Expires <= now || _impacts.Contains(pair.Key)) continue;
                var entity = shot.Missile.Entity;
                if (entity == null || !entity.WeakEntity.IsValid) continue;
                try
                {
                Vec3 expected = shot.Origin + shot.Velocity * (now - shot.Launched);
                Vec3 error = expected - shot.Missile.GetPosition();
                // Public native velocity update. Restore launch-line position and cancel the
                // next step of native gravity; never teleport geometry past collision checks.
                Vec3 velocity = shot.Velocity + error * (1f / dt);
                velocity.z += 0.5f * 9.806f * dt;
                shot.Missile.SetVelocity(ref velocity);
                if (!shot.Diagnosed && now - shot.Launched >= 0.3f && _flightLogs < 12)
                {
                    shot.Diagnosed = true;
                    _flightLogs++;
                    RuntimeLog.Write("BOLT-STRAIGHT-FLIGHT", "missile=" + pair.Key +
                        " age=" + (now - shot.Launched) + " launchLineError=" + error);
                }
                }
                catch (Exception ex)
                {
                    shot.Straight = false;
                    RuntimeLog.Write("BOLT-STRAIGHT-FAIL", "missile=" + pair.Key + " " + ex.Message);
                }
            }
        }
        private void Removed(int index) { _shots.Remove(index); _impacts.Remove(index); }
        public override void OnMissionTick(float dt)
        {
            base.OnMissionTick(dt);
            float now = Mission.CurrentTime;
            CorrectFlight(now, dt);
            if (now < _nextSweep) return;
            _nextSweep = now + 0.05f;
            _live.Clear();
            // Discover both the arm missiles and the backing crossbow shots.
            foreach (var missile in Mission.MissilesList)
            {
                if (!IsBolt(missile)) continue;
                _live.Add(missile);
                Shot shot;
                if (!_shots.TryGetValue(missile.Index, out shot) || !ReferenceEquals(shot.Missile, missile))
                    _shots[missile.Index] = new Shot { Missile = missile, Expires = now + Lifetime };
            }
            _expired.Clear();
            foreach (var pair in _shots)
                if (pair.Value.Expires <= now || _impacts.Contains(pair.Key)) _expired.Add(pair.Key);
            // Snapshot indices before removal callbacks change the tracking dictionary.
            foreach (int index in _expired)
            {
                Shot shot;
                if (!_shots.TryGetValue(index, out shot)) continue;
                _shots.Remove(index);
                bool impact = _impacts.Remove(index);
                // Validate exact object ownership; indices may be reused by the engine.
                if (!_live.Contains(shot.Missile)) continue;
                var entity = shot.Missile.Entity;
                if (entity != null && entity.WeakEntity.IsValid) entity.Remove(81);
                Mission.RemoveMissileAsClient(index);
                if (_logs++ < 12)
                    RuntimeLog.Write("BOLT-CLEANUP-REMOVE", "missile=" + index + " cause=" + (impact ? "impact" : "timeout"));
            }
        }
        protected override void OnEndMission()
        {
            Mission.OnMissileRemovedEvent -= Removed;
            if (_patch != null) _patch.UnpatchAll(_patch.Id);
            _shots.Clear(); _impacts.Clear(); _expired.Clear(); _live.Clear();
            base.OnEndMission();
        }
    }
}
