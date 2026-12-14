using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

// Sound-only cooldown. No particle emitters, bursts, FX entities or steam effects.
namespace SeparatistCrisis.BlasterCooldownFx
{
    public sealed class SubModule : MBSubModuleBase
    {
        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);
            if (mission != null)
                mission.AddMissionBehavior(new BlasterCooldownSoundOnly());
        }
    }

    public sealed class BlasterCooldownSoundOnly : MissionBehavior
    {
        private sealed class ReloadState
        {
            public string ItemId = "";
            public bool WasReloading;
        }

        public override MissionBehaviorType BehaviorType { get { return MissionBehaviorType.Other; } }
        private const string Hiss = "swsc/blaster/cooldown";
        private static readonly HashSet<string> SupportedWeapons = new HashSet<string>(StringComparer.Ordinal)
        {
            "swsc_test_blaster",
            "swsc_ee_4_blaster_carbine",
            "swsc_slavemaster_stun_carbine",
            "swsc_mk_ii_paladin_blaster_rifle",
            "swsc_il_25x_blaster",
            "swsc_dlt_19x_sniper_rifle",
            "swsc_dh_447_sniper_rifle",
            "swsc_shadow_repeater",
            "swsc_ee_3_blaster_carbine",
            "swsc_dl_18_pistol",
            "swsc_geonosian_sonic_blaster",
            "swsc_lj_50_concussion_rifle",
            "swsc_mon_calamari_spear_blaster",
            "swsc_q2_blaster_pistol",
            "swsc_quarren_spear_blaster",
            "swsc_relby_k23_blaster_pistol",
            "swsc_sci_fi_blaster_rifle",
            "swsc_worn_galactic_blaster"
        };

        private readonly Dictionary<Agent, ReloadState> _states = new Dictionary<Agent, ReloadState>();
        private readonly List<Agent> _obsoleteAgents = new List<Agent>();
        private int _soundId = -2;
        private float _cleanupTimer;

        private static bool IsReload(Agent agent, int channel)
        {
            try
            {
                var action = agent.GetCurrentAction(channel);
                string name = action.Index >= 0 ? action.GetName() ?? "" : "";
                return name.IndexOf("_reload", StringComparison.OrdinalIgnoreCase) >= 0
                    && name.IndexOf("reload_continue", StringComparison.OrdinalIgnoreCase) < 0;
            }
            catch { return false; }
        }

        public override void OnMissionTick(float deltaTime)
        {
            Mission mission = Mission;
            if (mission == null || mission.Scene == null || mission.MissionEnded || deltaTime <= 0f)
                return;

            foreach (Agent agent in mission.Agents)
            {
                if (agent == null || !agent.IsActive()) continue;

                ItemObject item;
                try { item = agent.WieldedWeapon.Item; }
                catch { continue; }
                if (item == null || !SupportedWeapons.Contains(item.StringId)) continue;

                ReloadState state;
                if (!_states.TryGetValue(agent, out state))
                {
                    state = new ReloadState();
                    _states[agent] = state;
                }
                if (state.ItemId != item.StringId)
                {
                    state.ItemId = item.StringId;
                    state.WasReloading = false;
                }

                bool reloading = IsReload(agent, 0) || IsReload(agent, 1);
                bool newReload = reloading && !state.WasReloading;
                state.WasReloading = reloading;
                if (!newReload) continue;

                try
                {
                    if (_soundId == -2)
                        _soundId = SoundEvent.GetEventIdFromString(Hiss);
                    if (_soundId >= 0)
                    {
                        // Sound at agent chest; no dependency on unreliable muzzle FX coordinates.
                        Vec3 position = agent.GetChestGlobalPosition();
                        mission.MakeSound(_soundId, position, false, false, -1, -1);
                    }
                }
                catch { }
            }

            _cleanupTimer += deltaTime;
            if (_cleanupTimer >= 5f)
            {
                _cleanupTimer = 0f;
                _obsoleteAgents.Clear();
                foreach (var pair in _states)
                    if (pair.Key == null || !pair.Key.IsActive()) _obsoleteAgents.Add(pair.Key);
                foreach (Agent agent in _obsoleteAgents) _states.Remove(agent);
            }
        }

        public override void OnMissionStateDeactivated()
        {
            _states.Clear();
            base.OnMissionStateDeactivated();
        }
    }
}
