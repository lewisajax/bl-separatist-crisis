using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Loading;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.LoadingRotation
{
	internal static class Branding
	{
		private sealed class RegionSprite : Sprite
		{
			private readonly TaleWorlds.TwoDimension.Texture texture;

			private readonly Vec2 min;

			private readonly Vec2 max;

			public override TaleWorlds.TwoDimension.Texture Texture => texture;

			public RegionSprite(string name, TaleWorlds.Engine.Texture r, int x, int y, int w, int h)
				: base(name, w, h, SpriteNinePatchParameters.Empty)
			{
				texture = new TaleWorlds.TwoDimension.Texture(new EngineTexture(r));
				min = new Vec2((float)x / (float)r.Width, (float)y / (float)r.Height);
				max = new Vec2((float)(x + w) / (float)r.Width, (float)(y + h) / (float)r.Height);
			}

			public override Vec2 GetMinUvs()
			{
				return min;
			}

			public override Vec2 GetMaxUvs()
			{
				return max;
			}
		}

		private sealed class Overlay
		{
			public readonly Widget[] LogoParts;

			public readonly Widget Wheel;

			public Overlay(LoadingWindowWidget parent)
			{
				LogoParts = new Widget[9];
				for (int i = 0; i < 9; i++)
				{
					LogoParts[i] = parent.FindChild("SCLoadingLogo" + i, includeAllChildren: true);
				}
				Wheel = parent.FindChild("SCLoadingWheel", includeAllChildren: true);
			}
		}

		private static readonly string Root = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(Branding).Assembly.Location), "..", ".."));

		private static Sprite logo;

		private static Sprite wheel;

		private static bool tried;

		private static bool failed;

		private static bool reported;

		private static readonly ConditionalWeakTable<LoadingWindowWidget, Overlay> views = new ConditionalWeakTable<LoadingWindowWidget, Overlay>();

		private static void Log(string s)
		{
			try
			{
				File.AppendAllText(System.IO.Path.Combine(Root, "loading_rotation.log"), DateTime.Now.ToString("s") + " [branding] " + s + Environment.NewLine);
			}
			catch
			{
			}
		}

		internal static void Install(Harmony h)
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected Obj, but got Unknown
			MethodInfo methodInfo = AccessTools.DeclaredMethod(typeof(LoadingWindowWidget), "OnLateUpdate", (Type[])null, (Type[])null);
			if (methodInfo == null)
			{
				throw new MissingMethodException("LoadingWindowWidget.OnLateUpdate");
			}
			h.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(Branding), "Update", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			Log("Shared gameplay branding hook installed.");
		}

		private static TaleWorlds.Engine.Texture Read(string file)
		{
			string? directoryName = System.IO.Path.GetDirectoryName(file);
			char directorySeparatorChar = System.IO.Path.DirectorySeparatorChar;
			string folder = directoryName + directorySeparatorChar;
			TaleWorlds.Engine.Texture texture = TaleWorlds.Engine.Texture.LoadTextureFromPath(System.IO.Path.GetFileName(file), folder);
			if (texture == null || !texture.IsValid)
			{
				texture = TaleWorlds.Engine.Texture.CreateFromMemory(File.ReadAllBytes(file));
			}
			if (texture == null || !texture.IsValid)
			{
				throw new IOException("Cannot load " + file);
			}
			texture.SetTextureAsAlwaysValid();
			texture.PreloadTexture(blocking: true);
			return texture;
		}

		private static void Load()
		{
			if (tried)
			{
				return;
			}
			tried = true;
			try
			{
				TaleWorlds.Engine.Texture texture = Read(System.IO.Path.Combine(Root, "GUI", "AssetSources", "GauntletUI", "ui_sc_menu_1.png"));
				if (texture.Width != 4096 || texture.Height != 2048)
				{
					throw new InvalidDataException("Unexpected logo atlas dimensions");
				}
				logo = new RegionSprite("SC_LoadingTitle", texture, 45, 39, 1611, 470);
				TaleWorlds.Engine.Texture texture2 = Read(System.IO.Path.Combine(Root, "GUI", "SpriteParts", "ui_sc_factions", "separatist_logo.png"));
				wheel = new RegionSprite("SC_LoadingWheel", texture2, 0, 0, texture2.Width, texture2.Height);
				Log("Title and rotating emblem loaded.");
			}
			catch (Exception ex)
			{
				Log("Artwork load failed: " + ex);
			}
		}

		private static void Update(LoadingWindowWidget __instance, float dt)
		{
			if (failed || !__instance.IsVisible)
			{
				return;
			}
			try
			{
				string text = __instance.ImageName;
				if (text == null || !text.StartsWith("SC_Loading_", StringComparison.Ordinal))
				{
					text = __instance.Sprite?.Name;
				}
				bool flag = text != null && text.StartsWith("SC_Loading_", StringComparison.Ordinal) && int.TryParse(text.Substring(11), out var result) && result >= 0 && result < 6;
				Overlay value = views.GetValue(__instance, (LoadingWindowWidget w) => new Overlay(w));
				if (value.Wheel == null || value.LogoParts[8] == null)
				{
					if (!reported)
					{
						reported = true;
						Log("Branding widgets absent; leaving loading screen unchanged.");
					}
					return;
				}
				if (flag)
				{
					Load();
				}
				Widget[] logoParts = value.LogoParts;
				foreach (Widget widget in logoParts)
				{
					if (widget != null)
					{
						if (flag && logo != null && widget.Sprite != logo)
						{
							widget.Sprite = logo;
						}
						widget.IsVisible = flag && logo != null;
					}
				}
				if (flag && wheel != null && value.Wheel.Sprite != wheel)
				{
					value.Wheel.Sprite = wheel;
				}
				value.Wheel.IsVisible = flag && wheel != null;
				if (value.Wheel.IsVisible)
				{
					value.Wheel.Rotation = (float)((System.Diagnostics.Stopwatch.GetTimestamp() / (double)System.Diagnostics.Stopwatch.Frequency * 150.0) % 360.0);
				}
			}
			catch (Exception ex)
			{
				failed = true;
				Log("Branding disabled after error: " + ex);
			}
		}
	}
}
