using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SeparatistCrisis.Scenes.ScriptComponents
{
    public class SCRotateSubMesh: ScriptComponentBehavior
    {

        [EditableScriptComponentVariable(true, "X")]
        private float _xRotation;

        [EditableScriptComponentVariable(true, "Y")]
        private float _yRotation;

        [EditableScriptComponentVariable(true, "Z")]
        private float _zRotation;

        [EditableScriptComponentVariable(true, "Mesh Tag")]
        private string _subMeshTag = "";

        public Mesh[]? Meshes { get; set; }

        public bool IsEntityVisible { get; set; }

        protected override void OnInit()
        {
            base.OnInit();
            InitializeMeshes();
            base.SetScriptComponentToTick(this.GetTickRequirement());
        }

        private void Rotate(float dt)
        {
            if (this.Meshes != null && this.Meshes.Length > 0)
            {
                foreach (Mesh mesh in this.Meshes)
                {
                    // Preserve each mesh's own origin and orientation. Using the
                    // first base mesh's frame collapses separate submeshes together.
                    MatrixFrame frame = mesh.GetLocalFrame();
                    frame.rotation.RotateAboutForward(this._yRotation * dt);
                    frame.rotation.RotateAboutSide(this._xRotation * dt);
                    frame.rotation.RotateAboutUp(this._zRotation * dt);
                    mesh.SetLocalFrame(frame);
                }

            }
        }

        public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
        {
            return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick;
        }

        protected override void OnTick(float dt)
        {
            if (this.IsEntityVisible)
            {
                this.Rotate(dt);
            }
        }

        protected override void OnEditorInit()
        {
            base.OnEditorInit();
            InitializeMeshes();
        }

        protected override void OnEditorTick(float dt)
        {
            base.OnEditorTick(dt);
            if (this.IsEntityVisible)
            {
                this.Rotate(dt);
            }
        }

        protected override void OnEditorVariableChanged(string variableName)
        {
            base.OnEditorVariableChanged(variableName);
            if (variableName == "Mesh Tag" || variableName == nameof(_subMeshTag))
                InitializeMeshes();
        }

        private void InitializeMeshes()
        {
            this.Meshes = string.IsNullOrWhiteSpace(_subMeshTag) || this.GameEntity == null
                ? Array.Empty<Mesh>() : this.GameEntity.GetAllMeshesWithTag(_subMeshTag).ToArray();
            this.IsEntityVisible = true;
        }
    }
}
