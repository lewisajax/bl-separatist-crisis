using System;
using System.Globalization;
using HarmonyLib;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;

namespace SeparatistCrisis.Patches
{
    // Read-only, bounded tracing for the unresolved setup-screen preview defect.
    internal static class SCPreviewDiagnostics
    {
        private const string Domain = "separatistcrisis.preview.diagnostics";
        private static Harmony? _harmony;
        private static int _remaining;
        internal static void Install()
        {
            if (_harmony != null) return;
            _remaining = 64;
            _harmony = new Harmony(Domain);
            _harmony.Patch(AccessTools.Method(typeof(AgentVisuals), "Create",
                new[] { typeof(AgentVisualsData), typeof(string), typeof(bool), typeof(bool), typeof(bool) }),
                prefix: new HarmonyMethod(typeof(SCPreviewDiagnostics), nameof(BeforeCreate)));
            _harmony.Patch(AccessTools.Method(typeof(AgentVisuals), "Refresh",
                new[] { typeof(bool), typeof(AgentVisualsData), typeof(bool) }),
                prefix: new HarmonyMethod(typeof(SCPreviewDiagnostics), nameof(BeforeRefresh)));
        }
        internal static void Uninstall()
        {
            _harmony?.UnpatchAll(Domain);
            _harmony = null;
        }
        private static void BeforeCreate(AgentVisualsData __0, string __1) => Trace(__0, __1);
        private static void BeforeRefresh(AgentVisualsData __1) => Trace(__1, "Refresh");
        private static void Trace(AgentVisualsData data, string name)
        {
            if (data == null || _remaining <= 0 || Mission.Current != null) return;
            --_remaining;
            try { Debug.Print(Describe(data, name)); }
            catch (Exception exception)
            {
                _remaining = 0;
                Debug.Print("[SC Preview] Tracing disabled: " + exception.GetType().Name);
            }
        }
        internal static string Describe(AgentVisualsData data, string name)
        {
            MatrixFrame frame = data.FrameData;
            return string.Format(CultureInfo.InvariantCulture,
                "[SC Preview] {0}; character={1}; scale={2}; race={3}; skeleton={4}; actionSet={5}; action={6}; origin={7}; side={8}; forward={9}; up={10}; morph={11}",
                name, data.CharacterObjectStringIdData, data.ScaleData, data.RaceData,
                data.SkeletonTypeData, AccessTools.Field(typeof(MBActionSet), "Index").GetValue(data.ActionSetData), data.ActionCodeData.Index,
                frame.origin, frame.rotation.s, frame.rotation.f, frame.rotation.u, data.UseMorphAnimsData);
        }
    }
}
