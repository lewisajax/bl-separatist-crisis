using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.ObjectSystem;
using TaleWorlds.Localization;
namespace SCSiegeDefence {
 internal static class FactionWanderers {
  static Settlement? destination;
  static string Family(CultureObject? c) {
   var id=c?.StringId??"";
   return id=="jedi"||id.EndsWith("_battalion",StringComparison.Ordinal)?"republic":id;
  }
  static bool Match(CharacterObject t,Settlement s)=>Family(t.Culture)==Family(s.Culture);
  internal static void Install(){
   var h=new Harmony("sc.v18.faction.wanderers");
   try{
    var t=typeof(CompanionsCampaignBehavior);
    h.Patch(AccessTools.PropertyGetter(t,"_desiredTotalCompanionCount"),postfix:new HarmonyMethod(typeof(FactionWanderers),nameof(Target)));
    h.Patch(AccessTools.Method(t,"CreateCompanionAndAddToSettlement"),prefix:new HarmonyMethod(typeof(FactionWanderers),nameof(Begin)),finalizer:new HarmonyMethod(typeof(FactionWanderers),nameof(End)));
    h.Patch(AccessTools.Method(t,"GetCompanionTemplateToSpawn"),prefix:new HarmonyMethod(typeof(FactionWanderers),nameof(Choose)));
    h.Patch(AccessTools.Method(t,"SwapCompanions"),prefix:new HarmonyMethod(typeof(FactionWanderers),nameof(NoRandomSwap)));
    Hooks.Log("Faction wanderer density and placement installed");
   }catch(Exception e){h.UnpatchAll(h.Id);Hooks.Log("Faction wanderer hooks reverted: "+e);}
  }
  public static void Target(ref float __result){__result=Town.AllTowns.Count;}
  public static void Begin(Settlement settlement){destination=settlement;}
  public static Exception? End(Exception? __exception){destination=null;return __exception;}
  public static bool NoRandomSwap()=>false;
  public static bool Choose(ref CharacterObject __result){
   if(destination==null)return true;
   var used=new HashSet<CharacterObject>(Hero.AllAliveHeroes.Where(h=>h.Template!=null).Select(h=>h.Template));
   foreach(var h in Hero.DeadOrDisabledHeroes)if(h.Template!=null)used.Add(h.Template);
   var options=MBObjectManager.Instance.GetObjectTypeList<CharacterObject>().Where(t=>t.IsTemplate&&t.Occupation==Occupation.Wanderer&&Match(t,destination)&&!used.Contains(t)).ToList();
   var named=options.Where(t=>t.StringId.StartsWith("sc_companion_",StringComparison.Ordinal)).ToList();
   if(named.Count>0)options=named;
   __result=options.Count>0?options[MBRandom.RandomInt(options.Count)]:null!;
   return false;
  }
  internal static void CorrectExisting(){
   foreach(var hero in Hero.AllAliveHeroes.Where(h=>h.IsWanderer&&h.CompanionOf==null&&h.PartyBelongedTo==null&&h.CurrentSettlement!=null).ToList()){
    if(hero.CurrentSettlement==Hero.MainHero.CurrentSettlement||hero.CurrentSettlement.SiegeEvent!=null)continue;
    if(hero.Template!=null&&hero.Template.StringId.StartsWith("sc_local_spc_wanderer_",StringComparison.Ordinal)&&hero.Name.ToString().Contains("Independent Specialist")){
     var n=new TextObject(hero.Template.Name.ToString());hero.SetName(n,n);
    }
    if(Family(hero.Culture)==Family(hero.CurrentSettlement.Culture))continue;
    var target=Town.AllTowns.Where(t=>Family(t.Culture)==Family(hero.Culture)&&t.Settlement.SiegeEvent==null&&t.Settlement!=Hero.MainHero.CurrentSettlement).OrderBy(t=>t.Settlement.HeroesWithoutParty.Count(h=>h.IsWanderer&&h.CompanionOf==null)).FirstOrDefault();
    if(target!=null){LeaveSettlementAction.ApplyForCharacterOnly(hero);EnterSettlementAction.ApplyForCharacterOnly(hero,target.Settlement);}
   }
  }
 }
 internal sealed class DroidMarketsAndWanderers : CampaignBehaviorBase {
  public override void RegisterEvents(){CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this,Session);CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this,Weekly);}
  public override void SyncData(IDataStore store){}
  void Session(CampaignGameStarter starter){
   try{RaceCompanions.MigrateCompanionNames();}catch(Exception e){Hooks.Log("Wanderer name migration: "+e);}
   Weekly();
   try{
    var behavior=Campaign.Current.GetCampaignBehavior<CompanionsCampaignBehavior>();
    var create=AccessTools.Method(typeof(CompanionsCampaignBehavior),"CreateCompanionAndAddToSettlement");
    if(behavior==null||create==null)return;
    var empty=Town.AllTowns.Where(t=>t.Settlement!=Hero.MainHero.CurrentSettlement&&t.Settlement.SiegeEvent==null&&!t.Settlement.HeroesWithoutParty.Any(h=>h.IsWanderer&&h.CompanionOf==null)).ToList();
    // A bounded catch-up pass for existing saves; normal native daily spawning continues afterward.
    foreach(var t in empty.Take(12))create.Invoke(behavior,new object[]{t.Settlement});
   }catch(Exception e){Hooks.Log("Wanderer catch-up: "+e);}
  }
  void Weekly(){
   try{FactionWanderers.CorrectExisting();}catch(Exception e){Hooks.Log("Wanderer placement: "+e);}
   try{
    var items=MBObjectManager.Instance.GetObjectTypeList<ItemObject>().Where(i=>i.Value>0&&(i.StringId.StartsWith("swsc_b2_head_cover")||i.StringId.StartsWith("swsc_b2_heavy_plating")||i.StringId=="sc_b2_wrist_rocket_launcher"||i.StringId=="sc_b2_rocket_charge"||i.StringId=="sw_mg_head"||i.StringId=="sw_mg_plating"||i.StringId=="sw_bx_head"||i.StringId=="sw_bx_plating"||i.StringId=="dka_frame"||i.StringId=="dka_head_cover")).ToList();
    var roles=new[]{"security","commander","marksman","heavy","enforcer","grapple","air","veteran"};
    foreach(var town in Town.AllTowns.Where(t=>t.Culture.StringId=="separatist"&&t.Settlement.SiegeEvent==null)){
     int index=(int)((uint)town.StringId.Aggregate(0,(a,c)=>unchecked(a*31+c))%(uint)roles.Length);
     var stock=items.Concat(MBObjectManager.Instance.GetObjectTypeList<ItemObject>().Where(i=>i.ArmorComponent!=null&&i.Value>0&&i.StringId.StartsWith("sc_b1_"+roles[index]+"_")&&!i.StringId.Contains("_sc_")));
     foreach(var i in stock){if(town.Settlement.ItemRoster.GetItemNumber(i)<1)town.Settlement.ItemRoster.AddToCounts(i,1);}
    }
   }catch(Exception e){Hooks.Log("Droid market stocking: "+e);}
  }
 }
}
