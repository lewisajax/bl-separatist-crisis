using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Tableaus;

namespace SCDroidekaTableauFix;

public static class Render
{
	private sealed class State
	{
		public GameEntity Root;

		public WeakGameEntity Weak;

		public Scene Scene;

		public bool Failed;
	}

	internal static Action<GameEntity, Scene, float> Attach;

	private static readonly ConditionalWeakTable<CharacterTableau, State> States = new ConditionalWeakTable<CharacterTableau, State>();

	private static bool logged;

	public static bool SkipLegacy()
	{
		return false;
	}

	private static void Error(Exception ex)
	{
		if (!logged)
		{
			logged = true;
			Debug.Print("[SC Droideka Tableau] " + ex);
		}
	}

	private static bool Match(Equipment equipment, string id)
	{
		if (!string.Equals(id, "separatist_droideka_test", StringComparison.OrdinalIgnoreCase))
		{
			if (equipment != null)
			{
				return equipment[EquipmentIndex.Body].Item?.StringId == "dka_frame";
			}
			return false;
		}
		return true;
	}

	private static void Remove(State s)
	{
		if (s.Root != null && s.Weak.IsValid)
		{
			s.Root.SetVisibilityExcludeParents(visible: false);
			s.Root.Remove(100);
		}
		s.Root = null;
		s.Weak = default;
		s.Scene = null;
		s.Failed = false;
	}

	private static void ShowTree(GameEntity e)
	{
		e.SetVisibilityExcludeParents(visible: true);
		for (int i = 0; i < e.ChildCount; i++)
		{
			GameEntity child = e.GetChild(i);
			if (child != null)
			{
				ShowTree(child);
			}
		}
	}

	public static void Tick(CharacterTableau __instance, Equipment ____equipment, Scene ____tableauScene, MatrixFrame ____initialSpawnFrame, float ____mainCharacterRotation, string ____charStringId, AgentVisuals ____agentVisuals, AgentVisuals ____oldAgentVisuals, bool ____isFinalized)
	{
		if (____isFinalized)
		{
			return;
		}
		if (!Match(____equipment, ____charStringId))
		{
			if (States.TryGetValue(__instance, out var value))
			{
				try
				{
					Remove(value);
				}
				catch (Exception ex)
				{
					Error(ex);
				}
				States.Remove(__instance);
			}
		}
		else
		{
			if (____tableauScene == null || ____agentVisuals == null)
			{
				return;
			}
			State value2 = States.GetValue(__instance, (CharacterTableau _) => new State());
			try
			{
				if (value2.Scene != null && value2.Scene != ____tableauScene)
				{
					Remove(value2);
				}
				if (value2.Failed)
				{
					return;
				}
				if (value2.Root != null && !value2.Weak.IsValid)
				{
					value2.Root = null;
					value2.Scene = null;
					value2.Failed = true;
					return;
				}
				if (value2.Root == null)
				{
					value2.Scene = ____tableauScene;
					value2.Root = GameEntity.CreateEmpty(____tableauScene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
					value2.Weak = value2.Root.WeakEntity;
					value2.Root.Name = "sc_droideka_independent_preview";
					Attach(value2.Root, ____tableauScene, 1.05f);
					if (value2.Root.ChildCount == 0)
					{
						throw new InvalidOperationException("Droideka pose returned no meshes");
					}
					ShowTree(value2.Root);
					value2.Root.CheckResources(addToQueue: true, checkFaceResources: true);
					Debug.Print("[SC Droideka Tableau] Independent full-size preview created.");
				}
				MatrixFrame frame = ____initialSpawnFrame;
				frame.rotation.RotateAboutUp(____mainCharacterRotation);
				value2.Root.SetGlobalFrame(in frame);
				value2.Root.SetVisibilityExcludeParents(visible: true);
				____agentVisuals.SetVisible(false);
				if (____oldAgentVisuals != null)
				{
					____oldAgentVisuals.SetVisible(false);
				}
			}
			catch (Exception ex2)
			{
				try
				{
					Remove(value2);
				}
				catch (Exception ex3)
				{
					Error(ex3);
				}
				value2.Failed = true;
				Error(ex2);
			}
		}
	}

	public static void FinalizeTableau(CharacterTableau __instance)
	{
		States.Remove(__instance);
	}
}
