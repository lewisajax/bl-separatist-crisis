using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.Source.Missions;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.GunshipTest;

public sealed class CommandDefenseCampaign : CampaignBehaviorBase
{
    private float nextDay;
    private bool outstanding;
    private const float Cooldown = 25f;
    public override void RegisterEvents()
    {
        CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Register);
    }
    public override void SyncData(IDataStore data)
    {
        data.SyncData("sc_command_defense_next_day", ref nextDay);
        data.SyncData("sc_command_defense_outstanding", ref outstanding);
    }
    private void Register(CampaignGameStarter starter)
    {
        outstanding = false;
        // Disabled temporarily. Keep the behavior and save fields for future reactivation.
        try { SeparatistCrisis.Behaviors.SCFactionShipRefresh.Refresh(); }
        catch (Exception ex) { Debug.Print("[SC Fleet refresh] " + ex); }
    }
    private void Start()
    {
        if (outstanding || CampaignTime.Now.ToDays < nextDay) return;
        outstanding = true;
        try
        {
            CommandDefenseMission.Open(Succeeded, Finished);
            nextDay = (float)CampaignTime.Now.ToDays + Cooldown;
        }
        catch (Exception ex)
        {
            outstanding = false;
            InformationManager.DisplayMessage(new InformationMessage("Operation could not start: " + ex.Message));
            Debug.Print("[SC Operation] " + ex);
        }
    }
    private void Succeeded()
    {
        GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, 15000);
        InformationManager.DisplayMessage(new InformationMessage("Republic Command secured. Contract reward: 15,000 credits."));
    }
    private void Finished() { outstanding = false; }
}

public sealed class CommandDefenseMission : MissionLogic, IBattlePowerCalculationLogic
{
    public const string Name = "SCCommandDefense";
    public const string SceneName = "Alderaan_battlemap_06";
    private const int Troopers = 45, Jedi = 5;
    private const float HoverHeight = 2.0f;
    private readonly Action reward, finished;
    private readonly List<Agent> enemies = new List<Agent>();
    private readonly List<Agent> defenders = new List<Agent>();
    private readonly List<Vec3> posts = new List<Vec3>();
    private readonly List<Flyby> flybys = new List<Flyby>();
    private Team republic, cis;
    private Agent player, carrier, cockpit, command, boss, bossMount;
    private GameEntity ship;
    private MatrixFrame shipFrame;
    private Vec2 commandXY, enemyXY, axis, side, hoverXY;
    private float elapsed, nextOrder, waveReady, endingAt;
    private int wave, spawnedDroids, startupStage, startupIndex, pendingDroids;
    private float nextStartup, nextDroid, nextAmmo;
    private readonly float defenderPower, attackerPower;
    private static bool inputHookInstalled;
    private bool started, terminal, success, rewarded;
    private class Flyby { public GameEntity Entity; public float Phase; public int Side; public float CrashAt; public bool Wreck; public GameEntity Bolt; public Vec3 Position, ShotStart, ShotEnd; public float ShotAt = -10; }

    private CommandDefenseMission(Action reward, Action finished, float defenderPower, float attackerPower)
    {
        this.reward = reward; this.finished = finished;
        this.defenderPower = defenderPower; this.attackerPower = attackerPower;
    }

    // Native query totals include reserves and casualties; CasualtyHandler subtracts losses.
    public float GetTotalTeamPower(Team team) => team.Side == BattleSideEnum.Defender ? defenderPower :
        team.Side == BattleSideEnum.Attacker ? attackerPower : 0f;

    private static void InstallInputHook()
    {
        if (inputHookInstalled) return;
        var method = AccessTools.Method(typeof(MissionMainAgentController), "ControlTick");
        if (method == null) throw new InvalidOperationException("Passenger control hook unavailable.");
        new Harmony("SeparatistCrisis.CommandDefense.Passenger").Patch(method,
            postfix: new HarmonyMethod(typeof(CommandDefenseMission), nameof(AfterPassengerInput)));
        inputHookInstalled = true;
    }

    public static void AfterPassengerInput()
    {
        var operation = Mission.Current?.GetMissionBehavior<CommandDefenseMission>();
        if (operation != null) operation.LockPassengerInput();
    }

    private void LockPassengerInput()
    {
        if (player == null || !player.IsActive() || carrier == null || player.MountAgent != carrier) return;
        player.MovementInputVector = Vec2.Zero;
        player.MovementFlags &= ~Agent.MovementControlFlag.MoveMask;
        player.EventControlFlags &= ~(Agent.EventControlFlag.Dismount | Agent.EventControlFlag.Mount |
            Agent.EventControlFlag.Rear | Agent.EventControlFlag.Jump | Agent.EventControlFlag.DoubleTapToDirectionMask);
    }
    public static void Open(Action reward, Action finished)
    {
        var rec = new MissionInitializerRecord(SceneName) { PlayingInCampaignMode = false, DamageToFriendsMultiplier = 0f, DamageFromPlayerToFriendsMultiplier = 0f };
        var hero = CharacterObject.PlayerCharacter;
        var clone = Troop("republic_clone_trooper");
        var jedi = Troop("sc_jedi_consular");
        var droid = Troop("separatist_b1_battle_droid");
        var friendly = new CustomBattleCombatant(new TextObject("Republic Command"), clone.Culture, Hero.MainHero.Clan.Banner, default(BattleEnvironment)) { Side = BattleSideEnum.Defender };
        var hostile = new CustomBattleCombatant(new TextObject("Droid Army"), droid.Culture, new Banner(), default(BattleEnvironment)) { Side = BattleSideEnum.Attacker };
        var pilot = Troop("swsc_clone_laat_cockpit");
        friendly.AddCharacter(hero, 1); friendly.AddCharacter(clone, Troopers); friendly.AddCharacter(jedi, Jedi); friendly.AddCharacter(pilot, 1);
        hostile.AddCharacter(droid, 201); friendly.SetGeneral(hero); hostile.SetGeneral(droid);
        MissionState.OpenNew(Name, rec, mission => new MissionBehavior[] {
            new MissionCombatantsLogic(new IBattleCombatant[] { friendly, hostile }, friendly, friendly, hostile, Mission.MissionTeamAITypeEnum.NoTeamAI, false),
            new CasualtyHandler(),
            new MissionOptionsComponent(),
            new AgentHumanAILogic(),
            new CustomBattleAgentLogic(),
            new CommandDefenseMission(reward, finished, hero.GetPower() + clone.GetPower() * Troopers + jedi.GetPower() * Jedi + pilot.GetPower(), droid.GetPower() * 201),
            ViewCreator.CreateMissionSingleplayerEscapeMenu(false),
            ViewCreator.CreateOptionsUIHandler(),
            ViewCreator.CreateMissionAgentStatusUIHandler(mission),
            ViewCreator.CreateMissionMainAgentEquipmentController(mission),
            ViewCreator.CreateSingleplayerMissionKillNotificationUIHandler()
        }, true, true);
    }
    private static CharacterObject Troop(string id) => MBObjectManager.Instance.GetObject<CharacterObject>(id) ?? throw new InvalidOperationException("Missing troop: " + id);
    private static ItemObject Item(string id) => MBObjectManager.Instance.GetObject<ItemObject>(id) ?? throw new InvalidOperationException("Missing item: " + id);
    private void Say(string text) => InformationManager.DisplayMessage(new InformationMessage(text));
    private Vec3 Ground(Vec2 xy)
    {
        return new Vec3(xy.x, xy.y, Mission.Scene.GetTerrainHeight(xy) + 0.12f);
    }
    private bool Valid(Vec2 xy)
    {
        if (!Mission.IsPositionInsideBoundaries(xy)) return false;
        Vec3 p = Ground(xy);
        return !float.IsNaN(p.z) && !float.IsInfinity(p.z) && Mission.Scene.GetNavigationMeshForPosition(in p) != UIntPtr.Zero;
    }
    private Vec2 FindGround(Vec2 center, int seed, float radius = 45f)
    {
        if (Valid(center)) return center;
        for (float r = 2; r <= radius; r += 2)
            for (int k = 0; k < 16; k++) {
                float a = (seed + k) * 0.3926991f;
                Vec2 p = center + new Vec2((float)Math.Cos(a), (float)Math.Sin(a)) * r;
                if (Valid(p)) return p;
            }
        throw new InvalidOperationException("No navigable ground near " + center);
    }
    private Agent Spawn(CharacterObject troop, Team team, Equipment gear, Vec3 where, Vec2 direction, bool humanPlayer = false, bool assignFormation = true)
    {
        var build = new AgentBuildData(new BasicBattleAgentOrigin(troop)).Team(team)
            .Controller(humanPlayer ? AgentControllerType.Player : AgentControllerType.AI)
            .Equipment(gear).FixedEquipment(true).InitialPosition(in where).InitialDirection(in direction);
        if (!humanPlayer && assignFormation)
        {
            var formation = team.GetFormation(gear[EquipmentIndex.Horse].Item != null ? FormationClass.Cavalry : FormationClass.Infantry);
            if (formation != null) build.Formation(formation);
        }
        var a = Mission.SpawnAgent(build);
        if (a == null) throw new InvalidOperationException("Could not spawn " + troop.StringId);
        a.WieldInitialWeapons();
        return a;
    }
    private static Equipment Gear(CharacterObject troop) => new Equipment(troop.FirstBattleEquipment);
    private GameEntity Visual(string mesh)
    {
        MetaMesh copy = MetaMesh.GetCopy(mesh, showErrors: true, mayReturnNull: true);
        if (copy == null) throw new InvalidOperationException("Missing mission mesh " + mesh);
        var entity = GameEntity.CreateEmpty(Mission.Scene, false, false, false);
        entity.SetMobility(GameEntity.Mobility.Dynamic);
        entity.AddMultiMesh(copy);
        return entity;
    }
    private static MatrixFrame Frame(Vec3 pos, Vec2 heading)
    {
        MatrixFrame f = MatrixFrame.Identity; f.origin = pos;
        // Use the same local-forward convention as the operational LAAT.
        Vec2 forward = new Vec2(VehicleFacing.LocalForward(heading.x), VehicleFacing.LocalForward(heading.y)); forward.Normalize();
        f.rotation.f = new Vec3(forward.x, forward.y, 0f);
        f.rotation.s = new Vec3(forward.y, -forward.x, 0f);
        f.rotation.u = new Vec3(0, 0, 1);
        return f;
    }
    public override void AfterStart()
    {
        nextStartup = 0.5f;
        Debug.Print("[SC Operation] Native battle startup complete; waiting for first mission ticks.");
    }
    private void AdvanceStartup()
    {
        nextStartup = elapsed + 0.15f;
        if (startupStage == 0)
        {
            InstallInputHook();
            republic = Mission.DefenderTeam; cis = Mission.AttackerTeam;
            if (republic == null || cis == null || Mission.PlayerTeam != republic)
                throw new InvalidOperationException("Native mission teams not initialized.");
            commandXY = FindGround(new Vec2(616.604f, 894.850f), 0);
            enemyXY = FindGround(new Vec2(795.774f, 884.745f), 2);
            axis = enemyXY - commandXY; axis.Normalize(); side = new Vec2(-axis.y, axis.x);
            hoverXY = FindGround(commandXY - axis * 14f, 3);
            var hero = CharacterObject.PlayerCharacter;
            Equipment eq = Gear(hero);
            for (int i = 0; i < 4; i++) eq[(EquipmentIndex)i] = EquipmentElement.Invalid;
            eq[EquipmentIndex.Horse] = new EquipmentElement(Item("swsc_command_passenger_mount")); eq[EquipmentIndex.HorseHarness] = EquipmentElement.Invalid;
            eq[EquipmentIndex.Weapon0] = new EquipmentElement(Item("swsc_gingy_z_6_cannon_sc_command"));
            eq[EquipmentIndex.Weapon1] = new EquipmentElement(Item("sc_command_defense_bolts"));
            Vec2 safe = FindGround(hoverXY - axis * 3f, 4);
            player = Spawn(hero, republic, eq, Ground(safe), axis, true);
            if (Mission.MainAgent != player) Mission.MainAgent = player;
            player.SetMortalityState(Agent.MortalityState.Invulnerable);
            carrier = player.MountAgent;
            if (carrier == null) throw new InvalidOperationException("Passenger carrier failed to spawn.");
            carrier.SetMortalityState(Agent.MortalityState.Invulnerable);
            carrier.SetMaximumSpeedLimit(0f, false);
            carrier.SetIsPhysicsForceClosed(true);
            carrier.SetExcludedFromGravity(true, false);
            carrier.AgentVisuals.GetEntity().SetVisibilityExcludeParents(false);
            player.SetExcludedFromGravity(true, false);
            player.SetIsPhysicsForceClosed(true);
            LockPassengerInput();
            Debug.Print("[SC Operation] Player spawned on navigable ground.");
            startupStage++; nextStartup = elapsed + 0.5f;
        }
        else if (startupStage == 1)
        {
            Vec3 origin = Ground(hoverXY); origin.z += HoverHeight;
            ship = Visual("sc_laat_v4_airframe");
            shipFrame = Frame(origin, axis); ship.SetGlobalFrame(in shipFrame);
            PlacePassenger();
            var pilot = Troop("swsc_clone_laat_cockpit");
            cockpit = Spawn(pilot, republic, Gear(pilot), Ground(hoverXY), axis, false, false);
            cockpit.SetIsAIPaused(true);
            cockpit.SetMaximumSpeedLimit(0f, false);
            cockpit.SetIsPhysicsForceClosed(true);
            cockpit.SetExcludedFromGravity(true, false);
            cockpit.SetMortalityState(Agent.MortalityState.Invulnerable);
            MoveCockpit();
            cockpit.SetActionChannel(0, ActionIndexCache.Create("act_sit_1"), true);
            Debug.Print("[SC Operation] Player boarded LAAT at low altitude.");
            startupStage++;
        }
        else if (startupStage == 2)
        {
            int limit = Math.Min(startupIndex + 5, Troopers + Jedi);
            for (; startupIndex < limit; startupIndex++)
            {
                int i = startupIndex;
                Vec2 p = FindGround(commandXY + side * ((i % 10 - 4.5f) * 2.1f) - axis * ((i / 10) * 2.4f), i, 12);
                var t = Troop(i < Troopers ? "republic_clone_trooper" : "sc_jedi_consular");
                var agent = Spawn(t, republic, Gear(t), Ground(p), axis);
                defenders.Add(agent); posts.Add(Ground(p));
                Hold(agent, Ground(p), false);
                if (i == Troopers + Jedi - 1) command = agent;
            }
            if (startupIndex == Troopers + Jedi)
            {
                Debug.Print("[SC Operation] All 50 defenders spawned.");
                startupIndex = 0; startupStage++;
            }
        }
        else if (startupStage == 3)
        {
            int i = startupIndex++;
            var f = new Flyby { Entity = Visual(i < 3 ? "sc_laat_v4_airframe" : "swsc_sith_vehicle_visual"),
                Phase = i * 1.0472f, Side = i < 3 ? 1 : -1, CrashAt = (i == 1 ? 38 : i == 4 ? 62 : i == 5 ? 90 : float.MaxValue) };
            Vec2 xy = (commandXY + enemyXY) * 0.5f + axis * (float)Math.Cos(f.Phase) * 106f + side * (float)Math.Sin(f.Phase) * 78f;
            Vec3 p = Ground(xy); p.z += 55f;
            MatrixFrame initial = Frame(p, axis); f.Entity.SetGlobalFrame(in initial); f.Position = p;
            f.Bolt = Visual(i < 3 ? "blaster_bolt_medium_blue" : "blaster_bolt_medium_red"); f.Bolt.SetVisibilityExcludeParents(false); flybys.Add(f);
            if (startupIndex == 6)
            {
                Debug.Print("[SC Operation] Flyby visuals initialized.");
                startupStage++;
            }
        }
        else
        {
            started = true; NextWave();
            Debug.Print("[SC Operation] Combat phase started.");
            Say("DEFEND REPUBLIC COMMAND | 45 clone troopers and 5 Jedi hold the line. Destroy the droid advance. Use V for full-auto if needed.");
        }
    }
    private Vec3 Seat(MatrixFrame f)
    {
        // Handheld Z-6 uses the open starboard cargo station, not the enclosed bubble turret.
        var s = CrewLayout.Slots[1];
        return f.origin + f.rotation.s * s.X + f.rotation.f * s.Y + f.rotation.u * s.Z;
    }
    private void PlacePassenger()
    {
        if (carrier == null || !carrier.IsActive() || player.MountAgent != carrier)
            throw new InvalidOperationException("Passenger no longer mounted.");
        Vec3 target = Seat(shipFrame);
        // Move the native mount, never the player. It carries the rider through native animation/camera.
        if ((carrier.Position - target).LengthSquared > 0.0004f) carrier.TeleportToPosition(target);
        Vec2 outward = shipFrame.rotation.s.AsVec2;
        carrier.SetMovementDirection(in outward);
        LockPassengerInput();
    }
    private void MoveCockpit()
    {
        if (cockpit == null || !cockpit.IsActive()) return;
        var seat = VehicleProfile.CockpitSeat("swsc_clone_gunship_pilot");
        Vec3 pos = shipFrame.origin + shipFrame.rotation.s * seat.X + shipFrame.rotation.f * seat.Y + shipFrame.rotation.u * seat.Z;
        if ((cockpit.Position - pos).LengthSquared > 0.0004f) cockpit.TeleportToPosition(pos);
        Vec2 nose = -shipFrame.rotation.f.AsVec2;
        cockpit.SetMovementDirection(in nose);
        cockpit.LookDirection = new Vec3(nose.x, nose.y, 0f);
    }
    private void NextWave()
    {
        wave++;
        if (wave <= 4)
        {
            pendingDroids = 50;
            nextDroid = elapsed + 0.15f;
            Say("Droid wave " + wave + "/4 approaching.");
        }
        else
        {
            var pilot = Troop("sc_atst_pilot");
            var droid = Troop("separatist_b1_battle_droid");
            var e = Gear(droid); var p = Gear(pilot);
            for (int i = 0; i < 4; i++) e[(EquipmentIndex)i] = p[(EquipmentIndex)i];
            e[EquipmentIndex.Horse] = p[EquipmentIndex.Horse]; e[EquipmentIndex.HorseHarness] = p[EquipmentIndex.HorseHarness];
            // Existing AT-ST control weapon and walker mechanics; CIS B1 pilot, no clone roster impact.
            Vec2 pos = FindGround(enemyXY + axis * 8f, 5);
            boss = Spawn(droid, cis, e, Ground(pos), -axis);
            bossMount = boss.MountAgent;
            if (bossMount == null) throw new InvalidOperationException("AT-ST mount did not spawn.");
            bossMount.BaseHealthLimit = 2200f; bossMount.HealthLimit = 2200f; bossMount.Health = 2200f;
            boss.BaseHealthLimit = 500f; boss.HealthLimit = 500f; boss.Health = 500f;
            enemies.Add(boss);
            Say("FINAL WAVE | AT-ST approaching! Gunship descending to the command line.");
        }
    }
    private void SpawnDroidBatch()
    {
        if (pendingDroids <= 0 || elapsed < nextDroid) return;
        nextDroid = elapsed + 0.15f;
        var droid = Troop("separatist_b1_battle_droid");
        for (int j = 0; j < 5 && pendingDroids > 0; j++)
        {
            int i = 50 - pendingDroids;
            Vec2 p = FindGround(enemyXY + side * ((i % 10 - 4.5f) * 2.0f) + axis * (i / 10 * 2.5f), i, 12);
            var agent = Spawn(droid, cis, Gear(droid), Ground(p), -axis);
            enemies.Add(agent); spawnedDroids++; pendingDroids--;
        }
        if (pendingDroids == 0) { Debug.Print("[SC Operation] Droid wave fully deployed: " + spawnedDroids); Say(spawnedDroids + "/200 droids deployed."); }
    }
    private void Hold(Agent a, Vec3 p, bool noAttack)
    {
        if (a == null || !a.IsActive()) return;
        var wp = new WorldPosition(Mission.Scene, p);
        a.SetScriptedPosition(ref wp, false, noAttack ? Agent.AIScriptedFrameFlags.NoAttack | Agent.AIScriptedFrameFlags.DoNotRun : Agent.AIScriptedFrameFlags.None);
    }
    public override void OnPreMissionTick(float dt)
    {
        if (!terminal) LockPassengerInput();
        // Keep the carrier at its station while the staged defender/flyby setup runs.
        if ((!started || terminal) && ship != null && carrier != null && carrier.IsActive() && player != null && player.IsActive() && player.MountAgent == carrier)
        {
            try { PlacePassenger(); MoveCockpit(); }
            catch (Exception ex) { Debug.Print("[SC Operation] carrier update: " + ex); Finish(false, "Passenger carrier failed."); }
        }
    }
    public override void OnMissionTick(float dt)
    {
        elapsed += dt;
        if (terminal) { if (elapsed >= endingAt) Mission.EndMission(); return; }
        try
        {
            if (!started) { if (elapsed >= nextStartup) AdvanceStartup(); return; }
            SpawnDroidBatch();
            FlyPlayer(dt);
            UpdateFlybys(dt);
            if (elapsed < nextOrder) return;
            nextOrder = elapsed + 0.5f;
            for (int i = 0; i < defenders.Count; i++) Hold(defenders[i], posts[i], false);
            foreach (Agent a in enemies)
                if (a.IsActive()) {
                    var goal = commandXY + side * ((a.Index % 8 - 3.5f) * 2f) + axis * 4f;
                    if ((a.Position.AsVec2 - commandXY).Length > 14f)
                        Hold(a, Ground(FindGround(goal, a.Index, 14)), wave <= 4);
                    else { a.DisableScriptedMovement(); if (command.IsActive()) a.SetTargetAgent(command); }
                }
            if (!command.IsActive()) { Finish(false, "Command position lost."); return; }
            bool alive = enemies.Any(a => a.IsActive());
            if (wave == 5) alive = (boss != null && boss.IsActive()) || (bossMount != null && bossMount.IsActive() && bossMount.Health > 1f);
            if (alive || pendingDroids > 0) { waveReady = 0; return; }
            if (waveReady == 0) waveReady = elapsed + 4;
            if (elapsed < waveReady) return;
            if (wave == 5) Finish(true, "Command secured. All droids and the AT-ST defeated.");
            else { waveReady = 0; NextWave(); }
        }
        catch (Exception ex) { Debug.Print("[SC Operation] " + ex); Finish(false, "Operation aborted due to a mission error."); }
    }
    private void FlyPlayer(float dt)
    {
        if (player == null || !player.IsActive()) { Finish(false, "Gunship crew lost."); return; }
        Vec2 target; Vec2 heading; float height;
        if (wave < 5)
        {
            float a = elapsed * 0.075f;
            target = (commandXY + enemyXY) * 0.5f + axis * (float)Math.Cos(a) * 48f + side * (float)Math.Sin(a) * 49f;
            heading = axis * (-(float)Math.Sin(a)) + side * (float)Math.Cos(a);
            height = 38f;
        }
        else { target = hoverXY; heading = -side; height = HoverHeight; }
        Vec3 desired = Ground(target); desired.z += height;
        Vec3 delta = desired - shipFrame.origin;
        float step = (wave == 5 ? 15f : 24f) * dt;
        Vec3 pos = delta.Length <= step ? desired : shipFrame.origin + delta * (step / delta.Length);
        shipFrame = Frame(pos, heading); ship.SetGlobalFrame(in shipFrame, isTeleportation: false);
        PlacePassenger();
        MoveCockpit();
        if (elapsed >= nextAmmo)
        {
            nextAmmo = elapsed + 0.25f;
            if (player.Equipment[EquipmentIndex.Weapon1].Amount < 350)
                player.SetWeaponAmountInSlot(EquipmentIndex.Weapon1, 600, true);
        }
    }
    private void UpdateFlybys(float dt)
    {
        Vec2 center = (commandXY + enemyXY) * 0.5f;
        foreach (var s in flybys)
        {
            if (s.Wreck) { s.Bolt.SetVisibilityExcludeParents(false); continue; }
            float a = elapsed * 0.14f * s.Side + s.Phase;
            Vec2 xy = center + axis * (float)Math.Cos(a) * 106f + side * (float)Math.Sin(a) * 78f;
            Vec2 head = axis * (-(float)Math.Sin(a) * s.Side) + side * ((float)Math.Cos(a) * s.Side);
            float fall = Math.Max(0, elapsed - s.CrashAt);
            Vec3 p = Ground(xy); p.z += Math.Max(0.4f, 55f - fall * 14f);
            MatrixFrame f = Frame(p, head);
            if (fall > 0) f.rotation.RotateAboutForward(Math.Min(1.48f, fall * 0.40f));
            s.Entity.SetGlobalFrame(in f); s.Position = p;
            if (fall >= 4) { s.Wreck = true; Burst(s.Entity); }
            if (s.Wreck) { s.Bolt.SetVisibilityExcludeParents(false); continue; }
            if (elapsed - s.ShotAt >= 1.4f + s.Phase * 0.1f)
            {
                var target = flybys.Where(other => other.Side != s.Side && !other.Wreck && other.Position.LengthSquared > 1).OrderBy(other => (other.Position - p).LengthSquared).FirstOrDefault();
                if (target != null)
                {
                    s.ShotAt = elapsed; s.ShotStart = p + new Vec3(0, 0, 1);
                    s.ShotEnd = target.Position + new Vec3(0, 0, 2);
                }
            }
            float fraction = (elapsed - s.ShotAt) / 0.45f;
            if (fraction >= 0 && fraction < 1)
            {
                Vec3 shot = s.ShotStart + (s.ShotEnd - s.ShotStart) * fraction;
                Vec2 direction = (s.ShotEnd - s.ShotStart).AsVec2;
                if (direction.LengthSquared > 0.01f)
                {
                    direction.Normalize(); MatrixFrame laser = Frame(shot, direction);
                    s.Bolt.SetGlobalFrame(in laser); s.Bolt.SetVisibilityExcludeParents(true);
                }
            }
            else s.Bolt.SetVisibilityExcludeParents(false);
        }
    }
    private void Burst(GameEntity entity)
    {
        try {
            MatrixFrame local = MatrixFrame.Identity;
            ParticleSystem.CreateParticleSystemAttachedToEntity("psys_game_sparkle_a", entity, ref local);
            ParticleSystem.CreateParticleSystemAttachedToEntity("psys_smoke", entity, ref local);
            ParticleSystem.CreateParticleSystemAttachedToEntity("psys_fire_vertical", entity, ref local);
            int sound = SoundEvent.GetEventIdFromString("event:/mission/combat/impact/burning_jar/default");
            if (sound >= 0) Mission.MakeSound(sound, entity.GlobalPosition, false, true, -1, -1);
        } catch (Exception ex) { Debug.Print("[SC Operation] crash effect: " + ex.Message); }
    }
    private void Finish(bool won, string reason)
    {
        if (terminal) return;
        terminal = true; success = won; endingAt = elapsed + 4f; Say(reason);
    }
    protected override void OnEndMission()
    {
        try
        {
            if (success && !rewarded) { rewarded = true; reward(); }
        }
        finally
        {
            try
            {
                if (inputHookInstalled)
                {
                    var method = AccessTools.Method(typeof(MissionMainAgentController), "ControlTick");
                    if (method != null)
                        new Harmony("SeparatistCrisis.CommandDefense.Passenger").Unpatch(method, HarmonyPatchType.Postfix, "SeparatistCrisis.CommandDefense.Passenger");
                    inputHookInstalled = false;
                }
            }
            finally
            {
                // Mission owns these temporary agents and scene entities; native EndMission
                // removes agents immediately after behavior callbacks. Do not dismount in midair.
                player = carrier = cockpit = null;
                ship = null;
                flybys.Clear();
                finished();
            }
        }
    }
}