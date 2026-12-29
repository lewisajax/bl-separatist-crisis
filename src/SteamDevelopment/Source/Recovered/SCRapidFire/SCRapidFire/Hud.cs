using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.MapBar;
using TaleWorlds.TwoDimension;

namespace SCRapidFire;

internal static class Hud
{
	private sealed class RawSprite : Sprite
	{
		private readonly TaleWorlds.TwoDimension.Texture texture;

		public override TaleWorlds.TwoDimension.Texture Texture => texture;

		public RawSprite(TaleWorlds.Engine.Texture r)
			: base("SC_ArmyThreeShips", r.Width, r.Height, SpriteNinePatchParameters.Empty)
		{
			texture = new TaleWorlds.TwoDimension.Texture(new EngineTexture(r));
		}

		public override Vec2 GetMinUvs()
		{
			return Vec2.Zero;
		}

		public override Vec2 GetMaxUvs()
		{
			return Vec2.One;
		}
	}

	private static Sprite ships;

	private static bool attempted;

	private static bool failed;

	internal static void Install()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		Harmony val = new Harmony("separatistcrisis.hud.fleet.v1");
		val.Patch((MethodBase)AccessTools.DeclaredMethod(typeof(MapNavigationItemVM), "GetTooltip", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Hud), "Tooltip", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		Type type = AccessTools.TypeByName("SeparatistCrisis.Map.NavElements.SpaceShipNavigationElement");
		MethodInfo methodInfo = ((type == null) ? null : AccessTools.DeclaredMethod(type, "GetTooltip", (Type[])null, (Type[])null));
		if (methodInfo != null)
		{
			val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(Hud), "FleetTooltip", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		}
		val.Patch((MethodBase)AccessTools.DeclaredMethod(typeof(IconOffsetButtonWidget), "OnUpdate", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Hud), "Size", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.DeclaredMethod(typeof(MapBarGatherArmyBrushWidget), "OnLateUpdate", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Hud), "Army", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		Debug.Print("[SC HUD] Fleet tooltip, size, and army icon hooks installed.");
	}

	public static void Tooltip(MapNavigationItemVM __instance, ref string __result)
	{
		if (__instance.NavigationElement?.GetType().FullName == "SeparatistCrisis.Map.NavElements.SpaceShipNavigationElement" && (__instance.IsEnabled || __instance.IsActive || string.IsNullOrEmpty(__result)))
		{
			__result = "Fleet Manager";
		}
	}

	public static void FleetTooltip(ref TextObject __result)
	{
		__result = new TextObject("Fleet Manager");
	}

	public static void Size(IconOffsetButtonWidget __instance)
	{
		if ((__instance.IconID == "kingdom" || __instance.IconID == "manage_fleet") && __instance.ParentWidget?.ParentWidget?.Id == "SecondaryMapBar")
		{
			__instance.SuggestedWidth = 54f;
			__instance.SuggestedHeight = 34f;
		}
	}

	public static void Army(MapBarGatherArmyBrushWidget __instance)
	{
		if (failed || !__instance.IsVisible)
		{
			return;
		}
		try
		{
			Widget widget = __instance.FindChild("SCArmyShips", includeAllChildren: true);
			if (widget == null)
			{
				return;
			}
			if (!attempted)
			{
				attempted = true;
				string fullPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(Hud).Assembly.Location), "..", "..", "GUI", "AssetSources", "GauntletUI"));
				char directorySeparatorChar = System.IO.Path.DirectorySeparatorChar;
				string text = fullPath + directorySeparatorChar;
				string text2 = "sc_army_three_ships.png";
				TaleWorlds.Engine.Texture texture = TaleWorlds.Engine.Texture.LoadTextureFromPath(text2, text);
				if (texture == null || !texture.IsValid)
				{
					texture = TaleWorlds.Engine.Texture.CreateFromMemory(File.ReadAllBytes(System.IO.Path.Combine(text, text2)));
				}
				if (texture == null || !texture.IsValid)
				{
					throw new IOException("Fleet icon unavailable");
				}
				texture.SetTextureAsAlwaysValid();
				texture.PreloadTexture(blocking: true);
				ships = new RawSprite(texture);
			}
			if (ships != null)
			{
				if (widget.Sprite != ships)
				{
					widget.Sprite = ships;
				}
				widget.IsVisible = true;
				Widget widget2 = __instance.FindChild("ArmyIcon", includeAllChildren: true);
				if (widget2 != null)
				{
					widget2.IsVisible = false;
				}
			}
		}
		catch (Exception ex)
		{
			failed = true;
			Debug.Print("[SC HUD] Army icon skipped: " + ex.Message);
		}
	}
}
