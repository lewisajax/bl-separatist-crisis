using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Patches
{
    // Use the game's menu music lifecycle, including its pause/loading transitions.
    internal static class SCMenuMusic
    {
        internal const string EventPath = "event:/sc/music/main_music";
        private static readonly PropertyInfo Mode = AccessTools.Property(typeof(MBMusicManager), "CurrentMode");
        private static SoundEvent? _event;
        private static Harmony? _harmony;

        internal static void Install()
        {
            if (_harmony != null) return;
            var harmony = new Harmony("SeparatistCrisis.MenuMusic");
            harmony.Patch(AccessTools.Method(typeof(MBMusicManager), "ActivateMenuMode"),
                prefix: new HarmonyMethod(typeof(SCMenuMusic), nameof(Activate)));
            harmony.Patch(AccessTools.Method(typeof(MBMusicManager), "DeactivateMenuMode"),
                prefix: new HarmonyMethod(typeof(SCMenuMusic), nameof(Stop)));
            _harmony = harmony;
        }

        private static bool Activate(MBMusicManager __instance, bool ____systemPaused)
        {
            if (____systemPaused) return true;
            try
            {
                if (_event == null)
                {
                    // The string factory supports a null scene and resolves custom
                    // paths through the loaded strings bank. The index factory
                    // dereferences scene.Pointer, which fails on the main menu.
                    _event = SoundEvent.CreateEventFromString(EventPath, null);
                }
                if (!_event.IsValid || (!_event.IsPlaying() && !_event.Play()))
                {
                    Stop();
                    Debug.Print("[SC Audio] Menu event could not start; keeping Native music: " + EventPath);
                    return true; // Keep Native music when the bank is unavailable.
                }
                Mode.SetValue(__instance, (MusicMode)1, null);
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
            var sound = _event;
            _event = null;
            if (sound == null) return;
            try { sound.Stop(); }
            finally { sound.Release(); }
        }

        internal static void Uninstall()
        {
            Stop();
            _harmony?.UnpatchAll("SeparatistCrisis.MenuMusic");
            _harmony = null;
        }
    }
}
