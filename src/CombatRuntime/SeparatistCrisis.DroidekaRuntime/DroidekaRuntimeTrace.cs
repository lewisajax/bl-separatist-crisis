using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.DroidekaRuntime
{
    public sealed class SubModule : MBSubModuleBase
    {
        private const string HarmonyId = "separatistcrisis.droideka.taomstyle.clean";
        private Harmony _harmony;
        private bool _patched;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            RuntimeLog.StartFresh();
            RuntimeLog.Write("LOAD", "STANDALONE BIPED V1 loaded. Human troop initialization and native rendering preload enabled; custom mechanical mesh and authored three-leg animations preserved.");
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);

            if (mission == null)
                return;

            mission.AddMissionBehavior(new DroidekaMissionTraceLogic());
            mission.AddMissionBehavior(new DroidekaBoltCleanupLogic());
            mission.AddMissionBehavior(new DroidekaArmBlasterLogic());
            RuntimeLog.Write("MISSION-TRACE", "Read-only Droideka mission trace added; AI and agent identity remain on normal troop initialization.");
        }

        public override void OnGameInitializationFinished(Game game)
        {
            base.OnGameInitializationFinished(game);
            if (_patched) return;
            _patched = true;

            try
            {
                _harmony = new Harmony(HarmonyId);

                PatchPrefix(
                    "TaleWorlds.MountAndBlade.View.Scripts.CharacterSpawner",
                    "InitWithCharacter",
                    new Type[] { typeof(CharacterCode), typeof(bool) },
                    typeof(DroidekaCharacterSpawnerPatch),
                    "Prefix",
                    "CharacterSpawner.InitWithCharacter");

                // Install this first: InitializeAgentVisuals() calls it during SetRace.
                PatchPrefix(
                    "TaleWorlds.Core.ActionSetCode",
                    "GenerateActionSetNameWithSuffix",
                    new Type[] { typeof(Monster), typeof(bool), typeof(string) },
                    typeof(DroidekaActionSetNamePatch),
                    "Prefix",
                    "ActionSetCode.GenerateActionSetNameWithSuffix");

                PatchSetRaceLifecycle();

                PatchPrefix(
                    "TaleWorlds.MountAndBlade.View.Tableaus.CharacterTableau",
                    "OnTick",
                    new Type[] { typeof(float) },
                    typeof(DroidekaCharacterTableauPatch),
                    "OnTickPrefix",
                    "CharacterTableau.OnTick");

                PatchPrefix(
                    "TaleWorlds.MountAndBlade.GauntletUI.BodyGenerator.BodyGeneratorView",
                    "TaleWorlds.MountAndBlade.IFaceGeneratorHandler.RefreshCharacterEntity",
                    Type.EmptyTypes,
                    typeof(DroidekaBodyGeneratorPatch),
                    "RefreshPrefix",
                    "BodyGenerator.RefreshCharacterEntity");

                PatchPrefix(
                    "TaleWorlds.MountAndBlade.GauntletUI.BodyGenerator.BodyGeneratorView",
                    "OnTick",
                    new Type[] { typeof(float) },
                    typeof(DroidekaBodyGeneratorPatch),
                    "OnTickPrefix",
                    "BodyGenerator.OnTick");

                PatchPrefix(
                    "TaleWorlds.MountAndBlade.Mission",
                    "CreateAgent",
                    new Type[]
                    {
                        typeof(Monster),
                        typeof(bool),
                        typeof(int),
                        typeof(Agent.CreationType),
                        typeof(float),
                        typeof(int),
                        typeof(int),
                        typeof(BasicCharacterObject)
                    },
                    typeof(DroidekaCreateAgentTracePatch),
                    "Prefix",
                    "Mission.CreateAgent semantic trace");

                PatchPostfix(
                    "TaleWorlds.MountAndBlade.Agent",
                    "Build",
                    new Type[] { typeof(AgentBuildData) },
                    typeof(AgentActionPointerTracePatch),
                    "Postfix",
                    "Agent.Build action-pointer trace");

                PatchLifecycleTrace(
                    "EquipItemsFromSpawnEquipment",
                    new Type[] { typeof(bool), typeof(bool), typeof(bool), typeof(int) },
                    "EquipPrefix",
                    "EquipPostfix");
                PatchLifecycleTrace(
                    "InitializeAgentRecord",
                    Type.EmptyTypes,
                    "InitRecordPrefix",
                    "InitRecordPostfix");
                PatchLifecycleTrace(
                    "PreloadForRendering",
                    Type.EmptyTypes,
                    "PreloadPrefix",
                    "PreloadPostfix");

                RuntimeLog.Write("READY",
                    "Clean runtime ready. Human/other races are vanilla. Droideka custom branches only.");
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("LOAD-FAIL", ex.ToString());
            }
        }

        private void PatchSetRaceLifecycle()
        {
            Type t = AccessTools.TypeByName(
                "TaleWorlds.MountAndBlade.View.Tableaus.CharacterTableau");
            MethodInfo target = t == null
                ? null
                : AccessTools.Method(t, "SetRace", new Type[] { typeof(int) });
            MethodInfo prefix = AccessTools.Method(
                typeof(DroidekaCharacterTableauPatch),
                "SetRaceCapturePrefix");
            MethodInfo postfix = AccessTools.Method(
                typeof(DroidekaCharacterTableauPatch),
                "SetRacePostfix");

            if (target == null || prefix == null || postfix == null)
                throw new MissingMethodException("CharacterTableau.SetRace lifecycle target missing.");

            _harmony.Patch(
                target,
                prefix: new HarmonyMethod(prefix),
                postfix: new HarmonyMethod(postfix));

            RuntimeLog.Write(
                "PATCH",
                "CharacterTableau.SetRace -> TAOM-style Droideka lifecycle Prefix+Postfix.");
        }

        private void PatchPrefix(
            string typeName,
            string methodName,
            Type[] args,
            Type patchType,
            string patchMethod,
            string label)
        {
            Type t = AccessTools.TypeByName(typeName);
            MethodInfo target = t == null ? null : AccessTools.Method(t, methodName, args);
            MethodInfo prefix = AccessTools.Method(patchType, patchMethod);

            if (target == null || prefix == null)
            {
                RuntimeLog.Write("PATCH-FAIL", label + " target/prefix missing.");
                return;
            }

            try
            {
                _harmony.Patch(target, prefix: new HarmonyMethod(prefix));
                RuntimeLog.Write("PATCH", label + " -> Droideka-gated Prefix.");
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("PATCH-FAIL", label + " -> " + ex.ToString());
            }
        }
        private void PatchPostfix(
            string typeName,
            string methodName,
            Type[] args,
            Type patchType,
            string patchMethod,
            string label)
        {
            Type t = AccessTools.TypeByName(typeName);
            MethodInfo target = t == null ? null : AccessTools.Method(t, methodName, args);
            MethodInfo postfix = AccessTools.Method(patchType, patchMethod);

            if (target == null || postfix == null)
            {
                RuntimeLog.Write("PATCH-FAIL", label + " target/postfix missing.");
                return;
            }

            try
            {
                _harmony.Patch(target, postfix: new HarmonyMethod(postfix));
                RuntimeLog.Write("PATCH", label + " -> read-only Postfix.");
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("PATCH-FAIL", label + " -> " + ex.ToString());
            }
        }
        private void PatchLifecycleTrace(
            string methodName,
            Type[] args,
            string prefixName,
            string postfixName)
        {
            MethodInfo target = AccessTools.Method(typeof(Agent), methodName, args);
            MethodInfo prefix = AccessTools.Method(typeof(AgentActionPointerTracePatch), prefixName);
            MethodInfo postfix = AccessTools.Method(typeof(AgentActionPointerTracePatch), postfixName);

            if (target == null || prefix == null || postfix == null)
            {
                RuntimeLog.Write("PATCH-FAIL", "Agent." + methodName + " lifecycle trace target missing.");
                return;
            }

            try
            {
                _harmony.Patch(
                    target,
                    prefix: new HarmonyMethod(prefix),
                    postfix: new HarmonyMethod(postfix));
                RuntimeLog.Write("PATCH", "Agent." + methodName + " -> pointer Prefix+Postfix.");
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("PATCH-FAIL", "Agent." + methodName + " pointer trace -> " + ex.ToString());
            }
        }
    }

    internal static class AgentActionPointerTracePatch
    {
        private static readonly FieldInfo NativeAgentPointerField =
            AccessTools.Field(typeof(Agent), "_pointer");
        private static readonly FieldInfo Channel0PointerField =
            AccessTools.Field(typeof(Agent), "_channel0CurrentActionPointer");
        private static readonly FieldInfo Channel1PointerField =
            AccessTools.Field(typeof(Agent), "_channel1CurrentActionPointer");

        private static int _humanSamples;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadProcessMemory(
            IntPtr hProcess,
            IntPtr lpBaseAddress,
            byte[] lpBuffer,
            UIntPtr nSize,
            out UIntPtr lpNumberOfBytesRead);

        private static bool TryReadInt32(UIntPtr address, out int value)
        {
            value = 0;
            if (address == UIntPtr.Zero)
                return false;

            try
            {
                byte[] buffer = new byte[4];
                UIntPtr read;
                IntPtr p = new IntPtr(unchecked((long)address.ToUInt64()));
                bool ok = ReadProcessMemory(
                    GetCurrentProcess(),
                    p,
                    buffer,
                    new UIntPtr(4),
                    out read);
                if (!ok || read.ToUInt64() != 4)
                    return false;

                value = BitConverter.ToInt32(buffer, 0);
                return true;
            }
            catch
            {
                return false;
            }
        }

        internal static void Postfix(Agent __instance)
        {
            LogStage(__instance, "BUILD-POST", true);
        }

        internal static void EquipPrefix(Agent __instance)
        {
            LogStage(__instance, "EQUIP-PRE", false);
        }

        internal static void EquipPostfix(Agent __instance)
        {
            LogStage(__instance, "EQUIP-POST", false);
        }

        internal static void InitRecordPrefix(Agent __instance)
        {
            LogStage(__instance, "RECORD-PRE", false);
        }

        internal static void InitRecordPostfix(Agent __instance)
        {
            LogStage(__instance, "RECORD-POST", false);
        }

        internal static bool PreloadPrefix(Agent __instance)
        {
            LogStage(__instance, "PRELOAD-PRE", false);
            return true;
        }

        internal static void PreloadPostfix(Agent __instance)
        {
            LogStage(__instance, "PRELOAD-POST", false);
            Agent agent = __instance;
            if (agent != null && agent.Monster != null &&
                string.Equals(agent.Monster.StringId, "droideka", StringComparison.OrdinalIgnoreCase))
                RuntimeLog.Write("NATIVE-PRELOAD-PASS", "agent=" + agent.Index);
        }

        private static void LogStage(Agent agent, string stage, bool countHumanBuild)
        {
            try
            {
                if (agent == null || agent.Monster == null)
                    return;

                bool isDroid = string.Equals(
                    agent.Monster.StringId,
                    "droideka",
                    StringComparison.OrdinalIgnoreCase);

                if (!isDroid)
                {
                    if (!agent.IsHuman)
                        return;

                    if (countHumanBuild)
                    {
                        if (_humanSamples >= 3)
                            return;
                        _humanSamples++;
                    }
                    else if (agent.Index != 0)
                    {
                        return;
                    }
                }

                UIntPtr nativePtr = NativeAgentPointerField == null
                    ? UIntPtr.Zero
                    : (UIntPtr)NativeAgentPointerField.GetValue(agent);
                UIntPtr ch0 = Channel0PointerField == null
                    ? UIntPtr.Zero
                    : (UIntPtr)Channel0PointerField.GetValue(agent);
                UIntPtr ch1 = Channel1PointerField == null
                    ? UIntPtr.Zero
                    : (UIntPtr)Channel1PointerField.GetValue(agent);

                int ch0Value;
                int ch1Value;
                bool ch0Readable = TryReadInt32(ch0, out ch0Value);
                bool ch1Readable = TryReadInt32(ch1, out ch1Value);

                RuntimeLog.Write(
                    isDroid ? "ACTION-PTR-DROID-STAGE" : "ACTION-PTR-HUMAN-STAGE",
                    "stage=" + stage +
                    " agent=" + agent.Index +
                    " monster=" + agent.Monster.StringId +
                    " native=0x" + nativePtr.ToUInt64().ToString("X") +
                    " ch0=0x" + ch0.ToUInt64().ToString("X") +
                    " ch0read=" + ch0Readable +
                    " ch0val=" + (ch0Readable ? ch0Value.ToString() : "UNREADABLE") +
                    " ch1=0x" + ch1.ToUInt64().ToString("X") +
                    " ch1read=" + ch1Readable +
                    " ch1val=" + (ch1Readable ? ch1Value.ToString() : "UNREADABLE"));
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("ACTION-PTR-TRACE-FAIL", stage + " " + ex.ToString());
            }
        }
    }
    internal sealed class DroidekaMissionTraceLogic : MissionLogic
    {
        private static readonly float[] Checkpoints = { 0.25f, 1f, 5f, 10f, 15f, 20f, 30f, 45f, 60f, 90f, 120f };
        private float _elapsed;
        private int _checkpoint;
        private readonly DroidekaCombatDiagnostics _combat = new DroidekaCombatDiagnostics();

        private static bool IsDroid(Agent agent)
        {
            return agent != null && agent.Monster != null &&
                string.Equals(agent.Monster.StringId, "droideka", StringComparison.OrdinalIgnoreCase);
        }

        private static void Trace(Agent agent, string tag, string extra)
        {
            if (!IsDroid(agent)) return;
            try
            {
                RuntimeLog.Write(tag,
                    "agent=" + agent.Index +
                    " isHuman=" + agent.IsHuman +
                    " aiControlled=" + agent.IsAIControlled +
                    " humanAI=" + (agent.HumanAIComponent == null ? "NULL" : "PRESENT") +
                    " hasMount=" + agent.HasMount +
                    " hasRider=" + (agent.RiderAgent != null) +
                    " active=" + agent.IsActive() +
                    " position=" + agent.Position + " " + extra);
                if (tag == "TROOP-TICK")
                {
                    var weapon = agent.WieldedWeapon;
                    var target = agent.GetTargetAgent();
                    var action0 = agent.GetCurrentAction(0);
                    var action1 = agent.GetCurrentAction(1);
                    RuntimeLog.Write("COMBAT-STATE", "agent=" + agent.Index +
                        " wielded=" + (weapon.Item == null ? "NONE" : weapon.Item.StringId) +
                        " loadedAmmo=" + weapon.Ammo +
                        " reloadPhase=" + weapon.ReloadPhase +
                        " reloading=" + weapon.IsReloading +
                        " slot1Ammo=" + agent.Equipment[EquipmentIndex.Weapon1].Amount +
                        " ranged=" + agent.IsRangedCached +
                        " combatEnabled=" + agent.CombatActionsEnabled +
                        " itemUseDisabled=" + agent.IsItemUseDisabled +
                        " target=" + (target == null ? "NONE" : target.Index.ToString()) +
                        " actionSet=" + agent.ActionSet.GetName() +
                        " name0=" + action0.GetName() +
                        " clip0=" + agent.ActionSet.GetAnimationName(in action0) +
                        " name1=" + action1.GetName() +
                        " clip1=" + agent.ActionSet.GetAnimationName(in action1) +
                        " targetDistance=" + (target == null ? "NONE" : (target.Position - agent.Position).Length.ToString()) +
                        " action0=" + agent.GetCurrentActionType(0) +
                        " stage0=" + agent.GetCurrentActionStage(0) +
                        " progress0=" + agent.GetCurrentActionProgress(0) +
                        " action1=" + agent.GetCurrentActionType(1) +
                        " stage1=" + agent.GetCurrentActionStage(1) +
                        " progress1=" + agent.GetCurrentActionProgress(1));
                }
            }
            catch (Exception ex) { RuntimeLog.Write("MISSION-TRACE-FAIL", tag + " " + ex); }
        }

        public override void OnAgentCreated(Agent agent)
        {
            base.OnAgentCreated(agent);
            Trace(agent, "TROOP-CREATED", "");
        }

        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            base.OnAgentBuild(agent, banner);
            Trace(agent, "TROOP-BUILD-PASS", "");
            _combat.AddAgent(agent);
        }

        public override void OnMissionTick(float dt)
        {
            base.OnMissionTick(dt);
            _combat.Tick(dt);
            _elapsed += dt;
            if (_checkpoint >= Checkpoints.Length || _elapsed < Checkpoints[_checkpoint]) return;
            float threshold = Checkpoints[_checkpoint++];
            int count = 0;
            foreach (Agent agent in Mission.Agents)
            {
                if (!IsDroid(agent) || !agent.IsActive()) continue;
                count++;
                if (count <= 3) Trace(agent, "TROOP-TICK", "missionSeconds=" + threshold);
            }
            RuntimeLog.Write("MISSION-CHECKPOINT", "missionSeconds=" + threshold + " activeDroidekas=" + count);
        }

        public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
        {
            base.OnAgentShootMissile(shooterAgent, weaponIndex, position, velocity, orientation, hasRigidBody, forcedMissileIndex);
            _combat.Shot(shooterAgent, position, velocity);
        }

        protected override void OnEndMission()
        {
            _combat.Dispose();
            base.OnEndMission();
        }

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
            Trace(affectedAgent, "TROOP-REMOVED", "state=" + agentState);
        }
    }

    internal static class DroidekaCreateAgentTracePatch
    {
        private static string Arr(sbyte[] a)
        {
            if (a == null) return "NULL";
            string[] s = new string[a.Length];
            for (int i = 0; i < a.Length; i++) s[i] = a[i].ToString();
            return string.Join(",", s);
        }

        internal static void Prefix(Monster __0)
        {
            try
            {
                Monster m = __0;
                if (m == null || !string.Equals(m.StringId, "droideka", StringComparison.OrdinalIgnoreCase))
                    return;

                RuntimeLog.Write("CREATEAGENT-TRACE-1",
                    "monster=" + m.StringId +
                    " flags=" + m.Flags +
                    " usage=" + m.MonsterUsage +
                    " head=" + m.HeadLookDirectionBoneIndex +
                    " spineL=" + m.SpineLowerBoneIndex +
                    " spineU=" + m.SpineUpperBoneIndex +
                    " thorax=" + m.ThoraxLookDirectionBoneIndex +
                    " neck=" + m.NeckRootBoneIndex +
                    " pelvis=" + m.PelvisBoneIndex +
                    " rArm=" + m.RightUpperArmBoneIndex +
                    " lArm=" + m.LeftUpperArmBoneIndex +
                    " fall=" + m.FallBlowDamageBoneIndex +
                    " terrain0=" + m.TerrainDecalBone0Index +
                    " terrain1=" + m.TerrainDecalBone1Index);

                RuntimeLog.Write("CREATEAGENT-TRACE-2",
                    "mainHand=" + m.MainHandBoneIndex +
                    " offHand=" + m.OffHandBoneIndex +
                    " mainItem=" + m.MainHandItemBoneIndex +
                    " offItem=" + m.OffHandItemBoneIndex +
                    " mainItem2=" + m.MainHandItemSecondaryBoneIndex +
                    " offItem2=" + m.OffHandItemSecondaryBoneIndex +
                    " shoulder=" + m.OffHandShoulderBoneIndex +
                    " handIK=" + m.HandNumBonesForIk +
                    " primaryFoot=" + m.PrimaryFootBoneIndex +
                    " secondaryFoot=" + m.SecondaryFootBoneIndex +
                    " rFootEnd=" + m.RightFootIkEndEffectorBoneIndex +
                    " lFootEnd=" + m.LeftFootIkEndEffectorBoneIndex +
                    " rFootTip=" + m.RightFootIkTipBoneIndex +
                    " lFootTip=" + m.LeftFootIkTipBoneIndex +
                    " footIK=" + m.FootNumBonesForIk);

                RuntimeLog.Write("CREATEAGENT-TRACE-ARRAYS",
                    "corpse=[" + Arr(m.IndicesOfRagdollBonesToCheckForCorpses) + "] " +
                    "fallSound=[" + Arr(m.RagdollFallSoundBoneIndices) + "] " +
                    "stationary=[" + Arr(m.RagdollStationaryCheckBoneIndices) + "] " +
                    "moveAdder=[" + Arr(m.MoveAdderBoneIndices) + "] " +
                    "splash=[" + Arr(m.SplashDecalBoneIndices) + "] " +
                    "blood=[" + Arr(m.BloodBurstBoneIndices) + "]");

                RuntimeLog.Write("CREATEAGENT-TRACE-QUAD",
                    "bodyRef=" + m.BodyRotationReferenceBoneIndex +
                    " riderSit=" + m.RiderSitBoneIndex +
                    " reinHandle=" + m.ReinHandleBoneIndex +
                    " reinCol1=" + m.ReinCollision1BoneIndex +
                    " reinCol2=" + m.ReinCollision2BoneIndex +
                    " reinHead=" + m.ReinHeadBoneIndex +
                    " reinHeadR=" + m.ReinHeadRightAttachmentBoneIndex +
                    " reinHeadL=" + m.ReinHeadLeftAttachmentBoneIndex +
                    " reinRHand=" + m.ReinRightHandBoneIndex +
                    " reinLHand=" + m.ReinLeftHandBoneIndex +
                    " slope=[" + Arr(m.BoneIndicesToModifyOnSlopingGround) + "]" +
                    " slopeFrontIndex=" + m.FrontBoneToDetectGroundSlopeIndex +
                    " slopeBackIndex=" + m.BackBoneToDetectGroundSlopeIndex);
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("CREATEAGENT-TRACE-FAIL", ex.ToString());
            }
        }
    }

    internal static class RuntimeLog
    {
        private static readonly object Sync = new object();
        private static string _path;

        internal static void StartFresh()
        {
            lock (Sync)
            {
                string location = Assembly.GetExecutingAssembly().Location;
                string basePath = BasePath.Name;
                string moduleLog = string.IsNullOrEmpty(basePath) ? null :
                    System.IO.Path.Combine(basePath, "Modules", "SeparatistCrisis.DroidekaTest", "bin", "Win64_Shipping_Client");
                string assemblyDir = string.IsNullOrEmpty(location) ? null : System.IO.Path.GetDirectoryName(location);
                string documents = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Mount and Blade II Bannerlord", "DroidekaDiagnostics");
                foreach (string dir in new[] { moduleLog, assemblyDir, documents })
                {
                    if (string.IsNullOrEmpty(dir)) continue;
                    try
                    {
                        Directory.CreateDirectory(dir);
                        string path = System.IO.Path.Combine(dir, "Droideka Standalone Biped V1.log");
                        if (File.Exists(path)) File.Copy(path, path + ".previous", true);
                        File.WriteAllText(path,
                            "DROIDEKA STANDALONE BIPED V1\r\n" + DateTime.Now.ToString("O") +
                            "\r\nAssemblyLocation=" + location + "\r\nBasePath=" + basePath + "\r\n");
                        _path = path;
                        return;
                    }
                    catch { }
                }
            }
        }

        internal static void Write(string tag, string message)
        {
            try
            {
                if (string.IsNullOrEmpty(_path)) StartFresh();
                if (string.IsNullOrEmpty(_path)) return;
                string line = "[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] [" + tag + "] " + message + Environment.NewLine;
                lock (Sync) File.AppendAllText(_path, line);
            }
            catch { }
        }
    }

    internal static class DroidekaGuard
    {
        internal const string SkeletonName = "swsc_droideka_v8_skeleton";
        internal const int BoneCount = 47;

        internal static bool IsDroidekaRace(int race)
        {
            try
            {
                string[] names = TaleWorlds.Core.FaceGen.GetRaceNames();
                return names != null &&
                       race >= 0 &&
                       race < names.Length &&
                       string.Equals(names[race], "droideka", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        internal static MBActionSet GetActionSet(bool female)
        {
            return MBGlobals.GetActionSet(
                female ? "as_droideka_female_warrior" : "as_droideka_warrior");
        }

        internal static Monster GetMonster(int race)
        {
            try { return TaleWorlds.Core.FaceGen.GetBaseMonsterFromRace(race); }
            catch { return null; }
        }

        internal static string DescribeVisual(TaleWorlds.MountAndBlade.View.AgentVisuals visual)
        {
            if (visual == null) return "NULL";
            try
            {
                MBAgentVisuals v = visual.GetVisuals();
                Skeleton s = v == null ? null : v.GetSkeleton();
                return s == null ? "NO_SKELETON" : s.GetName() + "/" + s.GetBoneCount();
            }
            catch (Exception ex)
            {
                return "ERR:" + ex.GetType().Name;
            }
        }

        internal static bool ValidateVisual(
            TaleWorlds.MountAndBlade.View.AgentVisuals visual,
            string context)
        {
            if (visual == null)
            {
                RuntimeLog.Write(context + "-FAIL", "visual=NULL");
                return false;
            }

            try
            {
                MBAgentVisuals v = visual.GetVisuals();
                Skeleton s = v == null ? null : v.GetSkeleton();
                string name = s == null ? "NULL" : s.GetName();
                int count = s == null ? -1 : s.GetBoneCount();

                bool ok =
                    s != null &&
                    string.Equals(name, SkeletonName, StringComparison.OrdinalIgnoreCase) &&
                    count == BoneCount;

                RuntimeLog.Write(
                    context + (ok ? "-OK" : "-FAIL"),
                    "skeleton=" + name + "/" + count);

                return ok;
            }
            catch (Exception ex)
            {
                RuntimeLog.Write(context + "-FAIL", ex.ToString());
                return false;
            }
        }
    }

    internal static class DroidekaCharacterSpawnerPatch
    {
        private static readonly Type SpawnerType =
            AccessTools.TypeByName("TaleWorlds.MountAndBlade.View.Scripts.CharacterSpawner");

        private static readonly FieldInfo AgentVisualsField =
            SpawnerType == null ? null : AccessTools.Field(SpawnerType, "_agentVisuals");
        private static readonly FieldInfo AgentEntityField =
            SpawnerType == null ? null : AccessTools.Field(SpawnerType, "_agentEntity");
        private static readonly FieldInfo HorseEntityField =
            SpawnerType == null ? null : AccessTools.Field(SpawnerType, "_horseEntity");
        private static readonly FieldInfo SpawnFrameField =
            SpawnerType == null ? null : AccessTools.Field(SpawnerType, "_spawnFrame");
        private static readonly FieldInfo BodyPropertiesStringField =
            SpawnerType == null ? null : AccessTools.Field(SpawnerType, "BodyPropertiesString");
        private static readonly FieldInfo Cloth1Field =
            SpawnerType == null ? null : AccessTools.Field(SpawnerType, "<ClothColor1>k__BackingField");
        private static readonly FieldInfo Cloth2Field =
            SpawnerType == null ? null : AccessTools.Field(SpawnerType, "<ClothColor2>k__BackingField");
        private static readonly FieldInfo CreateFaceImmediatelyField =
            SpawnerType == null ? null : AccessTools.Field(SpawnerType, "CreateFaceImmediately");

        private static readonly PropertyInfo GameEntityProperty =
            AccessTools.Property(typeof(ScriptComponentBehavior), "GameEntity");

        private static int _builds;

        private static bool Prefix(object __instance, CharacterCode __0, bool __1)
        {
            if (__0 == null || !DroidekaGuard.IsDroidekaRace(__0.Race))
                return true;

            try
            {
                int build = System.Threading.Interlocked.Increment(ref _builds);
                RuntimeLog.Write(
                    "SPAWNER-ENTER",
                    "#" + build +
                    " race=" + __0.Race +
                    " formation=" + __0.FormationClass +
                    " female=" + __0.IsFemale);

                if (!BuildDroideka(__instance, __0, __1))
                {
                    RuntimeLog.Write(
                        "SPAWNER-ABORT",
                        "Droideka custom spawn failed. Vanilla human fallback is deliberately blocked.");
                }

                // TAOM-style custom-race gate: never run vanilla CharacterSpawner
                // for the Droideka after taking the custom branch.
                return false;
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("SPAWNER-EXCEPTION", ex.ToString());
                return false;
            }
        }

        private static bool BuildDroideka(object spawner, CharacterCode code, bool useBodyPropertiesString)
        {
            if (spawner == null ||
                AgentVisualsField == null ||
                AgentEntityField == null ||
                GameEntityProperty == null)
            {
                RuntimeLog.Write("SPAWNER-FAIL", "Required 1.4.6 fields/properties missing.");
                return false;
            }

            WeakGameEntity parent = (WeakGameEntity)GameEntityProperty.GetValue(spawner, null);
            parent.BreakPrefab();
            Scene scene = parent.Scene;
            if (scene == null)
            {
                RuntimeLog.Write("SPAWNER-FAIL", "parent scene=NULL");
                return false;
            }

            TaleWorlds.MountAndBlade.View.AgentVisuals oldVisual =
                AgentVisualsField.GetValue(spawner) as TaleWorlds.MountAndBlade.View.AgentVisuals;

            if (oldVisual != null)
            {
                try
                {
                    oldVisual.Reset();
                    MBAgentVisuals oldNative = oldVisual.GetVisuals();
                    if (oldNative != null)
                        oldNative.ManualInvalidate();
                }
                catch { }
                AgentVisualsField.SetValue(spawner, null);
            }

            GameEntity oldEntity = AgentEntityField.GetValue(spawner) as GameEntity;
            if (oldEntity != null)
            {
                try
                {
                    if (oldEntity.Parent == parent)
                        parent.RemoveChild(oldEntity.WeakEntity, false, false, true, 35);
                }
                catch { }
            }

            GameEntity horse = HorseEntityField == null ? null : HorseEntityField.GetValue(spawner) as GameEntity;
            if (horse != null)
            {
                try
                {
                    if (horse.Scene != null)
                        horse.Scene.RemoveEntity(horse, 98);
                }
                catch { }
                if (HorseEntityField != null) HorseEntityField.SetValue(spawner, null);
            }

            GameEntity agentEntity = GameEntity.CreateEmpty(scene, false, true, true);
            agentEntity.Name = "DroidekaThumbnailAgentVisualsEntity";
            AgentEntityField.SetValue(spawner, agentEntity);

            MatrixFrame frame = agentEntity.GetFrame();
            if (SpawnFrameField != null) SpawnFrameField.SetValue(spawner, frame);

            BodyProperties body = code.BodyProperties;
            if (useBodyPropertiesString && BodyPropertiesStringField != null)
            {
                string bodyString = BodyPropertiesStringField.GetValue(spawner) as string;
                if (!string.IsNullOrEmpty(bodyString))
                    BodyProperties.FromString(bodyString, out body);
            }

            uint cloth1 = code.Color1;
            uint cloth2 = code.Color2;
            if (cloth1 == uint.MaxValue && Cloth1Field != null)
                cloth1 = (uint)Cloth1Field.GetValue(spawner);
            if (cloth2 == uint.MaxValue && Cloth2Field != null)
                cloth2 = (uint)Cloth2Field.GetValue(spawner);
            if (cloth1 != uint.MaxValue && Cloth1Field != null) Cloth1Field.SetValue(spawner, cloth1);
            if (cloth2 != uint.MaxValue && Cloth2Field != null) Cloth2Field.SetValue(spawner, cloth2);

            Monster monster = DroidekaGuard.GetMonster(code.Race);
            MBActionSet actionSet = DroidekaGuard.GetActionSet(code.IsFemale);

            if (monster == null || !actionSet.IsValid)
            {
                RuntimeLog.Write(
                    "SPAWNER-FAIL",
                    "monster=" + (monster == null ? "NULL" : monster.StringId) +
                    " actionSetValid=" + actionSet.IsValid);
                return false;
            }

            RuntimeLog.Write(
                "SPAWNER-CONTRACT",
                "monster=" + monster.StringId +
                " actionSet=" + actionSet.GetName() +
                " skeleton=" + actionSet.GetSkeletonName() +
                " equipment=NULL prepare=true morph=false");

            if (!string.Equals(
                    actionSet.GetSkeletonName(),
                    DroidekaGuard.SkeletonName,
                    StringComparison.OrdinalIgnoreCase))
            {
                RuntimeLog.Write("SPAWNER-FAIL", "ActionSet resolved wrong skeleton. BLOCKING fallback.");
                return false;
            }

            ActionIndexCache staticAction =
                ActionIndexCache.Create("act_inventory_idle_start");

            AgentVisualsData data = new AgentVisualsData()
                .Scene(scene)
                .Monster(monster)
                .Race(code.Race)
                .BodyProperties(body)
                .SkeletonType((SkeletonType)(code.IsFemale ? 1 : 0))
                .ActionSet(actionSet)
                .ActionCode(ref staticAction)
                .Entity(agentEntity)
                .Frame(frame)
                .Equipment(null)
                .UseMorphAnims(false)
                .UseTranslucency(true)
                .UseTesselation(false)
                .PrepareImmediately(true);

            if (cloth1 != uint.MaxValue) data.ClothColor1(cloth1);
            if (cloth2 != uint.MaxValue) data.ClothColor2(cloth2);
            if (code.Banner != null) data.Banner(code.Banner);

            TaleWorlds.MountAndBlade.View.AgentVisuals fresh =
                TaleWorlds.MountAndBlade.View.AgentVisuals.Create(
                    data,
                    "DroidekaThumbnailAgentVisuals",
                    false,
                    false,
                    false);

            if (!DroidekaGuard.ValidateVisual(fresh, "SPAWNER-VISUAL"))
            {
                try { if (fresh != null) fresh.Reset(); } catch { }
                return false;
            }

            fresh.SetAgentLodZeroOrMaxExternal(true);
            try { fresh.SetAction(ref staticAction, 0f, false); } catch { }
            fresh.SetVisible(true);

            AgentVisualsField.SetValue(spawner, fresh);
            parent.AddChild(agentEntity.WeakEntity, false);
            parent.SetVisibilityExcludeParents(true);
            agentEntity.SetVisibilityExcludeParents(true);

            RuntimeLog.Write("SPAWNER-DONE", "Droideka thumbnail/spawner completed without entering vanilla human path.");
            return true;
        }
    }

    internal static class DroidekaCharacterTableauPatch
    {
        private static readonly Type TableauType =
            AccessTools.TypeByName("TaleWorlds.MountAndBlade.View.Tableaus.CharacterTableau");

        private static readonly FieldInfo RaceField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_race");
        private static readonly FieldInfo FemaleField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_isFemale");
        private static readonly FieldInfo SceneField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_tableauScene");
        private static readonly FieldInfo BodyPropertiesField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_bodyProperties");
        private static readonly FieldInfo InitialSpawnFrameField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_initialSpawnFrame");
        private static readonly FieldInfo AgentVisualsField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_agentVisuals");
        private static readonly FieldInfo OldAgentVisualsField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_oldAgentVisuals");
        private static readonly FieldInfo MountVisualsField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_mountVisuals");
        private static readonly FieldInfo OldMountVisualsField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_oldMountVisuals");
        private static readonly FieldInfo CharacterActionSetField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_characterActionSet");
        private static readonly FieldInfo AgentVisualLoadingCounterField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_agentVisualLoadingCounter");
        private static readonly FieldInfo MountVisualLoadingCounterField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_mountVisualLoadingCounter");
        private static readonly FieldInfo EquipmentIndicesDirtyField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_isEquipmentIndicesDirty");
        private static readonly FieldInfo DirtyField =
            TableauType == null ? null : AccessTools.Field(TableauType, "_isVisualsDirty");
        private static readonly MethodInfo InitializeAgentVisualsMethod =
            TableauType == null ? null : AccessTools.Method(TableauType, "InitializeAgentVisuals");
        private static readonly PropertyInfo ViewProperty =
            TableauType == null ? null : AccessTools.Property(TableauType, "View");

        private static int _refreshes;
        private static int _frozenTicks;
        private static int _raceTransitions;

        private static void SetRaceCapturePrefix(object __instance, int __0, ref int __state)
        {
            try
            {
                __state =
                    (__instance == null || RaceField == null)
                        ? -1
                        : (int)RaceField.GetValue(__instance);
            }
            catch
            {
                __state = -1;
            }
        }

        private static void SetRacePostfix(object __instance, int __0, int __state)
        {
            try
            {
                int oldRace = __state;
                int newRace = __0;
                bool oldIsDroid = DroidekaGuard.IsDroidekaRace(oldRace);
                bool newIsDroid = DroidekaGuard.IsDroidekaRace(newRace);

                if (!oldIsDroid && !newIsDroid)
                    return;

                TaleWorlds.MountAndBlade.View.AgentVisuals current =
                    AgentVisualsField == null
                        ? null
                        : AgentVisualsField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals;
                TaleWorlds.MountAndBlade.View.AgentVisuals old =
                    OldAgentVisualsField == null
                        ? null
                        : OldAgentVisualsField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals;
                TaleWorlds.MountAndBlade.View.AgentVisuals mount =
                    MountVisualsField == null
                        ? null
                        : MountVisualsField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals;
                TaleWorlds.MountAndBlade.View.AgentVisuals oldMount =
                    OldMountVisualsField == null
                        ? null
                        : OldMountVisualsField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals;

                int hit = System.Threading.Interlocked.Increment(ref _raceTransitions);
                RuntimeLog.Write(
                    "SET-RACE-V5-BEFORE",
                    "#" + hit +
                    " oldRace=" + oldRace +
                    " newRace=" + newRace +
                    " current=" + DroidekaGuard.DescribeVisual(current) +
                    " old=" + DroidekaGuard.DescribeVisual(old) +
                    " mount=" + DroidekaGuard.DescribeVisual(mount) +
                    " oldMount=" + DroidekaGuard.DescribeVisual(oldMount));

                ResetVisual(mount, "mount");
                if (!object.ReferenceEquals(oldMount, mount))
                    ResetVisual(oldMount, "oldMount");
                if (MountVisualsField != null)
                    MountVisualsField.SetValue(__instance, null);
                if (OldMountVisualsField != null)
                    OldMountVisualsField.SetValue(__instance, null);
                if (MountVisualLoadingCounterField != null)
                    MountVisualLoadingCounterField.SetValue(__instance, 0);

                if (newIsDroid)
                {
                    // Keep current human visual only as the transition source.
                    // Drop any older buffer so repeated swaps cannot leak visuals.
                    if (old != null && !object.ReferenceEquals(old, current))
                        ResetVisual(old, "oldAgent");
                    if (OldAgentVisualsField != null)
                        OldAgentVisualsField.SetValue(__instance, null);

                    if (DirtyField != null)
                        DirtyField.SetValue(__instance, true);
                    if (EquipmentIndicesDirtyField != null)
                        EquipmentIndicesDirtyField.SetValue(__instance, false);

                    RuntimeLog.Write(
                        "SET-RACE-V5-ENTER-DROID",
                        "#" + hit +
                        " retainedCurrent=" + DroidekaGuard.DescribeVisual(current) +
                        " oldCleared=true mountsCleared=true");
                    return;
                }

                // Leaving Droideka: destroy all Droid residency and rebuild the
                // normal native human double buffer, then let human OnTick stay vanilla.
                ResetVisual(current, "agent");
                if (!object.ReferenceEquals(old, current))
                    ResetVisual(old, "oldAgent");

                if (AgentVisualsField != null)
                    AgentVisualsField.SetValue(__instance, null);
                if (OldAgentVisualsField != null)
                    OldAgentVisualsField.SetValue(__instance, null);
                if (AgentVisualLoadingCounterField != null)
                    AgentVisualLoadingCounterField.SetValue(__instance, 0);
                if (EquipmentIndicesDirtyField != null)
                    EquipmentIndicesDirtyField.SetValue(__instance, false);

                if (InitializeAgentVisualsMethod == null)
                {
                    RuntimeLog.Write("SET-RACE-V5-FAIL", "InitializeAgentVisuals missing.");
                    return;
                }

                InitializeAgentVisualsMethod.Invoke(__instance, null);
                if (DirtyField != null)
                    DirtyField.SetValue(__instance, true);

                RuntimeLog.Write(
                    "SET-RACE-V5-EXIT-DROID",
                    "#" + hit +
                    " current=" + DroidekaGuard.DescribeVisual(
                        AgentVisualsField == null ? null :
                        AgentVisualsField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals) +
                    " old=" + DroidekaGuard.DescribeVisual(
                        OldAgentVisualsField == null ? null :
                        OldAgentVisualsField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals));
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("SET-RACE-V5-FAIL", ex.ToString());
            }
        }

        private static void ResetVisual(
            TaleWorlds.MountAndBlade.View.AgentVisuals visual,
            string label)
        {
            if (visual == null)
                return;

            try
            {
                visual.Reset();
            }
            catch (Exception ex)
            {
                RuntimeLog.Write(
                    "SET-RACE-RESET-WARN",
                    label + " " + ex.GetType().Name + ": " + ex.Message);
            }
        }

        private static bool OnTickPrefix(object __instance, float __0)
        {
            if (!IsDroidekaTableau(__instance))
                return true;

            try
            {
                bool dirty = DirtyField != null && (bool)DirtyField.GetValue(__instance);
                TaleWorlds.MountAndBlade.View.AgentVisuals current =
                    AgentVisualsField == null
                        ? null
                        : AgentVisualsField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals;

                string desc = DroidekaGuard.DescribeVisual(current);

                if (dirty || !desc.StartsWith(
                        DroidekaGuard.SkeletonName + "/",
                        StringComparison.OrdinalIgnoreCase))
                {
                    BuildFreshDroideka(__instance, current);
                }

                // Native OnTick normally reaches:
                //     View.SetDoNotRenderThisFrame(false)
                // before the visibility handoff. V5 froze the whole method,
                // which left the last HUMAN frame cached on screen even though
                // _agentVisuals already contained droideka_skeleton/16.
                try
                {
                    TaleWorlds.Engine.TableauView view =
                        ViewProperty == null
                            ? null
                            : ViewProperty.GetValue(__instance, null) as TaleWorlds.Engine.TableauView;

                    if (view != null)
                        view.SetDoNotRenderThisFrame(false);
                }
                catch (Exception ex)
                {
                    RuntimeLog.Write(
                        "TABLEAU-V6-RENDER-WARN",
                        ex.GetType().Name + ": " + ex.Message);
                }

                int hit = System.Threading.Interlocked.Increment(ref _frozenTicks);
                if (hit <= 12 || hit % 180 == 0)
                {
                    RuntimeLog.Write(
                        "TABLEAU-V6-RENDER",
                        "#" + hit +
                        " current=" + DroidekaGuard.DescribeVisual(
                            AgentVisualsField == null ? null :
                            AgentVisualsField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals) +
                        " renderFrame=true");
                }

                // Still skip native Droid TickVisuals/Refresh/weapon processing.
                return false;
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("TABLEAU-V5-TICK-FAIL", ex.ToString());
                return false;
            }
        }

        private static bool BuildFreshDroideka(
            object tableau,
            TaleWorlds.MountAndBlade.View.AgentVisuals previousCurrent)
        {
            try
            {
                int race = RaceField == null ? -1 : (int)RaceField.GetValue(tableau);
                bool female = FemaleField != null && (bool)FemaleField.GetValue(tableau);
                Scene scene = SceneField == null ? null : SceneField.GetValue(tableau) as Scene;

                if (!DroidekaGuard.IsDroidekaRace(race) || scene == null)
                {
                    RuntimeLog.Write(
                        "TABLEAU-V5-BUILD-FAIL",
                        "race=" + race + " scene=" + (scene == null ? "NULL" : "OK"));
                    return false;
                }

                Monster monster = DroidekaGuard.GetMonster(race);
                MBActionSet actionSet = DroidekaGuard.GetActionSet(female);

                if (monster == null || !actionSet.IsValid ||
                    !string.Equals(
                        actionSet.GetSkeletonName(),
                        DroidekaGuard.SkeletonName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    RuntimeLog.Write(
                        "TABLEAU-V5-BUILD-FAIL",
                        "monster=" + (monster == null ? "NULL" : monster.StringId) +
                        " actionSetValid=" + actionSet.IsValid +
                        (actionSet.IsValid ? " skeleton=" + actionSet.GetSkeletonName() : string.Empty));
                    return false;
                }

                BodyProperties body =
                    BodyPropertiesField == null
                        ? BodyProperties.Default
                        : (BodyProperties)BodyPropertiesField.GetValue(tableau);

                MatrixFrame frame =
                    InitialSpawnFrameField == null
                        ? MatrixFrame.Identity
                        : (MatrixFrame)InitialSpawnFrameField.GetValue(tableau);

                ActionIndexCache staticAction =
                    ActionIndexCache.Create("act_pose_troop_blaster");

                AgentVisualsData data = new AgentVisualsData()
                    .Scene(scene)
                    .Monster(monster)
                    .Race(race)
                    .BodyProperties(body)
                    .SkeletonType((SkeletonType)(female ? 1 : 0))
                    .ActionSet(actionSet)
                    .ActionCode(ref staticAction)
                    .Frame(frame)
                    .Equipment(null)
                    .UseMorphAnims(false)
                    .UseTranslucency(true)
                    .UseTesselation(false)
                    .PrepareImmediately(true);

                RuntimeLog.Write(
                    "TABLEAU-V5-BUILD-BEFORE",
                    "monster=" + monster.StringId +
                    " actionSet=" + actionSet.GetName() +
                    " skeleton=" + actionSet.GetSkeletonName() +
                    " action=act_pose_troop_blaster");

                TaleWorlds.MountAndBlade.View.AgentVisuals fresh =
                    TaleWorlds.MountAndBlade.View.AgentVisuals.Create(
                        data,
                        "DroidekaPartyFresh",
                        false,
                        false,
                        false);

                if (!DroidekaGuard.ValidateVisual(fresh, "TABLEAU-V5-VISUAL"))
                {
                    try { if (fresh != null) fresh.Reset(); } catch { }
                    return false;
                }

                fresh.SetAgentLodZeroOrMaxExternal(true);
                try { fresh.SetAction(ref staticAction, 0f, false); } catch { }

                TaleWorlds.MountAndBlade.View.AgentVisuals previousOld =
                    OldAgentVisualsField == null
                        ? null
                        : OldAgentVisualsField.GetValue(tableau) as TaleWorlds.MountAndBlade.View.AgentVisuals;

                if (previousOld != null &&
                    !object.ReferenceEquals(previousOld, previousCurrent))
                    ResetVisual(previousOld, "previousOld");

                if (previousCurrent != null)
                {
                    try { previousCurrent.SetVisible(false); } catch { }
                }

                fresh.SetVisible(true);

                if (AgentVisualsField != null)
                    AgentVisualsField.SetValue(tableau, fresh);
                if (OldAgentVisualsField != null)
                    OldAgentVisualsField.SetValue(tableau, previousCurrent);
                if (CharacterActionSetField != null)
                    CharacterActionSetField.SetValue(tableau, actionSet);
                if (AgentVisualLoadingCounterField != null)
                    AgentVisualLoadingCounterField.SetValue(tableau, 0);
                if (MountVisualLoadingCounterField != null)
                    MountVisualLoadingCounterField.SetValue(tableau, 0);
                if (EquipmentIndicesDirtyField != null)
                    EquipmentIndicesDirtyField.SetValue(tableau, false);
                if (DirtyField != null)
                    DirtyField.SetValue(tableau, false);

                TaleWorlds.MountAndBlade.View.AgentVisuals mount =
                    MountVisualsField == null
                        ? null
                        : MountVisualsField.GetValue(tableau) as TaleWorlds.MountAndBlade.View.AgentVisuals;
                TaleWorlds.MountAndBlade.View.AgentVisuals oldMount =
                    OldMountVisualsField == null
                        ? null
                        : OldMountVisualsField.GetValue(tableau) as TaleWorlds.MountAndBlade.View.AgentVisuals;

                ResetVisual(mount, "mount");
                if (!object.ReferenceEquals(oldMount, mount))
                    ResetVisual(oldMount, "oldMount");
                if (MountVisualsField != null)
                    MountVisualsField.SetValue(tableau, null);
                if (OldMountVisualsField != null)
                    OldMountVisualsField.SetValue(tableau, null);

                RuntimeLog.Write(
                    "TABLEAU-V5-BUILD-DONE",
                    "current=" + DroidekaGuard.DescribeVisual(fresh) +
                    " old=" + DroidekaGuard.DescribeVisual(previousCurrent) +
                    " mounts=NULL");

                return true;
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("TABLEAU-V5-BUILD-FAIL", ex.ToString());
                return false;
            }
        }

        private static bool IsDroidekaTableau(object tableau)
        {
            try
            {
                if (tableau == null || RaceField == null)
                    return false;

                int race = (int)RaceField.GetValue(tableau);
                return DroidekaGuard.IsDroidekaRace(race);
            }
            catch
            {
                return false;
            }
        }
    }

    internal static class DroidekaActionSetNamePatch
    {
        private static int _hits;

        private static bool Prefix(
            ref string __result,
            Monster __0,
            bool __1,
            string __2)
        {
            if (__0 == null)
                return true;

            string id = __0.StringId;
            if (!string.Equals(id, "droideka", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(id, "droideka_preview", StringComparison.OrdinalIgnoreCase))
                return true;

            __result =
                "as_droideka" +
                (__1 ? "_female" : string.Empty) +
                (__2 ?? string.Empty);

            int hit = System.Threading.Interlocked.Increment(ref _hits);
            if (hit <= 12)
            {
                RuntimeLog.Write(
                    "ACTIONSET-NAME",
                    "#" + hit +
                    " monster=" + id +
                    " baseMonster=" + __0.BaseMonster +
                    " suffix=" + (__2 ?? "<null>") +
                    " -> " + __result);
            }

            return false;
        }
    }

    internal static class DroidekaBodyGeneratorPatch
    {
        private static readonly Type ViewType =
            AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.BodyGenerator.BodyGeneratorView");

        private static readonly PropertyInfo BodyGenProperty =
            ViewType == null ? null : AccessTools.Property(ViewType, "BodyGen");
        private static readonly FieldInfo SceneField =
            ViewType == null ? null : AccessTools.Field(ViewType, "_facegenScene");
        private static readonly FieldInfo InitialFrameField =
            ViewType == null ? null : AccessTools.Field(ViewType, "_initialCharacterFrame");
        private static readonly FieldInfo VisualField =
            ViewType == null ? null : AccessTools.Field(ViewType, "_visualToShow");
        private static readonly FieldInfo NextVisualField =
            ViewType == null ? null : AccessTools.Field(ViewType, "_nextVisualToShow");
        private static readonly FieldInfo RefreshFlagField =
            ViewType == null ? null : AccessTools.Field(ViewType, "_refreshCharacterEntityNextFrame");
        private static readonly FieldInfo CurrentIndexField =
            ViewType == null ? null : AccessTools.Field(ViewType, "_currentAgentVisualIndex");
        private static readonly MethodInfo ClearMethod =
            ViewType == null ? null : AccessTools.Method(ViewType, "ClearAgentVisuals");
        private static readonly MethodInfo AddCharacterMethod =
            ViewType == null ? null : AccessTools.Method(ViewType, "AddCharacterEntity");

        private static int _droidBuilds;
        private static int _humanRestores;
        private static int _frozenTicks;

        private static BodyGenerator GetBodyGen(object view)
        {
            try
            {
                return view == null || BodyGenProperty == null
                    ? null
                    : BodyGenProperty.GetValue(view, null) as BodyGenerator;
            }
            catch
            {
                return null;
            }
        }

        private static bool RefreshPrefix(object __instance)
        {
            BodyGenerator bodyGen = GetBodyGen(__instance);
            if (bodyGen == null)
                return true;

            bool wantsDroid = DroidekaGuard.IsDroidekaRace(bodyGen.Race);

            TaleWorlds.MountAndBlade.View.AgentVisuals current =
                VisualField == null
                    ? null
                    : VisualField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals;
            TaleWorlds.MountAndBlade.View.AgentVisuals next =
                NextVisualField == null
                    ? null
                    : NextVisualField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals;

            RuntimeLog.Write(
                "BODYGEN-ROUTE",
                "race=" + bodyGen.Race +
                " target=" + (wantsDroid ? "DROID" : "VANILLA") +
                " current=" + DroidekaGuard.DescribeVisual(current) +
                " next=" + DroidekaGuard.DescribeVisual(next));

            if (wantsDroid)
            {
                BuildFreshDroid(__instance, bodyGen);
                return false;
            }

            // Normal humans/other races are untouched unless we are explicitly
            // cleaning up a Droideka visual left by the immediately prior race.
            if (!IsDroidVisual(current) && !IsDroidVisual(next))
                return true;

            try
            {
                ClearVisualState(__instance);

                if (bodyGen.Character != null)
                {
                    Equipment equipment = bodyGen.Character.Equipment;
                    bodyGen.CurrentBodyProperties =
                        bodyGen.Character.GetBodyProperties(equipment, -1);
                }

                if (AddCharacterMethod == null)
                {
                    RuntimeLog.Write("BODYGEN-HUMAN-FAIL", "AddCharacterEntity missing.");
                    return true;
                }

                AddCharacterMethod.Invoke(__instance, null);

                if (RefreshFlagField != null)
                    RefreshFlagField.SetValue(__instance, false);

                int hit = System.Threading.Interlocked.Increment(ref _humanRestores);
                RuntimeLog.Write(
                    "BODYGEN-HUMAN-RESTORE",
                    "#" + hit +
                    " next=" +
                    DroidekaGuard.DescribeVisual(
                        NextVisualField == null
                            ? null
                            : NextVisualField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals));

                return false;
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("BODYGEN-HUMAN-FAIL", ex.ToString());
                return true;
            }
        }

        private static bool OnTickPrefix(object __instance, float __0)
        {
            BodyGenerator bodyGen = GetBodyGen(__instance);
            if (bodyGen == null || !DroidekaGuard.IsDroidekaRace(bodyGen.Race))
                return true;

            int hit = System.Threading.Interlocked.Increment(ref _frozenTicks);
            if (hit <= 12 || hit % 180 == 0)
            {
                TaleWorlds.MountAndBlade.View.AgentVisuals current =
                    VisualField == null
                        ? null
                        : VisualField.GetValue(__instance) as TaleWorlds.MountAndBlade.View.AgentVisuals;

                RuntimeLog.Write(
                    "BODYGEN-FREEZE",
                    "#" + hit + " current=" + DroidekaGuard.DescribeVisual(current));
            }

            return false;
        }

        private static bool BuildFreshDroid(object view, BodyGenerator bodyGen)
        {
            try
            {
                Scene scene = SceneField == null ? null : SceneField.GetValue(view) as Scene;
                if (scene == null)
                {
                    RuntimeLog.Write("BODYGEN-DROID-FAIL", "scene=NULL");
                    return false;
                }

                Monster monster = DroidekaGuard.GetMonster(bodyGen.Race);
                MBActionSet actionSet = DroidekaGuard.GetActionSet(bodyGen.IsFemale);

                if (monster == null || !actionSet.IsValid)
                {
                    RuntimeLog.Write(
                        "BODYGEN-DROID-FAIL",
                        "monster=" + (monster == null ? "NULL" : monster.StringId) +
                        " actionSetValid=" + actionSet.IsValid);
                    return false;
                }

                if (!string.Equals(
                        actionSet.GetSkeletonName(),
                        DroidekaGuard.SkeletonName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    RuntimeLog.Write(
                        "BODYGEN-DROID-FAIL",
                        "wrong action-set skeleton=" + actionSet.GetSkeletonName());
                    return false;
                }

                MatrixFrame frame =
                    InitialFrameField == null
                        ? MatrixFrame.Identity
                        : (MatrixFrame)InitialFrameField.GetValue(view);

                ClearVisualState(view);

                AgentVisualsData data = new AgentVisualsData()
                    .Scene(scene)
                    .Monster(monster)
                    .Race(bodyGen.Race)
                    .BodyProperties(bodyGen.CurrentBodyProperties)
                    .SkeletonType((SkeletonType)(bodyGen.IsFemale ? 1 : 0))
                    .ActionSet(actionSet)
                    .Frame(frame)
                    .Equipment(null)
                    .UseMorphAnims(false)
                    .UseTranslucency(true)
                    .UseTesselation(false)
                    .PrepareImmediately(true);

                int hit = System.Threading.Interlocked.Increment(ref _droidBuilds);
                RuntimeLog.Write(
                    "BODYGEN-DROID-ENTER",
                    "#" + hit +
                    " monster=" + monster.StringId +
                    " actionSet=" + actionSet.GetName() +
                    " skeleton=" + actionSet.GetSkeletonName());

                TaleWorlds.MountAndBlade.View.AgentVisuals fresh =
                    TaleWorlds.MountAndBlade.View.AgentVisuals.Create(
                        data,
                        "DroidekaFaceGenPreview",
                        false,
                        false,
                        false);

                if (!DroidekaGuard.ValidateVisual(fresh, "BODYGEN-DROID-VISUAL"))
                {
                    try { if (fresh != null) fresh.Reset(); } catch { }
                    return false;
                }

                fresh.SetAgentLodZeroOrMaxExternal(true);

                try
                {
                    GameEntity entity = fresh.GetEntity();
                    if (entity != null)
                        entity.SetFrame(ref frame, true);
                }
                catch { }

                fresh.SetVisible(true);

                if (VisualField != null)
                    VisualField.SetValue(view, fresh);
                if (NextVisualField != null)
                    NextVisualField.SetValue(view, null);
                if (RefreshFlagField != null)
                    RefreshFlagField.SetValue(view, false);

                RuntimeLog.Write(
                    "BODYGEN-DROID-DONE",
                    "visual=" + DroidekaGuard.DescribeVisual(fresh));

                return true;
            }
            catch (Exception ex)
            {
                RuntimeLog.Write("BODYGEN-DROID-EXCEPTION", ex.ToString());
                return false;
            }
        }

        private static bool IsDroidVisual(TaleWorlds.MountAndBlade.View.AgentVisuals visual)
        {
            string s = DroidekaGuard.DescribeVisual(visual);
            return s.StartsWith(
                DroidekaGuard.SkeletonName + "/",
                StringComparison.OrdinalIgnoreCase);
        }

        private static void ClearVisualState(object view)
        {
            try
            {
                if (ClearMethod != null)
                    ClearMethod.Invoke(view, null);
            }
            catch { }

            if (NextVisualField != null)
                NextVisualField.SetValue(view, null);
            if (CurrentIndexField != null)
                CurrentIndexField.SetValue(view, 0);
            if (RefreshFlagField != null)
                RefreshFlagField.SetValue(view, false);
        }
    }
}


