using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.FieldMaps {
 public sealed class Entry : MBSubModuleBase {
  private static readonly string[] pool = { "Alderaan_battlemap_04", "Alderaan_battlemap_05", "Alderaan_battlemap_06", "geonosis_battlemap_01a", "geonosis_battlemap_11a", "Scarif_battlemap_01", "Scarif_battlemap_02", "Scarif_battlemap_03" };
  private static readonly Random rng = new Random();
  private static int left;
  private static object? last;
  private static string? chosen;
  protected override void OnSubModuleLoad() {
   base.OnSubModuleLoad();
   try { Install(); } catch(Exception ex) { TaleWorlds.Library.Debug.Print("[SC FieldMaps] Vanilla fallback "+ex.Message); }
  }
  public static void Install() {
   new Harmony("sc.fieldmaps.village").Patch(AccessTools.Method(typeof(CampaignMission),"OpenBattleMission",new[]{typeof(string),typeof(bool),typeof(string)}),prefix:new HarmonyMethod(typeof(Entry),"Raid"));
   new Harmony("sc.fieldmaps.rotation").Patch(AccessTools.Method(typeof(DefaultSceneModel),"GetBattleSceneForMapPatch"),postfix:new HarmonyMethod(typeof(Entry),"After"));
  }
  private static void Raid(ref string __0,string __2) {
   if(__2!="land_raid")return;
   if(__0=="sc_village_desert_01")__0="sc_battle_desert_village_01";
   else if(__0=="sc_village_swamp_01")__0="sc_battle_swamp_village_01";
  }
  public static string Pick(object battle) {
   if(ReferenceEquals(last,battle)&&chosen!=null)return chosen;
   if(left==0) {
    left=pool.Length;
    for(int i=left-1;i>0;i--) {int j=rng.Next(i+1);string t=pool[j];pool[j]=pool[i];pool[i]=t;}
    if(pool[left-1]==chosen){pool[left-1]=pool[0];pool[0]=chosen!;}
   }
   last=battle;
   return chosen=pool[--left];
  }
  private static void After(bool __1,ref string __result) {
   if(__1||string.IsNullOrEmpty(__result)||!__result.StartsWith("battle_terrain_",StringComparison.OrdinalIgnoreCase))return;
   try { var battle=MapEvent.PlayerMapEvent;if(battle!=null&&battle.IsFieldBattle)__result=Pick(battle); } catch(Exception ex){TaleWorlds.Library.Debug.Print("[SC FieldMaps] Fallback "+ex.Message);}
  }
 }
}