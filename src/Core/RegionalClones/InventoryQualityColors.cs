using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory;

namespace SeparatistCrisis.RegionalClones
{
	internal static class InventoryQualityColors
	{
		private sealed class Row
		{
			public TextWidget? Text;

			public Brush? Original;

			public Brush? Applied;

			public ItemQuality Quality;

			public bool Busy;
		}

		private static readonly Dictionary<string, ItemQuality> qualities = new Dictionary<string, ItemQuality>();

		private static readonly ConditionalWeakTable<InventoryItemTupleWidget, Row> rows = new ConditionalWeakTable<InventoryItemTupleWidget, Row>();

		public static void Clear()
		{
			qualities.Clear();
		}

		public static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected Obj, but got Unknown
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected Obj, but got Unknown
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.inventory.quality.colors");
			Type typeFromHandle = typeof(SPItemVM);
			Type typeFromHandle2 = typeof(InventoryItemTupleWidget);
			HarmonyMethod val2 = new HarmonyMethod(typeof(InventoryQualityColors), "Record", (Type[])null);
			ConstructorInfo[] constructors = typeFromHandle.GetConstructors();
			foreach (ConstructorInfo constructorInfo in constructors)
			{
				val.Patch((MethodBase)constructorInfo, (HarmonyMethod)null, val2, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			val.Patch((MethodBase)AccessTools.Method(typeFromHandle, "RefreshWith", (Type[])null, (Type[])null), new HarmonyMethod(typeof(InventoryQualityColors), "BeforeRefresh", (Type[])null), val2, (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(typeFromHandle, "RefreshValues", (Type[])null, (Type[])null), (HarmonyMethod)null, val2, (HarmonyMethod)null, (HarmonyMethod)null);
			HarmonyMethod val3 = new HarmonyMethod(typeof(InventoryQualityColors), "Apply", (Type[])null);
			string[] array = new string[4] { "set_ItemID", "set_NameTextWidget", "OnConnectedToRoot", "RefreshState" };
			foreach (string text in array)
			{
				MethodInfo methodInfo = AccessTools.DeclaredMethod(typeFromHandle2, text, (Type[])null, (Type[])null);
				if (methodInfo != null)
				{
					val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, val3, (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
		}

		private static void BeforeRefresh(SPItemVM itemVM)
		{
			Record(itemVM);
		}

		private static void Record(SPItemVM __instance)
		{
			if (__instance != null && !string.IsNullOrEmpty(__instance.StringId))
			{
				ItemModifier itemModifier = __instance.ItemRosterElement.EquipmentElement.ItemModifier;
				qualities[__instance.StringId] = itemModifier?.ItemQuality ?? ItemQuality.Common;
			}
		}

		private static Color Tint(ItemQuality q)
		{
			return q switch
			{
				ItemQuality.Poor => new Color(0.64f, 0.66f, 0.7f), 
				ItemQuality.Inferior => new Color(0.82f, 0.67f, 0.51f), 
				ItemQuality.Fine => new Color(0.47f, 0.86f, 0.63f), 
				ItemQuality.Masterwork => new Color(0.63f, 0.52f, 1f), 
				ItemQuality.Legendary => new Color(1f, 0.79f, 0.42f), 
				_ => new Color(1f, 1f, 1f), 
			};
		}

		private static void Apply(InventoryItemTupleWidget __instance)
		{
			TextWidget nameTextWidget = __instance.NameTextWidget;
			if (nameTextWidget == null || nameTextWidget.Brush == null)
			{
				return;
			}
			Row value = rows.GetValue(__instance, (InventoryItemTupleWidget _) => new Row());
			if (value.Busy)
			{
				return;
			}
			ItemQuality itemQuality = ItemQuality.Common;
			if (!string.IsNullOrEmpty(__instance.ItemID) && qualities.TryGetValue(__instance.ItemID, out var value2))
			{
				itemQuality = value2;
			}
			if (value.Text != nameTextWidget || (nameTextWidget.Brush != value.Applied && nameTextWidget.Brush != value.Original))
			{
				value.Text = nameTextWidget;
				value.Original = nameTextWidget.Brush;
				value.Applied = null;
			}
			if (value.Original == null || (value.Applied != null && value.Quality == itemQuality && nameTextWidget.Brush == value.Applied) || (itemQuality == ItemQuality.Common && value.Applied == null))
			{
				return;
			}
			value.Busy = true;
			try
			{
				if (itemQuality == ItemQuality.Common)
				{
					nameTextWidget.Brush = value.Original;
					value.Applied = null;
					value.Quality = itemQuality;
					return;
				}
				Brush brush = value.Original.Clone();
				Color fontColor = (brush.FontColor = Tint(itemQuality));
				brush.GetStyleOrDefault("Pressed").FontColor = fontColor;
				value.Applied = brush;
				value.Quality = itemQuality;
				nameTextWidget.Brush = brush;
			}
			finally
			{
				value.Busy = false;
			}
		}
	}
}
