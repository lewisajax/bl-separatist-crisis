using System;
namespace SeparatistCrisis.DroidekaRuntime
{
    internal enum RollMode { Standing, Folding, Rolling, Braking, Deploying }
    internal sealed class RollState
    {
        internal const float EnterMeters = 80f, ExitMeters = 60f;
        internal const float FoldSeconds = 35f/30f, DeploySeconds = 38f/30f, RollSeconds = 1f;
        internal const float WalkSpeed = 0.17f, RollSpeed = 6.5f, CheckInterval = .25f;
        internal RollMode Mode { get; private set; }
        internal float Since { get; private set; } internal float RollPhase, BrakeFinishAt; internal int InterruptedChecks;
        internal bool BlocksFire { get { return Mode != RollMode.Standing; } }
        internal float Speed { get { return Mode == RollMode.Rolling ? RollSpeed : Mode == RollMode.Standing ? WalkSpeed : 0f; } }
        internal bool Step(float now, bool canTravel, float distance, bool rollAtSeam)
        {
            var next = Mode;
            bool approach = canTravel && !float.IsNaN(distance) && !float.IsInfinity(distance) && distance >= 0;
            bool stop = !approach || distance <= ExitMeters;
            switch (Mode)
            {
                case RollMode.Standing: if (approach && distance > EnterMeters) next = RollMode.Folding; break;
                case RollMode.Folding: if (now-Since >= FoldSeconds) next = stop ? RollMode.Deploying : RollMode.Rolling; break;
                case RollMode.Rolling: if (stop) next = RollMode.Braking; break;
                case RollMode.Braking: if (rollAtSeam || now-Since >= RollSeconds + CheckInterval) next = RollMode.Deploying; break;
                case RollMode.Deploying: if (now-Since >= DeploySeconds) next = RollMode.Standing; break;
            }
            if (next == Mode) return false;
            Mode = next; Since = now; return true;
        }
        internal void Reset(float now) { Mode=RollMode.Standing; Since=now; RollPhase=0f; BrakeFinishAt=0f; InterruptedChecks=0; }
    }
}


