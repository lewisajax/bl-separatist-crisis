using SeparatistCrisis.Entities;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.ScriptComponents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Abilities
{
    [AbilityAttribute("abi_force_lightning")]
    public class ForceLightningAbility : BaseAbility
    {
        private const float BaseBoxLength = 12f;
        private const float MaxBoxLength = 28f;
        private const float BonusLengthPerSkillPoint = 0.05f;
        private const float BaseBoxSize = 2f;

        private float _boxLength;
        private float _boxSize;

        public float BoxLength
        {
            get { return _boxLength; }
            set { this._boxLength = value; }
        }

        public float BoxSize
        {
            get { return _boxSize; }
            set { this._boxSize = value; }
        }

        public float LastCheck { get; set; }

        public GameEntity? ActiveEntity { get; set; }

        public ForceLightningAbility(AbilityAgent abilityAgent, Ability options) : base(abilityAgent, options)
        {
            this._boxLength = BaseBoxLength;
            this._boxSize = BaseBoxSize;
            this.LastCheck = Mission.Current.CurrentTime;
            this.IsActive = false;
        }

        private float CalculateSkillScaledLength()
        {
            BasicCharacterObject? character = this.AbilityAgent?.Agent?.Character;
            if (character == null)
            {
                return BaseBoxLength;
            }

            // Use a combat/discipline skill available on BasicCharacterObject (e.g., TwoHanded)
            // and scale smoothly from BaseBoxLength up to MaxBoxLength.
            int skillValue = Math.Max(0, character.GetSkillValue(DefaultSkills.TwoHanded));
            float scaledLength = BaseBoxLength + (skillValue * BonusLengthPerSkillPoint);
            return MathF.Clamp(scaledLength, BaseBoxLength, MaxBoxLength);
        }

        private GameEntity CreateReachIndicatorEntity(float reachLength)
        {
            GameEntity reachEntity = GameEntity.CreateEmptyDynamic(Mission.Current.Scene);

            // Place a visible arc/tip marker at the exact end of the current reach length
            // so higher skill levels visibly push the effect line farther forward.
            Mesh tipMarker = Mesh.GetFromResource("editor_cube").CreateCopy();
            tipMarker.SetMaterial(Material.GetFromResource("editor_gizmo"));
            tipMarker.Color = 0xFF33CCFF;

            UIntPtr uintPtr = tipMarker.LockEditDataWrite();
            ManagedMeshEditOperations edit = ManagedMeshEditOperations.Create(tipMarker);

            MatrixFrame tipTransform = new MatrixFrame(
                0.35f, 0f, 0f, 0f,
                0f, 0.35f, 0f, 0f,
                0f, 0f, 0.35f, 0f,
                0f, reachLength, 0f, 1f);

            edit.TransformVerticesToParent(tipTransform);
            edit.Weld();
            edit.EnsureTransformedVertices();
            edit.FinalizeEditing();

            tipMarker.ComputeNormals();
            tipMarker.ComputeTangents();
            tipMarker.UnlockEditDataWrite(uintPtr);
            tipMarker.RecomputeBoundingBox();
            tipMarker.UpdateBoundingBox();
            reachEntity.AddMesh(tipMarker);

            GameEntity tipParticles = GameEntity.CreateEmptyDynamic(Mission.Current.Scene);
            tipParticles.AddParticleSystemComponent("prt_basic_fire_smoke");
            MatrixFrame tipPrtFrame = new MatrixFrame(
                0.6f, 0f, 0f, 0f,
                0f, 0.6f, 0f, 0f,
                0f, 0f, 0.6f, 0f,
                0f, reachLength, 0f, 1f);
            tipParticles.SetFrame(ref tipPrtFrame);
            reachEntity.AddChild(tipParticles);

            return reachEntity;
        }

        public Mesh CreateMesh()
        {
            Mesh cube = Mesh.GetFromResource("editor_cube").CreateCopy();
            cube.SetMaterial(Material.GetFromResource("editor_gizmo"));
            cube.Color = 0xFF1E90FF;

            // Changes the material globally
            /*cube.GetMaterial().SetAlphaBlendMode(Material.MBAlphaBlendMode.Multiply);
            cube.SetColorAlpha(0U);*/

            UIntPtr uintPtr = cube.LockEditDataWrite();
            ManagedMeshEditOperations edit = ManagedMeshEditOperations.Create(cube);

            MatrixFrame transform = new MatrixFrame(
                this.BoxSize, 0f, 0f, 0f,
                0f, this.BoxLength, 0f, 0f,
                0f, 0f, this.BoxSize, 0f,
                0f, this.BoxLength / 2, 0f, 1f);

            edit.TransformVerticesToParent(transform);
            edit.Weld();
            edit.EnsureTransformedVertices();
            edit.FinalizeEditing();

            cube.ComputeNormals();
            cube.ComputeTangents();
            cube.UnlockEditDataWrite(uintPtr);
            cube.RecomputeBoundingBox();
            cube.UpdateBoundingBox();
            return cube;
        }

        /*anim_reactions_scared_1
        anim_scared_idle_1 - crouched panicing
        anim_scared_idle_2 - hands to chest

        beggar_walk_forward - staggered walk if we want the npc to still move

        musician_idle_stand_active
        musician_idle_stand_cheerful*/

        public override void OnTick(float dt)
        {
            if (Mission.Current.InputManager.IsKeyReleased(TaleWorlds.InputSystem.InputKey.B))
            {
                this.ActiveEntity?.Remove(0);
                this.ActiveEntity = null;
                this.LastCheck = Mission.Current.CurrentTime;
                this.IsActive = false;

                return;
            }

            if (Mission.Current.InputManager.IsKeyDown(TaleWorlds.InputSystem.InputKey.B))
            {
                if (!this.IsActive && Mission.Current.CurrentTime > ((this.LastCheck + dt) + 4f))
                {
                    this._boxLength = this.CalculateSkillScaledLength();
                    this._boxSize = BaseBoxSize;

                    Agent agent = this.AbilityAgent.Agent;

                    Mesh cube = this.CreateMesh();
                    // Mesh cube = Mesh.GetFromResource("physics_capsule");

                    // physics_capsule
                    // physics_test_capsule
                    // barrier_capsule

                    // bo_editor_cube

                    // editor_cylinder
                    // bo_physics_test_cylinder

                    // bo_barrier_cone for cone collider

                    GameEntity entity = GameEntity.CreateEmptyDynamic(Mission.Current.Scene);
                    PhysicsShape body = PhysicsShape.GetFromResource("bo_editor_cube");

                    object obj = new object();
                    lock(obj)
                    {
                        body.Prepare();
                        CapsuleData capsule = new CapsuleData(this.BoxSize, cube.GetBoundingBoxMin(), cube.GetBoundingBoxMax());
                        body.AddCapsule(capsule);
                    }

                    entity.SetBodyShape(body);
                    entity.AddPhysics(1, entity.CenterOfMass, entity.GetBodyShape(), agent.LookDirection * 10, agent.LookDirection * 10, PhysicsMaterial.GetFromName("boulder_stone"), false, 1);
                    // entity.SetPhysicsState(true, true);
                    // entity.EnableDynamicBody();

                    entity.AddMesh(cube);

                    MatrixFrame globalFrame = agent.AgentVisuals.GetGlobalFrame();
                    MatrixFrame boneEntitialFrameWithIndex = agent.AgentVisuals.GetSkeleton().GetBoneEntitialFrameWithIndex(agent.Monster.MainHandItemBoneIndex);
                    MatrixFrame matrixFrame = globalFrame.TransformToParent(boneEntitialFrameWithIndex);

                    entity.SetGlobalFrame(new MatrixFrame(agent.LookRotation, matrixFrame.origin));

                    entity.SetFrameChanged();
                    entity.RecomputeBoundingBox();

                    GameEntity prtEntity = GameEntity.CreateEmptyDynamic(Mission.Current.Scene);
                    prtEntity.AddParticleSystemComponent("prt_basic_fire_smoke");

                    MatrixFrame prtTransform = new MatrixFrame(
                        this.BoxSize, 0f, 0f, 0f,
                        0f, this.BoxLength, 0f, 0f,
                        0f, 0f, this.BoxSize, 0f,
                        0f, 1f, 0f, 1f);
                    prtTransform.rotation.RotateAboutForward(90f);

                    prtEntity.SetFrame(ref prtTransform);

                    entity.AddChild(prtEntity);
                    entity.AddChild(this.CreateReachIndicatorEntity(this._boxLength));

                    entity.CreateAndAddScriptComponent(ForceLightningProjectile.Name, false);
                    entity.GetFirstScriptOfType<ForceLightningProjectile>().AbilityAgent = this.AbilityAgent;
                    entity.CallScriptCallbacks(true);

                    /*GameEntity entity2 = GameEntity.CreateEmptyDynamic(Mission.Current.Scene);
                    Mesh cube2 = Mesh.GetFromResource("editor_cube").CreateCopy();
                    cube2.Color = 0xFF0000;
                    entity2.AddMesh(cube2);
                    entity2.SetGlobalFrame(new MatrixFrame(entity.GetFrame().rotation, entity.GlobalBoxMax));

                    GameEntity entity3 = GameEntity.CreateEmptyDynamic(Mission.Current.Scene);
                    Mesh cube3 = Mesh.GetFromResource("editor_cube").CreateCopy();
                    cube3.Color = 0x00F0FF;
                    entity3.AddMesh(cube2);
                    entity3.SetGlobalFrame(new MatrixFrame(entity.GetFrame().rotation, entity.GlobalBoxMin));*/

                    if (this.ActiveEntity == null)
                    {
                        this.ActiveEntity = entity;
                        this.IsActive = true;
                    }
                }
            }
        }

        public override void Dispose()
        {
            base.Dispose();
            this.ActiveEntity?.ClearEntityComponents(true, true, true);
            this.ActiveEntity = null;
        }
    }
}
