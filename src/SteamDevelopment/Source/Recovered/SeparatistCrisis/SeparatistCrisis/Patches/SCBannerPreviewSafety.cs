using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SandBox.GauntletUI.BannerEditor;
using SandBox.GauntletUI.CharacterCreation;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Patches;

internal static class SCBannerPreviewSafety
{
	private const string Domain = "separatistcrisis.banner.preview";

	private static Harmony? _harmony;

	private static void RepairMissingBackground(Clan __instance, Banner ____banner)
	{
		Restore(__instance.Banner, __instance.StringId);
		if (____banner != __instance.Banner)
		{
			Restore(____banner, __instance.StringId);
		}
	}

	private static void Restore(Banner? banner, string id)
	{
		if (banner != null && banner.BannerDataList.Count == 0)
		{
			Banner banner2 = Banner.CreateOneColoredEmptyBanner(0);
			banner.AddIconData(banner2.BannerDataList[0]);
			Debug.Print("[SC banner] Restored missing background for " + id);
		}
	}

	internal static void Install()
	{
		if (_harmony == null)
		{
			_harmony = new Harmony("separatistcrisis.banner.preview");
			_harmony.Patch(AccessTools.DeclaredMethod(typeof(Clan), "UpdateBannerColorsAccordingToKingdom"), new HarmonyMethod(typeof(SCBannerPreviewSafety), "RepairMissingBackground"));
			_harmony.Patch(AccessTools.Method(typeof(BannerEditorView), "OnNewBannerReadyForShield"), new HarmonyMethod(typeof(SCBannerPreviewSafety), "ApplyShieldTexture"));
			_harmony.Patch(ClanShieldCallback(), new HarmonyMethod(typeof(SCBannerPreviewSafety), "ApplyClanShieldTexture"));
		}
	}

	internal static MethodInfo ClanShieldCallback()
	{
		return (from type in typeof(CharacterCreationClanNamingStageView).GetNestedTypes(BindingFlags.NonPublic)
			where AccessTools.Field(type, "shieldWeapon")?.FieldType == typeof(MissionWeapon)
			select type).SelectMany((Type type) => type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)).Single((MethodInfo method) => method.Name.StartsWith("<RefreshCharacterEntity>", StringComparison.Ordinal) && method.ReturnType == typeof(void) && method.GetParameters().Length == 1 && method.GetParameters()[0].ParameterType == typeof(Texture));
	}

	private static bool ApplyClanShieldTexture(Texture __0, ref MissionWeapon ___shieldWeapon)
	{
		return ApplyShieldTexture(__0, ref ___shieldWeapon);
	}

	internal static void Uninstall()
	{
		_harmony?.UnpatchAll("separatistcrisis.banner.preview");
		_harmony = null;
	}

	private static bool ApplyShieldTexture(Texture __0, ref MissionWeapon ____shieldWeapon)
	{
		if (!____shieldWeapon.IsEmpty && __0 != null)
		{
			Material tableauMaterial = ____shieldWeapon.GetWeaponData(needBatchedVersionForMeshes: false).TableauMaterial;
			if (tableauMaterial != null)
			{
				tableauMaterial.SetTexture(Material.MBTextureType.DiffuseMap2, __0);
			}
		}
		return false;
	}
}
