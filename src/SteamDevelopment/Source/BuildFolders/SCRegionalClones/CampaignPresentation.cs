using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TD=TaleWorlds.TwoDimension;
namespace SCRegionalClones {
 internal static class CampaignPresentation {
  const string OldLaat="swsc_laat_v3_airframe",NewLaat="swsc_laat_vehicle_visual";
  static Type widgetType; static PropertyInfo iconBrush,iconId;
  static readonly Dictionary<string,string> Glyphs=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase) {
   {"gold","credits"},{"speed","speed"},{"speed_at_sea","speed"},{"hit_points","health"},{"hit_points_sick","health"},
   {"troops","troops"},{"food","supplies"},{"morale","rank"},{"influence","rank"}
  };
  static readonly Dictionary<string,TD.Sprite> cache=new Dictionary<string,TD.Sprite>();
  internal static void Install() {
   var h=new Harmony("sc.regionalclones.campaignpresentation");
   try {
    var ship=AccessTools.TypeByName("SeparatistCrisis.ObjectTypes.SpaceShip");
    var getter=AccessTools.PropertyGetter(ship,"Mesh");
    if(getter!=null)h.Patch(getter,postfix:new HarmonyMethod(typeof(CampaignPresentation),nameof(ShipMesh)));
   }catch{}
   try {
    widgetType=AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Widgets.IconBrushWidget");
    if(widgetType==null)widgetType=Type.GetType("TaleWorlds.MountAndBlade.GauntletUI.Widgets.IconBrushWidget, TaleWorlds.MountAndBlade.GauntletUI.Widgets"); if(widgetType==null)return;
    iconBrush=AccessTools.Property(widgetType,"IconBrush");iconId=AccessTools.Property(widgetType,"IconID");
    var update=AccessTools.DeclaredMethod(widgetType,"UpdateIcon");
    if(update!=null)h.Patch(update,postfix:new HarmonyMethod(typeof(CampaignPresentation),nameof(ApplyIcon)));
    var render=AccessTools.DeclaredMethod(typeof(BrushWidget),"OnRender");
    if(render!=null)h.Patch(render,prefix:new HarmonyMethod(typeof(CampaignPresentation),nameof(BeforeRender)));
   }catch{}
  }
  public static void ShipMesh(SeparatistCrisis.ObjectTypes.SpaceShip __instance,ref string __result) {
   if(IsLaat(__result)||__instance.StringId=="laat_gunship"||(__instance.Name??"").IndexOf("LAAT",StringComparison.OrdinalIgnoreCase)>=0)__result=NewLaat;
  }
  internal static bool IsLaat(string id)=>string.Equals(id,OldLaat,StringComparison.OrdinalIgnoreCase)||string.Equals(id,NewLaat,StringComparison.OrdinalIgnoreCase)||string.Equals(id,"swsc_laat_gunship_mount",StringComparison.OrdinalIgnoreCase);
  internal static void AdjustLaat(MetaMesh m,int mode) {
   if(m==null||m.MeshCount==0)return;
   try {
    var old=MetaMesh.GetMultiMesh(NewLaat);
    var bounds=m.GetBoundingBox();
    var span=Span(bounds);var oldSpan=old==null?0:Span(old.GetBoundingBox());
    float scale=oldSpan>0.00001f&&span>0.00001f?oldSpan/span:1f;
    if(float.IsNaN(scale)||float.IsInfinity(scale)||scale<0.001f||scale>1000f)scale=1f;
    var correction=MatrixFrame.Identity;
    if(mode==1)correction.rotation.RotateAboutUp((float)Math.PI);
    correction.rotation.ApplyScaleLocal(scale);
    var center=(bounds.min+bounds.max)*0.5f;
    if(span>0.00001f&&span<100000f)correction.origin=correction.rotation.TransformToParent(center)*-1f;
    var original=m.Frame;
    m.Frame=correction.TransformToParent(in original);
    m.RecomputeBoundingBox(false);
   }catch{}
  }
  static float Span(BoundingBox b)=>Math.Max(b.max.x-b.min.x,Math.Max(b.max.y-b.min.y,b.max.z-b.min.z));
  public static void BeforeRender(BrushWidget __instance) {
   if(widgetType!=null&&widgetType.IsInstanceOfType(__instance))ApplyIcon(__instance);
  }
  public static void ApplyIcon(BrushWidget __instance) {
   try {
    var source=iconBrush?.GetValue(__instance) as Brush;
    if(source==null)return; if(source.Name!="MapBar.Right.Icons"&&__instance.Id!="SCMapStatusIcon")return;
    var id=iconId?.GetValue(__instance) as string;
    if(id==null||!Glyphs.TryGetValue(id,out var glyph))return;
    var brush=__instance.Brush;if(brush==null)return;
    var original=source.GetLayer(id)?.Sprite;if(original==null)return;
    if(!cache.TryGetValue(glyph,out var sprite)) {
     var art=HudArt.Load(glyph,"MapBarIcons");if(art==null)return;
     sprite=new CultureSprite("sc_mapbar_"+glyph,art.Texture,Math.Max(1,original.Width),Math.Max(1,original.Height));
     cache[glyph]=sprite;
    }
    if(!ReferenceEquals(brush.Sprite,sprite))brush.Sprite=sprite; var srcLayer=source.GetLayer(id);if(srcLayer!=null&&!ReferenceEquals(srcLayer.Sprite,sprite))srcLayer.Sprite=sprite; foreach(var layer in brush.Layers)if(!ReferenceEquals(layer.Sprite,sprite))layer.Sprite=sprite;
   }catch{}
  }
  internal static void Clear(){cache.Clear();}
 }
}