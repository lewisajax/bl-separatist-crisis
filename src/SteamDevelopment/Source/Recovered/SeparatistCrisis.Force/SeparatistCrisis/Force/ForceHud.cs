using System;
using System.Runtime.CompilerServices;
using SeparatistCrisis.Views;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.Force;

public static class ForceHud
{
	private sealed class Panel
	{
		internal ForceHudVM VM;

		internal GauntletLayer Layer;

		internal GauntletMovieIdentifier Movie;

		internal MissionScreen Screen;

		internal bool Loaded;

		internal bool Added;

		internal bool Failed;
	}

	private static readonly ConditionalWeakTable<MissionGauntletMainAgentAbilityEquipView, Panel> Panels = new ConditionalWeakTable<MissionGauntletMainAgentAbilityEquipView, Panel>();

	public static void ScreenTick(MissionGauntletMainAgentAbilityEquipView __instance)
	{
		if (__instance == null)
		{
			return;
		}
		Mission mission = ((MissionBehavior)(object)__instance).Mission;
		if (mission == null || mission != Mission.Current || mission.MissionEnded || mission.IsMissionEnding || mission.MissionIsEnding || GameNetwork.IsMultiplayer)
		{
			return;
		}
		Panel value = Panels.GetValue(__instance, (MissionGauntletMainAgentAbilityEquipView _) => new Panel());
		if (value.Failed)
		{
			return;
		}
		try
		{
			if (!ForceRuntime.GetHud(((MissionBehavior)(object)__instance).Mission, out var selected, out var remaining))
			{
				if (value.VM != null)
				{
					value.VM.IsVisible = false;
				}
				return;
			}
			if (!value.Loaded)
			{
				MissionScreen missionScreen = ((MissionView)__instance).MissionScreen;
				if (missionScreen == null || (object)ScreenManager.TopScreen != missionScreen)
				{
					return;
				}
				value.Screen = missionScreen;
				value.VM = new ForceHudVM();
				value.Layer = new GauntletLayer("SC Force HUD", 21);
				value.Movie = value.Layer.LoadMovie("SCForceHUD", value.VM);
				value.Loaded = true;
				((ScreenBase)(object)missionScreen).AddLayer((ScreenLayer)value.Layer);
				value.Added = true;
				Debug.Print("[SC Force v2] Passive cooldown HUD loaded.");
			}
			value.VM.Update(selected, remaining);
		}
		catch (Exception ex)
		{
			value.Failed = true;
			Debug.Print("[SC Force v2] HUD could not load: " + ex);
			Cleanup(value);
		}
	}

	private static void Cleanup(Panel p)
	{
		if (p.Added && p.Screen != null && p.Layer != null)
		{
			try
			{
				((ScreenBase)(object)p.Screen).RemoveLayer((ScreenLayer)p.Layer);
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Force HUD] remove: " + ex.Message);
			}
		}
		if (p.Loaded && p.Layer != null)
		{
			try
			{
				p.Layer.ReleaseMovie(p.Movie);
			}
			catch (Exception ex2)
			{
				Debug.Print("[SC Force HUD] release: " + ex2.Message);
			}
		}
		if (p.VM != null)
		{
			try
			{
				p.VM.OnFinalize();
			}
			catch (Exception ex3)
			{
				Debug.Print("[SC Force HUD] finalize: " + ex3.Message);
			}
		}
		p.Added = (p.Loaded = false);
		p.Layer = null;
		p.VM = null;
		p.Screen = null;
	}

	public static void FinalizeScreen(MissionGauntletMainAgentAbilityEquipView __instance)
	{
		if (__instance != null && Panels.TryGetValue(__instance, out var value))
		{
			value.Failed = true;
			Panels.Remove(__instance);
			Cleanup(value);
		}
	}
}
