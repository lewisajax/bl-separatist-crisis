using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.IO;
using HarmonyLib;
using SeparatistCrisis.Map.Views;
using SeparatistCrisis.Map.ViewModels;
using SandBox.ViewModelCollection.MapSiege;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCSiegeDefence
{
    public sealed class Entry : MBSubModuleBase
    {
        private const string Id = "separatistcrisis.hempire.defenderpanel";
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad(); SaveMenuRig.Install(); CampaignPolish.Install(); RaceCompanions.Install(); FactionWanderers.Install(); DroidArmorRules.Install(); BattleFreezeTrace.Install(); QuestMarketRepair.Install();
            var harmony = new Harmony(Id);
            try
            {
                Hooks.Resolve(); ForceLightningLifetime.Install();
                harmony.Patch(AccessTools.DeclaredMethod(typeof(SCMapSiegeOverlayView), "CreateLayout"),
                    postfix: new HarmonyMethod(typeof(Hooks), nameof(Hooks.AfterLayout)));
                harmony.Patch(AccessTools.DeclaredMethod(typeof(SCMapSiegeVM), "Update", new[] { typeof(float) }),
                    prefix: new HarmonyMethod(typeof(Hooks), nameof(Hooks.BeforeUpdate)), postfix: new HarmonyMethod(typeof(Hooks), nameof(Hooks.AfterUpdate)));
                harmony.Patch(AccessTools.DeclaredMethod(typeof(SCMapSiegeVM), "RefreshValues"),
                    postfix: new HarmonyMethod(typeof(Hooks), nameof(Hooks.AfterRefresh)));
                harmony.Patch(AccessTools.DeclaredMethod(typeof(SCMapSiegeOverlayView), "OnFinalize"),
                    prefix: new HarmonyMethod(typeof(Hooks), nameof(Hooks.BeforeFinalize)));
                Hooks.Log("Defender panel hooks registered; core assembly unchanged.");
            }
            catch (Exception e)
            {
                try { harmony.UnpatchAll(Id); } catch (Exception undo) { Hooks.Log("Unpatch: " + undo); }
                Hooks.Log("Panel unavailable: " + e);
            }
        }
        protected override void OnGameStart(Game game, IGameStarter starter) { base.OnGameStart(game,starter); if(starter is TaleWorlds.CampaignSystem.CampaignGameStarter c) {c.AddBehavior(new CampaignPolish());c.AddBehavior(new DroidCreationFinal());c.AddBehavior(new DroidMarketsAndWanderers());} }
        public override void OnMissionBehaviorInitialize(Mission mission) { base.OnMissionBehaviorInitialize(mission); if(mission.GetMissionBehavior<ForceLightningLifetime>()==null) mission.AddMissionBehavior(new ForceLightningLifetime()); }
        public override void OnGameEnd(Game game)
        {
            Hooks.CloseAll();
            base.OnGameEnd(game);
        }
    }

    internal static class Hooks
    {
        private sealed class Binding
        {
            public SCMapSiegeOverlayView View = null!;
            public SCMapSiegeVM Source = null!;
            public SCMapSiegePanelVM Panel = null!;
            public GauntletLayer Layer = null!;
            public GauntletMovieIdentifier? Movie;
        }
        private static readonly Dictionary<SCMapSiegeOverlayView, Binding> ByView = new Dictionary<SCMapSiegeOverlayView, Binding>();
        private static readonly Dictionary<SCMapSiegeVM, Binding> BySource = new Dictionary<SCMapSiegeVM, Binding>();
        private static FieldInfo _source = null!, _layer = null!, _camera = null!;
        private static MethodInfo _select = null!, _leader = null!;

        internal static void Resolve()
        {
            var view = typeof(SCMapSiegeOverlayView);
            var vm = typeof(SCMapSiegeVM);
            _source = AccessTools.Field(view,"_dataSource") ?? throw new MissingFieldException(view.FullName,"_dataSource");
            _layer = AccessTools.Field(view,"_layerAsGauntletLayer") ?? throw new MissingFieldException(view.FullName,"_layerAsGauntletLayer");
            _camera = AccessTools.Field(vm,"_mapCamera") ?? throw new MissingFieldException(vm.FullName,"_mapCamera");
            _select = AccessTools.DeclaredMethod(vm,"OnPOISelection", new[] { typeof(MapSiegePOIVM) }) ?? throw new MissingMethodException(vm.FullName,"OnPOISelection");
            _leader = AccessTools.PropertyGetter(vm,"IsPlayerLeaderOfSiegeEvent") ?? throw new MissingMethodException(vm.FullName,"get_IsPlayerLeaderOfSiegeEvent");
            if (_source.FieldType != vm || _layer.FieldType != typeof(GauntletLayer) || _camera.FieldType != typeof(Camera) ||
                _select.ReturnType != typeof(void) || _leader.ReturnType != typeof(bool)) throw new InvalidOperationException("Unexpected core signature");
            if (AccessTools.DeclaredMethod(view,"CreateLayout") == null || AccessTools.DeclaredMethod(view,"OnFinalize") == null ||
                AccessTools.DeclaredMethod(vm,"Update",new[]{typeof(float)}) == null || AccessTools.DeclaredMethod(vm,"RefreshValues") == null)
                throw new MissingMethodException("Core siege lifecycle changed");
        }
        internal static void Log(string message)
        {
            try {
                var dir = System.IO.Path.GetDirectoryName(typeof(Entry).Assembly.Location);
                if (dir != null) File.AppendAllText(System.IO.Path.Combine(dir,"sc_siege_defence.log"),DateTime.UtcNow.ToString("O")+" "+message+Environment.NewLine);
            } catch { }
        }
        public static void AfterLayout(SCMapSiegeOverlayView __instance)
        {
            Binding? state = null;
            try
            {
                if (ByView.TryGetValue(__instance,out var previous)) Close(previous);
                if (PlayerSiege.PlayerSiegeEvent == null || !SCMapSiegePanelVM.IsShownForSide(PlayerSiege.PlayerSide)) return;
                var source = (SCMapSiegeVM?)_source.GetValue(__instance);
                var layer = (GauntletLayer?)_layer.GetValue(__instance);
                if (source == null || layer == null) return;
                var camera = (Camera?)_camera.GetValue(source);
                if (camera == null || source.ProductionController == null) return;
                var slots = source.PointsOfInterest.Where(x => x.Type == MapSiegePOIVM.POIType.DefenderSiegeMachine).OrderBy(x=>x.MachineIndex).ToArray();
                if (slots.Length == 0) return;
                if (slots.Where((x,i)=>x.MachineIndex != i).Any()) { Log("Unmapped siege slots; panel skipped."); return; }
                var select = (Action<MapSiegePOIVM>)Delegate.CreateDelegate(typeof(Action<MapSiegePOIVM>),source,_select);
                var leader = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>),source,_leader);
                var panel = new SCMapSiegePanelVM(MapSiegePOIVM.POIType.DefenderSiegeMachine,slots.Select(x=>x.MapSceneLocationFrame).ToArray(),camera,source.ProductionController,select,leader);
                panel.Update();
                state = new Binding { View=__instance, Source=source, Panel=panel, Layer=layer };
                state.Movie = layer.LoadMovie("SCMapSiegePanel",panel);
                if (state.Movie == null) throw new InvalidOperationException("Panel movie did not load.");
                ByView.Add(__instance,state);
                BySource.Add(source,state);
                Log("Defender panel loaded: "+slots.Length+" slots.");
            }
            catch (Exception e) { if(state!=null) Close(state); Log("Create panel failed: "+e); }
        }
        public static void BeforeUpdate(SCMapSiegeVM __instance)
        {
            if (!BySource.TryGetValue(__instance,out var state)) return;
            try
            {
                if (PlayerSiege.PlayerSiegeEvent == null || !SCMapSiegePanelVM.IsShownForSide(PlayerSiege.PlayerSide)) { Close(state); return; }
                state.Panel.Update();
            }
            catch (Exception e) { Log("Panel update failed, reverting to standard overlay: "+e); Close(state); }
        }
        public static void AfterUpdate(SCMapSiegeVM __instance) { try { OrbitMarkers.Update(__instance, (Camera?)_camera.GetValue(__instance)); } catch (Exception e) { Log("Marker layout unavailable: "+e); } }
        public static void AfterRefresh(SCMapSiegeVM __instance)
        {
            if (!BySource.TryGetValue(__instance,out var state)) return;
            try
            {
                if (PlayerSiege.PlayerSiegeEvent == null) { Close(state); return; }
                state.Panel.RefreshValues();
            }
            catch (Exception e) { Log("Panel refresh failed: "+e); Close(state); }
        }
        public static void BeforeFinalize(SCMapSiegeOverlayView __instance)
        {
            if (ByView.TryGetValue(__instance,out var state)) Close(state);
        }
        private static void Close(Binding state)
        {
            ByView.Remove(state.View);
            BySource.Remove(state.Source);
            try
            {
                var production = state.Source.ProductionController;
                if (production != null && production.IsEnabled && state.Panel.Slots.Any(slot=>slot.POI==production.LatestSelectedPOI))
                    production.ExecuteDisable();
            } catch (Exception e) { Log("Close production: "+e); }
            try { if (state.Movie != null) state.Layer.ReleaseMovie(state.Movie); }
            catch (Exception e) { Log("Release panel: "+e); }
            state.Movie = null;
        }
        internal static void CloseAll()
        {
            foreach (var state in ByView.Values.ToArray()) Close(state);
        }
    }
}


