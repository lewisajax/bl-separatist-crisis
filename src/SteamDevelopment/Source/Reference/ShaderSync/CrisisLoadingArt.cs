using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Loading;
using TaleWorlds.TwoDimension;
using EngineTextureResource = TaleWorlds.Engine.Texture;
namespace SeparatistCrisis.ShaderSync {
 internal static class CrisisLoadingArt {
  private static readonly Sprite[] cache = new Sprite[6];
  private static bool installed;
  private static int next=2;
  private static string folder;
  internal static void Install() {
   if(installed)return;
   try {
    var root=Directory.GetParent(Path.GetDirectoryName(typeof(CrisisLoadingArt).Assembly.Location)).Parent.FullName;
    folder=Path.Combine(root,"GUI","AssetSources","LoadingScreens");
    if(!File.Exists(Path.Combine(folder,"loadingscreen02.png")))return;
    var manager=AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.GauntletDefaultLoadingWindowManager");
    var vm=AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.LoadingWindowViewModel");
    var target=manager==null?null:AccessTools.Method(manager,"LoadImage",new[]{typeof(int),typeof(string).MakeByRefType()});
    var widget=AccessTools.Method(typeof(LoadingWindowWidget),"UpdateImage",new[]{typeof(string)});
    var update=vm==null?null:AccessTools.Method(vm,"Update");
    if(target==null||widget==null||update==null)return;
    var harmony=new Harmony("separatistcrisis.loadingart");
    harmony.Patch(widget,prefix:new HarmonyMethod(typeof(CrisisLoadingArt),nameof(ReplaceSprite)));
    harmony.Patch(target,postfix:new HarmonyMethod(typeof(CrisisLoadingArt),nameof(ChooseImage)));
    harmony.Patch(update,postfix:new HarmonyMethod(typeof(CrisisLoadingArt),nameof(RefreshInitial)));
    installed=true;
    Debug.Print("[SC Loading] Module artwork hooks installed.");
   } catch(Exception e){Debug.Print("[SC Loading] Hooks unavailable: "+e.Message);}
  }
  private static string Choose(){var i=next;next=(next+1)%6;return "sc_loading_"+i;}
  private static void ChooseImage(ref string imageName){if(!string.IsNullOrEmpty(imageName))imageName=Choose();}
  private static void RefreshInitial(object __instance) {
   try {
    var t=__instance.GetType();
    if(!(bool)t.GetProperty("Enabled").GetValue(__instance)|| (bool)t.GetProperty("IsMultiplayer").GetValue(__instance))return;
    var p=t.GetProperty("LoadingImageName");var current=p.GetValue(__instance) as string;
    if(!string.IsNullOrEmpty(current)&&!current.StartsWith("sc_loading_",StringComparison.Ordinal))p.SetValue(__instance,Choose());
   }catch(Exception){}
  }
  private static bool ReplaceSprite(LoadingWindowWidget __instance,string imageName) {
   if(string.IsNullOrEmpty(imageName)||!imageName.StartsWith("sc_loading_",StringComparison.Ordinal))return true;
   try {
    if(!int.TryParse(imageName.Substring(11),out int i)||i<0||i>=cache.Length)return true;
    if(cache[i]==null) {
     var path=Path.Combine(folder,"loadingscreen0"+i+".png");
     if(!File.Exists(path))return true;
     var tx=EngineTextureResource.LoadTextureFromPath(Path.GetFileName(path),folder+Path.DirectorySeparatorChar);
     if(tx==null||!tx.IsValid||tx.Width<=0||tx.Height<=0)return true;
     cache[i]=new LoadingSprite(imageName,tx);
     Debug.Print("[SC Loading] Loaded "+path);
    }
    __instance.Sprite=cache[i];
    return false;
   } catch(Exception e){Debug.Print("[SC Loading] Artwork fallback: "+e.Message);return true;}
  }
  private sealed class LoadingSprite : Sprite {
   private readonly Texture texture;
   public LoadingSprite(string name,EngineTextureResource source):base(name,source.Width,source.Height,default(SpriteNinePatchParameters)){
    texture=new Texture(new EngineTexture(source));
   }
   public override Texture Texture=>texture;
   public override Vec2 GetMinUvs()=>new Vec2(0,0);
   public override Vec2 GetMaxUvs()=>new Vec2(1,1);
  }
 }
}