using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Localization;
using TaleWorlds.GauntletUI.BaseTypes;
using TD=TaleWorlds.TwoDimension;
namespace SCRegionalClones {
 internal static class SettlementProjects {
  sealed class Project { public string Name,Description,Icon; public Project(string n,string d,string i){Name=n;Description=d;Icon=i;} }
  static readonly Dictionary<string,Project> Projects=new Dictionary<string,Project>{
   {"fortifications",new Project("Deflector Perimeter","Reinforced perimeter defenses expand garrison and detention capacity.","shield")},
   {"barracks",new Project("Garrison Complex","Modular troop quarters expand garrison capacity and reduce maintenance wages.","troops")},
   {"training_fields",new Project("Combat Sim Center","Combat simulators improve garrison experience and militia veterancy.","target")},
   {"guard_house",new Project("Security Command", "Security facilities expand detention and improve local patrols or militia recruitment.","security")},
   {"siege_workshop",new Project("Defense Foundry","Defense emplacement crews build and maintain siege defenses faster.","turret")},
   {"tax_office",new Project("Revenue Bureau","Automated credit processing increases tax income.","credits")},
   {"marketplace",new Project("Trade Exchange","Regulated trade terminals improve tariffs and caravan accessibility.","exchange")},
   {"warehouse",new Project("Logistics Depot","Climate-controlled storage increases food reserves and workshop output.","supplies")},
   {"mason",new Project("Droid Construction Hub","Construction droids accelerate infrastructure projects and fortification repairs.","droid")},
   {"waterworks",new Project("Water Reclaimer","Recycling infrastructure reduces daily resource consumption.","water")},
   {"courthouse",new Project("Civil Admin Center","Civil administrators strengthen public loyalty and political influence.","civic")},
   {"roads_and_paths",new Project("Transit Network","Transit relays improve linked settlement production and growth.","transit")},
   {"castallans_office",new Project("Garrison Command","Logistics officers reduce wages and improve automatic recruitment.","security")},
   {"granary",new Project("Ration Silo","Preserved ration stockpiles increase food storage capacity.","supplies")},
   {"craftmans_quarters",new Project("Industrial Fabricator","Fabrication contracts generate revenue from linked settlements.","droid")},
   {"farmlands",new Project("Hydroponics Facility","Hydroponic crops increase daily food output.","water")},
   {"daily_housing",new Project("Habitat Expansion","New modular habitats improve daily prosperity.","habitat")},
   {"daily_train_militia",new Project("Civil Defense Training","Train reserves and improve daily recruitment.","target")},
   {"daily_festival_and_games",new Project("Civic Broadcasts","Public broadcasts increase population loyalty.","civic")},
   {"daily_irrigation",new Project("Agricultural Support","Distribute supplies and water to increase linked settlement growth.","water")},
   {"daily_slacken_garrison",new Project("Economy Readiness","Streamline garrison logistics to reduce wages.","credits")},
   {"daily_raise_troops",new Project("Recruitment Directive","Recruit reserves and replenish the local garrison.","troops")},
   {"daily_drills",new Project("Simulation Drills","Daily combat exercises increase garrison experience.","target")},
   {"shipyard",new Project("Orbital Service Dock","Ship maintenance and construction facilities.","transit")}
  };
  static Project Find(string id) {
   if(id==null)return null;
   var k=id.Replace("building_settlement_","").Replace("building_castle_","").Replace("building_","");
   Projects.TryGetValue(k,out var result);return result;
  }
  static PropertyInfo code,front;
  static readonly Dictionary<string,TD.Sprite> cache=new Dictionary<string,TD.Sprite>();
  internal static void Install(){
   var h=new Harmony("sc.settlement.projects");
   try{
    h.Patch(AccessTools.Method(typeof(BuildingType),"Initialize"),prefix:new HarmonyMethod(typeof(SettlementProjects),nameof(Build)));
    h.Patch(AccessTools.Method(typeof(BuildingType),"InitializeDailyProject"),prefix:new HarmonyMethod(typeof(SettlementProjects),nameof(Daily)));
   }catch{}
   try{
    var t=AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.TownManagement.DevelopmentItemVisualButtonWidget");
    if(t==null)return;code=AccessTools.Property(t,"SpriteCode");front=AccessTools.Property(t,"DevelopmentFrontVisualWidget");
    h.Patch(AccessTools.DeclaredMethod(t,"OnLateUpdate"),postfix:new HarmonyMethod(typeof(SettlementProjects),nameof(Icon)));
   }catch{}
  }
  static float Balance(BuildingEffectEnum e,float value) {
   switch(e.ToString()){
    case "BallistaOnSiegeStart":case "CatapultOnSiegeStart":case "PatrolPartyStrength":case "CaravanAccessibility":return value;
    case "GarrisonCapacity":case "PrisonCapacity":case "FoodStock":return (float)Math.Round(value*1.2f);
    case "ExperiencePerDay":case "ConstructionPerDay":case "FoodProduction":return (float)Math.Round(value*1.5f,1);
    case "GarrisonAutoRecruitment":case "Militia":return value+1f;
    case "MilitiaVeterancyChance":return Math.Min(0.5f,value*1.25f);
    case "GarrisonWageReduction":case "FoodConsumption":return Math.Max(-0.4f,value*1.2f);
    case "Loyalty":case "Influence":case "Prosperity":return (float)Math.Round(value*1.25f,2);
    default:return (float)Math.Round(value*1.2f,3);
   }
  }
  static void Adjust(BuildingType b,ref TextObject name,ref TextObject explanation,ref Tuple<BuildingEffectEnum,BuildingEffectIncrementType,float,float,float>[] effects){
   var p=Find(b.StringId);if(p==null)return;
   name=new TextObject(p.Name);explanation=new TextObject(p.Description);
   if(effects==null)return;
   var revised=new Tuple<BuildingEffectEnum,BuildingEffectIncrementType,float,float,float>[effects.Length];
   for(int i=0;i<effects.Length;i++){var e=effects[i];revised[i]=Tuple.Create(e.Item1,e.Item2,Balance(e.Item1,e.Item3),Balance(e.Item1,e.Item4),Balance(e.Item1,e.Item5));}
   effects=revised;
  }
  public static void Build(BuildingType __instance,ref TextObject __0,ref TextObject __1,ref Tuple<BuildingEffectEnum,BuildingEffectIncrementType,float,float,float>[] __3){Adjust(__instance,ref __0,ref __1,ref __3);}
  public static void Daily(BuildingType __instance,ref TextObject __0,ref TextObject __1,ref Tuple<BuildingEffectEnum,BuildingEffectIncrementType,float,float,float>[] __2){Adjust(__instance,ref __0,ref __1,ref __2);}
  public static void Icon(Widget __instance){
   try {
    var p=Find(code?.GetValue(__instance) as string);if(p==null)return;
    var original=__instance.Sprite;if(original==null)return;
    var key=p.Icon+"|"+original.Width+"|"+original.Height;
    if(!cache.TryGetValue(key,out var sprite)){
     var art=HudArt.Load(p.Icon,"ProjectIcons");if(art==null)return;
     sprite=new CultureSprite("sc_project_"+p.Icon,art.Texture,Math.Max(1,original.Width),Math.Max(1,original.Height));cache[key]=sprite;
    }
    if(__instance.Sprite!=sprite)__instance.Sprite=sprite;
    var fg=front?.GetValue(__instance) as Widget;if(fg!=null&&fg.Sprite!=sprite)fg.Sprite=sprite;
   }catch{}
  }
  internal static void Clear(){cache.Clear();}
 }
}