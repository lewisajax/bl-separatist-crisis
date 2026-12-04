using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Items
{
    internal sealed class SCBattleAudio : MissionLogic
    {
        private sealed class State
        {
            internal string? MainSaber, OffSaber;
            internal Agent.ActionCodeType Action;
            internal float Progress, LastShot = -10, LastContact = -10, LastRattle = -10;
            internal Vec3 Position;
            internal float Distance;
            internal SoundEvent? Hum;
        }

        private readonly Dictionary<Agent, State> _agents = new Dictionary<Agent, State>();
        private readonly List<SoundEvent> _oneShots = new List<SoundEvent>();
        private float _time, _poll;
        private static readonly string[] Reload = { "reload_a", "reload_b", "reload_c", "reload_d" };
        private static readonly string[] Rattle = { "clone_armor_rattle_a", "clone_armor_rattle_b", "clone_armor_rattle_c", "clone_armor_rattle_d", "clone_armor_rattle_e", "clone_armor_rattle_f" };
        private static readonly string[] Swing = { "saber_attack_a", "saber_attack_b", "saber_attack_c", "saber_attack_d" };
        private static readonly string[] Contact = { "saber_connect_a", "saber_connect_b", "saber_connect_c", "saber_connect_d" };
        private static readonly string[] Equip = { "saber_equip_a", "saber_equip_b" };
        private static readonly string[] Unequip = { "saber_unequip_a", "saber_unequip_b" };

        private State Track(Agent agent)
        {
            if (!_agents.TryGetValue(agent, out var state))
            {
                state = new State { Position = agent.Position };
                _agents.Add(agent, state);
            }
            return state;
        }

        private void Play(Agent agent, string[] variants)
        {
            if (_oneShots.Count >= 128) return;
            // Custom FMOD paths resolve through our strings bank, not Native's ID table.
            var sound = SoundEvent.CreateEventFromString("event:/sc/items/" + variants[MBRandom.RandomInt(variants.Length)], Mission.Scene);
            if (sound.IsValid && sound.PlayInPosition(agent.Position)) _oneShots.Add(sound);
            else sound.Release();
        }

        public override void OnAgentShootMissile(Agent shooter, EquipmentIndex slot, Vec3 position,
            Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
        {
            var item = shooter.Equipment[slot].Item;
            if (item == null || !SCAudioCatalog.Shots.TryGetValue(item.StringId, out var variants)) return;
            if (Mission.MainAgent != null && (shooter.Position - Mission.MainAgent.Position).LengthSquared > 10000) return;
            var state = Track(shooter);
            // Shotgun pellets share the firing callback; one sound per discharge.
            if (_time - state.LastShot < 0.025f) return;
            state.LastShot = _time;
            Play(shooter, variants);
        }

        public override void OnMeleeHit(Agent attacker, Agent victim, bool isCanceled, AttackCollisionData collisionData)
        {
            if (attacker == null || isCanceled) return;
            if (!IsSaber(attacker.WieldedWeapon.Item) && !IsSaber(victim?.WieldedWeapon.Item)) return;
            var state = Track(attacker);
            if (_time - state.LastContact < 0.08f) return;
            state.LastContact = _time;
            Play(attacker, Contact);
        }

        private static bool IsSaber(ItemObject? item) => item != null && SCAudioCatalog.Sabers.Contains(item.StringId);

        public override void OnMissionTick(float dt)
        {
            _time += dt;
            _poll += dt;
            if (_poll < 0.06f) return;
            _poll = 0;
            for (int i = _oneShots.Count - 1; i >= 0; i--)
                if (!_oneShots[i].IsPlaying()) { _oneShots[i].Release(); _oneShots.RemoveAt(i); }
            foreach (var agent in Mission.Agents)
            {
                if (!agent.IsHuman || !agent.IsActive()) continue;
                var state = Track(agent);
                var main = agent.WieldedWeapon.Item;
                var off = agent.WieldedOffhandWeapon.Item;
                string? saber = IsSaber(main) ? main!.StringId : null;
                string? offSaber = IsSaber(off) ? off!.StringId : null;
                bool near = Mission.MainAgent == null || (agent.Position - Mission.MainAgent.Position).LengthSquared < 10000;
                if (saber != state.MainSaber || offSaber != state.OffSaber)
                {
                    if (near)
                    {
                        if (state.MainSaber != null || state.OffSaber != null) Play(agent, Unequip);
                        if (saber != null || offSaber != null) Play(agent, Equip);
                    }
                    state.MainSaber = saber; state.OffSaber = offSaber;
                }
                bool humming = near && (saber != null || offSaber != null);
                if (humming && state.Hum == null)
                {
                    var hum = SoundEvent.CreateEventFromString("event:/sc/items/saber_idle_loop", Mission.Scene);
                    if (hum.IsValid && hum.PlayInPosition(agent.Position)) state.Hum = hum;
                    else hum.Release();
                }
                if (!humming) StopHum(state);
                state.Hum?.SetPosition(agent.Position);

                var action = agent.GetCurrentActionType(1);
                float progress = agent.GetCurrentActionProgress(1);
                bool began = action != state.Action || progress + 0.15f < state.Progress;
                if (near && began)
                {
                    if (action == Agent.ActionCodeType.Reload && main != null && SCAudioCatalog.Shots.ContainsKey(main.StringId)) Play(agent, Reload);
                    if (action == Agent.ActionCodeType.ReleaseMelee && humming) Play(agent, Swing);
                }
                state.Action = action; state.Progress = progress;
                float moved = (agent.Position - state.Position).Length;
                state.Position = agent.Position;
                var body = agent.SpawnEquipment[EquipmentIndex.Body].Item;
                bool close = Mission.MainAgent == null || (agent.Position - Mission.MainAgent.Position).LengthSquared < 144;
                if (close && moved > 0.005f && moved < 2 && agent.GetCurrentVelocity().LengthSquared > 0.04f && body != null && SCAudioCatalog.CloneArmor.Contains(body.StringId))
                {
                    state.Distance += moved;
                    if (state.Distance >= 1.2f && _time - state.LastRattle >= 0.32f)
                    {
                        state.Distance = 0; state.LastRattle = _time;
                        Play(agent, Rattle);
                    }
                }
                else state.Distance = 0;
            }
            // Removed/dead agents must not retain a looping sound or a managed reference.
            var removed = new List<Agent>();
            foreach (var pair in _agents)
                if (!pair.Key.IsActive()) { StopHum(pair.Value); removed.Add(pair.Key); }
            foreach (var agent in removed) _agents.Remove(agent);
        }

        private static void StopHum(State state)
        {
            if (state.Hum == null) return;
            state.Hum.Stop(); state.Hum.Release(); state.Hum = null;
        }

        public override void OnRemoveBehavior()
        {
            foreach (var state in _agents.Values) StopHum(state);
            foreach (var sound in _oneShots) { sound.Stop(); sound.Release(); }
            _agents.Clear(); _oneShots.Clear();
            base.OnRemoveBehavior();
        }
    }
}
