using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.Engine;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.RegionalClones
{
	internal static class CampaignPresentation
	{
		private const string OldLaat = "swsc_laat_v3_airframe";

		private const string NewLaat = "swsc_laat_vehicle_visual";

		private static Type widgetType;

		private static PropertyInfo iconBrush;

		private static PropertyInfo iconId;

		private static readonly Dictionary<string, string> Glyphs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{ "gold", "credits" },
			{ "speed", "speed" },
			{ "speed_at_sea", "speed" },
			{ "hit_points", "health" },
			{ "hit_points_sick", "health" },
			{ "troops", "troops" },
			{ "food", "supplies" },
			{ "morale", "rank" },
			{ "influence", "rank" }
		};

		private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

		internal static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Expected Obj, but got Unknown
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Expected Obj, but got Unknown
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.regionalclones.campaignpresentation");
			try
			{
				MethodInfo methodInfo = AccessTools.PropertyGetter(AccessTools.TypeByName("SeparatistCrisis.ObjectTypes.SpaceShip"), "Mesh");
				if (methodInfo != null)
				{
					val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(CampaignPresentation), "ShipMesh", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			catch
			{
			}
			try
			{
				widgetType = AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Widgets.IconBrushWidget");
				if (widgetType == null)
				{
					widgetType = Type.GetType("TaleWorlds.MountAndBlade.GauntletUI.Widgets.IconBrushWidget, TaleWorlds.MountAndBlade.GauntletUI.Widgets");
				}
				if (!(widgetType == null))
				{
					iconBrush = AccessTools.Property(widgetType, "IconBrush");
					iconId = AccessTools.Property(widgetType, "IconID");
					MethodInfo methodInfo2 = AccessTools.DeclaredMethod(widgetType, "UpdateIcon", (Type[])null, (Type[])null);
					if (methodInfo2 != null)
					{
						val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(CampaignPresentation), "ApplyIcon", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
					}
					MethodInfo methodInfo3 = AccessTools.DeclaredMethod(typeof(BrushWidget), "OnRender", (Type[])null, (Type[])null);
					if (methodInfo3 != null)
					{
						val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(CampaignPresentation), "BeforeRender", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					}
				}
			}
			catch
			{
			}
		}

		public static void ShipMesh(SpaceShip __instance, ref string __result)
		{
			if (IsLaat(__result) || __instance.StringId == "laat_gunship" || (__instance.Name ?? "").IndexOf("LAAT", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				__result = "swsc_laat_vehicle_visual";
			}
		}

		internal static bool IsLaat(string id)
		{
			if (!string.Equals(id, "swsc_laat_v3_airframe", StringComparison.OrdinalIgnoreCase) && !string.Equals(id, "swsc_laat_vehicle_visual", StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(id, "swsc_laat_gunship_mount", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}

		internal static void AdjustLaat(MetaMesh m, int mode)
		{
			if (m == null || m.MeshCount == 0)
			{
				return;
			}
			try
			{
				MetaMesh multiMesh = MetaMesh.GetMultiMesh("swsc_laat_vehicle_visual");
				BoundingBox boundingBox = m.GetBoundingBox();
				float num = Span(boundingBox);
				float num2 = ((multiMesh == null) ? 0f : Span(multiMesh.GetBoundingBox()));
				float num3 = ((num2 > 1E-05f && num > 1E-05f) ? (num2 / num) : 1f);
				if (float.IsNaN(num3) || float.IsInfinity(num3) || num3 < 0.001f || num3 > 1000f)
				{
					num3 = 1f;
				}
				MatrixFrame identity = MatrixFrame.Identity;
				if (mode == 1)
				{
					identity.rotation.RotateAboutUp(((float)System.Math.PI));
				}
				identity.rotation.ApplyScaleLocal(num3);
				Vec3 v = (boundingBox.min + boundingBox.max) * 0.5f;
				if (num > 1E-05f && num < 100000f)
				{
					identity.origin = identity.rotation.TransformToParent(in v) * -1f;
				}
				m.Frame = identity.TransformToParent(m.Frame);
				m.RecomputeBoundingBox(recomputeMeshes: false);
			}
			catch
			{
			}
		}

		private static float Span(BoundingBox b)
		{
			return Math.Max(b.max.x - b.min.x, Math.Max(b.max.y - b.min.y, b.max.z - b.min.z));
		}

		public static void BeforeRender(BrushWidget __instance)
		{
			if (widgetType != null && widgetType.IsInstanceOfType(__instance))
			{
				ApplyIcon(__instance);
			}
		}

		public static void ApplyIcon(BrushWidget __instance)
		{
			try
			{
				if (!(iconBrush?.GetValue(__instance) is Brush brush) || (brush.Name != "MapBar.Right.Icons" && __instance.Id != "SCMapStatusIcon") || !(iconId?.GetValue(__instance) is string text) || !Glyphs.TryGetValue(text, out string value))
				{
					return;
				}
				Brush brush2 = __instance.Brush;
				if (brush2 == null)
				{
					return;
				}
				Sprite sprite = brush.GetLayer(text)?.Sprite;
				if (sprite == null)
				{
					return;
				}
				if (!cache.TryGetValue(value, out Sprite value2))
				{
					Sprite sprite2 = HudArt.Load(value, "MapBarIcons");
					if (sprite2 == null)
					{
						return;
					}
					value2 = new CultureSprite("sc_mapbar_" + value, sprite2.Texture, Math.Max(1, sprite.Width), Math.Max(1, sprite.Height));
					cache[value] = value2;
				}
				if (brush2.Sprite != value2)
				{
					brush2.Sprite = value2;
				}
				BrushLayer layer = brush.GetLayer(text);
				if (layer != null && layer.Sprite != value2)
				{
					layer.Sprite = value2;
				}
				foreach (BrushLayer layer2 in brush2.Layers)
				{
					if (layer2.Sprite != value2)
					{
						layer2.Sprite = value2;
					}
				}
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
}
