using System;
using System.IO;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Loading;
using TaleWorlds.TwoDimension;
using Path=System.IO.Path;
using EngineTextureResource=TaleWorlds.Engine.Texture;
using UITexture=TaleWorlds.TwoDimension.Texture;

namespace SeparatistCrisis.LoadingRotation {
 internal static class Branding {
  static readonly string Root=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(Branding).Assembly.Location),"..",".."));
  static Sprite logo, wheel;
  static bool tried,failed,reported;
  static readonly ConditionalWeakTable<LoadingWindowWidget, Overlay> views=new ConditionalWeakTable<LoadingWindowWidget, Overlay>();
  sealed class RegionSprite:Sprite {
   readonly UITexture texture;
   readonly Vec2 min,max;
   public RegionSprite(string name,EngineTextureResource r,int x,int y,int w,int h):base(name,w,h,SpriteNinePatchParameters.Empty){
    texture=new UITexture(new EngineTexture(r)); min=new Vec2((float)x/r.Width,(float)y/r.Height); max=new Vec2((float)(x+w)/r.Width,(float)(y+h)/r.Height);
   }
   public override UITexture Texture=>texture;
   public override Vec2 GetMinUvs()=>min;
   public override Vec2 GetMaxUvs()=>max;
  }
  sealed class Overlay {
   public readonly Widget[] LogoParts;
   public readonly Widget Wheel;
   public Overlay(LoadingWindowWidget parent) {
    LogoParts=new Widget[9];
    for(int i=0;i<9;i++)LogoParts[i]=parent.FindChild("SCLoadingLogo"+i, true);
    Wheel=parent.FindChild("SCLoadingWheel", true);
   }
  }
  static void Log(string s){try{File.AppendAllText(Path.Combine(Root,"loading_rotation.log"),DateTime.Now.ToString("s")+" [branding] "+s+Environment.NewLine);}catch{}}
  internal static void Install(Harmony h) {
   var target=AccessTools.DeclaredMethod(typeof(LoadingWindowWidget),"OnLateUpdate");
   if(target==null)throw new MissingMethodException("LoadingWindowWidget.OnLateUpdate");
   h.Patch(target,postfix:new HarmonyMethod(typeof(Branding),nameof(Update)));
   Log("Shared gameplay branding hook installed.");
  }
  static EngineTextureResource Read(string file) {
   string dir=Path.GetDirectoryName(file)+Path.DirectorySeparatorChar;
   var r=EngineTextureResource.LoadTextureFromPath(Path.GetFileName(file),dir);
   if(r==null||!r.IsValid)r=EngineTextureResource.CreateFromMemory(File.ReadAllBytes(file));
   if(r==null||!r.IsValid)throw new IOException("Cannot load "+file);
   r.SetTextureAsAlwaysValid(); r.PreloadTexture(true); return r;
  }
  static void Load() {
   if(tried)return; tried=true;
   try{
    var atlas=Read(Path.Combine(Root,"GUI","AssetSources","GauntletUI","ui_sc_menu_1.png"));
    if(atlas.Width!=4096||atlas.Height!=2048)throw new InvalidDataException("Unexpected logo atlas dimensions");
    // This is the existing title's original art, excluding the separate tagline.
    logo=new RegionSprite("SC_LoadingTitle",atlas,45,39,1611,470);
    var emblem=Read(Path.Combine(Root,"GUI","SpriteParts","ui_sc_factions","separatist_logo.png"));
    wheel=new RegionSprite("SC_LoadingWheel",emblem,0,0,emblem.Width,emblem.Height);
    Log("Title and rotating emblem loaded.");
   }catch(Exception e){Log("Artwork load failed: "+e);}
  }
  static void Update(LoadingWindowWidget __instance,float dt) {
   if(failed||!__instance.IsVisible)return;
   try{
    // The blue clone splash is already branded. Overlay only the six rotating gameplay images.
    string n=__instance.ImageName; if(n==null||!n.StartsWith("SC_Loading_",StringComparison.Ordinal))n=__instance.Sprite?.Name;
    int i;
    bool show=n!=null&&n.StartsWith("SC_Loading_",StringComparison.Ordinal)&&Int32.TryParse(n.Substring(11),out i)&&i>=0&&i<6;
    var v=views.GetValue(__instance,w=>new Overlay(w));
    if(v.Wheel==null||v.LogoParts[8]==null){if(!reported){reported=true;Log("Branding widgets absent; leaving loading screen unchanged.");}return;}
    if(show)Load();
    foreach(var w in v.LogoParts){if(w==null)continue; if(show&&logo!=null&&w.Sprite!=logo)w.Sprite=logo;w.IsVisible=show&&logo!=null;}
    if(show&&wheel!=null&&v.Wheel.Sprite!=wheel)v.Wheel.Sprite=wheel;
    v.Wheel.IsVisible=show&&wheel!=null;
    if(v.Wheel.IsVisible){v.Wheel.Rotation=(v.Wheel.Rotation+Math.Max(0f,Math.Min(dt,.1f))*150f)%360f;}
   }catch(Exception e){failed=true;Log("Branding disabled after error: "+e);}
  }
 }
}