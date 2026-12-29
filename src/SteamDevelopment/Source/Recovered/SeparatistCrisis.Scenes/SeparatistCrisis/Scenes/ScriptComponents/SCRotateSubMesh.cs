using System.Collections.Generic;
using System.Linq;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SeparatistCrisis.Scenes.ScriptComponents;

public class SCRotateSubMesh : ScriptComponentBehavior
{
	private Mat3 _currentRotaton;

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
		SetScriptComponentToTick(GetTickRequirement());
	}

	private void Rotate(float dt)
	{
		if (Meshes != null && Meshes.Length != 0)
		{
			Mesh baseMesh = Meshes[0].GetBaseMesh();
			_currentRotaton.RotateAboutForward(_yRotation * dt);
			_currentRotaton.RotateAboutSide(_xRotation * dt);
			_currentRotaton.RotateAboutUp(_zRotation * dt);
			for (int i = 0; i < Meshes.Length; i++)
			{
				Mesh obj = Meshes[i];
				ref Mat3 currentRotaton = ref _currentRotaton;
				MatrixFrame localFrame = baseMesh.GetLocalFrame();
				obj.SetLocalFrame(new MatrixFrame(in currentRotaton, in localFrame.origin));
			}
			GameEntity.UpdateTriadFrameForEditorForAllChildren();
		}
	}

	public override TickRequirement GetTickRequirement()
	{
		return base.GetTickRequirement() | TickRequirement.TickParallel;
	}

	protected override void OnTickParallel(float dt)
	{
		if (IsEntityVisible)
		{
			Rotate(dt);
		}
	}

	protected override void OnEditorInit()
	{
		base.OnEditorInit();
		IsEntityVisible = true;
	}

	protected override void OnEditorTick(float dt)
	{
		base.OnEditorTick(dt);
		if (IsEntityVisible)
		{
			Rotate(dt);
		}
	}

	protected override void OnEditorVariableChanged(string variableName)
	{
		base.OnEditorVariableChanged(variableName);
		if (variableName == "Mesh Tag" && GameEntity != null)
		{
			IEnumerable<Mesh> allMeshesWithTag = GameEntity.GetAllMeshesWithTag(_subMeshTag);
			Meshes = allMeshesWithTag.ToArray();
			if (Meshes.Length != 0)
			{
				_currentRotaton = Meshes[0].GetBaseMesh().GetLocalFrame().rotation.ToQuaternion().ToMat3();
			}
		}
	}
}
