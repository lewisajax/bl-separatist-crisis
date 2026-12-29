using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.ViewModels;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.Force;

public static class ForceIcons
{
	private static readonly Dictionary<string, Brush> BrushCache = new Dictionary<string, Brush>(StringComparer.OrdinalIgnoreCase);

	private static readonly FieldInfo InitializedField = AccessTools.Field(typeof(ItemTypeVisualBrushWidget), "_isInitialized");

	private static string _iconFolder;

	private static string GetIconFolder()
	{
		if (_iconFolder != null)
		{
			return _iconFolder;
		}
		try
		{
			string directoryName = System.IO.Path.GetDirectoryName(typeof(Entry).Assembly.Location);
			if (!string.IsNullOrEmpty(directoryName))
			{
				string text = System.IO.Path.Combine(System.IO.Path.GetFullPath(System.IO.Path.Combine(directoryName, "..", "..")), "GUI", "ForceIcons");
				if (Directory.Exists(text))
				{
					_iconFolder = text;
					return _iconFolder;
				}
			}
		}
		catch
		{
		}
		_iconFolder = string.Empty;
		return _iconFolder;
	}

	private static string MapAbilityToIcon(string abilityId)
	{
		if (string.IsNullOrEmpty(abilityId))
		{
			return null;
		}
		return abilityId switch
		{
			"abi_force_push" => "sc_force_push", 
			"abi_force_choke" => "sc_force_choke", 
			"abi_force_lightning" => "sc_force_lightning", 
			_ => null, 
		};
	}

	private static Brush GetOrCreateBrush(UIContext context, string iconKey)
	{
		if (BrushCache.TryGetValue(iconKey, out var value))
		{
			return value;
		}
		try
		{
			string iconFolder = GetIconFolder();
			if (string.IsNullOrEmpty(iconFolder))
			{
				return null;
			}
			string text = iconKey + ".png";
			if (!File.Exists(System.IO.Path.Combine(iconFolder, text)))
			{
				return null;
			}
			TaleWorlds.Engine.Texture texture = TaleWorlds.Engine.Texture.LoadTextureFromPath(text, iconFolder);
			if (texture == null || !texture.IsValid)
			{
				return null;
			}
			TaleWorlds.TwoDimension.Texture texture2 = new TaleWorlds.TwoDimension.Texture(new EngineTexture(texture));
			int width = ((texture.Width > 0) ? texture.Width : 256);
			int height = ((texture.Height > 0) ? texture.Height : 256);
			ForceIconSprite sprite = new ForceIconSprite(iconKey, texture2, width, height);
			Brush brush = context?.Brushes?.FirstOrDefault((Brush b) => b.Name == "Item.Type.Icon.Shield");
			Brush brush2 = ((brush != null) ? brush.Clone() : new Brush());
			brush2.Name = "SC.Force.Icon." + iconKey;
			if (brush2.DefaultLayer != null)
			{
				brush2.DefaultLayer.Sprite = sprite;
			}
			StyleLayer styleLayer = brush2.DefaultStyle?.GetLayer("Default");
			if (styleLayer != null)
			{
				styleLayer.Sprite = sprite;
			}
			if (brush2.Styles != null)
			{
				foreach (Style style in brush2.Styles)
				{
					StyleLayer styleLayer2 = style?.GetLayer("Default");
					if (styleLayer2 != null)
					{
						styleLayer2.Sprite = sprite;
					}
				}
			}
			BrushCache[iconKey] = brush2;
			Debug.Print("[SC Force v2.2] Loaded custom Force wheel icon: " + iconKey);
			return brush2;
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Force v2.2] Failed to load icon " + iconKey + ": " + ex);
			return null;
		}
	}

	public static void AssignWheelIcons(MainAgentAbilityEquipVM __instance, bool isEnabled)
	{
		if (!isEnabled || __instance?.AbilityHero?.Abilities == null || __instance.EquippedAbilities == null)
		{
			return;
		}
		IList<Ability> list = __instance.AbilityHero.Abilities;
		Collection<ControllerEquippedItemVM> collection = __instance.EquippedAbilities;
		for (int i = 0; i < collection.Count; i++)
		{
			EquipmentActionItemVM equipmentActionItemVM = collection[i];
			if (equipmentActionItemVM?.Identifier is int num && num >= 0 && num < list.Count)
			{
				string text = MapAbilityToIcon(list[num].StringId);
				if (!string.IsNullOrEmpty(text))
				{
					equipmentActionItemVM.TypeAsString = text;
				}
			}
		}
	}

	public static bool ApplyCustomBrush(ItemTypeVisualBrushWidget __instance)
	{
		string text = __instance?.ItemTypeAsString;
		if (string.IsNullOrEmpty(text) || !text.StartsWith("sc_force_", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		bool flag = default;
		int num;
		if (InitializedField != null)
		{
			object value = InitializedField.GetValue(__instance);
			if (value is bool)
			{
				flag = (bool)value;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0)
		{
			return false;
		}
		Brush orCreateBrush = GetOrCreateBrush(__instance.Context, text);
		if (orCreateBrush != null)
		{
			__instance.Brush = orCreateBrush;
			if (InitializedField != null)
			{
				InitializedField.SetValue(__instance, true);
			}
			return false;
		}
		return true;
	}
}
