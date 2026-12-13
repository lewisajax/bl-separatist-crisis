using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.GUI
{
    /// <summary>
    /// Shared asset substitution for every Gauntlet screen. Namespaced SC art
    /// stays opt-in through an exact audited table; no prefab/control bindings,
    /// brush state machines, sound properties or Native files are replaced.
    /// </summary>
    internal static class SCSharedUITheme
    {
        private static Harmony _harmony;
        private static readonly ConditionalWeakTable<Brush, object> Themed = new ConditionalWeakTable<Brush, object>();
        private static readonly object Marker = new object();
        private static readonly ConditionalWeakTable<SpriteData, System.Collections.Generic.Dictionary<string, SpriteAlias>> Aliases =
            new ConditionalWeakTable<SpriteData, System.Collections.Generic.Dictionary<string, SpriteAlias>>();
        private sealed class SpriteAlias
        {
            internal Sprite Original, Art, Result;
        }
        // Preserve intrinsic layout sizes for controls using their sprite's
        // natural size. Texture coordinates still come from the SC atlas.
        private sealed class SizedSprite : Sprite
        {
            private readonly Sprite _art;
            internal SizedSprite(Sprite original, Sprite art)
                : base(art.Name, LayoutWidth(original, art), LayoutHeight(original, art), ScaledPatches(original, art)) { _art = art; }
            public override Texture Texture => _art.Texture;
            public override Vec2 GetMinUvs() => _art.GetMinUvs();
            public override Vec2 GetMaxUvs() => _art.GetMaxUvs();
            private static bool IsButton(Sprite art) => art.Name.StartsWith("sc_ui_button_", StringComparison.Ordinal);
            private static int LayoutWidth(Sprite original, Sprite art) => IsButton(art) ? 240 : original.Width;
            private static int LayoutHeight(Sprite original, Sprite art) => IsButton(art) ? 38 : original.Height;
            private static SpriteNinePatchParameters ScaledPatches(Sprite original, Sprite art)
            {
                var patch = art.NinePatchParameters;
                if (!patch.IsValid) return SpriteNinePatchParameters.Empty;
                float x = (float)LayoutWidth(original, art) / Math.Max(1, art.Width);
                float y = (float)LayoutHeight(original, art) / Math.Max(1, art.Height);
                return new SpriteNinePatchParameters((int)Math.Round(patch.LeftWidth * x),
                    (int)Math.Round(patch.RightWidth * x), (int)Math.Round(patch.TopHeight * y),
                    (int)Math.Round(patch.BottomHeight * y));
            }
        }

        internal static void Install()
        {
            if (_harmony != null) return;
            var harmony = new Harmony("separatistcrisis.ui.shared.assets");
            harmony.Patch(AccessTools.Method(typeof(SpriteData), nameof(SpriteData.GetSprite), new[] { typeof(string) }),
                prefix: new HarmonyMethod(typeof(SCSharedUITheme), nameof(BeforeGetSprite)));
            // Native can preload brushes before Core loads. Apply those same
            // aliases lazily when a preloaded brush is requested by a new screen.
            harmony.Patch(AccessTools.Method(typeof(BrushFactory), nameof(BrushFactory.GetBrush), new[] { typeof(string) }),
                postfix: new HarmonyMethod(typeof(SCSharedUITheme), nameof(AfterGetBrush)));
            _harmony = harmony;
        }

        private static Sprite Resolve(SpriteData data, string name)
        {
            if (name == null || !SCSpriteThemeMap.Sprites.TryGetValue(name, out string target) ||
                !data.Sprites.TryGetValue(target, out Sprite art)) return null;
            if (!data.Sprites.TryGetValue(name, out Sprite original)) return art;
            var aliases = Aliases.GetValue(data, _ => new System.Collections.Generic.Dictionary<string, SpriteAlias>());
            lock (aliases)
            {
                if (!aliases.TryGetValue(name, out SpriteAlias entry) ||
                    !ReferenceEquals(entry.Original, original) || !ReferenceEquals(entry.Art, art))
                {
                    entry = new SpriteAlias { Original = original, Art = art,
                        Result = original.Width == art.Width && original.Height == art.Height && !art.Name.StartsWith("sc_ui_button_", StringComparison.Ordinal) ? art : new SizedSprite(original, art) };
                    aliases[name] = entry;
                }
                return entry.Result;
            }
        }
        private static bool BeforeGetSprite(SpriteData __instance, string __0, ref Sprite __result)
        {
            Sprite replacement = Resolve(__instance, __0);
            if (replacement == null) return true; // Art not loaded: retain Native.
            __result = replacement;
            return false;
        }
        private static void ApplyLayer(IBrushLayerData layer, SpriteData data)
        {
            if (layer.Sprite != null)
            {
                Sprite replacement = Resolve(data, layer.Sprite.Name);
                if (replacement != null) layer.Sprite = replacement;
            }
            // Native button textures include decorative transparent gutters.
            // SC artwork reaches the image edges; retaining Native extensions
            // draws outside the control and overlaps adjacent rows.
            if (layer.Sprite != null && (layer.Sprite.Name.StartsWith("sc_ui_button_", StringComparison.Ordinal) ||
                layer.Sprite.Name.StartsWith("sc_ui_dropdown_", StringComparison.Ordinal)))
            {
                if (layer.Sprite.Name.StartsWith("sc_ui_button_", StringComparison.Ordinal) &&
                    (layer.Sprite.Width != 240 || layer.Sprite.Height != 38))
                    layer.Sprite = new SizedSprite(layer.Sprite, layer.Sprite);
                layer.ExtendLeft = layer.ExtendRight = layer.ExtendTop = layer.ExtendBottom = 0f;
                layer.WidthPolicy = BrushLayerSizePolicy.StretchToTarget;
                layer.HeightPolicy = BrushLayerSizePolicy.StretchToTarget;
                layer.OverridenWidth = layer.OverridenHeight = 0f;
            }
            if (layer.OverlaySprite != null)
            {
                Sprite replacement = Resolve(data, layer.OverlaySprite.Name);
                if (replacement != null) layer.OverlaySprite = replacement;
            }
        }
        private static void AfterGetBrush(Brush __result, SpriteData ____spriteData)
        {
            if (__result == null || ____spriteData == null ||
                !____spriteData.Sprites.ContainsKey("sc_ui_button_primary_9_slice") ||
                Themed.TryGetValue(__result, out _)) return;
            foreach (BrushLayer layer in __result.Layers) ApplyLayer(layer, ____spriteData);
            foreach (Style style in __result.Styles)
            {
                for (int i = 0; i < style.LayerCount; i++) ApplyLayer(style.GetLayer(i), ____spriteData);
                // These labels originally sit on beige selection/voting cards.
                // Their dark text needs contrast on the new dark SC backgrounds.
                if (__result.Name == "Kingdom.Voter.TupleName.Text" ||
                    __result.Name == "Kingdom.Voter.TupleDescription.Text" ||
                    __result.Name == "Kingdom.Voter.SupportAmount.Text" ||
                    __result.Name == "MPLobby.CustomServer.ServerList.ItemText" ||
                    __result.Name == "MPLobby.CustomServer.ServerList.ItemText.ServerName")
                {
                    Color color = style.FontColor;
                    if (color.Red < 0.4f && color.Green < 0.4f && color.Blue < 0.4f && color.Alpha > 0f)
                        style.FontColor = new Color(0.88f, 0.92f, 0.96f, color.Alpha);
                }
            }
            Themed.GetValue(__result, brush => Marker);
        }
    }
}

