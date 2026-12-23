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
   Patch(h,AccessTools.Method(typeof(AgentVisuals),"Refresh",new[]{typeof(bool),typeof(AgentVisualsData),typeof(bool)}),nameof(PreviewRefresh),null);
   Patch(h,AccessTools.Method(typeof(Mission),"SpawnAgent",new[]{typeof(AgentBuildData),typeof(bool),typeof(Equipment),typeof(ItemObject)}),nameof(SpawnDroidHero),null);
   Patch(h,AccessTools.Method(typeof(TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages.EncyclopediaHeroPageVM),"Refresh"),nameof(EncyclopediaTrace),null);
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
  static void SetArmor(Equipment e,int race,EquipmentIndex slot,string? fallback){
   var item=e[slot].Item;
   if(item!=null){
    var id=item.StringId;
    bool valid=race==B1?(id.StartsWith("b1_droid_",StringComparison.Ordinal)||id.StartsWith("sc_b1_",StringComparison.Ordinal)):id.StartsWith("swsc_b2_heavy_plating",StringComparison.Ordinal);
    if(valid)return;
   }
   if(fallback==null){e[slot]=default;return;}
   var replacement=MBObjectManager.Instance.GetObject<ItemObject>(fallback);
   if(replacement!=null)e[slot]=new EquipmentElement(replacement);
  }
  static void RepairVisualEquipment(Equipment e,int race){
   SetHead(e,race);
   SetArmor(e,race,EquipmentIndex.Body,race==B1?"b1_droid_body_factory_new":"swsc_b2_heavy_plating");
   SetArmor(e,race,EquipmentIndex.Leg,race==B1?"b1_droid_feet_factory_new":null);
   SetArmor(e,race,EquipmentIndex.Gloves,race==B1?"b1_droid_hands_factory_new":null);
   SetArmor(e,race,EquipmentIndex.Cape,null);
  }
  public static void PreviewHead(AgentVisualsData data,string name){
   if(data==null||!Droid(data.RaceData))return;
   try{
    var e=data.EquipmentData?.Clone(false)??new Equipment();
    RepairVisualEquipment(e,data.RaceData); data.Equipment(e);
   }catch(Exception ex){Hooks.Log("Droid visual equipment repair: "+ex.Message);}
  }
  public static void PreviewRefresh(AgentVisualsData data){PreviewHead(data,"refresh");}
  public static void EncyclopediaTrace(Hero ____hero){if(____hero!=null)Hooks.Log("Encyclopedia hero refresh: "+____hero.StringId+" race="+____hero.CharacterObject.Race);}
  public static void SpawnDroidHero(AgentBuildData agentBuildData,ref Equipment agentSpawnEquipment){
   var c=agentBuildData?.AgentCharacter;
   if(c==null||!c.IsHero||!Droid(c.Race)||agentBuildData!.AgentOverridenSpawnMissionEquipment!=null)return;
   try{
    var e=(agentSpawnEquipment??agentBuildData.AgentOverridenSpawnEquipment??(agentBuildData.AgentCivilianEquipment?c.FirstCivilianEquipment:c.FirstBattleEquipment))?.Clone(false);
    if(e==null)return;RepairVisualEquipment(e,c.Race);
    if(agentSpawnEquipment!=null)agentSpawnEquipment=e;else agentBuildData.Equipment(e);
   }catch(Exception e){Hooks.Log("Droid hero mission outfit: "+e.Message);}
  }
  static readonly EquipmentIndex[] DroidSlots={EquipmentIndex.Head,EquipmentIndex.Body,EquipmentIndex.Leg,EquipmentIndex.Gloves,EquipmentIndex.Cape};
  static void RepairOwnedOutfit(Hero hero,string field,Equipment defaultOutfit,bool returnItems){
   var prop=AccessTools.Property(typeof(Hero),field);
   if(prop==null||prop.GetSetMethod(true)==null){Hooks.Log("Droid outfit property not found: "+field);return;}
   var owned=prop.GetValue(hero) as Equipment;
   var e=(owned??defaultOutfit)?.Clone(false);
   if(e==null)return;
   RepairVisualEquipment(e,hero.CharacterObject.Race);
   if(owned!=null){
    if(returnItems){
     var roster=TaleWorlds.CampaignSystem.Party.MobileParty.MainParty?.ItemRoster;
     if(roster==null)return;
     foreach(var slot in DroidSlots){
      var before=owned[slot];
      if(!before.IsEmpty&&before.Item!=e[slot].Item)roster.AddToCounts(before,1);
     }
    }
    bool changed=DroidSlots.Any(slot=>owned[slot].Item!=e[slot].Item);
    if(!changed)return;
   }
   prop.SetValue(hero,e);
  }
  internal static void EnsurePlayerHead(bool returnItems=false){
   var hero=Hero.MainHero; if(hero==null||!Droid(hero.CharacterObject.Race))return;
   // Hero.StealthEquipment can return a shared campaign-wide default. Never mutate it.
   try{
    RepairOwnedOutfit(hero,"_battleEquipment",hero.BattleEquipment,returnItems);
    RepairOwnedOutfit(hero,"_civilianEquipment",hero.CivilianEquipment,returnItems);
    RepairOwnedOutfit(hero,"_stealthEquipment",hero.StealthEquipment,returnItems);
   }catch(Exception ex){Hooks.Log("Droid outfit migration failed: "+ex);}
  }
  public static void SaveHead(BodyGenerator __instance){
   if(Campaign.Current!=null&&Hero.MainHero!=null&&__instance.Character==Hero.MainHero.CharacterObject) EnsurePlayerHead();
  }
  public static void Unique(ref CharacterObject __result){
   if(!Named(__result)||Campaign.Current==null)return;
   var template=__result;
   if(Hero.AllAliveHeroes.Any(x=>x.Template==template)||Hero.DeadOrDisabledHeroes.Any(x=>x.Template==template)) __result=null!;
  }
  static bool IsLocalWanderer(CharacterObject t)=>t!=null&&t.StringId.StartsWith("sc_local_spc_wanderer_",StringComparison.Ordinal);
  internal static bool FixedCompanionName(CharacterObject t)=>t!=null&&(Named(t)||IsLocalWanderer(t)||t.StringId.StartsWith("republic_spc_wanderer_",StringComparison.Ordinal));
  internal static void ApplyCompanionName(Hero hero,CharacterObject template){
   if(!FixedCompanionName(template)||hero.Name.ToString()==template.Name.ToString())return;
   var name=new TextObject(template.Name.ToString());hero.SetName(name,name);
  }
  internal static void MigrateCompanionNames(){
   foreach(var hero in Hero.AllAliveHeroes.Where(h=>h.Template!=null&&FixedCompanionName(h.Template)&&(h.IsWanderer||h.CompanionOf!=null)).ToList()){
    var current=hero.Name.ToString();
    // Keep custom names on recruited companions unless they are legacy generic names.
    bool legacy=current.IndexOf("Specialist",StringComparison.OrdinalIgnoreCase)>=0||current.Contains("{FIRSTNAME}");
    if(hero.Template.StringId.StartsWith("republic_spc_wanderer_",StringComparison.Ordinal)){
     var titles=new[]{" the Scholar"," the Bull"," the Silent"," the Boar"," the Robber"," the Butcher"," of the Hills"," the Wanderer"," the Exile"," the Black"," the Surgeon"," the Dispossessed"};
     legacy|=titles.Any(t=>current.EndsWith(t,StringComparison.OrdinalIgnoreCase));
    }
    if(hero.CompanionOf==null||legacy)ApplyCompanionName(hero,hero.Template);
   }
  }
  public static void NameHero(CharacterObject template,Hero __result){
   if(__result!=null&&FixedCompanionName(template)) ApplyCompanionName(__result,template); if(__result!=null&&(Named(template)||IsLocalWanderer(template))){ if(template.FirstBattleEquipment!=null&&!template.FirstBattleEquipment.IsEmpty()) __result.BattleEquipment.FillFrom(template.FirstBattleEquipment,false); if(template.FirstCivilianEquipment!=null&&!template.FirstCivilianEquipment.IsEmpty()) __result.CivilianEquipment.FillFrom(template.FirstCivilianEquipment,false); foreach(var skill in TaleWorlds.CampaignSystem.Extensions.Skills.All){int v=template.GetSkillValue(skill);if(v>__result.GetSkillValue(skill)) __result.SetSkillValue(skill,v);}}
  }
 }
 internal sealed class DroidCreationFinal : CampaignBehaviorBase {
   public override void RegisterEvents(){CampaignEvents.OnCharacterCreationIsOverEvent.AddNonSerializedListener(this,OnCreation);CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,OnSession);}
   public override void SyncData(IDataStore store){}
   void OnCreation(int stage){if(stage>=0)RaceCompanions.EnsurePlayerHead();}
   void OnSession(CampaignGameStarter starter){RaceCompanions.EnsurePlayerHead(true);}
 }
}



