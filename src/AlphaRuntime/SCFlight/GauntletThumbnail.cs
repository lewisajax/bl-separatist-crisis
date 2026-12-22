using System;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;
namespace SWTC.Sound {
 internal static class GauntletThumbnail {
  internal static void Init(){
   try{
    var method=AccessTools.Method(typeof(ItemThumbnailCache),"CreateItemBaseEntity",new[]{typeof(ItemObject),typeof(Scene),typeof(Camera).MakeByRefType()});
    if(method==null)throw new MissingMethodException("ItemThumbnailCache.CreateItemBaseEntity");
    new Harmony("SeparatistCrisis.V15.GauntletThumbnail").Patch(method,postfix:new HarmonyMethod(typeof(GauntletThumbnail),nameof(Frame)));
   }catch(Exception e){Packs.Error(e);}
  }
  // The clone gauntlets are full forearm meshes, not the short native gloves.
  // Frame their generated entity instead of relying on the fixed native glove camera.
  static void Frame(ItemObject __0,ref Camera __2,GameEntity __result){
   try{
    if(__0==null || __0.ItemType!=ItemObject.ItemTypeEnum.HandArmor || __result==null || __2==null)return;
    string mesh=__0.MultiMeshName;
    if(string.IsNullOrEmpty(mesh) || mesh.IndexOf("gauntlet",StringComparison.OrdinalIgnoreCase)<0)return;
    __result.RecomputeBoundingBox();
    var box=__result.GetGlobalBoundingBox();
    var size=box.max-box.min;
    var center=(box.max+box.min)*0.5f;
    if(!center.IsValid || !size.IsValid || size.Length<0.03f || size.Length>4f)return;
    // Preserve the native camera's orientation and lighting; fit the actual geometry.
    var direction=__2.Direction.NormalizedCopy();
    if(!direction.IsValid || direction.LengthSquared<0.1f)return;
    float radius=Math.Max(0.16f,size.Length*0.5f);
    const float verticalFov=0.60f;
    float distance=radius/(float)Math.Sin(verticalFov*0.5f)*1.12f;
    __2.Position=center-direction*distance;
    __2.SetFovVertical(verticalFov,256f/120f,0.01f,100f);
   }catch(Exception e){Packs.Error(e);}
  }
 }
}
