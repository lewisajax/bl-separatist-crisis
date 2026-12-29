using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Patches;

internal static class SCMenuMusic
{
	internal const string EventPath = "event:/sc/music/main_music";

	private static readonly PropertyInfo Mode = AccessTools.Property(typeof(MBMusicManager), "CurrentMode");

	private static SoundEvent? _event;

	private static Harmony? _harmony;

	internal static void Install()
	{
		if (_harmony == null)
		{
			Harmony harmony = new Harmony("SeparatistCrisis.MenuMusic");
			harmony.Patch(AccessTools.Method(typeof(MBMusicManager), "ActivateMenuMode"), new HarmonyMethod(typeof(SCMenuMusic), "Activate"));
			harmony.Patch(AccessTools.Method(typeof(MBMusicManager), "DeactivateMenuMode"), new HarmonyMethod(typeof(SCMenuMusic), "Stop"));
			_harmony = harmony;
		}
	}

	private static bool Activate(MBMusicManager __instance, bool ____systemPaused)
	{
		if (____systemPaused)
		{
			return true;
		}
		try
		{
			if (_event == null)
			{
				_event = SoundEvent.CreateEventFromString("event:/sc/music/main_music", null);
			}
			if (!_event.IsValid || (!_event.IsPlaying() && !_event.Play()))
			{
				Stop();
				Debug.Print("[SC Audio] Menu event could not start; keeping Native music: event:/sc/music/main_music");
				return true;
			}
			Mode.SetValue(__instance, MusicMode.Menu, null);
			__instance.ForceStopThemeWithFadeOut();
			return false;
		}
		catch (Exception ex)
		{
			Stop();
			Debug.Print("[SC Audio] Menu music fallback: " + ex.Message);
			return true;
		}
	}

	private static void Stop()
	{
		SoundEvent soundEvent = _event;
		_event = null;
		if (soundEvent == null)
		{
			return;
		}
		try
		{
			soundEvent.Stop();
		}
		finally
		{
			soundEvent.Release();
		}
	}

	internal static void Uninstall()
	{
		Stop();
		_harmony?.UnpatchAll("SeparatistCrisis.MenuMusic");
		_harmony = null;
	}
}
