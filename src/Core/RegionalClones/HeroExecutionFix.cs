using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.Core;

namespace SeparatistCrisis.RegionalClones
{
	internal static class HeroExecutionFix
	{
		public static void Install()
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected Obj, but got Unknown
			ExecutionIntegrity.Install();
			new Harmony("sc.execution.scene.culture.fallback").Patch((MethodBase)AccessTools.Method(typeof(HeroExecutionSceneNotificationData), "GetSceneNotificationCharacters", (Type[])null, (Type[])null), new HarmonyMethod(typeof(HeroExecutionFix), "ReplaceMissingExecutioner", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		}

		private static bool ReplaceMissingExecutioner(HeroExecutionSceneNotificationData __instance, ref SceneNotificationData.SceneNotificationCharacter[] __result)
		{
			Hero executer = __instance.Executer;
			Hero victim = __instance.Victim;
			if (executer == null || victim == null)
			{
				return true;
			}
			CharacterObject characterObject = executer.Culture?.Executioner;
			if (characterObject?.FirstBattleEquipment != null && victim.BattleEquipment != null)
			{
				return true;
			}
			Equipment equipment = victim.BattleEquipment?.Clone(cloneWithoutWeapons: true) ?? new Equipment();
			Equipment equipment2 = (characterObject?.FirstBattleEquipment ?? executer.BattleEquipment)?.Clone(cloneWithoutWeapons: true) ?? new Equipment();
			EquipmentIndex[] array = new EquipmentIndex[5]
			{
				EquipmentIndex.WeaponItemBeginSlot,
				EquipmentIndex.Weapon1,
				EquipmentIndex.Weapon2,
				EquipmentIndex.Weapon3,
				EquipmentIndex.ExtraWeaponSlot
			};
			foreach (EquipmentIndex equipmentIndex in array)
			{
				equipment.AddEquipmentToSlotWithoutAgent(equipmentIndex, default);
				equipment2.AddEquipmentToSlotWithoutAgent(equipmentIndex, default);
			}
			equipment.AddEquipmentToSlotWithoutAgent(EquipmentIndex.NumAllWeaponSlots, default);
			ItemObject itemObject = Items.All.FirstOrDefault((ItemObject itemObject2) => itemObject2.StringId == "execution_axe");
			if (itemObject != null)
			{
				equipment2.AddEquipmentToSlotWithoutAgent(EquipmentIndex.WeaponItemBeginSlot, new EquipmentElement(itemObject));
			}
			__result = new SceneNotificationData.SceneNotificationCharacter[2]
			{
				CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(victim, equipment),
				CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(executer, equipment2)
			};
			return false;
		}
	}
}
