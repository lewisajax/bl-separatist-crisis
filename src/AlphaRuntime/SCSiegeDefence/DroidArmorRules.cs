using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.ViewModelCollection.Inventory;
using TaleWorlds.Localization;
namespace SCSiegeDefence {
 internal static class DroidArmorRules {
  private static int Family(CharacterObject? c){
   if(c==null)return 0;
   int r=c.Race;
   if(r<=0)return 0;
   if(r==TaleWorlds.Core.FaceGen.GetRaceOrDefault("b1_droid"))return 1;
   if(r==TaleWorlds.Core.FaceGen.GetRaceOrDefault("b2_droid"))return 2;
   if(r==TaleWorlds.Core.FaceGen.GetRaceOrDefault("dka_droideka"))return 3;
   if(r==TaleWorlds.Core.FaceGen.GetRaceOrDefault("mg_droid"))return 4;
   if(r==TaleWorlds.Core.FaceGen.GetRaceOrDefault("bx_droid"))return 5;
   return 0;
  }
  internal static bool Permitted(CharacterObject c,ItemObject item){
   if(item==null)return true;
   int f=Family(c); string id=item.StringId;
   if(id=="sc_b2_wrist_rocket_launcher"||id=="sc_b2_rocket_charge")return f==2;
   if(f==4)return id=="sw_mg_head"||id=="sw_mg_plating"||id=="sw_mgstaff";
   if(f==5)return id=="sw_bx_head"||id=="sw_bx_plating"||id=="swsc_gingy_e_5c_rifle"||id=="blaster_bolt_medium_red"||id=="bx_droid_vibrosword";
   if(id=="sw_mg_head"||id=="sw_mg_plating"||id=="sw_bx_head"||id=="sw_bx_plating")return false;
   if(item.ArmorComponent==null)return true;
   switch(f){
    case 1:return id.StartsWith("b1_droid_",StringComparison.Ordinal)||id.StartsWith("sc_b1_",StringComparison.Ordinal);
    case 2:return id.StartsWith("swsc_b2_head_cover",StringComparison.Ordinal)||id.StartsWith("swsc_b2_heavy_plating",StringComparison.Ordinal);
    case 3:return id.StartsWith("dka_frame",StringComparison.Ordinal)||id.StartsWith("dka_head_cover",StringComparison.Ordinal);
    default:return !(id.StartsWith("b1_droid_")||id.StartsWith("sc_b1_")||id.StartsWith("swsc_b2_head_cover")||id.StartsWith("swsc_b2_heavy_plating")||id.StartsWith("dka_frame")||id.StartsWith("dka_head_cover"));
   }
  }
  static void Notify(CharacterObject c){int f=Family(c);if(f==0){MBInformationManager.AddQuickInformation(new TextObject("Droid equipment requires a compatible droid chassis."));return;}var name=f==1?"B1":f==2?"B2":f==3?"Droideka":f==4?"MagnaGuard":"BX Commando"; MBInformationManager.AddQuickInformation(new TextObject(name+" units can only equip compatible droid equipment."));}
  public static bool CanEquip(SPItemVM itemVM,CharacterObject ____currentCharacter,ref bool __result){
   if(itemVM==null||Permitted(____currentCharacter,itemVM.ItemRosterElement.EquipmentElement.Item))return true;
   Notify(____currentCharacter);__result=false;return false;
  }
  public static bool Transfer(ref TransferCommand transferCommand,ref List<TransferCommandResult> __result){
   if(!InventoryLogic.IsEquipmentSide(transferCommand.ToSide)||Permitted(transferCommand.Character,transferCommand.ElementToTransfer.EquipmentElement.Item))return true;
   Notify(transferCommand.Character);__result=new List<TransferCommandResult>();return false;
  }
  public static bool Accessory(object __instance,EquipmentElement next){
   if(next.IsEmpty)return true;
   var c=AccessTools.Property(__instance.GetType(),"Character")?.GetValue(__instance) as CharacterObject;
   if(Family(c)==0)return true;
   Notify(c!);return false;
  }
  public static void Jedi(CharacterObject c,ref bool __result){
   if(c?.HeroObject?.Template?.StringId=="sc_companion_jedi_01"||c?.StringId=="sc_companion_jedi_01")__result=true;
  }
  internal static void Install(){
   var h=new Harmony("sc.v16.droid.armor");
   try{
    h.Patch(AccessTools.Method(typeof(SPInventoryVM),"IsItemEquipmentPossible",new[]{typeof(SPItemVM)}),prefix:new HarmonyMethod(typeof(DroidArmorRules),nameof(CanEquip)));
    h.Patch(AccessTools.Method(typeof(InventoryLogic),"TransferItem",new[]{typeof(TransferCommand).MakeByRefType()}),prefix:new HarmonyMethod(typeof(DroidArmorRules),nameof(Transfer)));
    Hooks.Log("Droid armor restrictions installed: UI and inventory transfer");
   } catch(Exception e){h.UnpatchAll(h.Id);Hooks.Log("Droid armor restrictions rolled back: "+e);}
   try {
    var t=AccessTools.TypeByName("SWTC.Sound.AccessoryVM");var m=t==null?null:AccessTools.Method(t,"Apply",new[]{typeof(EquipmentElement)});
    if(m!=null){h.Patch(m,prefix:new HarmonyMethod(typeof(DroidArmorRules),nameof(Accessory)));Hooks.Log("Droid accessory restriction installed");}
    else Hooks.Log("Droid accessory restriction unavailable");
   }catch(Exception e){Hooks.Log("Droid accessory restriction error: "+e);}
   try {
    var t=AccessTools.TypeByName("SeparatistCrisis.ForceTroops.Recruitment");var m=t==null?null:AccessTools.Method(t,"Force",new[]{typeof(CharacterObject)});
    if(m!=null){h.Patch(m,postfix:new HarmonyMethod(typeof(DroidArmorRules),nameof(Jedi)));Hooks.Log("Named Jedi companion Force AI recognition installed");}
    else Hooks.Log("Named Jedi companion Force AI recognition unavailable");
   }catch(Exception e){Hooks.Log("Named Jedi companion Force AI recognition error: "+e);}
  }
 }
}

