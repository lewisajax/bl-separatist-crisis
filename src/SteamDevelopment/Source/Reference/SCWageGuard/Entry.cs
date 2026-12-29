using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCWageGuard {
 public sealed class Entry : MBSubModuleBase {
  protected override void OnSubModuleLoad() {
   base.OnSubModuleLoad();
   try {
    var target=AccessTools.Method(typeof(DefaultPartyWageModel),nameof(DefaultPartyWageModel.GetTotalWage), new[]{typeof(MobileParty),typeof(TroopRoster),typeof(bool)});
    if(target==null)throw new MissingMethodException("DefaultPartyWageModel.GetTotalWage");
    new Harmony("sc.wage.culture.nullguard").Patch(target,transpiler:new HarmonyMethod(typeof(Entry),nameof(GuardCulture)));
    Debug.Print("[SC Wage Guard] Installed exact null-culture check for party wages");
   } catch(Exception ex) {
    Debug.Print("[SC Wage Guard] Could not install: "+ex);
   }
  }
  public static IEnumerable<CodeInstruction> GuardCulture(IEnumerable<CodeInstruction> instructions) {
    var original=instructions.ToList();
    var getCulture=typeof(CharacterObject).GetProperty(nameof(CharacterObject.Culture),BindingFlags.Public|BindingFlags.Instance|BindingFlags.DeclaredOnly).GetGetMethod();
    var getBandit=typeof(BasicCultureObject).GetProperty(nameof(BasicCultureObject.IsBandit),BindingFlags.Public|BindingFlags.Instance|BindingFlags.DeclaredOnly).GetGetMethod();
    var matches=Enumerable.Range(0,Math.Max(0,original.Count-1)).Where(i=>
       original[i].Calls(getCulture) && original[i+1].Calls(getBandit)).ToArray();
    if(matches.Length!=1)throw new InvalidOperationException("Expected exactly one CharacterObject.Culture.IsBandit call; found "+matches.Length);
    int k=matches[0];
    // Original evaluation stack: character -> culture -> bool.
    // New stack: character, mobileParty -> bool. All native wage math otherwise unchanged.
    original[k].opcode=OpCodes.Ldarg_1;original[k].operand=null;
    original[k+1].opcode=OpCodes.Call;original[k+1].operand=AccessTools.Method(typeof(Entry),nameof(IsBanditForWage));
    return original;
  }
  private static readonly HashSet<string> Warned=new HashSet<string>(StringComparer.Ordinal);
  public static bool IsBanditForWage(CharacterObject character,MobileParty party) {
    var culture=character.Culture;
    if(culture!=null)return culture.IsBandit;
    // Wages have already been added before this branch. Preserve normal wages,
    // skip only the culture-dependent bandit discount for unresolved data.
    string id=character.StringId??"<unidentified troop>";
    lock(Warned) {
     if(Warned.Count<128 && Warned.Add(id))
      Debug.Print("[SC Wage Guard] Missing culture on troop "+id+" in party "+(party?.StringId??"<unknown>")+"; normal wages retained, bandit discount skipped");
    }
    return false;
  }
 }
}