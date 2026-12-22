using System;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
namespace SCSiegeDefence {
 internal static class QuestMarketRepair {
  static System.Reflection.FieldInfo Price,Index;
  static int MarketPrice(){
   long total=0,count=0;
   foreach(var s in Settlement.All){
    if(!s.IsTown)continue;
    for(int i=0;i<s.ItemRoster.Count;i++){
     var e=s.ItemRoster[i];var item=e.EquipmentElement.Item;
     if(item?.WeaponComponent?.PrimaryWeapon==null||item.WeaponComponent.PrimaryWeapon.WeaponClass!=WeaponClass.Crossbow||e.Amount<=0)continue;
     int value=e.EquipmentElement.ItemValue;if(value<=0)continue;
     total+=(long)value*e.Amount;count+=e.Amount;
    }
   }
   return count>0?(int)Math.Max(1,Math.Min(int.MaxValue,total/count)):0;
  }
  internal static void Install(){ InstallPrerequisites();
   var h=new Harmony("sc.v16.quest.market");
   System.Reflection.FieldInfo list=null; WeaponClass original=WeaponClass.OneHandedAxe;
   try{
    var behavior=AccessTools.TypeByName("TaleWorlds.CampaignSystem.Issues.GangLeaderNeedsWeaponsIssueQuestBehavior");
    var issue=AccessTools.Inner(behavior,"GangLeaderNeedsWeaponsIssue");
    list=AccessTools.Field(behavior,"_canBeRequestedWeaponClassList");
    var classes=(WeaponClass[])list.GetValue(null);
    if(classes.Length!=1)throw new InvalidOperationException("Unexpected weapon class layout");
    original=classes[0];
    Price=AccessTools.Field(issue,"_averagePriceForItem");Index=AccessTools.Field(issue,"_requiredWeaponClassIndex");
    h.Patch(AccessTools.Method(issue,"CalculateAveragePriceForWeaponClass"),prefix:new HarmonyMethod(typeof(QuestMarketRepair),nameof(Average)));
    h.Patch(AccessTools.PropertyGetter(issue,"RequestedWeaponAmount"),prefix:new HarmonyMethod(typeof(QuestMarketRepair),nameof(AmountPre)),postfix:new HarmonyMethod(typeof(QuestMarketRepair),nameof(AmountPost)));
    h.Patch(AccessTools.PropertyGetter(issue,"RequestedWeaponClass"),prefix:new HarmonyMethod(typeof(QuestMarketRepair),nameof(AmountPre)));
    h.Patch(AccessTools.Method(behavior,"ConditionsHold"),postfix:new HarmonyMethod(typeof(QuestMarketRepair),nameof(Conditions)));
    h.Patch(AccessTools.Method(behavior,"GetNeededClassTextObject"),prefix:new HarmonyMethod(typeof(QuestMarketRepair),nameof(Name)));
    classes[0]=WeaponClass.Crossbow;
    Hooks.Log("V16 gang weapons quest now requests market-stocked blasters.");
   }catch(Exception e){h.UnpatchAll(h.Id);if(list!=null&&list.GetValue(null) is WeaponClass[] a&&a.Length==1)a[0]=original;Hooks.Log("V16 quest hook reverted: "+e);}
  }
  static void InstallPrerequisites(){
   var h=new Harmony("sc.v16.quest.prerequisites");
   var names=new[]{"GangLeaderNeedsSpecialWeaponsIssueBehavior","HeadmanVillageNeedsDraughtAnimalsIssueBehavior","HeadmanNeedsToDeliverAHerdIssueBehavior","ArtisanCantSellProductsAtAFairPriceIssueBehavior","VillageNeedsCraftingMaterialsIssueBehavior","VillageNeedsToolsIssueBehavior","HeadmanNeedsGrainIssueBehavior"};
   foreach(var name in names)try{
    var t=AccessTools.TypeByName("TaleWorlds.CampaignSystem.Issues."+name);
    var m=t==null?null:AccessTools.Method(t,"ConditionsHold");
    if(m!=null)h.Patch(m,prefix:new HarmonyMethod(typeof(QuestMarketRepair),nameof(Prerequisite)));
   }catch(Exception e){Hooks.Log("Quest prerequisite unavailable "+name+": "+e);}
  }
  static bool Has(string id){
   var i=TaleWorlds.ObjectSystem.MBObjectManager.Instance.GetObject<ItemObject>(id);
   return i!=null&&i.Value>0;
  }
  static bool HasAll(params string[] ids){foreach(string id in ids)if(!Has(id))return false;return true;}
  public static bool Prerequisite(System.Reflection.MethodBase __originalMethod,ref bool __result){
   bool valid=true;
   switch(__originalMethod.DeclaringType.Name){
    case "GangLeaderNeedsSpecialWeaponsIssueBehavior":
     var t=CraftingTemplate.GetTemplateFromId("Dagger");valid=t!=null&&t.Pieces!=null&&t.Pieces.Count>0&&t.WeaponDescriptions!=null&&t.WeaponDescriptions.Length>0;break;
    case "HeadmanVillageNeedsDraughtAnimalsIssueBehavior": valid=HasAll("cow","mule","sumpter_horse","meat");break;
    case "HeadmanNeedsToDeliverAHerdIssueBehavior": valid=HasAll("sheep","cow","hog","grain");break;
    case "ArtisanCantSellProductsAtAFairPriceIssueBehavior": valid=HasAll("olives","clay","flax","grape","wool","hardwood","hides");break;
    case "VillageNeedsCraftingMaterialsIssueBehavior": valid=HasAll("ironIngot1","ironIngot2");break;
    case "VillageNeedsToolsIssueBehavior": valid=Has("tools");break;
    case "HeadmanNeedsGrainIssueBehavior": valid=Has("grain");break;
   }
   if(valid)return true;__result=false;return false;
  }
  public static bool Average(WeaponClass weaponClass,ref int __result){if(weaponClass!=WeaponClass.Crossbow)return true;__result=MarketPrice();return false;}
  public static void Conditions(ref bool __result){if(__result)__result=MarketPrice()>0;}
  public static void AmountPre(object __instance){if((int)Index.GetValue(__instance)!=0)Index.SetValue(__instance,0);if((int)Price.GetValue(__instance)<=0){int p=MarketPrice();Price.SetValue(__instance,p>0?p:1000);}}
  public static void AmountPost(ref int __result){__result=Math.Max(1,Math.Min(20,__result));}
  public static bool Name(WeaponClass requestedWeaponClass,ref TextObject __result){if(requestedWeaponClass!=WeaponClass.Crossbow)return true;__result=new TextObject("blasters");return false;}
 }
}