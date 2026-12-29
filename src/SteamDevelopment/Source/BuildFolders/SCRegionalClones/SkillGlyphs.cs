using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Engine.GauntletUI;
using TD=TaleWorlds.TwoDimension;
namespace SCRegionalClones {
 public static class SkillGlyphs {
  static PropertyInfo skillId;
  static TD.Sprite aviation, medicine;
  static bool aviationFailed, medicineFailed;
  public static void Install() {
   try {
    var type=Type.GetType("TaleWorlds.MountAndBlade.GauntletUI.Widgets.SkillIconVisualWidget, TaleWorlds.MountAndBlade.GauntletUI.Widgets",false) ?? AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Widgets.SkillIconVisualWidget");
    if(type==null)return;
    skillId=AccessTools.Property(type,"SkillId");
    var target=AccessTools.DeclaredMethod(type,"OnLateUpdate",new[]{typeof(float)});
    if(skillId==null||target==null)return;
    new Harmony("sc.skill.glyphs.v18").Patch(target,postfix:new HarmonyMethod(typeof(SkillGlyphs),nameof(AfterUpdate)){priority=Priority.Last});
   }catch{}
  }
  internal static string Glyph(string id){
   if(string.Equals(id,"Crafting",StringComparison.OrdinalIgnoreCase)||string.Equals(id,"Aviation",StringComparison.OrdinalIgnoreCase))return "aviation";
   if(string.Equals(id,"Medicine",StringComparison.OrdinalIgnoreCase))return "medicine";
   return null;
  }
  static TD.Sprite Load(string key){
   var dir=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(SkillGlyphs).Assembly.Location),"..","..","GUI","SkillGlyphs"));
   if(!File.Exists(Path.Combine(dir,key+".png")))return null;
   var tex=TaleWorlds.Engine.Texture.LoadTextureFromPath(key+".png",dir);
   if(tex==null||!tex.IsValid)return null;
   return new CultureSprite("sc_new_skill_"+key,new TD.Texture(new EngineTexture(tex)),256,256);
  }
  public static void AfterUpdate(Widget __instance){
   if(__instance==null)return;
   try{
    var key=Glyph(skillId?.GetValue(__instance) as string);
    if(key=="aviation"&&!aviationFailed){
     if(aviation==null){aviation=Load(key);if(aviation==null){aviationFailed=true;return;}}
     if(__instance.Sprite!=aviation)__instance.Sprite=aviation;
    }else if(key=="medicine"&&!medicineFailed){
     if(medicine==null){medicine=Load(key);if(medicine==null){medicineFailed=true;return;}}
     if(__instance.Sprite!=medicine)__instance.Sprite=medicine;
    }
   }catch{}
  }
 }
}

