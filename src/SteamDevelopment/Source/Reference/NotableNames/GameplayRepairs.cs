using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.CampaignSystem.Encyclopedia.Pages;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.Library; using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate;
namespace SCNotableNames {
 public static class GameplayRepairs {
  static readonly HashSet<string> Republic=new HashSet<string>{"republic","jedi","kamino","naboo","212_battalion","104_battalion","501_legion","327_star","21_nova","9_assault","91_recon"};
  static readonly HashSet<string> Separatist=new HashSet<string>{"separatist","geonosis","zygerria","nimbus"};
  static readonly HashSet<string> Others=new HashSet<string>{"new_mandalorians","neutral_systems","death_watch","hutt"};
  static bool installed,aimInstalled;
  static int Group(string s){return Republic.Contains(s)?1:Separatist.Contains(s)?2:Others.Contains(s)?3:0;}
  static bool SameFaction(string a,string b){int x=Group(a);return x==3?a==b:x!=0&&x==Group(b);}
  static void TryPatch(Harmony h,MethodBase target,string pre,string post,string transpile){
   try{
    if(target==null)throw new MissingMethodException(pre??post??transpile);
    h.Patch(target,pre==null?null:new HarmonyMethod(typeof(GameplayRepairs),pre),post==null?null:new HarmonyMethod(typeof(GameplayRepairs),post),transpile==null?null:new HarmonyMethod(typeof(GameplayRepairs),transpile));
    Debug.Print("[SC Gameplay] Installed "+target.DeclaringType.Name+"."+target.Name);
   }catch(Exception e){Debug.Print("[SC Gameplay] Patch skipped: "+e.Message);}
  }
  public static void Install(){
   if(installed)return;installed=true;
   var h=new Harmony("sc.gameplay.recruitment.balance"); TryPatch(h,AccessTools.Method(typeof(SettlementNameplateWidget),"SetNameplateRelationType"),null,null,nameof(HostileColor)); TryPatch(h,AccessTools.Method(typeof(SettlementNameplateWidget),"DetermineTargetAlphaValue"),null,nameof(HostileOpacity),null);
   TryPatch(h,AccessTools.Method(typeof(DefaultVolunteerModel),"GetBasicVolunteer"),null,nameof(BasicVolunteer),null);
   TryPatch(h,AccessTools.Method(typeof(DefaultVolunteerModel),"GetDailyVolunteerProductionProbability"),null,nameof(SlowVillageUpgrade),null);
   TryPatch(h,AccessTools.Method(typeof(RecruitmentCampaignBehavior),"UpdateVolunteersOfNotablesInSettlement"),null,nameof(AfterVolunteerUpdate),null);
   TryPatch(h,AccessTools.Method(typeof(DefaultEncyclopediaUnitPage),"GetCultureFilterItems"),null,nameof(CultureFilters),null);
   TryPatch(h,AccessTools.Method(typeof(DefaultPartySpeedCalculatingModel),"CalculateFinalSpeed"),null,null,nameof(NoNightPenalty));
   var bt=AccessTools.TypeByName("SeparatistCrisis.BountyHunting.BountyTarget");
   if(bt!=null)TryPatch(h,AccessTools.Constructor(bt,new[]{typeof(Hero),typeof(int),typeof(int),typeof(int),typeof(bool)}),null,nameof(NewBounty),null);
   var bh=AccessTools.TypeByName("SeparatistCrisis.BountyHunting.BountyHunterBehavior");
   if(bh!=null)TryPatch(h,AccessTools.Method(bh,"TurnInBounty"),nameof(TurnIn),null,null);
  }
  public static IEnumerable<CodeInstruction> HostileColor(IEnumerable<CodeInstruction> instructions) { foreach(var c in instructions) { if(c.opcode==OpCodes.Ldstr && (string)c.operand=="#870707FF") c.operand="#FF4949FF"; yield return c; } } public static void HostileOpacity(SettlementNameplateWidget __instance,ref float __result) { if(__instance.RelationType==2 && __instance.IsInsideWindow && __instance.IsVisibleOnMap && __result>0f) __result=Math.Max(__result,0.85f); } public static void InstallAim(){
   if(aimInstalled)return;
   var t=AccessTools.TypeByName("SandBox.GameComponents.SandboxAgentStatCalculateModel");
   if(t==null)return;
   aimInstalled=true;
   TryPatch(new Harmony("sc.gameplay.blaster.aim"),AccessTools.Method(t,"UpdateAgentStats",new[]{typeof(Agent),typeof(AgentDrivenProperties)}),null,nameof(Aim),null);
  }
  public static void Aim(Agent agent,AgentDrivenProperties agentDrivenProperties){
   if(agent==null||agentDrivenProperties==null||!agent.IsHuman||!agent.IsMainAgent||GameNetwork.IsMultiplayer)return;
   var w=agent.WieldedWeapon;var item=w.Item;var use=w.CurrentUsageItem;
   if(item==null||use==null||use.WeaponClass!=WeaponClass.Crossbow)return;
   var ammo=w.AmmoWeapon.Item;string id=item.StringId;
   if(!(id.StartsWith("swsc_",StringComparison.Ordinal)||id.StartsWith("dc_",StringComparison.Ordinal)||id.StartsWith("e_5",StringComparison.Ordinal)|| (ammo!=null&&ammo.StringId.StartsWith("blaster_bolt_",StringComparison.Ordinal))))return;
   if(agentDrivenProperties.WeaponBestAccuracyWaitTime>0.25f)agentDrivenProperties.WeaponBestAccuracyWaitTime=0.25f;
  }
  internal static CharacterObject Base(Hero h){
   var s=h?.CurrentSettlement;var culture=s?.Culture;var owner=s?.MapFaction?.Culture;if(FactionRules.Group(owner)!=0 && FactionRules.Group(owner)!=FactionRules.Group(culture))culture=owner;
   if(culture==null||Group(culture.StringId)==0)return null;
   bool elite=h.IsRuralNotable&&s.IsVillage&&s.Village?.Bound?.IsCastle==true;
   return elite?culture.EliteBasicTroop:culture.BasicTroop;
  }
  public static void BasicVolunteer(Hero sellerHero,ref CharacterObject __result){
   var b=Base(sellerHero);if(b!=null)__result=b;
  }
  // Only existing village volunteers roll slower; empty recruitment slots replenish at normal speed.
  public static void SlowVillageUpgrade(Hero hero,int index,Settlement settlement,ref float __result){
   if(settlement?.IsVillage==true&&hero?.VolunteerTypes!=null&&index>=0&&index<hero.VolunteerTypes.Length&&hero.VolunteerTypes[index]!=null)
    __result*=0.35f;
  }
  internal static void ResetVillageStock(Settlement s,bool fresh){
   if(s?.IsVillage!=true)return;
   foreach(var h in s.Notables){
    if(h==null||!h.IsAlive||!h.CanHaveRecruits||h.VolunteerTypes==null)continue;
    var b=Base(h);
    if(b==null)continue;
    // Castle villages can keep their noble root only if it is low-tier.
    if(b.Tier>2)b=b.Culture?.BasicTroop;
    if(b==null||b.Tier>2)continue;
    for(int i=0;i<h.VolunteerTypes.Length;i++){
     var t=h.VolunteerTypes[i];
     if(t!=null&&!(FactionRules.IsForce(t)&&FactionRules.Allowed(b.Culture,t))&&(fresh||t.Tier>2))h.VolunteerTypes[i]=b;
    }
   }
  }
  public static void AfterVolunteerUpdate(Settlement settlement){Normalize(settlement);}
  public static void Normalize(Settlement s){
   if(s==null||(!s.IsTown&&!s.IsVillage)||s.Culture==null||Group(s.Culture.StringId)==0)return;
   foreach(var h in s.Notables){
    if(h==null||!h.IsAlive||!h.CanHaveRecruits)continue;
    var b=Base(h);if(b==null||h.VolunteerTypes==null)continue;
    for(int i=0;i<h.VolunteerTypes.Length;i++){
     var t=h.VolunteerTypes[i];if(t==null)continue;
     int cap=FactionRules.IsForce(t)?3:(i<4?2:3);
     if(t.Tier>cap || (t.Culture==null||!(FactionRules.Group(b.Culture)!=0?FactionRules.Allowed(b.Culture,t):SameFaction(t.Culture.StringId,b.Culture.StringId))))h.VolunteerTypes[i]=b;
    }
   }
  }
  public static void CultureFilters(ref List<EncyclopediaFilterItem> __result){
   if(__result==null||Campaign.Current==null)return;
   foreach(var c in Game.Current.ObjectManager.GetObjectTypeList<CultureObject>()){
    if(c.StringId!="republic"&&c.StringId!="separatist")continue;
    for(int i=0;i<__result.Count;i++){
     var old=__result[i];if(old.Name.ToString()!=c.Name.ToString())continue;
     var set=c.StringId=="republic"?Republic:Separatist;
     var replacement=new EncyclopediaFilterItem(old.Name,o=>old.Predicate(o)||(o is CharacterObject ch&&ch.Culture!=null&&set.Contains(ch.Culture.StringId)));replacement.IsActive=old.IsActive;__result[i]=replacement;
    }
   }
  }
  public static IEnumerable<CodeInstruction> NoNightPenalty(IEnumerable<CodeInstruction> instructions){
   var code=instructions.ToList();int index=-1,count=0;
   for(int i=0;i+1<code.Count;i++)if(code[i].opcode==OpCodes.Ldc_R4&&code[i].operand is float f&&f==-0.25f&&code[i+1].opcode==OpCodes.Ldsfld&&code[i+1].operand is FieldInfo fi&&fi.Name=="_night"){index=i;count++;}
   if(count==1){code[index].operand=0f;Debug.Print("[SC Gameplay] Night penalty removed; night/day perks retained.");}
   else Debug.Print("[SC Gameplay] Night speed IL unexpected; left unchanged.");
   return code;
  }
  static void AdjustBounty(object b){
   if(b==null||Campaign.Current==null||Hero.MainHero==null)return;
   try{
    var t=b.GetType();if((bool)AccessTools.Field(t,"IsPlayerBounty").GetValue(b))return;
    var hero=AccessTools.Field(t,"TargetHero").GetValue(b) as Hero;if(hero?.CharacterObject==null)return;
    var field=AccessTools.Field(t,"BountyValue");int old=(int)field.GetValue(b);
    int ransom=Campaign.Current.Models.RansomValueCalculationModel.PrisonerRansomValue(hero.CharacterObject,Hero.MainHero);
    int min=(int)Math.Min(int.MaxValue,Math.Ceiling(ransom*1.25)+100);
    if(min>old)field.SetValue(b,min);
   }catch(Exception e){Debug.Print("[SC Gameplay] Bounty floor skipped: "+e.Message);}
  }
  public static void NewBounty(object __instance){AdjustBounty(__instance);}
  public static void TurnIn(object bounty){AdjustBounty(bounty);}
 }
}



