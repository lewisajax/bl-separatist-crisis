using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Loading;
using TaleWorlds.ObjectSystem;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.LoadoutArt;

public sealed class Entry : MBSubModuleBase
{
	private static bool failed;

	private static bool artFailed;

	private static bool reported;

	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		Install();
	}

	public static void Install()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		Harmony val = new Harmony("sc.loadout.art");
		val.Patch((MethodBase)AccessTools.Method(typeof(Mission), "DecideAgentSpawnEquipment", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "Gear", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		val.Patch((MethodBase)AccessTools.DeclaredMethod(typeof(LoadingWindowWidget), "OnLateUpdate", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "Art", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
	}

	public static bool Include(Occupation o, bool combat, int level)
	{
		return combat && o == Occupation.Bandit && level >= 21;
	}

	private static void Gear(AgentBuildData __0, Equipment __result)
	{
		try
		{
			if (!(__0.AgentCharacter is CharacterObject characterObject) || __result == null || characterObject.IsPlayerCharacter)
			{
				return;
			}
			Occupation occupation = characterObject.Occupation;
			if (occupation != Occupation.Villager && occupation != Occupation.Bandit)
			{
				return;
			}
			bool flag = occupation == Occupation.Bandit && !__0.AgentCivilianEquipment && !__0.AgentNoWeapons && Include(occupation, combat: true, characterObject.Level);
			int num = -1;
			int num2 = -1;
			int num3 = 3;
			for (int i = 0; i < 4; i++)
			{
				EquipmentIndex index = (EquipmentIndex)i;
				ItemObject item = __result[index].Item;
				if (item == null)
				{
					if (num < 0)
					{
						num = i;
					}
				}
				else if (item.StringId == "thermal_detonator")
				{
					if (flag && num2 == -1)
					{
						num2 = i;
					}
					else
					{
						__result[index] = default;
					}
				}
				else if (i > 0 && item.StringId == "ancient_vibrosword")
				{
					num3 = i;
				}
			}
			if (flag && num2 == -1)
			{
				ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>("thermal_detonator");
				if (itemObject != null)
				{
					__result[(EquipmentIndex)((num < 0) ? num3 : num)] = new EquipmentElement(itemObject);
				}
			}
		}
		catch (Exception ex)
		{
			if (!failed)
			{
				Debug.Print("[SC Gear] " + ex);
			}
			failed = true;
		}
	}

	private static void Art(LoadingWindowWidget __instance)
	{
		if (artFailed || !__instance.IsActive || __instance.FindChild("SCRepublicArt") != null)
		{
			return;
		}
		try
		{
			UIContext context = __instance.Context;
			Sprite sprite = context.SpriteData.GetSprite("BlankWhiteSquare_9");
			if (sprite == null || context.SpriteData.GetSprite("sc_republic_parallax_02") == null)
			{
				return;
			}
			Widget widget = new Widget(context);
			widget.Id = "SCRepublicArt";
			widget.WidthSizePolicy = SizePolicy.StretchToParent;
			widget.HeightSizePolicy = SizePolicy.StretchToParent;
			widget.Sprite = sprite;
			widget.Color = Color.FromUint(4279576120u);
			widget.ClipContents = true;
			widget.DoNotAcceptEvents = true;
			widget.DoNotUseCustomScale = true;
			Widget widget2 = widget;
			int[] array = new int[4] { 4, 1, 3, 2 };
			foreach (int num in array)
			{
				Sprite sprite2 = context.SpriteData.GetSprite("sc_republic_parallax_0" + num);
				if (sprite2 == null)
				{
					return;
				}
				Widget widget3 = new Widget(context);
				widget3.WidthSizePolicy = SizePolicy.Fixed;
				widget3.HeightSizePolicy = SizePolicy.Fixed;
				widget3.SuggestedWidth = 1920f;
				widget3.SuggestedHeight = 1738f;
				widget3.HorizontalAlignment = HorizontalAlignment.Center;
				widget3.VerticalAlignment = VerticalAlignment.Center;
				widget3.Sprite = sprite2;
				widget3.DoNotAcceptEvents = true;
				widget3.DoNotUseCustomScale = true;
				Widget widget4 = widget3;
				widget2.AddChild(widget4);
			}
			__instance.AddChildAtIndex(widget2, 0);
			if (!reported)
			{
				Debug.Print("[SC Art] Republic layers installed");
			}
			reported = true;
		}
		catch (Exception ex)
		{
			artFailed = true;
			Debug.Print("[SC Art] " + ex);
		}
	}
}
