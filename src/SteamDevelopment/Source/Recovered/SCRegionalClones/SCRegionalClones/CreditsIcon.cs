using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.TwoDimension;

namespace SCRegionalClones;

internal static class CreditsIcon
{
	private static readonly HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "General\\Icons\\Coin@2x", "SPGeneral\\InventoryPartyExtension\\Extension\\gold_icon", "Inventory\\icon_gold", "Barter\\Gold" };

	private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

	internal static void Install()
	{
		try
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(SpriteData), "GetSprite", new Type[1] { typeof(string) });
			if (methodInfo != null)
			{
				new Harmony("sc.regionalclones.credits").Patch(methodInfo, null, new HarmonyMethod(typeof(CreditsIcon), "Replace"));
			}
		}
		catch
		{
		}
	}

	public static void Replace(string __0, ref Sprite __result)
	{
		if (__result == null || __0 == null || !names.Contains(__0.Replace('/', '\\')))
		{
			return;
		}
		try
		{
			string key = __0 + "|" + __result.Width + "|" + __result.Height;
			if (!cache.TryGetValue(key, out Sprite value))
			{
				Sprite sprite = HudArt.Load("credits", "Currency");
				if (sprite == null)
				{
					return;
				}
				value = new CultureSprite("sc_credits", sprite.Texture, __result.Width, __result.Height);
				cache[key] = value;
			}
			__result = value;
		}
		catch
		{
		}
	}

	internal static void Clear()
	{
		cache.Clear();
	}
}
