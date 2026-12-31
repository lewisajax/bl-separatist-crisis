using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.RegionalClones
{
	public static class RankGlyphs
	{
		private const string Prefix = "General\\TroopTierIcons\\icon_tier_";

		private static readonly Sprite[] Sprites = new Sprite[9];

		private static readonly bool[] Failed = new bool[9];

		public static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Expected Obj, but got Unknown
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Expected Obj, but got Unknown
			try
			{
				Harmony val = new Harmony("sc.rank.glyphs");
				MethodInfo methodInfo = AccessTools.Method(typeof(CampaignUIHelper), "GetCharacterTierData", new Type[2]
				{
					typeof(CharacterObject),
					typeof(bool)
				}, (Type[])null);
				MethodInfo methodInfo2 = AccessTools.Method(typeof(SpriteData), "GetSprite", new Type[1] { typeof(string) }, (Type[])null);
				if (!(methodInfo == null) && !(methodInfo2 == null))
				{
					val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(RankGlyphs), "GetRankSprite", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(RankGlyphs), "ExtendTier", (Type[])null), (HarmonyMethod)null);
				}
			}
			catch (Exception)
			{
			}
		}

		public static IEnumerable<CodeInstruction> ExtendTier(IEnumerable<CodeInstruction> instructions)
		{
			foreach (CodeInstruction instruction in instructions)
			{
				if (instruction.opcode == OpCodes.Ldc_I4_7)
				{
					instruction.opcode = OpCodes.Ldc_I4_8;
				}
				yield return instruction;
			}
		}

		public static bool GetRankSprite(string __0, ref Sprite __result)
		{
			if (string.IsNullOrEmpty(__0) || !__0.StartsWith("General\\TroopTierIcons\\icon_tier_", StringComparison.Ordinal))
			{
				return true;
			}
			string text = __0.Substring("General\\TroopTierIcons\\icon_tier_".Length);
			if (text.EndsWith("_big", StringComparison.Ordinal))
			{
				text = text.Substring(0, text.Length - 4);
			}
			if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result < 1 || result > 8)
			{
				return true;
			}
			if (Failed[result])
			{
				return true;
			}
			try
			{
				if (Sprites[result] == null)
				{
					string fullPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(RankGlyphs).Assembly.Location), "..", "..", "GUI", "RankGlyphs"));
					string text2 = "rank_" + result.ToString(CultureInfo.InvariantCulture) + ".png";
					if (!File.Exists(System.IO.Path.Combine(fullPath, text2)))
					{
						Failed[result] = true;
						return true;
					}
					TaleWorlds.Engine.Texture texture = TaleWorlds.Engine.Texture.LoadTextureFromPath(text2, fullPath);
					if (texture == null || !texture.IsValid)
					{
						Failed[result] = true;
						return true;
					}
					Sprites[result] = new CultureSprite("sc_rank_" + result, new TaleWorlds.TwoDimension.Texture(new EngineTexture(texture)), 256, 256);
				}
				__result = Sprites[result];
				return false;
			}
			catch (Exception)
			{
				Failed[result] = true;
				return true;
			}
		}
	}
}
