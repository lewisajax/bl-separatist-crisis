using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Loading;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.ShaderSync
{
	internal static class CrisisLoadingArt
	{
		private sealed class LoadingSprite : Sprite
		{
			private readonly TaleWorlds.TwoDimension.Texture texture;

			public override TaleWorlds.TwoDimension.Texture Texture => texture;

			public LoadingSprite(string name, TaleWorlds.Engine.Texture source)
				: base(name, source.Width, source.Height, default)
			{
				texture = new TaleWorlds.TwoDimension.Texture(new EngineTexture(source));
			}

			public override Vec2 GetMinUvs()
			{
				return new Vec2(0f, 0f);
			}

			public override Vec2 GetMaxUvs()
			{
				return new Vec2(1f, 1f);
			}
		}

		private static readonly Sprite[] cache = new Sprite[6];

		private static bool installed;

		private static int next = 2;

		private static string folder;

		internal static void Install()
		{
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Expected Obj, but got Unknown
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Expected Obj, but got Unknown
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Expected Obj, but got Unknown
			if (installed)
			{
				return;
			}
			try
			{
				folder = System.IO.Path.Combine(Directory.GetParent(System.IO.Path.GetDirectoryName(typeof(CrisisLoadingArt).Assembly.Location)).Parent.FullName, "GUI", "AssetSources", "LoadingScreens");
				if (File.Exists(System.IO.Path.Combine(folder, "loadingscreen02.png")))
				{
					Type type = AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.GauntletDefaultLoadingWindowManager");
					Type type2 = AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.LoadingWindowViewModel");
					MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "LoadImage", new Type[2]
					{
						typeof(int),
						typeof(string).MakeByRefType()
					}, (Type[])null));
					MethodInfo methodInfo2 = AccessTools.Method(typeof(LoadingWindowWidget), "UpdateImage", new Type[1] { typeof(string) }, (Type[])null);
					MethodInfo methodInfo3 = ((type2 == null) ? null : AccessTools.Method(type2, "Update", (Type[])null, (Type[])null));
					if (!(methodInfo == null) && !(methodInfo2 == null) && !(methodInfo3 == null))
					{
						Harmony val = new Harmony("separatistcrisis.loadingart");
						val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(CrisisLoadingArt), "ReplaceSprite", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
						val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(CrisisLoadingArt), "ChooseImage", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
						val.Patch((MethodBase)methodInfo3, (HarmonyMethod)null, new HarmonyMethod(typeof(CrisisLoadingArt), "RefreshInitial", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
						installed = true;
						Debug.Print("[SC Loading] Module artwork hooks installed.");
					}
				}
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Loading] Hooks unavailable: " + ex.Message);
			}
		}

		private static string Choose()
		{
			int num = next;
			next = (next + 1) % 6;
			return "sc_loading_" + num;
		}

		private static void ChooseImage(ref string imageName)
		{
			if (!string.IsNullOrEmpty(imageName))
			{
				imageName = Choose();
			}
		}

		private static void RefreshInitial(object __instance)
		{
			try
			{
				Type type = __instance.GetType();
				if ((bool)type.GetProperty("Enabled").GetValue(__instance) && !(bool)type.GetProperty("IsMultiplayer").GetValue(__instance))
				{
					PropertyInfo property = type.GetProperty("LoadingImageName");
					string text = property.GetValue(__instance) as string;
					if (!string.IsNullOrEmpty(text) && !text.StartsWith("sc_loading_", StringComparison.Ordinal))
					{
						property.SetValue(__instance, Choose());
					}
				}
			}
			catch (Exception)
			{
			}
		}

		private static bool ReplaceSprite(LoadingWindowWidget __instance, string imageName)
		{
			if (string.IsNullOrEmpty(imageName) || !imageName.StartsWith("sc_loading_", StringComparison.Ordinal))
			{
				return true;
			}
			try
			{
				if (!int.TryParse(imageName.Substring(11), out var result) || result < 0 || result >= cache.Length)
				{
					return true;
				}
				if (cache[result] == null)
				{
					string text = System.IO.Path.Combine(folder, "loadingscreen0" + result + ".png");
					if (!File.Exists(text))
					{
						return true;
					}
					string? fileName = System.IO.Path.GetFileName(text);
					string text2 = folder;
					char directorySeparatorChar = System.IO.Path.DirectorySeparatorChar;
					TaleWorlds.Engine.Texture texture = TaleWorlds.Engine.Texture.LoadTextureFromPath(fileName, text2 + directorySeparatorChar);
					if (texture == null || !texture.IsValid || texture.Width <= 0 || texture.Height <= 0)
					{
						return true;
					}
					cache[result] = new LoadingSprite(imageName, texture);
					Debug.Print("[SC Loading] Loaded " + text);
				}
				__instance.Sprite = cache[result];
				return false;
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Loading] Artwork fallback: " + ex.Message);
				return true;
			}
		}
	}
}
