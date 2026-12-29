using System.Linq;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.Core;

namespace SCRegionalClones;

internal static class HeroExecutionFix
{
	public static void Install()
	{
		ExecutionIntegrity.Install();
		new Harmony("sc.execution.scene.culture.fallback").Patch(AccessTools.Method(typeof(HeroExecutionSceneNotificationData), "GetSceneNotificationCharacters"), new HarmonyMethod(typeof(HeroExecutionFix), "ReplaceMissingExecutioner"));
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
