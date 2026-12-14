using System;
using HarmonyLib;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.DroidekaRuntime
{
    // Standalone troop only. Uses public missile APIs; never invokes the legacy private firing delegate.
    internal sealed class DroidekaArmBlasterLogic : MissionLogic
    {
        private sealed class GunState
        {
            internal Agent Agent;
            internal float NextShot;
            internal int Barrel;
            internal int Shots;
            internal bool Disabled; internal readonly RollState Roll = new RollState(); internal bool? OldItemDisabled;
        }
        private readonly DroidekaRollDriver _rollDriver = new DroidekaRollDriver(); private readonly Dictionary<Agent,GunState> _registered = new Dictionary<Agent,GunState>(); private readonly List<GunState> _guns = new List<GunState>();
        private ItemObject _projectile;
        private int _sound = -1;
        private int _cursor;
        private bool _initialized;
        private const float Interval = 0.25f;
        private const float WalkSpeedLimit = 0.17f;
        private float _nextMovementUpdate;
        private const short EnergyReserve = 1000;
        private Harmony _nativeShotPatch;
        private int _nativeSuppressed;
        private const float MuzzleForward = 0.005f;
        private const float BarrelSeparation = 0.035f;
        private const string SoundName = "droideka/blaster/repeater";
        private static bool IsDroid(Agent agent)
        {
            return agent != null && agent.Monster != null &&
                agent.Monster.StringId == "droideka";
        }
        public override void EarlyStart()
        {
            base.EarlyStart();
            var method = AccessTools.Method(typeof(Mission), "OnAgentShootMissile",
                new Type[] { typeof(Agent), typeof(EquipmentIndex), typeof(Vec3), typeof(Vec3),
                    typeof(Mat3), typeof(bool), typeof(bool), typeof(int) });
            if (method == null) throw new InvalidOperationException("Installed native shooting callback missing.");
            _nativeShotPatch = new Harmony("SeparatistCrisis.DroidekaArmFireOnly");
            _nativeShotPatch.Patch(method, prefix: new HarmonyMethod(typeof(DroidekaArmBlasterLogic), nameof(NativeShotPrefix)));
            var speedMethod = AccessTools.Method(typeof(Agent), "SetMaximumSpeedLimit",
                new Type[] { typeof(float), typeof(bool) });
            if (speedMethod == null) throw new InvalidOperationException("Installed agent speed API missing.");
            _nativeShotPatch.Patch(speedMethod, prefix: new HarmonyMethod(typeof(DroidekaArmBlasterLogic), nameof(SpeedLimitPrefix)));
            RuntimeLog.Write("ARM-FIRE-ONLY", "native extra projectile suppressed for AI droideka crossbow only");
        }
        private static bool NativeShotPrefix(Mission __instance, Agent __0, EquipmentIndex __1)
        {
            if (!IsDroid(__0) || !__0.IsAIControlled || __1 == EquipmentIndex.None) return true;
            var item = __0.Equipment[__1].Item;
            if (item == null || item.StringId != "droideka_test_crossbow") return true;
            var logic = __instance.GetMissionBehavior<DroidekaArmBlasterLogic>();
            if (logic == null) return true;
            if (logic._nativeSuppressed++ < 6)
                RuntimeLog.Write("ARM-NATIVE-SHOT-SUPPRESSED", "agent=" + __0.Index);
            return false;
        }
        private static void SpeedLimitPrefix(Agent __instance, ref float __0, ref bool __1)
        {
            if (!IsDroid(__instance)) return;
            var logic = __instance.Mission == null ? null : __instance.Mission.GetMissionBehavior<DroidekaArmBlasterLogic>(); GunState gs; float limit = logic != null && logic._rollDriver.Ready && logic._registered.TryGetValue(__instance, out gs) ? gs.Roll.Speed : WalkSpeedLimit; float requested = __0;
            if (__1 && requested >= 0f)
                requested *= __instance.GetMaximumForwardUnlimitedSpeed();
            __0 = requested < 0f ? limit : Math.Min(requested, limit);
            __1 = false;
        }
        private static void MaintainEnergy(Agent agent)
        {
            var slot = agent.GetPrimaryWieldedItemIndex();
            if (slot == EquipmentIndex.None || agent.WieldedWeapon.Item == null ||
                agent.WieldedWeapon.Item.StringId != "droideka_test_crossbow") return;
            var ammo = agent.Equipment[EquipmentIndex.Weapon1];
            if (ammo.Item == null || ammo.Item.StringId != "droideka_test_bolts") return;
            // The hidden crossbow remains loaded; replenish native bookkeeping, never force an action.
            var weapon = agent.WieldedWeapon;
            if (weapon.Ammo < EnergyReserve / 2)
                agent.SetReloadAmmoInSlot(slot, EquipmentIndex.Weapon1, EnergyReserve);
            short phases = weapon.CurrentUsageItem.ReloadPhaseCount;
            if (agent.Equipment[slot].ReloadPhase != phases)
                agent.SetWeaponReloadPhaseAsClient(slot, phases);
            if (agent.Equipment[EquipmentIndex.Weapon1].Amount < EnergyReserve)
                agent.SetWeaponAmountInSlot(EquipmentIndex.Weapon1, EnergyReserve, true);
        }
        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            base.OnAgentBuild(agent, banner);
            if (!IsDroid(agent)) return;
            agent.SetMaximumSpeedLimit(WalkSpeedLimit, false);
            RuntimeLog.Write("DROID-SLOW-WALK", "agent=" + agent.Index + " absoluteSpeedLimit=" + WalkSpeedLimit);
            var gun = new GunState { Agent = agent }; _guns.Add(gun); _registered[agent] = gun;
        }
        private void Initialize()
        {
            _initialized = true;
            _projectile = MBObjectManager.Instance.GetObject<ItemObject>("droideka_runtime_red_bolt");
            try { _sound = SoundEvent.GetEventIdFromString(SoundName); }
            catch (Exception ex) { RuntimeLog.Write("BLASTER-SOUND-FAIL", ex.Message); }
            RuntimeLog.Write("ARM-BLASTER-READY", "projectile=" + (_projectile == null ? "MISSING" : _projectile.StringId) +
                " soundId=" + _sound + " interval=" + Interval + " sequence=L1,R1,L2,R2 bones=43,45 energy=infinite nativeShot=suppressed");
        }
        public override void OnMissionTick(float dt)
        {
            base.OnMissionTick(dt);
            if (_guns.Count == 0) return;
            if (Mission.CurrentTime >= _nextMovementUpdate)
            {
                _nextMovementUpdate = Mission.CurrentTime + 0.25f;
                foreach (var state in _guns)
                    if (state.Agent.IsActive()) { if (_rollDriver.Ready && state.Agent.IsAIControlled) _rollDriver.Update(state.Agent,state.Roll,ref state.OldItemDisabled,Mission.CurrentTime); else { if(state.OldItemDisabled.HasValue){state.Agent.IsItemUseDisabled=state.OldItemDisabled.Value;state.OldItemDisabled=null;state.Roll.Reset(Mission.CurrentTime);} state.Agent.SetMaximumSpeedLimit(WalkSpeedLimit, false); } }
            }
            if (!_initialized) Initialize();
            if (_projectile == null) return;
            // Bound work per frame and discard missed intervals rather than emitting a catch-up storm.
            int budget = 4;
            int visited = 0;
            float now = Mission.CurrentTime;
            while (visited++ < _guns.Count && budget > 0)
            {
                if (_cursor >= _guns.Count) _cursor = 0;
                var gun = _guns[_cursor++];
                var agent = gun.Agent;
                if (gun.Roll.BlocksFire || gun.Disabled || !agent.IsActive() ||
                    !agent.IsAIControlled || !agent.CombatActionsEnabled || agent.IsItemUseDisabled) continue;
                if (agent.WieldedWeapon.Item == null || agent.WieldedWeapon.Item.StringId != "droideka_test_crossbow") continue;
                try { MaintainEnergy(agent); }
                catch (Exception ex) { gun.Disabled = true; RuntimeLog.Write("ARM-ENERGY-FAIL", ex.ToString()); continue; }
                if (now < gun.NextShot) continue;
                if (agent.Formation != null && agent.Formation.FiringOrder == FiringOrder.FiringOrderHoldYourFire) continue;
                var target = agent.GetTargetAgent();
                if (target == null || !target.IsActive() || !agent.IsEnemyOf(target)) continue;
                var action = agent.GetCurrentActionType(1);
                if (action != Agent.ActionCodeType.ReadyRanged && action != Agent.ActionCodeType.ReleaseRanged &&
                    action != Agent.ActionCodeType.Reload) continue;
                short reserve = agent.Equipment[EquipmentIndex.Weapon1].Amount;
                if (reserve <= 0) continue;
                try
                {
                    var visuals = agent.AgentVisuals;
                    if (visuals == null || !visuals.IsValid()) continue;
                    sbyte bone = (sbyte)((gun.Barrel % 2 == 0) ? 43 : 45);
                    var local = visuals.GetBoneEntitialFrame(bone, false);
                    var world = visuals.GetGlobalFrame().TransformToParent(local);
                    Vec3 localOffset; switch (gun.Barrel) { case 0: localOffset = new Vec3(-0.00488f,0.26530f,0.13532f); break; case 1: localOffset = new Vec3(-0.10320f,0.26800f,0.07801f); break; case 2: localOffset = new Vec3(-0.01250f,0.28924f,0.07751f); break; default: localOffset = new Vec3(-0.05677f,0.29022f,0.04162f); break; }
                    
                    Vec3 position = world.TransformToParent(localOffset);
                    Vec3 direction = target.GetChestGlobalPosition() - position;
                    float distance = direction.Normalize();
                    if (distance < 4f || distance > 180f) continue;
                    Vec3 aim = agent.LookDirection;
                    aim.Normalize();
                    if (Vec3.DotProduct(aim, direction) < 0.94f) continue;
                    position += direction * MuzzleForward;
                    float collision;
                    if (Mission.Scene.RayCastForClosestEntityOrTerrain(position + direction * 0.10f,
                        target.GetChestGlobalPosition(), out collision) && collision < distance - MuzzleForward - 0.65f) continue;
                    var ammunition = new MissionWeapon(_projectile, null, null, (short)1);
                    var orientation = Mat3.CreateMat3WithForward(direction);
                    float speed = agent.WieldedWeapon.GetModifiedMissileSpeedForCurrentUsage();
                    if (speed < 1f) speed = 90f;
                    gun.NextShot = now + Interval;
                    var missile = Mission.AddCustomMissile(agent, ammunition, position, direction,
                        orientation, speed, speed, true, null);
                    if (missile == null)
                    {
                        RuntimeLog.Write("ARM-BLASTER-SPAWN-FAIL", "agent=" + agent.Index);
                        gun.Disabled = true;
                        continue;
                    }
                    // Keep this exact launch ray; no homing and no changes to normal arrows.
                    var cleanup = Mission.GetMissionBehavior<DroidekaBoltCleanupLogic>();
                    if (cleanup != null) cleanup.RegisterStraightShot(missile, position, direction * speed);
                    // Arm projectiles use inexhaustible energy; do not consume reserve ammunition.
                    if (_sound >= 0)
                    {
                        try { Mission.MakeSound(_sound, position, false, true, agent.Index, -1); }
                        catch (Exception ex)
                        {
                            _sound = -1;
                            RuntimeLog.Write("BLASTER-SOUND-FAIL", ex.Message);
                        }
                    }
                    if (gun.Shots++ < 12)
                        RuntimeLog.Write("ARM-BLASTER-SHOT", "agent=" + agent.Index + " barrel=" + gun.Barrel +
                            " bone=" + bone + " missile=" + missile.Index + " position=" + position +
                            " velocity=" + missile.GetVelocity() + " reserve=" + reserve + " loaded=" + agent.WieldedWeapon.Ammo + " phase=" + agent.WieldedWeapon.ReloadPhase);
                    gun.Barrel = (gun.Barrel + 1) % 4;
                    budget--;
                }
                catch (Exception ex)
                {
                    gun.Disabled = true;
                    RuntimeLog.Write("ARM-BLASTER-FAIL", "agent=" + agent.Index + " " + ex);
                }
            }
        }
        protected override void OnEndMission()
        {
            if (_nativeShotPatch != null) _nativeShotPatch.UnpatchAll(_nativeShotPatch.Id);
            _guns.Clear(); _registered.Clear();
            base.OnEndMission();
        }
    }
}


