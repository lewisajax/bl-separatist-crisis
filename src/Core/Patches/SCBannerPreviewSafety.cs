using HarmonyLib;
using System;
using System.Linq;
using System.Reflection;
using SandBox.GauntletUI.BannerEditor;
using SandBox.GauntletUI.CharacterCreation;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Patches
{
    internal static class SCBannerPreviewSafety
    {
        private const string Domain = "separatistcrisis.banner.preview";
        private static Harmony? _harmony;

        internal static void Install()
        {
            if (_harmony != null) return;
            _harmony = new Harmony(Domain);
            _harmony.Patch(AccessTools.Method(typeof(BannerEditorView), "OnNewBannerReadyForShield"),
                prefix: new HarmonyMethod(typeof(SCBannerPreviewSafety), nameof(ApplyShieldTexture)));
            _harmony.Patch(ClanShieldCallback(),
                prefix: new HarmonyMethod(typeof(SCBannerPreviewSafety), nameof(ApplyClanShieldTexture)));
        }

        internal static MethodInfo ClanShieldCallback() => typeof(CharacterCreationClanNamingStageView)
            .GetNestedTypes(BindingFlags.NonPublic)
            .Where(type => AccessTools.Field(type, "shieldWeapon")?.FieldType == typeof(MissionWeapon))
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            .Single(method => method.Name.StartsWith("<RefreshCharacterEntity>", StringComparison.Ordinal) &&
                method.ReturnType == typeof(void) && method.GetParameters().Length == 1 &&
                method.GetParameters()[0].ParameterType == typeof(Texture));

        private static bool ApplyClanShieldTexture(Texture __0, ref MissionWeapon ___shieldWeapon)
            => ApplyShieldTexture(__0, ref ___shieldWeapon);

        internal static void Uninstall()
        {
            _harmony?.UnpatchAll(Domain);
            _harmony = null;
        }

        // Replacement shields need not have a banner tableau material. Native's
        // asynchronous callback assumes one exists; the rest of the editor can
        // still update its banner and character without painting this shield.
        private static bool ApplyShieldTexture(Texture __0, ref MissionWeapon ____shieldWeapon)
        {
            if (!____shieldWeapon.IsEmpty && __0 != null)
            {
                var material = ____shieldWeapon.GetWeaponData(false).TableauMaterial;
                if (material != null) material.SetTexture(Material.MBTextureType.DiffuseMap2, __0);
            }
            return false;
        }
    }
}
