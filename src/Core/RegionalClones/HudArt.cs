using System;
using System.Collections.Generic;
using System.IO;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.RegionalClones
{
	internal static class HudArt
	{
		private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

		internal static string Dir(string folder)
		{
			return System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(HudArt).Assembly.Location), "..", "..", "GUI", folder));
		}

		internal static Sprite Load(string key, string folder = "ReferenceHUD")
		{
			string key2 = folder + "/" + key;
			if (cache.TryGetValue(key2, out Sprite value))
			{
				return value;
			}
			string text = Dir(folder);
			if (!File.Exists(System.IO.Path.Combine(text, key + ".png")))
			{
				return null;
			}
			TaleWorlds.Engine.Texture texture = TaleWorlds.Engine.Texture.LoadTextureFromPath(key + ".png", text);
			if (texture == null || !texture.IsValid)
			{
				return null;
			}
			CultureSprite cultureSprite = new CultureSprite("sc_ref_" + key, new TaleWorlds.TwoDimension.Texture(new EngineTexture(texture)), Math.Max(1, texture.Width), Math.Max(1, texture.Height));
			cache[key2] = cultureSprite;
			return cultureSprite;
		}

		internal static void Clear()
		{
			cache.Clear();
		}
	}
}
