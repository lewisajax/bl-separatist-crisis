using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;

namespace SeparatistCrisis.Patches;

internal static class SCPreviewDiagnostics
{
	private const string Domain = "separatistcrisis.preview.diagnostics";

	private static Harmony? _harmony;

	private static int _remaining;

	private static readonly ConditionalWeakTable<AgentVisuals, object> MenuVisuals = new ConditionalWeakTable<AgentVisuals, object>();

	private static readonly object MenuVisual = new object();

	internal static void Install()
	{
		if (_harmony == null)
		{
			_remaining = 64;
			_harmony = new Harmony("separatistcrisis.preview.diagnostics");
			_harmony.Patch(AccessTools.Method(typeof(AgentVisuals), "Create", new Type[5]
			{
				typeof(AgentVisualsData),
				typeof(string),
				typeof(bool),
				typeof(bool),
				typeof(bool)
			}), new HarmonyMethod(typeof(SCPreviewDiagnostics), "BeforeCreate"), new HarmonyMethod(typeof(SCPreviewDiagnostics), "AfterCreate"));
			_harmony.Patch(AccessTools.Method(typeof(AgentVisuals), "Refresh", new Type[3]
			{
				typeof(bool),
				typeof(AgentVisualsData),
				typeof(bool)
			}), new HarmonyMethod(typeof(SCPreviewDiagnostics), "BeforeRefresh"));
		}
	}

	internal static void Uninstall()
	{
		_harmony?.UnpatchAll("separatistcrisis.preview.diagnostics");
		_harmony = null;
	}

	private static void BeforeCreate(AgentVisualsData __0, string __1, out bool __state)
	{
		__state = Mission.Current == null && IsMenuPreview(__1);
		if (__state)
		{
			SupplyStandingAction(__0);
		}
		Trace(__0, __1);
	}

	private static void AfterCreate(AgentVisuals __result, bool __state)
	{
		if (__state && __result != null)
		{
			MenuVisuals.GetValue(__result, (AgentVisuals _) => MenuVisual);
		}
	}

	private static void BeforeRefresh(AgentVisuals __instance, AgentVisualsData __1)
	{
		if (Mission.Current == null && MenuVisuals.TryGetValue(__instance, out object _))
		{
			SupplyStandingAction(__1);
		}
		Trace(__1, "Refresh");
	}

	private static bool IsMenuPreview(string name)
	{
		switch (name)
		{
		default:
			return name == "facegenvisual";
		case "CharacterTableau":
		case "TableauCharacterAgentVisuals":
		case "BannerEditorChar":
			return true;
		}
	}

	private static void SupplyStandingAction(AgentVisualsData data)
	{
		if (data != null && data.ActionCodeData.Index < 0)
		{
			ActionIndexCache actionIndexCache = ActionIndexCache.Create("act_run_idle_unarmed");
			if (actionIndexCache.Index >= 0 && MBActionSet.CheckActionAnimationClipExists(data.ActionSetData, in actionIndexCache))
			{
				data.ActionCode(in actionIndexCache);
			}
		}
	}

	private static void Trace(AgentVisualsData data, string name)
	{
		if (data == null || _remaining <= 0 || Mission.Current != null)
		{
			return;
		}
		_remaining--;
		try
		{
			Debug.Print(Describe(data, name));
		}
		catch (Exception ex)
		{
			_remaining = 0;
			Debug.Print("[SC Preview] Tracing disabled: " + ex.GetType().Name);
		}
	}

	internal static string Describe(AgentVisualsData data, string name)
	{
		MatrixFrame frameData = data.FrameData;
		return string.Format(CultureInfo.InvariantCulture, "[SC Preview] {0}; character={1}; scale={2}; race={3}; skeleton={4}; actionSet={5}; action={6}; origin={7}; side={8}; forward={9}; up={10}; morph={11}", name, data.CharacterObjectStringIdData, data.ScaleData, data.RaceData, data.SkeletonTypeData, AccessTools.Field(typeof(MBActionSet), "Index").GetValue(data.ActionSetData), data.ActionCodeData.Index, frameData.origin, frameData.rotation.s, frameData.rotation.f, frameData.rotation.u, data.UseMorphAnimsData);
	}
}
