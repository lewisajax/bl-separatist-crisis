using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using Debug = TaleWorlds.Library.Debug;

namespace SeparatistCrisis.Patches
{
    internal static class SCBarcPreview
    {
        private const string Root = "republic_mount_barc_speeder_";
        private const string Id = "swsc_barc_speeder_mount";
        private static bool installed;

        internal static void Install()
        {
            if (installed) return;
            var method = AccessTools.Method(typeof(MountVisualCreator), "AddMountMesh");
            if (method == null || method.ReturnType != typeof(MountVisualCreationOutput)) return;
            new Harmony("separatistcrisis.barc.preview").Patch(method,
                postfix: new HarmonyMethod(typeof(SCBarcPreview), nameof(BindPreview)));
            installed = true;
        }

        private static void BindPreview(ItemObject __1, Agent __4, MountVisualCreationOutput __result)
        {
            if (__1?.StringId != Id || __4 != null ||
                !(GameStateManager.Current?.ActiveState is CharacterCreationState)) return;
            var model = __result.MountMesh;
            if (model == null) return;
            try
            {
                // Each call owns a copy from GetMultiMesh. Never change a shared material.
                var bound = new Dictionary<string, Material>(StringComparer.OrdinalIgnoreCase);
                int changed = 0;
                for (int i = 0; i < model.MeshCount; i++)
                {
                    var mesh = model.GetMeshAtIndex(i);
                    var original = mesh?.GetMaterial();
                    string name = original?.Name ?? "";
                    if (mesh == null || original == null || !name.StartsWith(Root, StringComparison.OrdinalIgnoreCase)) continue;
                    string part = name.Substring(Root.Length).ToLowerInvariant();
                    if (part != "base" && part != "metals" && part != "seat") continue;
                    if (!bound.TryGetValue(part, out var mat))
                    {
                        var prefix = Root + part;
                        var diffuse = Load(prefix + "_d");
                        var normal = Load(prefix + "_n");
                        var specular = Load(prefix + "_s");
                        if (diffuse == null || normal == null || specular == null) continue;
                        mat = original.CreateCopy();
                        if (mat == null) continue;
                        mat.SetTextureAtSlot(0, diffuse);
                        mat.SetTextureAtSlot(2, normal);
                        mat.SetTextureAtSlot(4, specular);
                        bound.Add(part, mat);
                        Debug.Print("[SC BARC preview] " + part + " diffuse=" + mat.GetTextureWithSlot(0)?.Name);
                    }
                    mesh.SetMaterial(mat);
                    changed++;
                }
                if (changed > 0) model.PreloadForRendering();
                Debug.Print("[SC BARC preview] rebound=" + changed + "/" + model.MeshCount);
            }
            catch (Exception ex) { Debug.Print("[SC BARC preview] " + ex); }
        }

        private static Texture? Load(string name)
        {
            var texture = Texture.GetFromResource(name);
            if (texture != null)
            {
                texture.PreloadTexture(true);
                if (texture.IsLoaded() && string.Equals(texture.Name, name, StringComparison.OrdinalIgnoreCase))
                    return texture;
            }
            Debug.Print("[SC BARC preview] unavailable " + name);
            return null;
        }
    }
}