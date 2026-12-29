using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.MenuBackground;

internal static class MenuBackgroundIntegration
{
	private static Harmony _harmony;

	private static readonly Random Random = new Random();

	private static string _root;

	private static WeakReference _activeScreen;

	private static VideoPlayerView _activePlayer;

	internal static void TryInstall()
	{
		try
		{
			string directoryName = System.IO.Path.GetDirectoryName(typeof(MenuBackgroundIntegration).Assembly.Location);
			if (string.IsNullOrEmpty(directoryName))
			{
				return;
			}
			_root = System.IO.Path.GetFullPath(System.IO.Path.Combine(directoryName, "..", ".."));
			if (!Directory.Exists(System.IO.Path.Combine(_root, "Videos", "initial_menu")))
			{
				Log("No custom cinematic directory. Native menu retained.");
				return;
			}
			if (FindVideos().Count == 0)
			{
				Log("No complete IVF/OGG cinematic pairs. Native menu retained.");
				return;
			}
			MethodInfo methodInfo = AccessTools.Method(typeof(MBInitialScreenBase), "RefreshScene");
			FieldInfo fieldInfo = AccessTools.Field(typeof(MBInitialScreenBase), "_videoPlayerView");
			MethodInfo methodInfo2 = AccessTools.Method(typeof(MBInitialScreenBase), "RefreshVideoAspect");
			if (methodInfo == null || fieldInfo == null || methodInfo2 == null)
			{
				Log("Initial screen API differs from expected version. Native menu retained.");
				return;
			}
			_harmony = new Harmony("SeparatistCrisis.Core.CinematicMenu");
			MethodInfo method = AccessTools.Method(typeof(MenuBackgroundIntegration), "RefreshScenePrefix");
			_harmony.Patch(methodInfo, new HarmonyMethod(method));
			Log("Custom video hook installed.");
		}
		catch (Exception ex)
		{
			Log("Hook installation failed; native menu retained: " + ex);
		}
	}

	private static bool RefreshScenePrefix(MBInitialScreenBase __instance)
	{
		VideoPlayerView videoPlayerView = null;
		VideoPlayerView videoPlayerView2 = null;
		FieldInfo fieldInfo = null;
		bool flag = false;
		try
		{
			if (_activeScreen != null && _activeScreen.Target == __instance && _activePlayer != null)
			{
				fieldInfo = AccessTools.Field(typeof(MBInitialScreenBase), "_videoPlayerView");
				if (fieldInfo != null && fieldInfo.GetValue(__instance) == _activePlayer)
				{
					MethodInfo methodInfo = AccessTools.Method(typeof(MBInitialScreenBase), "RefreshVideoAspect");
					if (methodInfo != null)
					{
						methodInfo.Invoke(__instance, new object[1] { MBWindowManager.GetScreenResolution() });
					}
					return false;
				}
				_activeScreen = null;
				_activePlayer = null;
			}
			List<Tuple<string, string>> list = FindVideos();
			if (list.Count == 0)
			{
				return true;
			}
			Tuple<string, string> tuple = list[Random.Next(list.Count)];
			fieldInfo = AccessTools.Field(typeof(MBInitialScreenBase), "_videoPlayerView");
			MethodInfo methodInfo2 = AccessTools.Method(typeof(MBInitialScreenBase), "RefreshVideoAspect");
			if (fieldInfo == null || methodInfo2 == null)
			{
				return true;
			}
			videoPlayerView2 = fieldInfo.GetValue(__instance) as VideoPlayerView;
			videoPlayerView = VideoPlayerView.CreateVideoPlayerView();
			if (videoPlayerView == null)
			{
				return true;
			}
			Log("Starting video once: " + tuple.Item1 + " | audio: " + tuple.Item2);
			videoPlayerView.PlayVideo(tuple.Item1, tuple.Item2, 24f, looping: true);
			fieldInfo.SetValue(__instance, videoPlayerView);
			flag = true;
			methodInfo2.Invoke(__instance, new object[1] { MBWindowManager.GetScreenResolution() });
			if (videoPlayerView2 != null && (object)videoPlayerView2 != videoPlayerView)
			{
				try
				{
					videoPlayerView2.StopVideo();
					videoPlayerView2.FinalizePlayer();
				}
				catch (Exception ex)
				{
					Log("Old video cleanup: " + ex.Message);
				}
			}
			_activeScreen = new WeakReference(__instance);
			_activePlayer = videoPlayerView;
			Log("Custom player installed; subsequent RefreshScene calls reuse it.");
			return false;
		}
		catch (Exception ex2)
		{
			_activeScreen = null;
			_activePlayer = null;
			Log("Video playback failed; falling back to native: " + ex2);
			if (flag && fieldInfo != null)
			{
				try
				{
					fieldInfo.SetValue(__instance, videoPlayerView2);
				}
				catch (Exception ex3)
				{
					Log("Failed to restore native player: " + ex3.Message);
				}
			}
			if (videoPlayerView != null)
			{
				try
				{
					videoPlayerView.StopVideo();
					videoPlayerView.FinalizePlayer();
				}
				catch
				{
				}
			}
			return true;
		}
	}

	private static List<Tuple<string, string>> FindVideos()
	{
		List<Tuple<string, string>> list = new List<Tuple<string, string>>();
		if (string.IsNullOrEmpty(_root))
		{
			return list;
		}
		string path = System.IO.Path.Combine(_root, "Videos", "initial_menu");
		if (!Directory.Exists(path))
		{
			return list;
		}
		try
		{
			foreach (string item in Directory.GetDirectories(path).OrderBy((string x) => x, StringComparer.OrdinalIgnoreCase))
			{
				string text = Directory.GetFiles(item, "*_pc.ivf").OrderBy((string x) => x, StringComparer.OrdinalIgnoreCase).FirstOrDefault();
				string text2 = Directory.GetFiles(item, "*.ogg").OrderBy((string x) => x, StringComparer.OrdinalIgnoreCase).FirstOrDefault();
				if (text != null && text2 != null && new FileInfo(text).Length > 0 && new FileInfo(text2).Length > 0)
				{
					bool flag = HasMagic(text2, "OggS");
					bool flag2 = HasMagic(text, "DKIF");
					if (!flag || !flag2)
					{
						Log("Skipping malformed media headers: video=" + text + " (IVF=" + flag2 + ") audio=" + text2 + " (OGG=" + flag + ")");
					}
					else
					{
						list.Add(Tuple.Create(text, text2));
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Video discovery error: " + ex);
		}
		return list;
	}

	private static bool HasMagic(string file, string magic)
	{
		try
		{
			byte[] bytes = Encoding.ASCII.GetBytes(magic);
			byte[] array = new byte[bytes.Length];
			using (FileStream fileStream = File.OpenRead(file))
			{
				if (fileStream.Read(array, 0, array.Length) != array.Length)
				{
					return false;
				}
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != bytes[i])
				{
					return false;
				}
			}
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
			string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SeparatistCrisis", "MenuBackground");
			Directory.CreateDirectory(text);
			File.AppendAllText(System.IO.Path.Combine(text, "menu_background.log"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) + " " + message + Environment.NewLine);
		}
		catch
		{
		}
	}
}
