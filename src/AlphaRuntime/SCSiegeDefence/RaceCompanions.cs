using System;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.ViewModelCollection.FaceGenerator;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.ObjectSystem;
using TaleWorlds.Localization;
namespace SCSiegeDefence {
 internal static class RaceCompanions {
  static int B1=>TaleWorlds.Core.FaceGen.GetRaceOrDefault("b1_droid");
  static int B2=>TaleWorlds.Core.FaceGen.GetRaceOrDefault("b2_droid");
  static int Dka=>TaleWorlds.Core.FaceGen.GetRaceOrDefault("dka_droideka");
  static bool Droid(int race)=>race>0&&(race==B1||race==B2);
  static string Head(int race)=>race==B1?"b1_droid_head_factory_new":"swsc_b2_head_cover";
  static bool Named(CharacterObject t)=>t!=null&&t.StringId.StartsWith("sc_companion_",StringComparison.Ordinal);
  static bool Blocked(int race){
   if(race<0)return true;
   return race!=TaleWorlds.Core.FaceGen.GetRaceOrDefault("human")&&race!=B1&&race!=B2;
  }
  internal static void Install(){
   var h=new Harmony("sc.v16.race.companions");
   Patch(h,AccessTools.Method(typeof(FaceGenVM),"Refresh",new[]{typeof(bool)}),null,nameof(FilterRace));
   Patch(h,AccessTools.Method(typeof(FaceGenVM),"OnSelectRace"),nameof(GuardRace),null);
   Patch(h,AccessTools.Method(typeof(AgentVisuals),"Create",new[]{typeof(AgentVisualsData),typeof(string),typeof(bool),typeof(bool),typeof(bool)}),nameof(PreviewHead),null);
   Patch(h,AccessTools.Method(typeof(BodyGenerator),"SaveCurrentCharacter"),null,nameof(SaveHead));
   Patch(h,AccessTools.Method(typeof(CompanionsCampaignBehavior),"GetCompanionTemplateToSpawn"),null,nameof(Unique));
   Patch(h,AccessTools.Method(typeof(HeroCreator),"CreateSpecialHero"),null,nameof(NameHero));
  }
  static void Patch(Harmony h,System.Reflection.MethodBase? target,string? prefix,string? postfix){
   try {
    if(target==null)return;
    h.Patch(target,prefix:prefix==null?null:new HarmonyMethod(typeof(RaceCompanions),prefix),postfix:postfix==null?null:new HarmonyMethod(typeof(RaceCompanions),postfix));
   } catch(Exception e){Hooks.Log("Race/companion hook failed: "+(prefix??postfix)+": "+e.Message);}
  }
  public static void FilterRace(FaceGenVM __instance,bool ____openedFromMultiplayer){
   if(____openedFromMultiplayer)return;
   var selector=__instance.RaceSelector;
   if(selector==null)return;
   for(int i=0;i<selector.ItemList.Count;i++){
    if(Blocked(i))selector.ItemList[i].CanBeSelected=false;
   }
  }
  public static bool GuardRace(SelectorVM<SelectorItemVM> s,int ____selectedRace,bool ____openedFromMultiplayer){
   if(____openedFromMultiplayer||!Blocked(s.SelectedIndex))return true;
   if(s.SelectedIndex!=____selectedRace){
    int safe=____selectedRace;
    if(safe<0||safe>=s.ItemList.Count||Blocked(safe))safe=Enumerable.Range(0,s.ItemList.Count).FirstOrDefault(i=>!Blocked(i)&&s.ItemList[i].CanBeSelected);
    s.SelectedIndex=safe;
   }
   return false;
  }
   static void SetHead(Equipment e,int race){
   if(e==null||!Droid(race))return;
   var current=e[EquipmentIndex.Head].Item;
   if(current!=null && (race==B1?(current.StringId.StartsWith("b1_droid_head_")||current.StringId.StartsWith("sc_b1_")&&current.StringId.Contains("_head")):current.StringId.StartsWith("swsc_b2_head_cover")))return;
   var item=MBObjectManager.Instance.GetObject<ItemObject>(Head(race));
   if(item!=null)e[EquipmentIndex.Head]=new EquipmentElement(item);
  }
  public static void PreviewHead(AgentVisualsData data,string name){
   if(name!="facegenvisual"||data==null||!Droid(data.RaceData))return;
   var e=data.EquipmentData?.Clone(false)??new Equipment();
   SetHead(e,data.RaceData); data.Equipment(e);
  }
  internal static void EnsurePlayerHead(){
   var hero=Hero.MainHero; if(hero==null||!Droid(hero.CharacterObject.Race))return;
   SetHead(hero.BattleEquipment,hero.CharacterObject.Race);SetHead(hero.CivilianEquipment,hero.CharacterObject.Race);
  }
  public static void SaveHead(BodyGenerator __instance){
   if(Campaign.Current!=null&&Hero.MainHero!=null&&__instance.Character==Hero.MainHero.CharacterObject) EnsurePlayerHead();
  }
  public static void Unique(ref CharacterObject __result){
   if(!Named(__result)||Campaign.Current==null)return;
   var template=__result;
   if(Hero.AllAliveHeroes.Any(x=>x.Template==template)||Hero.DeadOrDisabledHeroes.Any(x=>x.Template==template)) __result=null!;
  }
  public static void NameHero(CharacterObject template,Hero __result){
   if(Named(template)&&__result!=null){var name=new TextObject(template.Name.ToString());__result.SetName(name,name); if(template.FirstBattleEquipment!=null&&!template.FirstBattleEquipment.IsEmpty()) __result.BattleEquipment.FillFrom(template.FirstBattleEquipment,false); if(template.FirstCivilianEquipment!=null&&!template.FirstCivilianEquipment.IsEmpty()) __result.CivilianEquipment.FillFrom(template.FirstCivilianEquipment,false); foreach(var skill in TaleWorlds.CampaignSystem.Extensions.Skills.All){int v=template.GetSkillValue(skill);if(v>__result.GetSkillValue(skill)) __result.SetSkillValue(skill,v);}}
  }
 }
 internal sealed class DroidCreationFinal : CampaignBehaviorBase {
   public override void RegisterEvents(){CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener(this,OnCreation);}
   public override void SyncData(IDataStore store){}
   void OnCreation(int stage){if(stage>=0)RaceCompanions.EnsurePlayerHead();}
 }
}



