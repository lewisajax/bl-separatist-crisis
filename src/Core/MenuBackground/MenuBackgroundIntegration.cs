using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Path = System.IO.Path;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.MenuBackground
{
    // Kept separate from the existing patch manager so changes in the initial-screen API
    // cannot break the module's other Harmony patch registration.
    internal static class MenuBackgroundIntegration
    {
        private static Harmony _harmony;
        private static readonly Random Random = new Random();
        private static string _root;
        // RefreshScene can be called repeatedly while the initial screen is visible.
        // The previous implementation recreated the video player on every call.
        private static WeakReference _activeScreen;
        private static VideoPlayerView _activePlayer;

        internal static void TryInstall()
        {
            try
            {
                string assemblyDirectory = Path.GetDirectoryName(typeof(MenuBackgroundIntegration).Assembly.Location);
                if (string.IsNullOrEmpty(assemblyDirectory)) return;
                // .../SeparatistCrisis.Core/bin/Win64_Shipping_Client/SeparatistCrisis.dll
                _root = Path.GetFullPath(Path.Combine(assemblyDirectory, "..", ".."));
                if (!Directory.Exists(Path.Combine(_root, "Videos", "initial_menu")))
                {
                    Log("No custom cinematic directory. Native menu retained.");
                    return;
                }
                if (FindVideos().Count == 0)
                {
                    Log("No complete IVF/OGG cinematic pairs. Native menu retained.");
                    return;
                }
                MethodInfo target = AccessTools.Method(typeof(MBInitialScreenBase), "RefreshScene");
                FieldInfo videoField = AccessTools.Field(typeof(MBInitialScreenBase), "_videoPlayerView");
                MethodInfo refreshAspect = AccessTools.Method(typeof(MBInitialScreenBase), "RefreshVideoAspect");
                if (target == null || videoField == null || refreshAspect == null)
                {
                    Log("Initial screen API differs from expected version. Native menu retained.");
                    return;
                }
                _harmony = new Harmony("SeparatistCrisis.Core.CinematicMenu");
                MethodInfo prefix = AccessTools.Method(typeof(MenuBackgroundIntegration), nameof(RefreshScenePrefix));
                _harmony.Patch(target, prefix: new HarmonyMethod(prefix));
                Log("Custom video hook installed.");
            }
            catch (Exception ex)
            {
                Log("Hook installation failed; native menu retained: " + ex);
            }
        }

        private static bool RefreshScenePrefix(MBInitialScreenBase __instance)
        {
            VideoPlayerView candidate = null;
            VideoPlayerView previous = null;
            FieldInfo field = null;
            bool assigned = false;
            try
            {
                // Reuse the existing player for repeated refreshes on the same screen.
                // This prevents thousands of VP8/FM0D startups and a permanently black frame.
                if (_activeScreen != null && ReferenceEquals(_activeScreen.Target, __instance)
                    && _activePlayer != null)
                {
                    field = AccessTools.Field(typeof(MBInitialScreenBase), "_videoPlayerView");
                    if (field != null && ReferenceEquals(field.GetValue(__instance), _activePlayer))
                    {
                        MethodInfo aspect = AccessTools.Method(typeof(MBInitialScreenBase), "RefreshVideoAspect");
                        if (aspect != null)
                            aspect.Invoke(__instance, new object[] { MBWindowManager.GetScreenResolution() });
                        return false;
                    }
                    // The engine replaced/cleared the player; allow one new initialization.
                    _activeScreen = null;
                    _activePlayer = null;
                }
                List<Tuple<string, string>> videos = FindVideos();
                if (videos.Count == 0) return true;
                Tuple<string, string> chosen = videos[Random.Next(videos.Count)];
                field = AccessTools.Field(typeof(MBInitialScreenBase), "_videoPlayerView");
                MethodInfo refreshAspect = AccessTools.Method(typeof(MBInitialScreenBase), "RefreshVideoAspect");
                if (field == null || refreshAspect == null) return true;
                previous = field.GetValue(__instance) as VideoPlayerView;
                candidate = VideoPlayerView.CreateVideoPlayerView();
                if (candidate == null) return true;
                Log("Starting video once: " + chosen.Item1 + " | audio: " + chosen.Item2);
                candidate.PlayVideo(chosen.Item1, chosen.Item2, 24f, true);
                field.SetValue(__instance, candidate);
                assigned = true;
                refreshAspect.Invoke(__instance, new object[] { MBWindowManager.GetScreenResolution() });
                if (previous != null && !ReferenceEquals(previous, candidate))
                {
                    try { previous.StopVideo(); previous.FinalizePlayer(); }
                    catch (Exception cleanupError) { Log("Old video cleanup: " + cleanupError.Message); }
                }
                _activeScreen = new WeakReference(__instance);
                _activePlayer = candidate;
                Log("Custom player installed; subsequent RefreshScene calls reuse it.");
                return false;
            }
            catch (Exception ex)
            {
                _activeScreen = null;
                _activePlayer = null;
                Log("Video playback failed; falling back to native: " + ex);
                if (assigned && field != null)
                {
                    try { field.SetValue(__instance, previous); }
                    catch (Exception restoreError) { Log("Failed to restore native player: " + restoreError.Message); }
                }
                if (candidate != null)
                {
                    try { candidate.StopVideo(); candidate.FinalizePlayer(); }
                    catch { }
                }
                return true;
            }
        }

        private static List<Tuple<string, string>> FindVideos()
        {
            var list = new List<Tuple<string, string>>();
            if (string.IsNullOrEmpty(_root)) return list;
            string parent = Path.Combine(_root, "Videos", "initial_menu");
            if (!Directory.Exists(parent)) return list;
            try
            {
                foreach (string folder in Directory.GetDirectories(parent).OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
                {
                    string video = Directory.GetFiles(folder, "*_pc.ivf").OrderBy(x => x, StringComparer.OrdinalIgnoreCase).FirstOrDefault();
                    string audio = Directory.GetFiles(folder, "*.ogg").OrderBy(x => x, StringComparer.OrdinalIgnoreCase).FirstOrDefault();
                    if (video != null && audio != null && new FileInfo(video).Length > 0 && new FileInfo(audio).Length > 0)
                    {
                        // Basic container checks; the decoder must still validate codec data.
                        bool ogg = HasMagic(audio, "OggS");
                        bool ivf = HasMagic(video, "DKIF");
                        if (!ogg || !ivf)
                        {
                            Log("Skipping malformed media headers: video=" + video + " (IVF=" + ivf + ") audio=" + audio + " (OGG=" + ogg + ")");
                            continue;
                        }
                        list.Add(Tuple.Create(video, audio));
                    }
                }
            }
            catch (Exception ex) { Log("Video discovery error: " + ex); }
            return list;
        }

        private static bool HasMagic(string file, string magic)
        {
            try
            {
                byte[] expected = System.Text.Encoding.ASCII.GetBytes(magic);
                byte[] bytes = new byte[expected.Length];
                using (FileStream stream = File.OpenRead(file))
                {
                    if (stream.Read(bytes, 0, bytes.Length) != bytes.Length) return false;
                }
                for (int i = 0; i < bytes.Length; i++)
                    if (bytes[i] != expected[i]) return false;
                return true;
            }
            catch (Exception ex)
            {
                Log("Could not inspect media header: " + file + " : " + ex.Message);
                return false;
            }
        }

        private static void Log(string message)
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "SeparatistCrisis", "MenuBackground");
                Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir, "menu_background.log"),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) + " " + message + Environment.NewLine);
            }
            catch { /* Diagnostics are never allowed to stop startup. */ }
        }
    }
}
