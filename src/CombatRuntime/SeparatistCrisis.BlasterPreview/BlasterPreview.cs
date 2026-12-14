using System;
using System.Collections.Generic;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
namespace SeparatistCrisis.BlasterPreview {
 public class SubModule:MBSubModuleBase {
  protected override void OnSubModuleLoad(){base.OnSubModuleLoad();try{PreviewPatch.Install();}catch(Exception e){Debug.Print("[Blaster preview] "+e);}}
 }
 public static class PreviewPatch{
  static readonly HashSet<string> Ids=new HashSet<string>{"swsc_test_blaster","swsc_ee_4_blaster_carbine","swsc_slavemaster_stun_carbine","swsc_mk_ii_paladin_blaster_rifle","swsc_il_25x_blaster","swsc_dlt_19x_sniper_rifle","swsc_dh_447_sniper_rifle","swsc_shadow_repeater","swsc_ee_3_blaster_carbine"};
  static bool IsBlaster(ItemObject i){return i!=null&&Ids.Contains(i.StringId);}
  public static void Install(){
   var h=new Harmony("SeparatistCrisis.BlasterPreview");
   var t=AccessTools.TypeByName("TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails.ItemThumbnailCache");
   if(t==null)throw new InvalidOperationException("Thumbnail type unavailable");
   h.Patch(AccessTools.Method(t,"GetItemPoseAndCamera"),postfix:new HarmonyMethod(typeof(PreviewPatch).GetMethod("FitThumbnail")));
   Debug.Print("[Blaster preview] thumbnail framing installed");
  }
  public static void FitThumbnail(ItemObject item,ref Camera camera,ref MatrixFrame itemFrame,ref MatrixFrame itemFrame1,ref MatrixFrame itemFrame2){
   if(!IsBlaster(item)||camera==null)return;
   try{
    var mesh=MetaMesh.GetCopy(item.MultiMeshName,true,true);
    if(mesh==null||mesh.MeshCount==0)return;
    var lo=new Vec3(float.MaxValue,float.MaxValue,float.MaxValue);
    var hi=new Vec3(-float.MaxValue,-float.MaxValue,-float.MaxValue);
    for(int i=0;i<mesh.MeshCount;i++){
     var part=mesh.GetMeshAtIndex(i);
     lo=Vec3.Vec3Min(lo,part.GetBoundingBoxMin());hi=Vec3.Vec3Max(hi,part.GetBoundingBoxMax());
    }
    var size=hi-lo;
    if(size.Length<.001f||size.Length>20f)return;
    var axes=PreviewFit.Axes(size.x,size.y,size.z);
    var origin=itemFrame.origin;
    var frame=MatrixFrame.Identity;frame.origin=origin;
    Vec3 center=origin+(lo+hi)*.5f;
    var up=Axis(axes[1]);var outward=Axis(axes[2]);
    // Choose an orthographic side view, with the longest model dimension horizontal.
    float half=PreviewFit.Half(size.x,size.y,size.z);Vec3 u,n;float fitted;if(Calibrated(item.StringId,out u,out n,out fitted)){up=u;outward=n;half=fitted;}
    camera.LookAt(center+outward*(half*4f+1f),center,up);
    camera.SetViewVolume(false,-half,half,-half,half,.01f,half*10f+10f);
    itemFrame=frame;itemFrame1=frame;itemFrame2=frame;
    Debug.Print("[Blaster preview] fitted "+item.StringId+" bounds="+size);
   }catch(Exception e){Debug.Print("[Blaster preview] native fallback "+item.StringId+": "+e.Message);}
  }
  static bool Calibrated(string id,out Vec3 up,out Vec3 outward,out float half){switch(id){case "swsc_test_blaster": up=new Vec3(0.99988023f,-0.00618732f,-0.01418611f);outward=new Vec3(0.00614463f,0.99997647f,-0.00305106f);half=0.37281222f;return true;
case "swsc_ee_4_blaster_carbine": up=new Vec3(0.86977106f,0.07053951f,-0.48838763f);outward=new Vec3(-0.05907785f,0.99749672f,0.03885995f);half=0.32000294f;return true;
case "swsc_slavemaster_stun_carbine": up=new Vec3(0.98358936f,0.14448589f,-0.10805459f);outward=new Vec3(-0.15769056f,0.97945158f,-0.12573106f);half=0.34650822f;return true;
case "swsc_mk_ii_paladin_blaster_rifle": up=new Vec3(0.94129692f,0.32451378f,0.09301027f);outward=new Vec3(-0.32172820f,0.94581179f,-0.04394349f);half=0.58391364f;return true;
case "swsc_il_25x_blaster": up=new Vec3(0.83504319f,-0.48243945f,-0.26449018f);outward=new Vec3(0.01332854f,0.49832750f,-0.86688641f);half=0.64245185f;return true;
case "swsc_dlt_19x_sniper_rifle": up=new Vec3(0.87732955f,-0.45945033f,0.13855779f);outward=new Vec3(0.41728015f,0.58778481f,-0.69309905f);half=0.82628656f;return true;
case "swsc_dh_447_sniper_rifle": up=new Vec3(0.91181066f,-0.39818290f,0.10025818f);outward=new Vec3(0.35320449f,0.63607499f,-0.68604314f);half=0.73171351f;return true;
case "swsc_shadow_repeater": up=new Vec3(0.88347368f,-0.45102237f,-0.12670072f);outward=new Vec3(0.25381166f,0.68812723f,-0.67975036f);half=0.69194807f;return true;
case "swsc_ee_3_blaster_carbine": up=new Vec3(0.89037641f,-0.31366430f,-0.32991599f);outward=new Vec3(0.12859472f,0.86851870f,-0.47868430f);half=0.63918368f;return true;}up=Vec3.Zero;outward=Vec3.Zero;half=0;return false;}
  static Vec3 Axis(int i){return i==0?new Vec3(1,0,0):i==1?new Vec3(0,1,0):new Vec3(0,0,1);}
 }
 public static class PreviewFit{
  public static int[] Axes(float x,float y,float z){
   var d=new[]{x,y,z};var a=new[]{0,1,2};
   Array.Sort(a,(i,j)=>d[j].CompareTo(d[i]));return a;
  }
  public static float Half(float x,float y,float z){return Math.Max(.05f,Math.Max(x,Math.Max(y,z))*.64f);}
 }
}

