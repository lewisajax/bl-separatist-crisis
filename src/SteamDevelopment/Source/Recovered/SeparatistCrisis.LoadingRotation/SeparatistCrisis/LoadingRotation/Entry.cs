using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Loading;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.LoadingRotation;

public sealed class Entry : MBSubModuleBase
{
	private sealed class RawSprite : Sprite
	{
		private readonly TaleWorlds.TwoDimension.Texture texture;

		public override TaleWorlds.TwoDimension.Texture Texture => texture;

		public RawSprite(string name, TaleWorlds.Engine.Texture r)
			: base(name, r.Width, r.Height, SpriteNinePatchParameters.Empty)
		{
			texture = new TaleWorlds.TwoDimension.Texture(new EngineTexture(r));
		}

		public override Vec2 GetMinUvs()
		{
			return Vec2.Zero;
		}

		public override Vec2 GetMaxUvs()
		{
			return Vec2.One;
		}
	}

	private const string Owner = "sc.loading.rotation.v5";

	private const string Prefix = "SC_Loading_";

	private static readonly string Root = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(Entry).Assembly.Location), "..", ".."));

	private static readonly string Art = System.IO.Path.Combine(Root, "GUI", "AssetSources", "LoadingScreens");

	private static readonly RawSprite[] Cache = new RawSprite[7];

	private static readonly bool[] Loading = new bool[7];

	private static readonly Random Rng = new Random();

	private static readonly int[] Bag = new int[6] { 0, 1, 2, 3, 4, 5 };

	private static int Pos = 6;

	private static int last = -1;

	private static int current = -1;

	private static bool ready;

	private static bool afterIntro;

	private static bool installed;

	private static bool reported;

	private static bool customLoaded;

	private static Harmony h;

	private static void Log(string s)
	{
		try
		{
			File.AppendAllText(System.IO.Path.Combine(Root, "loading_rotation.log"), DateTime.Now.ToString("s") + " [v5] " + s + Environment.NewLine);
		}
		catch
		{
		}
	}

	private static HarmonyMethod Method(string n)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		return new HarmonyMethod(typeof(Entry), n, (Type[])null);
	}

	private static MethodInfo Require(Type t, string n)
	{
		MethodInfo methodInfo = AccessTools.DeclaredMethod(t, n, (Type[])null, (Type[])null);
		if (methodInfo == null)
		{
			throw new MissingMethodException(t.FullName, n);
		}
		return methodInfo;
	}

	protected override void OnSubModuleLoad()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		base.OnSubModuleLoad();
		try
		{
			h = new Harmony("sc.loading.rotation.v5");
			h.Patch((MethodBase)Require(typeof(LoadingWindowViewModel), "SetTotalGenericImageCount"), Method("Count"), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			h.Patch((MethodBase)Require(typeof(GauntletDefaultLoadingWindowManager), "LoadImage"), Method("Image"), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			h.Patch((MethodBase)Require(typeof(GauntletDefaultLoadingWindowManager), "UnloadImage"), Method("Unload"), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			h.Patch((MethodBase)Require(typeof(SpriteData), "GetSprite"), Method("Lookup"), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			h.Patch((MethodBase)Require(typeof(TaleWorlds.MountAndBlade.Module), "OnInitialModuleScreenActivated"), Method("AfterIntro"), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			h.Patch((MethodBase)Require(typeof(MBInitialScreenBase), "OnFrameTick"), (HarmonyMethod)null, Method("MenuReady"), (HarmonyMethod)null, (HarmonyMethod)null);
			h.Patch((MethodBase)Require(typeof(Utilities), "EnableGlobalLoadingWindow"), Method("AllowWindow"), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			h.Patch((MethodBase)Require(typeof(LoadingWindow), "EnableGlobalLoadingWindow"), Method("AllowWindow"), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			DisableLegacy();
			try
			{
				Branding.Install(h);
			}
			catch (Exception ex)
			{
				Log("Branding hook error: " + ex);
			}
			try
			{
				MenuStatus.Install(h);
				Log("BARC-only status and button filter active.");
			}
			catch (Exception ex2)
			{
				Log("Menu status hook error: " + ex2);
			}
			installed = true;
			Log("Stock loading image provider installed; six gameplay images; legacy overlay removed.");
		}
		catch (Exception ex3)
		{
			try
			{
				if (h != null)
				{
					h.UnpatchAll("sc.loading.rotation.v5");
				}
			}
			catch
			{
			}
			Log("Install failed: " + ex3);
		}
	}

	private static void DisableLegacy()
	{
		h.Unpatch((MethodBase)Require(typeof(LoadingWindowWidget), "OnLateUpdate"), (HarmonyPatchType)2, "sc.loadout.art");
		h.Unpatch((MethodBase)Require(typeof(LoadingWindowWidget), "UpdateImage"), (HarmonyPatchType)0, "separatistcrisis.loadingart");
		h.Unpatch((MethodBase)Require(typeof(GauntletDefaultLoadingWindowManager), "LoadImage"), (HarmonyPatchType)0, "separatistcrisis.loadingart");
		h.Unpatch((MethodBase)Require(typeof(LoadingWindowViewModel), "Update"), (HarmonyPatchType)0, "separatistcrisis.loadingart");
	}

	protected override void OnBeforeInitialModuleScreenSetAsRoot()
	{
		base.OnBeforeInitialModuleScreenSetAsRoot();
		if (installed)
		{
			try
			{
				DisableLegacy();
			}
			catch (Exception ex)
			{
				Log(ex.Message);
			}
		}
	}

	protected override void OnGameStart(Game g, IGameStarter s)
	{
		ready = true;
		base.OnGameStart(g, s);
	}

	private static void Count(ref int totalGenericImageCount)
	{
		totalGenericImageCount = 6;
	}

	private static int Next()
	{
		if (Pos == 6)
		{
			for (int num = 5; num > 0; num--)
			{
				int num2 = Rng.Next(num + 1);
				int num3 = Bag[num];
				Bag[num] = Bag[num2];
				Bag[num2] = num3;
			}
			if (Bag[0] == last)
			{
				int num4 = Bag[0];
				Bag[0] = Bag[1];
				Bag[1] = num4;
			}
			Pos = 0;
		}
		return last = Bag[Pos++];
	}

	private static Sprite Load(int i)
	{
		if (Cache[i] != null && Cache[i].Texture.IsValid)
		{
			return Cache[i];
		}
		if (Loading[i])
		{
			return null;
		}
		Loading[i] = true;
		try
		{
			string text = ((i == 6) ? "startup_runtime.png" : ("loadingscreen" + i.ToString("00") + ".png"));
			string path = System.IO.Path.Combine(Art, text);
			string art = Art;
			char directorySeparatorChar = System.IO.Path.DirectorySeparatorChar;
			TaleWorlds.Engine.Texture texture = TaleWorlds.Engine.Texture.LoadTextureFromPath(text, art + directorySeparatorChar);
			if (texture == null || !texture.IsValid || texture.Width != 1920 || texture.Height != 1080)
			{
				texture = TaleWorlds.Engine.Texture.CreateFromMemory(File.ReadAllBytes(path));
			}
			if (texture == null || !texture.IsValid || texture.Width != 1920 || texture.Height != 1080)
			{
				throw new InvalidOperationException("Texture load failed: " + text);
			}
			texture.SetTextureAsAlwaysValid();
			texture.PreloadTexture(blocking: true);
			Cache[i] = new RawSprite("SC_Loading_" + i, texture);
			Log("Loaded " + text);
			return Cache[i];
		}
		catch (Exception ex)
		{
			if (!reported)
			{
				reported = true;
				Log("Artwork failed: " + ex);
			}
			return null;
		}
		finally
		{
			Loading[i] = false;
		}
	}

	private static bool Image(ref string imageName)
	{
		int num = (ready ? Next() : 6);
		Sprite sprite = Load(num);
		if (sprite == null)
		{
			customLoaded = false;
			return true;
		}
		current = num;
		SpriteData spriteData = UIResourceManager.SpriteData;
		if (spriteData != null)
		{
			spriteData.Sprites[sprite.Name] = sprite;
		}
		imageName = sprite.Name;
		customLoaded = true;
		Log("Native image provider selected " + ((num == 6) ? "clone startup" : ("gameplay " + num.ToString("00"))));
		return false;
	}

	private static bool Unload()
	{
		return !customLoaded;
	}

	private static bool Lookup(string name, ref Sprite __result)
	{
		if (!installed || string.IsNullOrEmpty(name))
		{
			return true;
		}
		int num = -1;
		int result2;
		if (name.StartsWith("SC_Loading_", StringComparison.Ordinal))
		{
			if (int.TryParse(name.Substring("SC_Loading_".Length), out var result) && result >= 0 && result <= 6)
			{
				num = result;
			}
		}
		else if (name.StartsWith("loading_", StringComparison.Ordinal) && int.TryParse(name.Substring(8), out result2) && result2 >= 1 && result2 <= 12)
		{
			num = (ready ? current : 6);
		}
		if (num < 0 || num > 6)
		{
			return true;
		}
		Sprite sprite = Load(num);
		if (sprite == null)
		{
			return true;
		}
		__result = sprite;
		return false;
	}

	private static void AfterIntro(bool isFromSplashScreenVideo)
	{
		if (ready)
		{
			return;
		}
		afterIntro = true;
		if (isFromSplashScreenVideo)
		{
			try
			{
				LoadingWindow.DisableGlobalLoadingWindow();
				Utilities.DisableGlobalLoadingWindow();
			}
			catch (Exception ex)
			{
				Log(ex.Message);
			}
			Log("Hammer intro finished; redundant startup loading windows suppressed.");
		}
	}

	private static bool AllowWindow()
	{
		if (afterIntro)
		{
			return ready;
		}
		return true;
	}

	private static void MenuReady()
	{
		ready = true;
	}
}
