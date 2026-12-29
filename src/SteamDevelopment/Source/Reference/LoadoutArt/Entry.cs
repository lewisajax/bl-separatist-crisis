using System;
using HarmonyLib;
using TaleWorlds.MountAndBlade;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Loading;
namespace SeparatistCrisis.LoadoutArt {
 public sealed class Entry:MBSubModuleBase {
  static bool failed,artFailed,reported;
  protected override void OnSubModuleLoad(){
   base.OnSubModuleLoad();
   Install();
  }
  public static void Install(){
   var h=new Harmony("sc.loadout.art");
   h.Patch(AccessTools.Method(typeof(Mission),"DecideAgentSpawnEquipment"),postfix:new HarmonyMethod(typeof(Entry),"Gear"));
   h.Patch(AccessTools.DeclaredMethod(typeof(LoadingWindowWidget),"OnLateUpdate"),postfix:new HarmonyMethod(typeof(Entry),"Art"));
  }
  public static bool Include(Occupation o,bool combat,int roll){return combat && o==Occupation.Bandit && roll==0;}
  static void Gear(AgentBuildData __0,Equipment __result){
   try{
    var c=__0.AgentCharacter as CharacterObject;
    if(c==null||__result==null||c.IsPlayerCharacter)return;
    var o=c.Occupation;
    if(o!=Occupation.Villager && o!=Occupation.Bandit)return;
    bool eligible=o==Occupation.Bandit && !__0.AgentCivilianEquipment && !__0.AgentNoWeapons;
    bool give=eligible && Include(o,true,MBRandom.RandomInt(4));
    int empty=-1,slot=-1,backup=3;
    for(int i=0;i<4;i++){
     var index=(EquipmentIndex)i;
     var item=__result[index].Item;
     if(item==null){if(empty<0)empty=i;continue;}
     if(item.StringId=="thermal_detonator"){
      if(give && slot==-1){slot=i;continue;}
      __result[index]=default(EquipmentElement);
     }else if(i>0 && item.StringId=="ancient_vibrosword")backup=i;
    }
    if(!give||slot!=-1)return;
    var thermal=MBObjectManager.Instance.GetObject<ItemObject>("thermal_detonator");
    if(thermal!=null)__result[(EquipmentIndex)(empty<0?backup:empty)]=new EquipmentElement(thermal);
   }catch(Exception e){if(!failed)Debug.Print("[SC Gear] "+e);failed=true;}
  }
  static void Art(LoadingWindowWidget __instance){
   if(artFailed||!__instance.IsActive||__instance.FindChild("SCRepublicArt")!=null)return;
   try{
    var ctx=__instance.Context;
    var blank=ctx.SpriteData.GetSprite("BlankWhiteSquare_9");
    if(blank==null)return;
    if(ctx.SpriteData.GetSprite("sc_republic_parallax_02")==null)return;
    var panel=new Widget(ctx){Id="SCRepublicArt",WidthSizePolicy=SizePolicy.StretchToParent,HeightSizePolicy=SizePolicy.StretchToParent,Sprite=blank,Color=Color.FromUint(0xFF152638),ClipContents=true,DoNotAcceptEvents=true,DoNotUseCustomScale=true};
    foreach(int i in new int[]{4,1,3,2}){
     var sp=ctx.SpriteData.GetSprite("sc_republic_parallax_0"+i);
     if(sp==null)return;
     var layer=new Widget(ctx){WidthSizePolicy=SizePolicy.Fixed,HeightSizePolicy=SizePolicy.Fixed,SuggestedWidth=1920,SuggestedHeight=1738,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Sprite=sp,DoNotAcceptEvents=true,DoNotUseCustomScale=true};
     panel.AddChild(layer);
    }
    __instance.AddChildAtIndex(panel,0);
    if(!reported)Debug.Print("[SC Art] Republic layers installed");
    reported=true;
   }catch(Exception e){artFailed=true;Debug.Print("[SC Art] "+e);}
  }
 }
}
