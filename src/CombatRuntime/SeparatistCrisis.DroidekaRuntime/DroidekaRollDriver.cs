using System;
using System.IO;
using TaleWorlds.MountAndBlade;
namespace SeparatistCrisis.DroidekaRuntime
{
    internal sealed class DroidekaRollDriver
    {
        private const string Marker = "DroidekaV8Roll.enabled";
        private const float WheelCircumference = 1.51f;
        private readonly bool _requested = File.Exists(Path.Combine(Path.GetDirectoryName(typeof(DroidekaRollDriver).Assembly.Location), Marker));
        private bool _ready, _checked;
        private ActionIndexCache _fold, _roll, _brake, _deploy;
        internal bool Ready
        {
            get
            {
                if (!_requested) return false;
                if (!_checked)
                {
                    _checked = true;
                    try
                    {
                        _fold = ActionIndexCache.Create("act_swsc_droideka_v8_fold");
                        _roll = ActionIndexCache.Create("act_swsc_droideka_v8_roll");
                        _brake = ActionIndexCache.Create("act_swsc_droideka_v8_brake");
                        _deploy = ActionIndexCache.Create("act_swsc_droideka_v8_deploy");
                        _ready = _fold.Index > 0 && _roll.Index > 0 && _brake.Index > 0 && _deploy.Index > 0;
                        RuntimeLog.Write("ROLL-ASSETS", "ready=" + _ready);
                    }
                    catch (Exception ex) { RuntimeLog.Write("ROLL-ASSETS-FAIL", ex.Message); }
                }
                return _ready;
            }
        }
        private static float Distance(TaleWorlds.Library.Vec2 v)
        {
            return (float)Math.Sqrt(v.x*v.x+v.y*v.y);
        }
        private static bool ValidDistance(float d)
        {
            return !float.IsNaN(d) && !float.IsInfinity(d) && d >= 0f && d < 10000f;
        }
        private static float Clamp(float value, float low, float high)
        {
            return Math.Max(low, Math.Min(high, value));
        }
        private static float EnemyDistance(Agent agent, Agent enemy)
        {
            return enemy != null && enemy.IsActive() && agent.IsEnemyOf(enemy)
                ? Distance(enemy.Position.AsVec2-agent.Position.AsVec2) : float.PositiveInfinity;
        }
        private static float RollRate(Agent agent)
        {
            var velocity = agent.GetRealGlobalVelocity().AsVec2;
            float speed = Distance(velocity);
            return ValidDistance(speed) ? Clamp(speed/WheelCircumference, .05f, 4.5f) : 1f;
        }
        internal void Update(Agent agent, RollState state, ref bool? oldItemDisabled, float now)
        {
            if (!Ready || !agent.IsAIControlled) return;
            var formation = agent.Formation;
            float enemyDistance = EnemyDistance(agent, agent.GetTargetAgent());
            if (formation != null && formation.QuerySystem != null)
                enemyDistance = Math.Min(enemyDistance, EnemyDistance(agent, formation.QuerySystem.ClosestEnemyAgentReadOnly));
            float distance = enemyDistance;
            bool travel = false;
            if (formation != null)
            {
                var order = formation.GetReadonlyMovementOrderReference().OrderType;
                switch (order)
                {
                    case OrderType.Charge:
                    case OrderType.ChargeWithTarget:
                    case OrderType.Advance:
                        if (!ValidDistance(distance) && formation.TargetFormation != null)
                            distance = Distance(formation.TargetFormation.CachedAveragePosition-agent.Position.AsVec2);
                        travel = ValidDistance(distance);
                        break;
                    case OrderType.Move:
                    case OrderType.MoveToLineSegment:
                    case OrderType.MoveToLineSegmentWithHorizontalLayout:
                    case OrderType.FollowMe:
                    case OrderType.FallBack:
                    case OrderType.Retreat:
                        var delta = agent.GetTargetPosition()-agent.Position.AsVec2;
                        float move = Distance(delta);
                        if (formation.OrderPositionIsValid)
                            move = Distance(formation.GetOrderPositionOfUnit(agent).AsVec2-agent.Position.AsVec2);
                        if (ValidDistance(move))
                        {
                            distance = move;
                            if (order != OrderType.Retreat && order != OrderType.FallBack)
                                distance = Math.Min(distance, enemyDistance);
                            travel = true;
                        }
                        break;
                }
            }
            else travel = ValidDistance(enemyDistance) && agent.GetCurrentVelocity().LengthSquared > .01f;
            var current = agent.GetCurrentAction(0);
            if (current == _roll) state.RollPhase = Clamp(agent.GetCurrentActionProgress(0),0f,1f);
            bool seam = state.Mode == RollMode.Braking &&
                ((current == _brake && agent.GetCurrentActionProgress(0) >= .985f) ||
                 (current != _brake && now >= state.BrakeFinishAt));
            bool changed = state.Step(now, travel, distance, seam);
            if (state.BlocksFire)
            {
                if (!oldItemDisabled.HasValue) oldItemDisabled = agent.IsItemUseDisabled;
                agent.IsItemUseDisabled = true;
            }
            else if (oldItemDisabled.HasValue)
            {
                agent.IsItemUseDisabled = oldItemDisabled.Value;
                oldItemDisabled = null;
            }
            bool ok = true;
            if (changed)
            {
                state.InterruptedChecks = 0;
                if (state.Mode == RollMode.Folding)
                {
                    state.RollPhase = 0f;
                    ok = Play(agent, _fold, false, 0f, 1f, .10f);
                }
                else if (state.Mode == RollMode.Rolling)
                {
                    state.RollPhase = 0f;
                    ok = Play(agent, _roll, true, 0f, RollRate(agent), .06f);
                }
                else if (state.Mode == RollMode.Braking)
                {
                    float start = Clamp(state.RollPhase, 0f, .999f);
                    state.BrakeFinishAt = now + 1f-start;
                    ok = Play(agent, _brake, false, start, 1f, .02f);
                }
                else if (state.Mode == RollMode.Deploying)
                    ok = Play(agent, _deploy, false, 0f, 1f, .08f);
                RuntimeLog.Write("ROLL-STATE", "agent=" + agent.Index + " mode=" + state.Mode + " distance=" + distance + " speedCap=" + state.Speed);
            }
            else if (state.Mode == RollMode.Rolling)
            {
                if (current == _roll)
                {
                    state.InterruptedChecks = 0;
                    agent.SetCurrentActionSpeed(0, RollRate(agent));
                }
                else
                {
                    state.InterruptedChecks++;
                    ok = state.InterruptedChecks <= 3 && Play(agent,_roll,true,state.RollPhase,RollRate(agent),.05f);
                }
            }
            else if (state.Mode == RollMode.Folding || state.Mode == RollMode.Deploying)
            {
                var expected = state.Mode == RollMode.Folding ? _fold : _deploy;
                if (current == expected) state.InterruptedChecks = 0;
                else
                {
                    state.InterruptedChecks++;
                    float length = state.Mode == RollMode.Folding ? RollState.FoldSeconds : RollState.DeploySeconds;
                    ok = state.InterruptedChecks <= 3 && Play(agent,expected,false,Clamp((now-state.Since)/length,0f,.98f),1f,.05f);
                }
            }
            if (!ok)
            {
                RuntimeLog.Write("ROLL-ACTION-FAIL","agent=" + agent.Index + " mode=" + state.Mode);
                state.Reset(now);
                if (oldItemDisabled.HasValue) { agent.IsItemUseDisabled = oldItemDisabled.Value; oldItemDisabled = null; }
                _ready = false;
            }
            agent.SetMaximumSpeedLimit(state.Speed,false);
        }
        private static bool Play(Agent agent, ActionIndexCache action, bool cyclic, float start, float speed, float blend)
        {
            var flags = AnimFlags.anf_disable_foot_ik | AnimFlags.anf_disable_hand_ik;
            if (cyclic) flags |= AnimFlags.anf_cyclic;
            return agent.SetActionChannel(0,action,true,flags,0f,speed,blend,.10f,start);
        }
    }
}

