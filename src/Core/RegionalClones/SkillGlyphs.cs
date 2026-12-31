using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;
namespace SeparatistCrisis.RegionalClones
{
public static class SkillGlyphs
{
    private static PropertyInfo skillId;
    private static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
    private static readonly HashSet<string> failed = new HashSet<string>();
    public static void Install()
    {
        try
        {
            var type=Type.GetType("TaleWorlds.MountAndBlade.GauntletUI.Widgets.SkillIconVisualWidget, TaleWorlds.MountAndBlade.GauntletUI.Widgets",false) ?? AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Widgets.SkillIconVisualWidget");
            if(type==null)return;
            skillId=AccessTools.Property(type,"SkillId");
            var target=AccessTools.DeclaredMethod(type,"OnLateUpdate",new[]{typeof(float)});
            if(skillId==null||target==null)return;
            new Harmony("sc.skill.glyphs.v18").Patch(target,postfix:new HarmonyMethod(typeof(SkillGlyphs),nameof(AfterUpdate)){priority=Priority.Last});
        }catch{}
    }
    internal static string Glyph(string id)
    {
        if(string.Equals(id,"sc_aviation",StringComparison.OrdinalIgnoreCase))return "aviation";
        if(string.Equals(id,"sc_dual_wielding",StringComparison.OrdinalIgnoreCase))return "dual_wielding";
        if(string.Equals(id,"sc_force_alchemy",StringComparison.OrdinalIgnoreCase))return "force_alchemy";
        if(string.Equals(id,"Medicine",StringComparison.OrdinalIgnoreCase))return "medicine";
        // Native Crafting now displays its unmodified Smithing sprite.
        return null;
    }
    static Sprite Load(string key)
    {
        var dir=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(SkillGlyphs).Assembly.Location),"..","..","GUI","SkillGlyphs"));
        if(!File.Exists(Path.Combine(dir,key+".png")))return null;
        var tex=TaleWorlds.Engine.Texture.LoadTextureFromPath(key+".png",dir);
        if(tex==null||!tex.IsValid)return null;
        return new CultureSprite("sc_new_skill_"+key,new Texture(new EngineTexture(tex)),256,256);
    }
    public static void AfterUpdate(Widget __instance)
    {
        if(__instance==null)return;
        try{
            var key=Glyph(skillId?.GetValue(__instance) as string);
            if(key==null||failed.Contains(key))return;
            if(!sprites.TryGetValue(key,out var sprite)){
               sprite=Load(key);
               if(sprite==null){failed.Add(key);return;}
               sprites[key]=sprite;
            }
            if(__instance.Sprite!=sprite)__instance.Sprite=sprite;
        }catch{}
    }
}

}
