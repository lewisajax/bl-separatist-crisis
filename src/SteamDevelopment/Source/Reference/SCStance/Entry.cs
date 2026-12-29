using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;
using TaleWorlds.CampaignSystem.CharacterCreationContent;
namespace SCStance {
 public sealed class Entry : MBSubModuleBase {
  private const string Id = "separatistcrisis.creationstance";
  protected override void OnSubModuleLoad() {
   base.OnSubModuleLoad();
   try {
    var menuHook = AccessTools.DeclaredMethod(typeof(TaleWorlds.MountAndBlade.Module), "AddInitialStateOption", new[] { typeof(InitialStateOption) });
    if(menuHook != null) new Harmony("separatistcrisis.hidebarcdiagnostic").Patch(menuHook, prefix: new HarmonyMethod(typeof(Entry), nameof(FilterMenu)));
   } catch(Exception) { }
   var h = new Harmony(Id);
   try {
    var callback = new HarmonyMethod(typeof(Entry), nameof(Apply));
    var modify = AccessTools.DeclaredMethod(typeof(CharacterCreationManager), "ModifyMenuCharacters");
    var select = AccessTools.DeclaredMethod(typeof(CharacterCreationManager), "OnNarrativeMenuOptionSelected");
    if(modify == null || select == null) throw new MissingMethodException("Character creation hooks");
    h.Patch(modify, postfix: callback);
    h.Patch(select, postfix: callback);
   } catch(Exception) { h.UnpatchAll(Id); }
  }
  public static bool FilterMenu(InitialStateOption initialStateOption) => initialStateOption == null || initialStateOption.Id != "sc_check_barc";
  public static void Apply(CharacterCreationManager __instance) {
   var menu = __instance.CurrentMenu;
   if(menu == null) return;
   foreach(var c in menu.Characters) {
    if(c == null || !c.IsHuman) continue;
    switch(c.StringId) {
     case "player_childhood_character":
     case "player_education_character":
     case "player_youth_character":
     case "player_adulthood_character":
     case "player_age_selection_character":
     case "mother_character":
     case "father_character":
      c.SetAnimationId("act_childhood_schooled");
      break;
    }
   }
  }
 }
}