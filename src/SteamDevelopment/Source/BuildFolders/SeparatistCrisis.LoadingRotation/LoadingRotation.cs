using System;
using System.IO;
using Path=System.IO.Path;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Loading;
using TaleWorlds.TwoDimension;
using EngineTextureResource=TaleWorlds.Engine.Texture;
using UITexture=TaleWorlds.TwoDimension.Texture;

namespace SeparatistCrisis.LoadingRotation {
 public sealed class Entry:MBSubModuleBase {
  const string Owner="sc.loading.rotation.v5";
  const string Prefix="SC_Loading_";
  static readonly string Root=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(Entry).Assembly.Location),"..",".."));
  static readonly string Art=Path.Combine(Root,"GUI","AssetSources","LoadingScreens");
  static readonly RawSprite[] Cache=new RawSprite[7];
  static readonly bool[] Loading=new bool[7];
  static readonly Random Rng=new Random();
  static readonly int[] Bag={0,1,2,3,4,5};
  static int Pos=6,last=-1,current=-1;
  static bool ready,afterIntro,installed,reported,customLoaded;
  static Harmony h;
  sealed class RawSprite:Sprite {
   readonly UITexture texture;
   public RawSprite(string name,EngineTextureResource r):base(name,r.Width,r.Height,SpriteNinePatchParameters.Empty){texture=new UITexture(new EngineTexture(r));}
   public override UITexture Texture {get{return texture;}}
   public override Vec2 GetMinUvs(){return Vec2.Zero;}
   public override Vec2 GetMaxUvs(){return Vec2.One;}
  }
  static void Log(string s){try{File.AppendAllText(Path.Combine(Root,"loading_rotation.log"),DateTime.Now.ToString("s")+" [v5] "+s+Environment.NewLine);}catch{}}
  static HarmonyMethod Method(string n){return new HarmonyMethod(typeof(Entry),n);}
  static System.Reflection.MethodInfo Require(Type t,string n){var m=AccessTools.DeclaredMethod(t,n);if(m==null)throw new MissingMethodException(t.FullName,n);return m;}
  protected override void OnSubModuleLoad(){
   base.OnSubModuleLoad();
   try{
    h=new Harmony(Owner);
    // Hook the stock view model and its actual image source, before the widget is drawn.
    h.Patch(Require(typeof(LoadingWindowViewModel),"SetTotalGenericImageCount"),prefix:Method("Count"));
    h.Patch(Require(typeof(GauntletDefaultLoadingWindowManager),"LoadImage"),prefix:Method("Image"));
    h.Patch(Require(typeof(GauntletDefaultLoadingWindowManager),"UnloadImage"),prefix:Method("Unload"));
    h.Patch(Require(typeof(SpriteData),"GetSprite"),prefix:Method("Lookup"));
    h.Patch(Require(typeof(TaleWorlds.MountAndBlade.Module),"OnInitialModuleScreenActivated"),prefix:Method("AfterIntro"));
    h.Patch(Require(typeof(MBInitialScreenBase),"OnFrameTick"),postfix:Method("MenuReady"));
    h.Patch(Require(typeof(Utilities),"EnableGlobalLoadingWindow"),prefix:Method("AllowWindow"));
    h.Patch(Require(typeof(LoadingWindow),"EnableGlobalLoadingWindow"),prefix:Method("AllowWindow"));
    DisableLegacy();
    try{Branding.Install(h);}catch(Exception ex){Log("Branding hook error: "+ex);} try{MenuStatus.Install(h);Log("BARC-only status and button filter active.");}catch(Exception ex){Log("Menu status hook error: "+ex);} installed=true;Log("Stock loading image provider installed; six gameplay images; legacy overlay removed.");
   }catch(Exception e){try{if(h!=null)h.UnpatchAll(Owner);}catch{} Log("Install failed: "+e);}
  }
  static void DisableLegacy(){h.Unpatch(Require(typeof(LoadingWindowWidget),"OnLateUpdate"),HarmonyPatchType.Postfix,"sc.loadout.art"); h.Unpatch(Require(typeof(LoadingWindowWidget),"UpdateImage"),HarmonyPatchType.All,"separatistcrisis.loadingart"); h.Unpatch(Require(typeof(GauntletDefaultLoadingWindowManager),"LoadImage"),HarmonyPatchType.All,"separatistcrisis.loadingart"); h.Unpatch(Require(typeof(LoadingWindowViewModel),"Update"),HarmonyPatchType.All,"separatistcrisis.loadingart");}
  protected override void OnBeforeInitialModuleScreenSetAsRoot(){base.OnBeforeInitialModuleScreenSetAsRoot();if(installed)try{DisableLegacy();}catch(Exception e){Log(e.Message);}}
  protected override void OnGameStart(Game g,IGameStarter s){ready=true;base.OnGameStart(g,s);}
  static void Count(ref int totalGenericImageCount){totalGenericImageCount=6;}
  static int Next(){if(Pos==6){for(int i=5;i>0;i--){int j=Rng.Next(i+1);int x=Bag[i];Bag[i]=Bag[j];Bag[j]=x;}if(Bag[0]==last){int x=Bag[0];Bag[0]=Bag[1];Bag[1]=x;}Pos=0;}return last=Bag[Pos++];}
  static Sprite Load(int i){
   if(Cache[i]!=null&&Cache[i].Texture.IsValid)return Cache[i];
   if(Loading[i])return null;
   Loading[i]=true;
   try{
    string file=i==6?"startup_runtime.png":"loadingscreen"+i.ToString("00")+".png";
    string path=Path.Combine(Art,file);
    var t=EngineTextureResource.LoadTextureFromPath(file,Art+Path.DirectorySeparatorChar);
    if(t==null||!t.IsValid||t.Width!=1920||t.Height!=1080)t=EngineTextureResource.CreateFromMemory(File.ReadAllBytes(path));
    if(t==null||!t.IsValid||t.Width!=1920||t.Height!=1080)throw new InvalidOperationException("Texture load failed: "+file);
    t.SetTextureAsAlwaysValid();t.PreloadTexture(true);
    Cache[i]=new RawSprite(Prefix+i,t);
    Log("Loaded "+file);
    return Cache[i];
   }catch(Exception e){if(!reported){reported=true;Log("Artwork failed: "+e);}return null;}
   finally{Loading[i]=false;}
  }
  static bool Image(ref string imageName){
   int i=ready?Next():6;
   var sprite=Load(i);
   if(sprite==null){customLoaded=false;return true;}
   current=i;
   var data=UIResourceManager.SpriteData;
   if(data!=null)data.Sprites[sprite.Name]=sprite;
   imageName=sprite.Name;customLoaded=true;
   Log("Native image provider selected "+(i==6?"clone startup":"gameplay "+i.ToString("00")));
   return false;
  }
  static bool Unload(){return !customLoaded;}
  static bool Lookup(string name,ref Sprite __result){
   if(!installed||String.IsNullOrEmpty(name))return true;
   int i=-1;
   if(name.StartsWith(Prefix,StringComparison.Ordinal)){
    int n;if(Int32.TryParse(name.Substring(Prefix.Length),out n)&&n>=0&&n<=6)i=n;
   }else if(name.StartsWith("loading_",StringComparison.Ordinal)){
    int n;if(Int32.TryParse(name.Substring(8),out n)&&n>=1&&n<=12)i=ready?current:6;
   }
   if(i<0||i>6)return true;
   var sprite=Load(i);
   if(sprite==null)return true;
   __result=sprite;return false;
  }
  static void AfterIntro(bool isFromSplashScreenVideo){
   if(ready)return;
   afterIntro=true;
   if(isFromSplashScreenVideo){
    try{LoadingWindow.DisableGlobalLoadingWindow();Utilities.DisableGlobalLoadingWindow();}catch(Exception e){Log(e.Message);}
    Log("Hammer intro finished; redundant startup loading windows suppressed.");
   }
  }
  static bool AllowWindow(){return !afterIntro||ready;}
  static void MenuReady(){ready=true;}
 }
}

