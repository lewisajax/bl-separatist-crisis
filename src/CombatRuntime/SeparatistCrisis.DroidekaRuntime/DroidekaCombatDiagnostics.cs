using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
namespace SeparatistCrisis.DroidekaRuntime
{
    internal sealed class DroidekaCombatDiagnostics
    {
        private sealed class Sample
        {
            internal Agent Agent;
            internal Action WeaponHandler;
            internal string LastState;
            internal int Transitions, Shots, WeaponChanges;
            internal bool Checked;
        }
        private readonly List<Sample> _samples = new List<Sample>();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private readonly int _processId = Process.GetCurrentProcess().Id;
        private double _sampleAt, _lastTick, _lastGapLog = -10;
        private bool? _focused;
        private int _focusChanges, _gapLogs;
        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
        private static bool IsDroid(Agent agent)
        {
            return agent != null && agent.Monster != null &&
                string.Equals(agent.Monster.StringId, "droideka", StringComparison.OrdinalIgnoreCase);
        }
        internal void AddAgent(Agent agent)
        {
            if (!IsDroid(agent) || _samples.Count >= 3) return;
            foreach (var existing in _samples) if (existing.Agent == agent) return;
            var sample = new Sample { Agent = agent };
            sample.WeaponHandler = () =>
            {
                if (++sample.WeaponChanges > 24) return;
                try
                {
                    var weapon = agent.WieldedWeapon;
                    RuntimeLog.Write("WEAPON-CHANGE", "agent=" + agent.Index +
                        " wielded=" + (weapon.Item == null ? "NONE" : weapon.Item.StringId));
                }
                catch (Exception ex) { RuntimeLog.Write("DIAGNOSTIC-FAIL", "weapon change " + ex.Message); }
            };
            agent.OnAgentWieldedItemChange += sample.WeaponHandler;
            _samples.Add(sample);
        }
        internal void Shot(Agent agent, TaleWorlds.Library.Vec3 position, TaleWorlds.Library.Vec3 velocity)
        {
            foreach (var sample in _samples)
            {
                if (sample.Agent != agent || ++sample.Shots > 12) continue;
                var ammo = agent.Equipment[EquipmentIndex.Weapon1].Item;
                RuntimeLog.Write("PROJECTILE-SHOT", "agent=" + agent.Index +
                    " flyingMesh=" + (ammo == null ? "NONE" : ammo.FlyingMeshName) +
                    " position=" + position + " velocity=" + velocity);
                return;
            }
        }
        internal void Tick(float dt)
        {
            if (_samples.Count == 0) return;
            double now = _clock.Elapsed.TotalSeconds;
            double gap = now - _lastTick;
            _lastTick = now;
            if (now < _sampleAt) return;
            _sampleAt = now + 0.25;
            try
            {
                uint foregroundId;
                GetWindowThreadProcessId(GetForegroundWindow(), out foregroundId);
                bool focused = foregroundId == (uint)_processId;
                if (_focused != focused && _focusChanges++ < 40)
                    RuntimeLog.Write("WINDOW-FOCUS", "gameFocused=" + focused + " foregroundProcessId=" + foregroundId);
                _focused = focused;
                if ((gap > 0.20 || dt > 0.15f) && now - _lastGapLog > 3 && _gapLogs++ < 24)
                {
                    _lastGapLog = now;
                    RuntimeLog.Write("FRAME-GAP", "wallSeconds=" + gap.ToString("F3") +
                        " missionDt=" + dt.ToString("F3") + " gameFocused=" + focused);
                }
                foreach (var sample in _samples)
                {
                    var agent = sample.Agent;
                    if (!agent.IsActive()) continue;
                    if (!sample.Checked)
                    {
                        sample.Checked = true;
                        foreach (var name in new[] { "act_ready_crossbow", "act_ready_continue_crossbow",
                            "act_release_crossbow", "act_reload_crossbow", "act_reload_crossbow_continue",
                            "act_2h_bash", "act_1h_bash" })
                        {
                            var action = ActionIndexCache.Create(name);
                            string clip = agent.ActionSet.GetAnimationName(in action);
                            RuntimeLog.Write("COMBAT-CLIP-CHECK", "agent=" + agent.Index + " action=" + name +
                                " clip=" + clip + " exists=" +
                                MBActionSet.CheckActionAnimationClipExists(agent.ActionSet, in action) +
                                " duration=" + MBAnimation.GetAnimationDuration(clip));
                        }
                    }
                    var weapon = agent.WieldedWeapon;
                    var action0 = agent.GetCurrentAction(0);
                    var action1 = agent.GetCurrentAction(1);
                    string state = (weapon.Item == null ? "NONE" : weapon.Item.StringId) +
                        "|" + weapon.Ammo + "|" + weapon.ReloadPhase + "|" + weapon.IsReloading +
                        "|" + action0.GetName() + "|" + action1.GetName();
                    if (state != sample.LastState && sample.Transitions++ < 160)
                    {
                        sample.LastState = state;
                        var target = agent.GetTargetAgent();
                        RuntimeLog.Write("COMBAT-TRANSITION", "agent=" + agent.Index + " state=" + state +
                            " clip0=" + agent.ActionSet.GetAnimationName(in action0) +
                            " clip1=" + agent.ActionSet.GetAnimationName(in action1) +
                            " targetDistance=" + (target == null ? "NONE" : (target.Position - agent.Position).Length.ToString()));
                    }
                }
            }
            catch (Exception ex) { RuntimeLog.Write("DIAGNOSTIC-FAIL", ex.Message); }
        }
        internal void Dispose()
        {
            foreach (var sample in _samples) sample.Agent.OnAgentWieldedItemChange -= sample.WeaponHandler;
            _samples.Clear();
        }
    }
}
