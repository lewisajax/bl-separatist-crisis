using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace SCRegionalClones;

public static class SkillGlyphs
{
	private static PropertyInfo skillId;

	private static Sprite aviation;

	private static Sprite medicine;

	private static bool aviationFailed;

	private static bool medicineFailed;

	public static void Install()
	{
		try
		{
			Type type = Type.GetType("TaleWorlds.MountAndBlade.GauntletUI.Widgets.SkillIconVisualWidget, TaleWorlds.MountAndBlade.GauntletUI.Widgets", throwOnError: false) ?? AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Widgets.SkillIconVisualWidget");
			if (!(type == null))
			{
				skillId = AccessTools.Property(type, "SkillId");
				MethodInfo methodInfo = AccessTools.DeclaredMethod(type, "OnLateUpdate", new Type[1] { typeof(float) });
				if (!(skillId == null) && !(methodInfo == null))
				{
					new Harmony("sc.skill.glyphs.v18").Patch(methodInfo, null, new HarmonyMethod(typeof(SkillGlyphs), "AfterUpdate")
					{
						priority = 0
					});
				}
			}
		}
		catch
		{
		}
	}

	internal static string Glyph(string id)
	{
		if (string.Equals(id, "Crafting", StringComparison.OrdinalIgnoreCase) || string.Equals(id, "Aviation", StringComparison.OrdinalIgnoreCase))
		{
			return "aviation";
		}
		if (string.Equals(id, "Medicine", StringComparison.OrdinalIgnoreCase))
		{
			return "medicine";
		}
		return null;
	}

	private static Sprite Load(string key)
	{
		string fullPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(SkillGlyphs).Assembly.Location), "..", "..", "GUI", "SkillGlyphs"));
		if (!File.Exists(System.IO.Path.Combine(fullPath, key + ".png")))
		{
			return null;
		}
		TaleWorlds.Engine.Texture texture = TaleWorlds.Engine.Texture.LoadTextureFromPath(key + ".png", fullPath);
		if (texture == null || !texture.IsValid)
		{
			return null;
		}
		return new CultureSprite("sc_new_skill_" + key, new TaleWorlds.TwoDimension.Texture(new EngineTexture(texture)), 256, 256);
	}

	public static void AfterUpdate(Widget __instance)
	{
		if (__instance == null)
		{
			return;
		}
		try
		{
			string text = Glyph(skillId?.GetValue(__instance) as string);
			if (text == "aviation" && !aviationFailed)
			{
				if (aviation == null)
				{
					aviation = Load(text);
					if (aviation == null)
					{
						aviationFailed = true;
						return;
					}
				}
				if (__instance.Sprite != aviation)
				{
					__instance.Sprite = aviation;
				}
			}
			else
			{
				if (!(text == "medicine") || medicineFailed)
				{
					return;
				}
				if (medicine == null)
				{
					medicine = Load(text);
					if (medicine == null)
					{
						medicineFailed = true;
						return;
					}
				}
				if (__instance.Sprite != medicine)
				{
					__instance.Sprite = medicine;
				}
			}
		}
		catch
		{
		}
	}
}
