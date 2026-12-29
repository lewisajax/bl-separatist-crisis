using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Engine.Screens;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.MapLighting;

public sealed class Entry : MBSubModuleBase
{
	private static Func<Scene, bool> isGalaxy;

	private static bool installed;

	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		if (installed)
		{
			return;
		}
		try
		{
			Install();
			Debug.Print("[SC Galaxy Lighting] Installed galaxy view preservation v2 using loaded modules.");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Galaxy Lighting] Using normal cleanup: " + ex);
		}
	}

	private static Type LoadedType(string assemblyName, string name)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			if (!assembly.IsDynamic && string.Equals(assembly.GetName().Name, assemblyName, StringComparison.OrdinalIgnoreCase))
			{
				return assembly.GetType(name, throwOnError: true);
			}
		}
		throw new TypeLoadException("Not loaded: " + assemblyName);
	}

	private static void Install()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		if (!installed)
		{
			Type type = LoadedType("SeparatistCrisis", "SeparatistCrisis.Map.SCGalaxyEnvironment");
			isGalaxy = (Func<Scene, bool>)Delegate.CreateDelegate(typeof(Func<Scene, bool>), AccessTools.DeclaredMethod(type, "IsGalaxyMap", new Type[1] { typeof(Scene) }, (Type[])null));
			Type type2 = LoadedType("SandBox.View", "SandBox.View.Map.MapScreen");
			MethodInfo methodInfo = AccessTools.DeclaredMethod(type2, "ClearGPUMemory", Type.EmptyTypes, (Type[])null);
			MethodInfo methodInfo2 = new Harmony("separatistcrisis.galaxy.preserveview").Patch((MethodBase)methodInfo, (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "KeepMapView", (Type[])null), (HarmonyMethod)null);
			if (methodInfo2 == null)
			{
				throw new InvalidOperationException("Harmony did not install the patch");
			}
			installed = true;
		}
	}

	internal static IEnumerable<CodeInstruction> KeepMapView(IEnumerable<CodeInstruction> instructions)
	{
		MethodInfo target = AccessTools.Method(typeof(SceneLayer), "ClearRuntimeGPUMemory", new Type[1] { typeof(bool) }, (Type[])null);
		MethodInfo wrapper = AccessTools.DeclaredMethod(typeof(Entry), "ReleaseView", (Type[])null, (Type[])null);
		int count = 0;
		foreach (CodeInstruction ins in instructions)
		{
			if (CodeInstructionExtensions.Calls(ins, target))
			{
				ins.opcode = OpCodes.Call;
				ins.operand = wrapper;
				count++;
			}
			yield return ins;
		}
		if (count != 1)
		{
			throw new InvalidOperationException("Unexpected map scene cleanup count: " + count);
		}
	}

	private static void ReleaseView(SceneLayer layer, bool removeTerrain)
	{
		try
		{
			Scene scene = layer.SceneView.GetScene();
			if (isGalaxy(scene))
			{
				Debug.Print("[SC Galaxy Lighting] Kept galaxy scene view during mission preload.");
				return;
			}
			Debug.Print("[SC Galaxy Lighting] Normal scene cleanup: " + scene.GetName());
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Galaxy Lighting] Galaxy check failed: " + ex.Message);
		}
		layer.ClearRuntimeGPUMemory(removeTerrain);
	}
}
