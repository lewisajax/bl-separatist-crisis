using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Engine.GauntletUI;
using TD = TaleWorlds.TwoDimension;

namespace SCRegionalClones {
 public static class RankGlyphs {
  private const string Prefix = @"General\TroopTierIcons\icon_tier_";
  private static readonly TD.Sprite[] Sprites = new TD.Sprite[9];
  private static readonly bool[] Failed = new bool[9];
  public static void Install() {
   try {
    var harmony = new Harmony("sc.rank.glyphs");
    var tierMethod = AccessTools.Method(typeof(CampaignUIHelper), "GetCharacterTierData", new[] {typeof(CharacterObject), typeof(bool)});
    var spriteMethod = AccessTools.Method(typeof(TD.SpriteData), "GetSprite", new[] {typeof(string)});
    if (tierMethod == null || spriteMethod == null) return;
    harmony.Patch(spriteMethod, prefix: new HarmonyMethod(typeof(RankGlyphs), nameof(GetRankSprite)));
    harmony.Patch(tierMethod, transpiler: new HarmonyMethod(typeof(RankGlyphs), nameof(ExtendTier)));
   } catch (Exception ex) { System.Diagnostics.Debug.WriteLine("SC rank icon install: " + ex); }
  }
  public static IEnumerable<CodeInstruction> ExtendTier(IEnumerable<CodeInstruction> instructions) {
   foreach (var i in instructions) {
    if (i.opcode == OpCodes.Ldc_I4_7) i.opcode = OpCodes.Ldc_I4_8;
    yield return i;
   }
  }
  public static bool GetRankSprite(string __0, ref TD.Sprite __result) {
   if (string.IsNullOrEmpty(__0) || !__0.StartsWith(Prefix, StringComparison.Ordinal)) return true;
   var suffix = __0.Substring(Prefix.Length);
   if (suffix.EndsWith("_big", StringComparison.Ordinal)) suffix = suffix.Substring(0, suffix.Length - 4);
   if (!int.TryParse(suffix, NumberStyles.None, CultureInfo.InvariantCulture, out int tier) || tier < 1 || tier > 8) return true;
   if (Failed[tier]) return true;
   try {
    if (Sprites[tier] == null) {
     var dir = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(RankGlyphs).Assembly.Location), "..", "..", "GUI", "RankGlyphs"));
     var file = "rank_" + tier.ToString(CultureInfo.InvariantCulture) + ".png";
     if (!File.Exists(Path.Combine(dir, file))) { Failed[tier] = true; return true; }
     var texture = TaleWorlds.Engine.Texture.LoadTextureFromPath(file, dir);
     if (texture == null || !texture.IsValid) { Failed[tier] = true; return true; }
     Sprites[tier] = new CultureSprite("sc_rank_" + tier, new TD.Texture(new EngineTexture(texture)),256,256);
    }
    __result = Sprites[tier];
    return false;
   } catch (Exception ex) {
    Failed[tier] = true;
    System.Diagnostics.Debug.WriteLine("SC rank icon load: " + ex);
    return true;
   }
  }
 }
}
