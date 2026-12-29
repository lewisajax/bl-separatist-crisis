using System;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;

namespace SCRegionalClones {
 internal static class HeroExecutionFix {
  public static void Install() {
   ExecutionIntegrity.Install(); var h=new Harmony("sc.execution.scene.culture.fallback");
   h.Patch(AccessTools.Method(typeof(HeroExecutionSceneNotificationData),"GetSceneNotificationCharacters"),prefix:new HarmonyMethod(typeof(HeroExecutionFix),nameof(ReplaceMissingExecutioner)));
  }
  static bool ReplaceMissingExecutioner(HeroExecutionSceneNotificationData __instance, ref SceneNotificationData.SceneNotificationCharacter[] __result) {
   var executer=__instance.Executer; var victim=__instance.Victim;
   if(executer==null || victim==null) return true;
   var culture=executer.Culture;
   var executioner=culture?.Executioner;
   if(executioner?.FirstBattleEquipment!=null && victim.BattleEquipment!=null) return true;
   var victimEquipment=victim.BattleEquipment?.Clone(cloneWithoutWeapons:true) ?? new Equipment();
   var executerEquipment=(executioner?.FirstBattleEquipment ?? executer.BattleEquipment)?.Clone(cloneWithoutWeapons:true) ?? new Equipment();
   foreach(var slot in new[]{EquipmentIndex.WeaponItemBeginSlot,EquipmentIndex.Weapon1,EquipmentIndex.Weapon2,EquipmentIndex.Weapon3,EquipmentIndex.ExtraWeaponSlot}) {
    victimEquipment.AddEquipmentToSlotWithoutAgent(slot,default);
    executerEquipment.AddEquipmentToSlotWithoutAgent(slot,default);
   }
   victimEquipment.AddEquipmentToSlotWithoutAgent(EquipmentIndex.NumAllWeaponSlots,default);
   var axe=Items.All.FirstOrDefault(i=>i.StringId=="execution_axe");
   if(axe!=null) executerEquipment.AddEquipmentToSlotWithoutAgent(EquipmentIndex.WeaponItemBeginSlot,new EquipmentElement(axe));
   __result=new[]{
    CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(victim,victimEquipment),
    CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(executer,executerEquipment)
   };
   return false;
  }
 }
}
