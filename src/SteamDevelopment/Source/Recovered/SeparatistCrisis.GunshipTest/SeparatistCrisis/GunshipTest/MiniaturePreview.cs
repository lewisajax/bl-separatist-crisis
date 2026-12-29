using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SeparatistCrisis.GunshipTest;

public static class MiniaturePreview
{
	private sealed class State
	{
		public GameEntity Entity;

		public bool Failed;

		public string Id;
	}

	private static readonly ConditionalWeakTable<object, State> States = new ConditionalWeakTable<object, State>();

	private static Type tableauType;

	private static bool installed;

	public static void Install()
	{
		if (!installed)
		{
			tableauType = AccessTools.TypeByName("TaleWorlds.MountAndBlade.View.Tableaus.CharacterTableau");
			if (!(tableauType == null))
			{
				Harmony harmony = new Harmony("SeparatistCrisis.LAAT.Miniature");
				harmony.Patch(AccessTools.Method(tableauType, "OnTick"), null, new HarmonyMethod(typeof(MiniaturePreview).GetMethod("AfterTick")));
				harmony.Patch(AccessTools.Method(tableauType, "OnFinalize"), new HarmonyMethod(typeof(MiniaturePreview).GetMethod("BeforeFinalize")));
				installed = true;
			}
		}
	}

	private static object Get(object obj, string name)
	{
		return AccessTools.Field(tableauType, name).GetValue(obj);
	}

	public static void BeforeFinalize(object __instance)
	{
		if (!States.TryGetValue(__instance, out var value))
		{
			return;
		}
		try
		{
			if (value.Entity != null)
			{
				value.Entity.Remove(0);
			}
		}
		catch
		{
		}
		States.Remove(__instance);
	}

	public static void AfterTick(object __instance)
	{
		try
		{
			string id = Get(__instance, "_charStringId") as string;
			if (!VehicleProfile.IsPilot(id))
			{
				BeforeFinalize(__instance);
				return;
			}
			if (States.TryGetValue(__instance, out var value) && value.Id != id)
			{
				BeforeFinalize(__instance);
			}
			State value2 = States.GetValue(__instance, (object key) => new State
			{
				Id = id
			});
			if (value2.Failed)
			{
				return;
			}
			if (value2.Entity == null)
			{
				Scene scene = Get(__instance, "_tableauScene") as Scene;
				if (scene == null)
				{
					return;
				}
				MetaMesh copy = MetaMesh.GetCopy(VehicleProfile.Visual(id), showErrors: true, mayReturnNull: true);
				if (copy == null)
				{
					value2.Failed = true;
					return;
				}
				value2.Entity = GameEntity.CreateEmpty(scene, isModifiableFromEditor: false, createPhysics: true, callScriptCallbacks: false);
				MatrixFrame frame = (MatrixFrame)Get(__instance, "_initialSpawnFrame");
				frame.origin += new Vec3(0f, 0f, 0.7f);
				frame.rotation.RotateAboutUp(3.6915927f);
				frame.rotation.s *= 0.1f;
				frame.rotation.f *= 0.1f;
				frame.rotation.u *= 0.1f;
				value2.Entity.AddMultiMesh(copy);
				value2.Entity.SetGlobalFrame(in frame);
			}
			string[] array = new string[4] { "_agentVisuals", "_oldAgentVisuals", "_mountVisuals", "_oldMountVisuals" };
			foreach (string name in array)
			{
				object obj = Get(__instance, name);
				if (obj != null)
				{
					AccessTools.Method(obj.GetType(), "SetVisible").Invoke(obj, new object[1] { false });
				}
			}
		}
		catch (Exception ex)
		{
			BeforeFinalize(__instance);
			States.GetValue(__instance, (object key) => new State()).Failed = true;
			Debug.Print("[Gunships V11.7 Radio] miniature preview fallback: " + ex.Message);
		}
	}
}
