using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.GUI;

internal static class SCSharedUITheme
{
	private sealed class SpriteAlias
	{
		internal Sprite Original;

		internal Sprite Art;

		internal Sprite Result;
	}

	private sealed class SizedSprite : Sprite
	{
		private readonly Sprite _art;

		public override Texture Texture => _art.Texture;

		internal SizedSprite(Sprite original, Sprite art)
			: base(art.Name, original.Width, original.Height, SpriteNinePatchParameters.Empty)
		{
			_art = art;
		}

		public override Vec2 GetMinUvs()
		{
			return _art.GetMinUvs();
		}

		public override Vec2 GetMaxUvs()
		{
			return _art.GetMaxUvs();
		}
	}

	private static Harmony _harmony;

	private static readonly ConditionalWeakTable<SpriteData, Dictionary<string, SpriteAlias>> Aliases = new ConditionalWeakTable<SpriteData, Dictionary<string, SpriteAlias>>();

	internal static void Install()
	{
		if (_harmony == null)
		{
			Harmony harmony = new Harmony("separatistcrisis.ui.skills");
			harmony.Patch(AccessTools.Method(typeof(SpriteData), "GetSprite", new Type[1] { typeof(string) }), new HarmonyMethod(typeof(SCSharedUITheme), "BeforeGetSprite"));
			harmony.Patch(AccessTools.Method(typeof(BrushFactory), "GetBrush", new Type[1] { typeof(string) }), null, new HarmonyMethod(typeof(SCSharedUITheme), "AfterGetBrush"));
			_harmony = harmony;
		}
	}

	private static Sprite Resolve(SpriteData data, string name)
	{
		if (data == null || name == null || !SCSpriteThemeMap.Sprites.TryGetValue(name, out var value) || !data.Sprites.TryGetValue(value, out var value2))
		{
			return null;
		}
		if (!data.Sprites.TryGetValue(name, out var value3))
		{
			return value2;
		}
		Dictionary<string, SpriteAlias> value4 = Aliases.GetValue(data, (SpriteData _) => new Dictionary<string, SpriteAlias>());
		lock (value4)
		{
			if (!value4.TryGetValue(name, out var value5) || value5.Original != value3 || value5.Art != value2)
			{
				value5 = (value4[name] = new SpriteAlias
				{
					Original = value3,
					Art = value2,
					Result = ((value3.Width == value2.Width && value3.Height == value2.Height) ? value2 : new SizedSprite(value3, value2))
				});
			}
			return value5.Result;
		}
	}

	private static bool BeforeGetSprite(SpriteData __instance, string __0, ref Sprite __result)
	{
		Sprite sprite = Resolve(__instance, __0);
		if (sprite == null)
		{
			return true;
		}
		__result = sprite;
		return false;
	}

	private static void ApplyLayer(IBrushLayerData layer, SpriteData data)
	{
		if (layer.Sprite != null)
		{
			Sprite sprite = Resolve(data, layer.Sprite.Name);
			if (sprite != null)
			{
				layer.Sprite = sprite;
			}
		}
		if (layer.OverlaySprite != null)
		{
			Sprite sprite2 = Resolve(data, layer.OverlaySprite.Name);
			if (sprite2 != null)
			{
				layer.OverlaySprite = sprite2;
			}
		}
	}

	private static void AfterGetBrush(Brush __result, SpriteData ____spriteData)
	{
		if (__result == null || ____spriteData == null || !____spriteData.Sprites.ContainsKey("sc_skill_onehanded"))
		{
			return;
		}
		foreach (BrushLayer layer in __result.Layers)
		{
			ApplyLayer(layer, ____spriteData);
		}
		foreach (Style style in __result.Styles)
		{
			for (int i = 0; i < style.LayerCount; i++)
			{
				ApplyLayer(style.GetLayer(i), ____spriteData);
			}
		}
	}
}
