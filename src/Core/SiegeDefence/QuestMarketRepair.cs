using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.SiegeDefence
{
	internal static class QuestMarketRepair
	{
		private static FieldInfo Price;

		private static FieldInfo Index;

		private static int MarketPrice()
		{
			long num = 0L;
			long num2 = 0L;
			foreach (Settlement item2 in Settlement.All)
			{
				if (!item2.IsTown)
				{
					continue;
				}
				for (int i = 0; i < item2.ItemRoster.Count; i++)
				{
					ItemRosterElement itemRosterElement = item2.ItemRoster[i];
					ItemObject item = itemRosterElement.EquipmentElement.Item;
					if (item?.WeaponComponent?.PrimaryWeapon != null && item.WeaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.Crossbow && itemRosterElement.Amount > 0)
					{
						int itemValue = itemRosterElement.EquipmentElement.ItemValue;
						if (itemValue > 0)
						{
							num += (long)itemValue * (long)itemRosterElement.Amount;
							num2 += itemRosterElement.Amount;
						}
					}
				}
			}
			if (num2 <= 0)
			{
				return 0;
			}
			return (int)Math.Max(1L, Math.Min(2147483647L, num / num2));
		}

		internal static void Install()
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected Obj, but got Unknown
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Expected Obj, but got Unknown
			//IL_00e6: Expected Obj, but got Unknown
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected Obj, but got Unknown
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Expected Obj, but got Unknown
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Expected Obj, but got Unknown
			InstallPrerequisites();
			Harmony val = new Harmony("sc.v16.quest.market");
			FieldInfo fieldInfo = null;
			WeaponClass weaponClass = WeaponClass.OneHandedAxe;
			try
			{
				Type type = AccessTools.TypeByName("TaleWorlds.CampaignSystem.Issues.GangLeaderNeedsWeaponsIssueQuestBehavior");
				Type type2 = AccessTools.Inner(type, "GangLeaderNeedsWeaponsIssue");
				fieldInfo = AccessTools.Field(type, "_canBeRequestedWeaponClassList");
				WeaponClass[] array = (WeaponClass[])fieldInfo.GetValue(null);
				if (array.Length != 1)
				{
					throw new InvalidOperationException("Unexpected weapon class layout");
				}
				weaponClass = array[0];
				Price = AccessTools.Field(type2, "_averagePriceForItem");
				Index = AccessTools.Field(type2, "_requiredWeaponClassIndex");
				val.Patch((MethodBase)AccessTools.Method(type2, "CalculateAveragePriceForWeaponClass", (Type[])null, (Type[])null), new HarmonyMethod(typeof(QuestMarketRepair), "Average", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)AccessTools.PropertyGetter(type2, "RequestedWeaponAmount"), new HarmonyMethod(typeof(QuestMarketRepair), "AmountPre", (Type[])null), new HarmonyMethod(typeof(QuestMarketRepair), "AmountPost", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)AccessTools.PropertyGetter(type2, "RequestedWeaponClass"), new HarmonyMethod(typeof(QuestMarketRepair), "AmountPre", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)AccessTools.Method(type, "ConditionsHold", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(QuestMarketRepair), "Conditions", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)AccessTools.Method(type, "GetNeededClassTextObject", (Type[])null, (Type[])null), new HarmonyMethod(typeof(QuestMarketRepair), "Name", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				array[0] = WeaponClass.Crossbow;
				Hooks.Log("V16 gang weapons quest now requests market-stocked blasters.");
			}
			catch (Exception ex)
			{
				val.UnpatchAll(val.Id);
				if (fieldInfo != null && fieldInfo.GetValue(null) is WeaponClass[] array2 && array2.Length == 1)
				{
					array2[0] = weaponClass;
				}
				Hooks.Log("V16 quest hook reverted: " + ex);
			}
		}

		private static void InstallPrerequisites()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.v16.quest.prerequisites");
			string[] array = new string[7] { "GangLeaderNeedsSpecialWeaponsIssueBehavior", "HeadmanVillageNeedsDraughtAnimalsIssueBehavior", "HeadmanNeedsToDeliverAHerdIssueBehavior", "ArtisanCantSellProductsAtAFairPriceIssueBehavior", "VillageNeedsCraftingMaterialsIssueBehavior", "VillageNeedsToolsIssueBehavior", "HeadmanNeedsGrainIssueBehavior" };
			foreach (string text in array)
			{
				try
				{
					Type type = AccessTools.TypeByName("TaleWorlds.CampaignSystem.Issues." + text);
					MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "ConditionsHold", (Type[])null, (Type[])null));
					if (methodInfo != null)
					{
						val.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(QuestMarketRepair), "Prerequisite", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					}
				}
				catch (Exception ex)
				{
					Hooks.Log("Quest prerequisite unavailable " + text + ": " + ex);
				}
			}
		}

		private static bool Has(string id)
		{
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>(id);
			if (itemObject != null)
			{
				return itemObject.Value > 0;
			}
			return false;
		}

		private static bool HasAll(params string[] ids)
		{
			for (int i = 0; i < ids.Length; i++)
			{
				if (!Has(ids[i]))
				{
					return false;
				}
			}
			return true;
		}

		public static bool Prerequisite(MethodBase __originalMethod, ref bool __result)
		{
			bool flag = true;
			switch (__originalMethod.DeclaringType.Name)
			{
			case "GangLeaderNeedsSpecialWeaponsIssueBehavior":
			{
				CraftingTemplate templateFromId = CraftingTemplate.GetTemplateFromId("Dagger");
				flag = templateFromId != null && templateFromId.Pieces != null && templateFromId.Pieces.Count > 0 && templateFromId.WeaponDescriptions != null && templateFromId.WeaponDescriptions.Length != 0;
				break;
			}
			case "HeadmanVillageNeedsDraughtAnimalsIssueBehavior":
				flag = HasAll("cow", "mule", "sumpter_horse", "meat");
				break;
			case "HeadmanNeedsToDeliverAHerdIssueBehavior":
				flag = HasAll("sheep", "cow", "hog", "grain");
				break;
			case "ArtisanCantSellProductsAtAFairPriceIssueBehavior":
				flag = HasAll("olives", "clay", "flax", "grape", "wool", "hardwood", "hides");
				break;
			case "VillageNeedsCraftingMaterialsIssueBehavior":
				flag = HasAll("ironIngot1", "ironIngot2");
				break;
			case "VillageNeedsToolsIssueBehavior":
				flag = Has("tools");
				break;
			case "HeadmanNeedsGrainIssueBehavior":
				flag = Has("grain");
				break;
			}
			if (flag)
			{
				return true;
			}
			__result = false;
			return false;
		}

		public static bool Average(WeaponClass weaponClass, ref int __result)
		{
			if (weaponClass != WeaponClass.Crossbow)
			{
				return true;
			}
			__result = MarketPrice();
			return false;
		}

		public static void Conditions(ref bool __result)
		{
			if (__result)
			{
				__result = MarketPrice() > 0;
			}
		}

		public static void AmountPre(object __instance)
		{
			if ((int)Index.GetValue(__instance) != 0)
			{
				Index.SetValue(__instance, 0);
			}
			if ((int)Price.GetValue(__instance) <= 0)
			{
				int num = MarketPrice();
				Price.SetValue(__instance, (num > 0) ? num : 1000);
			}
		}

		public static void AmountPost(ref int __result)
		{
			__result = Math.Max(1, Math.Min(20, __result));
		}

		public static bool Name(WeaponClass requestedWeaponClass, ref TextObject __result)
		{
			if (requestedWeaponClass != WeaponClass.Crossbow)
			{
				return true;
			}
			__result = new TextObject("blasters");
			return false;
		}
	}
}
