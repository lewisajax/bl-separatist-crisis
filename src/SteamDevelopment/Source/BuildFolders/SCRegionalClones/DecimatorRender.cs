using System;
using System.IO;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.CampaignSystem.Party;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.Library;
namespace SCRegionalClones {
 internal static class DecimatorRender {
  const string Name="sc_map_decimator";
  const string Reference="swsc_laat_v3_airframe";
  [ThreadStatic] static int mode;
  static bool mapLogged,previewLogged;
  static void Log(string message) {
   try { File.AppendAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"SC_DecimatorRender.log"),DateTime.Now.ToString("s")+" "+message+Environment.NewLine); } catch {}
  }
  internal static void Install() {
   try {
    var h=new Harmony("sc.regionalclones.decimator");
    var copy=AccessTools.Method(typeof(MetaMesh),"GetCopy",new[]{typeof(string),typeof(bool),typeof(bool)});
    var party=AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.PartyVisuals.SCMobilePartyVisual"),"AddShipToPartyIcon");
    var preview=AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.ShipMenu.ShipThumbnailCache"),"CreateShipBaseEntity");
    if(copy==null||party==null||preview==null){Log("Required render methods unavailable; original renderer retained.");return;}
    h.Patch(copy,postfix:new HarmonyMethod(typeof(DecimatorRender),nameof(FixCopy)));
    h.Patch(party,prefix:new HarmonyMethod(typeof(DecimatorRender),nameof(MapEnter)),finalizer:new HarmonyMethod(typeof(DecimatorRender),nameof(Leave)));
    h.Patch(preview,prefix:new HarmonyMethod(typeof(DecimatorRender),nameof(PreviewEnter)),finalizer:new HarmonyMethod(typeof(DecimatorRender),nameof(Leave)));
    Log("Installed both renderer hooks.");
   } catch(Exception ex){Log("Install: "+ex);}
  }
  public static void MapEnter(out int __state){__state=mode;mode=1;}
  public static void PreviewEnter(out int __state){__state=mode;mode=2;}
  public static Exception Leave(int __state,Exception __exception){mode=__state;return __exception;}
  static bool Finite(float f)=>!float.IsNaN(f)&&!float.IsInfinity(f);
  static bool Valid(Vec3 lo,Vec3 hi) {
   return Finite(lo.x)&&Finite(lo.y)&&Finite(lo.z)&&Finite(hi.x)&&Finite(hi.y)&&Finite(hi.z)&&hi.x>=lo.x&&hi.y>=lo.y&&hi.z>=lo.z&&Span(lo,hi)>0.00001f;
  }
  static float Span(Vec3 lo,Vec3 hi)=>Math.Max(hi.x-lo.x,Math.Max(hi.y-lo.y,hi.z-lo.z));
  static bool Bounds(MetaMesh m,out Vec3 lo,out Vec3 hi) {
   var b=m.GetBoundingBox();lo=b.min;hi=b.max;
   if(Valid(lo,hi))return true;
   bool found=false;
   for(int i=0;i<m.MeshCount;i++) {
    var mesh=m.GetMeshAtIndex(i);if(mesh==null||!mesh.IsValid)continue;
    var a=mesh.GetBoundingBoxMin();var z=mesh.GetBoundingBoxMax();
    if(!Valid(a,z))continue;
    if(!found){lo=a;hi=z;found=true;}else{lo=Vec3.Vec3Min(lo,a);hi=Vec3.Vec3Max(hi,z);}
   }
   return found;
  }
  public static void FixCopy(string __0, ref MetaMesh __result) {
   if(mode==0)return; if(CampaignPresentation.IsLaat(__0)){if(!string.Equals(__0,"swsc_laat_vehicle_visual",StringComparison.OrdinalIgnoreCase)){int saved=mode;try{mode=0;var replacement=MetaMesh.GetCopy("swsc_laat_vehicle_visual",true,true);if(replacement!=null)__result=replacement;}finally{mode=saved;}}if(__result!=null)CampaignPresentation.AdjustLaat(__result,mode);return;} if(!string.Equals(__0,Name,StringComparison.OrdinalIgnoreCase))return;
   bool first=mode==1?!mapLogged:!previewLogged;
   if(mode==1)mapLogged=true;else previewLogged=true;
   try {
    var m=__result;
    if(m==null){if(first)Log("Decimator copy is null; no replacement performed.");return;}
    if(m.MeshCount<=0){if(first)Log("Decimator has no native submeshes; asset repair required.");return;}
    var oldMask=m.GetVisibilityMask();
    m.SetVisibilityMask(oldMask|VisibilityMaskFlags.Final);
    for(int i=0;i<m.MeshCount;i++) {
     var mesh=m.GetMeshAtIndex(i);if(mesh==null||!mesh.IsValid)continue;
     mesh.VisibilityMask=mesh.VisibilityMask|VisibilityMaskFlags.Final;
     mesh.CullingMode=MBMeshCullingMode.None;
    }
    var r=MetaMesh.GetMultiMesh(Reference);
    if(!Bounds(m,out var lo,out var hi)||r==null||!Bounds(r,out var rl,out var rh)){
     if(first)Log("mode="+mode+" mesh count="+m.MeshCount+" mask="+oldMask+"; invalid bounds, visibility correction only.");
     return;
    }
    var span=Span(lo,hi);var refSpan=Span(rl,rh);
    // Existing map uses 0.68 for the Decimator and 0.14 for the LAAT.
    // Size Decimator 1.5x the working LAAT on the map, and the same
    // framing extent as LAAT for the fixed-scale portrait renderer.
    float target=refSpan*(mode==1?1.5f*0.14f/0.68f:1f);
    float scale=target/span;
    if(!Finite(scale)||scale<0.00001f||scale>100000f){if(first)Log("Implausible correction "+scale+"; visibility correction only.");return;}
    var center=(lo+hi)*0.5f;
    var correction=MatrixFrame.Identity;
    correction.rotation.ApplyScaleLocal(scale);
    correction.origin=center*(-scale);
    var original=m.Frame;
    m.Frame=correction.TransformToParent(ref original);
    // Native metamesh recalculation uses existing bounds, not editable geometry.
    m.RecomputeBoundingBox(false);
    if(first)Log("mode="+mode+" submeshes="+m.MeshCount+" mask="+oldMask+" bounds="+lo+" / "+hi+" referenceSpan="+refSpan+" scale="+scale+" center="+center+" result="+m.GetBoundingBox().min+" / "+m.GetBoundingBox().max);
   }catch(Exception ex){if(first)Log("mode="+mode+" correction failed: "+ex);}
  }
 }
}