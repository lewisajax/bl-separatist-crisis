using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SandBox.ViewModelCollection.MapSiege;
using SeparatistCrisis.Map.ViewModels;
using SeparatistCrisis.Map.Views;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;

namespace SeparatistCrisis.SiegeDefence
{
	internal static class Hooks
	{
		private sealed class Binding
		{
			public SCMapSiegeOverlayView View;

			public SCMapSiegeVM Source;

			public SCMapSiegePanelVM Panel;

			public GauntletLayer Layer;

			public GauntletMovieIdentifier? Movie;
		}

		private static readonly Dictionary<SCMapSiegeOverlayView, Binding> ByView = new Dictionary<SCMapSiegeOverlayView, Binding>();

		private static readonly Dictionary<SCMapSiegeVM, Binding> BySource = new Dictionary<SCMapSiegeVM, Binding>();

		private static FieldInfo _source = null;

		private static FieldInfo _layer = null;

		private static FieldInfo _camera = null;

		private static MethodInfo _select = null;

		private static MethodInfo _leader = null;

		internal static void Resolve()
		{
			Type typeFromHandle = typeof(SCMapSiegeOverlayView);
			Type typeFromHandle2 = typeof(SCMapSiegeVM);
			_source = AccessTools.Field(typeFromHandle, "_dataSource") ?? throw new MissingFieldException(typeFromHandle.FullName, "_dataSource");
			_layer = AccessTools.Field(typeFromHandle, "_layerAsGauntletLayer") ?? throw new MissingFieldException(typeFromHandle.FullName, "_layerAsGauntletLayer");
			_camera = AccessTools.Field(typeFromHandle2, "_mapCamera") ?? throw new MissingFieldException(typeFromHandle2.FullName, "_mapCamera");
			_select = AccessTools.DeclaredMethod(typeFromHandle2, "OnPOISelection", new Type[1] { typeof(MapSiegePOIVM) }, (Type[])null) ?? throw new MissingMethodException(typeFromHandle2.FullName, "OnPOISelection");
			_leader = AccessTools.PropertyGetter(typeFromHandle2, "IsPlayerLeaderOfSiegeEvent") ?? throw new MissingMethodException(typeFromHandle2.FullName, "get_IsPlayerLeaderOfSiegeEvent");
			if (_source.FieldType != typeFromHandle2 || _layer.FieldType != typeof(GauntletLayer) || _camera.FieldType != typeof(Camera) || _select.ReturnType != typeof(void) || _leader.ReturnType != typeof(bool))
			{
				throw new InvalidOperationException("Unexpected core signature");
			}
			if (AccessTools.DeclaredMethod(typeFromHandle, "CreateLayout", (Type[])null, (Type[])null) == null || AccessTools.DeclaredMethod(typeFromHandle, "OnFinalize", (Type[])null, (Type[])null) == null || AccessTools.DeclaredMethod(typeFromHandle2, "Update", new Type[1] { typeof(float) }, (Type[])null) == null || AccessTools.DeclaredMethod(typeFromHandle2, "RefreshValues", (Type[])null, (Type[])null) == null)
			{
				throw new MissingMethodException("Core siege lifecycle changed");
			}
		}

		internal static void Log(string message)
		{
			try
			{
				string directoryName = System.IO.Path.GetDirectoryName(typeof(Entry).Assembly.Location);
				if (directoryName != null)
				{
					File.AppendAllText(System.IO.Path.Combine(directoryName, "sc_siege_defence.log"), DateTime.UtcNow.ToString("O") + " " + message + Environment.NewLine);
				}
			}
			catch
			{
			}
		}

		public static void AfterLayout(SCMapSiegeOverlayView __instance)
		{
			Binding binding = null;
			try
			{
				if (ByView.TryGetValue(__instance, out var value))
				{
					Close(value);
				}
				if (PlayerSiege.PlayerSiegeEvent == null || !SCMapSiegePanelVM.IsShownForSide(PlayerSiege.PlayerSide))
				{
					return;
				}
				SCMapSiegeVM sCMapSiegeVM = (SCMapSiegeVM)_source.GetValue(__instance);
				GauntletLayer gauntletLayer = (GauntletLayer)_layer.GetValue(__instance);
				if (sCMapSiegeVM == null || gauntletLayer == null)
				{
					return;
				}
				Camera camera = (Camera)_camera.GetValue(sCMapSiegeVM);
				if (camera == null || sCMapSiegeVM.ProductionController == null)
				{
					return;
				}
				MapSiegePOIVM[] array = (from x in sCMapSiegeVM.PointsOfInterest
					where x.Type == MapSiegePOIVM.POIType.DefenderSiegeMachine
					orderby x.MachineIndex
					select x).ToArray();
				if (array.Length == 0)
				{
					return;
				}
				if (array.Where((MapSiegePOIVM x, int i) => x.MachineIndex != i).Any())
				{
					Log("Unmapped siege slots; panel skipped.");
					return;
				}
				Action<MapSiegePOIVM> onPOISelection = (Action<MapSiegePOIVM>)Delegate.CreateDelegate(typeof(Action<MapSiegePOIVM>), sCMapSiegeVM, _select);
				Func<bool> isPlayerLeaderOfSiegeSide = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), sCMapSiegeVM, _leader);
				SCMapSiegePanelVM sCMapSiegePanelVM = new SCMapSiegePanelVM(MapSiegePOIVM.POIType.DefenderSiegeMachine, array.Select((MapSiegePOIVM x) => x.MapSceneLocationFrame).ToArray(), camera, sCMapSiegeVM.ProductionController, onPOISelection, isPlayerLeaderOfSiegeSide);
				sCMapSiegePanelVM.Update();
				binding = new Binding
				{
					View = __instance,
					Source = sCMapSiegeVM,
					Panel = sCMapSiegePanelVM,
					Layer = gauntletLayer
				};
				binding.Movie = gauntletLayer.LoadMovie("SCMapSiegePanel", sCMapSiegePanelVM);
				if (binding.Movie == null)
				{
					throw new InvalidOperationException("Panel movie did not load.");
				}
				ByView.Add(__instance, binding);
				BySource.Add(sCMapSiegeVM, binding);
				Log("Defender panel loaded: " + array.Length + " slots.");
			}
			catch (Exception ex)
			{
				if (binding != null)
				{
					Close(binding);
				}
				Log("Create panel failed: " + ex);
			}
		}

		public static void BeforeUpdate(SCMapSiegeVM __instance)
		{
			if (!BySource.TryGetValue(__instance, out var value))
			{
				return;
			}
			try
			{
				if (PlayerSiege.PlayerSiegeEvent == null || !SCMapSiegePanelVM.IsShownForSide(PlayerSiege.PlayerSide))
				{
					Close(value);
				}
				else
				{
					value.Panel.Update();
				}
			}
			catch (Exception ex)
			{
				Log("Panel update failed, reverting to standard overlay: " + ex);
				Close(value);
			}
		}

		public static void AfterUpdate(SCMapSiegeVM __instance)
		{
			try
			{
				OrbitMarkers.Update(__instance, (Camera)_camera.GetValue(__instance));
			}
			catch (Exception ex)
			{
				Log("Marker layout unavailable: " + ex);
			}
		}

		public static void AfterRefresh(SCMapSiegeVM __instance)
		{
			if (!BySource.TryGetValue(__instance, out var value))
			{
				return;
			}
			try
			{
				if (PlayerSiege.PlayerSiegeEvent == null)
				{
					Close(value);
				}
				else
				{
					value.Panel.RefreshValues();
				}
			}
			catch (Exception ex)
			{
				Log("Panel refresh failed: " + ex);
				Close(value);
			}
		}

		public static void BeforeFinalize(SCMapSiegeOverlayView __instance)
		{
			if (ByView.TryGetValue(__instance, out var value))
			{
				Close(value);
			}
		}

		private static void Close(Binding state)
		{
			ByView.Remove(state.View);
			BySource.Remove(state.Source);
			try
			{
				MapSiegeProductionVM production = state.Source.ProductionController;
				if (production != null && production.IsEnabled && state.Panel.Slots.Any((SCMapSiegePanelSlotVM slot) => slot.POI == production.LatestSelectedPOI))
				{
					production.ExecuteDisable();
				}
			}
			catch (Exception ex)
			{
				Log("Close production: " + ex);
			}
			try
			{
				if (state.Movie != null)
				{
					state.Layer.ReleaseMovie(state.Movie);
				}
			}
			catch (Exception ex2)
			{
				Log("Release panel: " + ex2);
			}
			state.Movie = null;
		}

		internal static void CloseAll()
		{
			Binding[] array = ByView.Values.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				Close(array[i]);
			}
		}
	}
}
