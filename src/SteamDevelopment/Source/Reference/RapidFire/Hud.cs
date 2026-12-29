using System;
using System.IO;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.MapBar;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.TwoDimension;
using Path=System.IO.Path;
using EngineTextureResource=TaleWorlds.Engine.Texture;
using UITexture=TaleWorlds.TwoDimension.Texture;
namespace SCRapidFire {
 internal static class Hud {
  static Sprite ships;
  static bool attempted,failed;
  sealed class RawSprite:Sprite {
   readonly UITexture texture;
   public RawSprite(EngineTextureResource r):base("SC_ArmyThreeShips",r.Width,r.Height,SpriteNinePatchParameters.Empty){texture=new UITexture(new EngineTexture(r));}
   public override UITexture Texture=>texture;
   public override Vec2 GetMinUvs()=>Vec2.Zero;
   public override Vec2 GetMaxUvs()=>Vec2.One;
  }
  internal static void Install(){
   var h=new Harmony("separatistcrisis.hud.fleet.v1");
   h.Patch(AccessTools.DeclaredMethod(typeof(MapNavigationItemVM),"GetTooltip"),postfix:new HarmonyMethod(typeof(Hud),nameof(Tooltip)));
   var fleetType=AccessTools.TypeByName("SeparatistCrisis.Map.NavElements.SpaceShipNavigationElement");
   var fleetTooltip=fleetType==null?null:AccessTools.DeclaredMethod(fleetType,"GetTooltip");
   if(fleetTooltip!=null)h.Patch(fleetTooltip,postfix:new HarmonyMethod(typeof(Hud),nameof(FleetTooltip)));
   h.Patch(AccessTools.DeclaredMethod(typeof(IconOffsetButtonWidget),"OnUpdate"),postfix:new HarmonyMethod(typeof(Hud),nameof(Size)));
   h.Patch(AccessTools.DeclaredMethod(typeof(MapBarGatherArmyBrushWidget),"OnLateUpdate"),postfix:new HarmonyMethod(typeof(Hud),nameof(Army)));
   Debug.Print("[SC HUD] Fleet tooltip, size, and army icon hooks installed.");
  }
  public static void Tooltip(MapNavigationItemVM __instance,ref string __result){
   if(__instance.NavigationElement?.GetType().FullName=="SeparatistCrisis.Map.NavElements.SpaceShipNavigationElement"&&(__instance.IsEnabled||__instance.IsActive||string.IsNullOrEmpty(__result)))__result="Fleet Manager";
  }
  public static void FleetTooltip(ref TextObject __result){__result=new TextObject("Fleet Manager");}
  public static void Size(IconOffsetButtonWidget __instance){
   if((__instance.IconID=="kingdom"||__instance.IconID=="manage_fleet")&&__instance.ParentWidget?.ParentWidget?.Id=="SecondaryMapBar"){__instance.SuggestedWidth=54;__instance.SuggestedHeight=34;}
  }
  public static void Army(MapBarGatherArmyBrushWidget __instance){
   if(failed||!__instance.IsVisible)return;
   try{
    var replacement=__instance.FindChild("SCArmyShips",true);
    if(replacement==null)return;
    if(!attempted){
     attempted=true;
     string dir=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(Hud).Assembly.Location),"..","..","GUI","AssetSources","GauntletUI"))+Path.DirectorySeparatorChar;
     string file="sc_army_three_ships.png";
     var tex=EngineTextureResource.LoadTextureFromPath(file,dir);
     if(tex==null||!tex.IsValid)tex=EngineTextureResource.CreateFromMemory(File.ReadAllBytes(Path.Combine(dir,file)));
     if(tex==null||!tex.IsValid)throw new IOException("Fleet icon unavailable");
     tex.SetTextureAsAlwaysValid();tex.PreloadTexture(true);ships=new RawSprite(tex);
    }
    if(ships==null)return;
    if(replacement.Sprite!=ships)replacement.Sprite=ships;
    replacement.IsVisible=true;
    var original=__instance.FindChild("ArmyIcon",true);if(original!=null)original.IsVisible=false;
   }catch(Exception ex){failed=true;Debug.Print("[SC HUD] Army icon skipped: "+ex.Message);}
  }
 }
}