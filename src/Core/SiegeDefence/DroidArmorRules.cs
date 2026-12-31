using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace SeparatistCrisis.SiegeDefence
{
	internal static class DroidArmorRules
	{
		private static int Family(CharacterObject? c)
		{
			if (c == null)
			{
				return 0;
			}
			int race = c.Race;
			if (race <= 0)
			{
				return 0;
			}
			if (race == FaceGen.GetRaceOrDefault("b1_droid"))
			{
				return 1;
			}
			if (race == FaceGen.GetRaceOrDefault("b2_droid"))
			{
				return 2;
			}
			if (race == FaceGen.GetRaceOrDefault("dka_droideka"))
			{
				return 3;
			}
			if (race == FaceGen.GetRaceOrDefault("mg_droid"))
			{
				return 4;
			}
			if (race == FaceGen.GetRaceOrDefault("bx_droid"))
			{
				return 5;
			}
			return 0;
		}

		internal static bool Permitted(CharacterObject c, ItemObject item)
		{
			if (item == null)
			{
				return true;
			}
			int num = Family(c);
			string stringId = item.StringId;
			if (stringId == "sc_b2_wrist_rocket_launcher" || stringId == "sc_b2_rocket_charge")
			{
				return num == 2;
			}
			switch (num)
			{
			case 4:
				if (!(stringId == "sw_mg_head") && !(stringId == "sw_mg_plating"))
				{
					return stringId == "sw_mgstaff";
				}
				return true;
			case 5:
				switch (stringId)
				{
				default:
					return stringId == "bx_droid_vibrosword";
				case "sw_bx_head":
				case "sw_bx_plating":
				case "swsc_gingy_e_5c_rifle":
				case "blaster_bolt_medium_red":
					return true;
				}
			default:
				switch (stringId)
				{
				case "sw_mg_head":
				case "sw_mg_plating":
				case "sw_bx_head":
				case "sw_bx_plating":
					return false;
				default:
					if (item.ArmorComponent == null)
					{
						return true;
					}
					switch (num)
					{
					case 1:
						if (!stringId.StartsWith("b1_droid_", StringComparison.Ordinal))
						{
							return stringId.StartsWith("sc_b1_", StringComparison.Ordinal);
						}
						return true;
					case 2:
						if (!stringId.StartsWith("swsc_b2_head_cover", StringComparison.Ordinal))
						{
							return stringId.StartsWith("swsc_b2_heavy_plating", StringComparison.Ordinal);
						}
						return true;
					case 3:
						if (!stringId.StartsWith("dka_frame", StringComparison.Ordinal))
						{
							return stringId.StartsWith("dka_head_cover", StringComparison.Ordinal);
						}
						return true;
					default:
						if (!stringId.StartsWith("b1_droid_") && !stringId.StartsWith("sc_b1_") && !stringId.StartsWith("swsc_b2_head_cover") && !stringId.StartsWith("swsc_b2_heavy_plating") && !stringId.StartsWith("dka_frame"))
						{
							return !stringId.StartsWith("dka_head_cover");
						}
						return false;
					}
				}
			}
		}

		private static void Notify(CharacterObject c)
		{
			string text;
			switch (Family(c))
			{
			case 0:
				MBInformationManager.AddQuickInformation(new TextObject("Droid equipment requires a compatible droid chassis."));
				return;
			default:
				text = "BX Commando";
				break;
			case 4:
				text = "MagnaGuard";
				break;
			case 3:
				text = "Droideka";
				break;
			case 2:
				text = "B2";
				break;
			case 1:
				text = "B1";
				break;
			}
			MBInformationManager.AddQuickInformation(new TextObject(text + " units can only equip compatible droid equipment."));
		}

		public static bool CanEquip(SPItemVM itemVM, CharacterObject ____currentCharacter, ref bool __result)
		{
			if (itemVM == null || Permitted(____currentCharacter, itemVM.ItemRosterElement.EquipmentElement.Item))
			{
				return true;
			}
			Notify(____currentCharacter);
			__result = false;
			return false;
		}

		public static bool Transfer(ref TransferCommand transferCommand, ref List<TransferCommandResult> __result)
		{
			if (!InventoryLogic.IsEquipmentSide(transferCommand.ToSide) || Permitted(transferCommand.Character, transferCommand.ElementToTransfer.EquipmentElement.Item))
			{
				return true;
			}
			Notify(transferCommand.Character);
			__result = new List<TransferCommandResult>();
			return false;
		}

		public static bool Accessory(object __instance, EquipmentElement next)
		{
			if (next.IsEmpty)
			{
				return true;
			}
			CharacterObject c = AccessTools.Property(__instance.GetType(), "Character")?.GetValue(__instance) as CharacterObject;
			if (Family(c) == 0)
			{
				return true;
			}
			Notify(c);
			return false;
		}

		public static void Jedi(CharacterObject c, ref bool __result)
		{
			if (c?.HeroObject?.Template?.StringId == "sc_companion_jedi_01" || c?.StringId == "sc_companion_jedi_01")
			{
				__result = true;
			}
		}

		internal static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Expected Obj, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Expected Obj, but got Unknown
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Expected Obj, but got Unknown
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.v16.droid.armor");
			try
			{
				val.Patch((MethodBase)AccessTools.Method(typeof(SPInventoryVM), "IsItemEquipmentPossible", new Type[1] { typeof(SPItemVM) }, (Type[])null), new HarmonyMethod(typeof(DroidArmorRules), "CanEquip", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)AccessTools.Method(typeof(InventoryLogic), "TransferItem", new Type[1] { typeof(TransferCommand).MakeByRefType() }, (Type[])null), new HarmonyMethod(typeof(DroidArmorRules), "Transfer", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				Hooks.Log("Droid armor restrictions installed: UI and inventory transfer");
			}
			catch (Exception ex)
			{
				val.UnpatchAll(val.Id);
				Hooks.Log("Droid armor restrictions rolled back: " + ex);
			}
			try
			{
				Type type = AccessTools.TypeByName("SeparatistCrisis.Flight.AccessoryVM");
				MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "Apply", new Type[1] { typeof(EquipmentElement) }, (Type[])null));
				if (methodInfo != null)
				{
					val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(DroidArmorRules), "Accessory", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					Hooks.Log("Droid accessory restriction installed");
				}
				else
				{
					Hooks.Log("Droid accessory restriction unavailable");
				}
			}
			catch (Exception ex2)
			{
				Hooks.Log("Droid accessory restriction error: " + ex2);
			}
			try
			{
				Type type2 = AccessTools.TypeByName("SeparatistCrisis.ForceTroops.Recruitment");
				MethodInfo methodInfo2 = ((type2 == null) ? null : AccessTools.Method(type2, "Force", new Type[1] { typeof(CharacterObject) }, (Type[])null));
				if (methodInfo2 != null)
				{
					val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(DroidArmorRules), "Jedi", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
					Hooks.Log("Named Jedi companion Force AI recognition installed");
				}
				else
				{
					Hooks.Log("Named Jedi companion Force AI recognition unavailable");
				}
			}
			catch (Exception ex3)
			{
				Hooks.Log("Named Jedi companion Force AI recognition error: " + ex3);
			}
		}
	}
}
