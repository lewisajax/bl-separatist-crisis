using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;
using TD = TaleWorlds.TwoDimension;
namespace SCRegionalClones {
 internal sealed class CultureSprite : TD.Sprite {
  readonly TD.Texture texture;
  public CultureSprite(string name, TD.Texture t,int w,int h):base(name,w,h,TD.SpriteNinePatchParameters.Empty){texture=t;}
  public override TD.Texture Texture => texture;
  public override Vec2 GetMinUvs()=>Vec2.Zero;
  public override Vec2 GetMaxUvs()=>Vec2.One;
 }
 internal sealed class CultureHudModel : ViewModel {}
 internal static class HudArt {
  static readonly Dictionary<string,TD.Sprite> cache=new Dictionary<string,TD.Sprite>();
  internal static string Dir(string folder)=>Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(HudArt).Assembly.Location),"..","..","GUI",folder));
  internal static TD.Sprite Load(string key,string folder="ReferenceHUD"){
   var id=folder+"/"+key;
   if(cache.TryGetValue(id,out var found))return found;
   var dir=Dir(folder); if(!File.Exists(Path.Combine(dir,key+".png")))return null;
   var tex=TaleWorlds.Engine.Texture.LoadTextureFromPath(key+".png",dir);
   if(tex==null||!tex.IsValid)return null;
   var sprite=new CultureSprite("sc_ref_"+key,new TD.Texture(new EngineTexture(tex)),Math.Max(1,tex.Width),Math.Max(1,tex.Height));
   cache[id]=sprite;return sprite;
  }
  internal static void Clear(){cache.Clear();}
 }
 public sealed class CultureHudBehavior : MissionLogic {
  GauntletLayer layer; GauntletMovieIdentifier movie; ScreenBase screen;
  Widget panel,ring,ability,dimBlaster,dimJet,fuelTrack,fuel;
  TextWidget number; string theme; float next; bool failed;
  static readonly BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
  static object Field(object o,string n)=>o?.GetType().GetField(n,flags)?.GetValue(o);
  static object Prop(object o,string n)=>o?.GetType().GetProperty(n,flags)?.GetValue(o);
  internal bool IsReady=>panel!=null&&panel.IsVisible&&!failed;
  internal static string Theme(string id) {
   switch(id) {
    case "republic":case "jedi":case "212_battalion":case "104_battalion":case "501_legion":case "327_star":case "21_nova":case "9_assault":case "91_recon":case "kamino":return "republic";
    case "separatist":case "geonosis":return "separatist";
    case "new_mandalorians":case "death_watch":return "mandalorian";
    default:return "neutral";
   }
  }
  static Widget Child(Widget w,string id)=>w.FindChild(id,true);
  void Open(Agent a) {
   screen=ScreenManager.TopScreen;
   if(screen==null||screen.GetType().Name.IndexOf("MissionScreen",StringComparison.Ordinal)<0){screen=null;return;}
   var culture=Campaign.Current!=null?Hero.MainHero?.Culture?.StringId:a.Character?.Culture?.StringId;
   theme=Theme(culture);
   var frame=HudArt.Load(theme);var br=HudArt.Load("dim_blaster");var jt=HudArt.Load("dim_jetpack");
   if(frame==null||br==null||jt==null)throw new InvalidOperationException("HUD art unavailable");
   layer=new GauntletLayer("SC Reference HUD", 21,false);
   movie=layer.LoadMovie("SCCultureHUD",new CultureHudModel());
   panel=Child(movie.Movie.RootWidget,"CulturePanel");
   Child(panel,"Frame").Sprite=frame;ring=Child(panel,"Ring");ability=Child(panel,"Ability");
   dimBlaster=Child(panel,"DimBlaster");dimBlaster.Sprite=br;dimJet=Child(panel,"DimJetpack");dimJet.Sprite=jt;
   fuelTrack=Child(panel,"FuelTrack");fuel=Child(panel,"Fuel");number=(TextWidget)Child(panel,"Countdown");
   screen.AddLayer(layer);
  }
  void Ring(int lit) {
   lit=Math.Max(0,Math.Min(12,lit));
   var s=HudArt.Load(theme+"_ring_"+lit);if(s!=null&&ring.Sprite!=s)ring.Sprite=s;
  }
  void Ability(string key,bool active,int remaining) {
   var icon=key=="choke"?HudArt.Load("sc_force_choke","ForceIcons"):key=="lightning"?HudArt.Load("sc_force_lightning","ForceIcons"):HudArt.Load(key);
   if(icon==null)icon=HudArt.Load(theme=="republic"?"push":"support");
   ability.Sprite=icon;ability.AlphaFactor=active?(remaining>0?.34f:1f):.24f;
   number.Text=remaining>0?remaining.ToString():"";number.IsVisible=remaining>0;
  }
  public override void OnMissionTick(float dt) {
   if(failed)return;
   next-=dt;if(next>0)return;next=.08f;
   try {
    var a=Mission.MainAgent;
    if(Mission.Mode!=MissionMode.Battle||a==null||!a.IsActive()){if(panel!=null)panel.IsVisible=false;return;}
    if(layer==null)Open(a);if(panel==null)return;
    panel.IsVisible=true;
    string key=theme=="republic"?"push":"support";bool active=false;int remaining=0,lit=0;
    try {
     var t=AccessTools.TypeByName("SeparatistCrisis.Force.ForceRuntime");
     var p=AccessTools.TypeByName("SeparatistCrisis.Force.Powers");
     var args=new object[]{Mission,-1,0};
     var m=t?.GetMethod("GetHud",flags);
     if(m!=null&&(bool)m.Invoke(null,args)){
      var selected=(int)args[1];remaining=Math.Max(0,(int)args[2]);
      if(selected>=0&&selected<=2){
       key=selected==0?"push":selected==1?"choke":"lightning";active=true;
       var durations=(float[])p?.GetField("Cooldown",flags)?.GetValue(null);
       lit=remaining<=0?12:durations!=null&&selected<durations.Length&&durations[selected]>0?(int)Math.Ceiling(remaining/durations[selected]*12):0;
      }
     }else{
      foreach(var behavior in Mission.MissionBehaviors){
       if(behavior.GetType().FullName!="SeparatistCrisis.GunshipTest.GunshipLogic")continue;
       var radio=Field(behavior,"radioHud");if(Prop(radio,"IsVisible") is bool visible&&visible){
        active=true;key="support";var text=Convert.ToString(Prop(radio,"CooldownText"))??"";
        int.TryParse(text.Trim().TrimEnd('s','S'),out remaining);lit=remaining>0?0:12;
       }break;
      }
     }
    }catch{}
    Ring(lit);Ability(key,active,remaining);
    bool auto=false;
    try{
     var f=AccessTools.TypeByName("SCRapidFire.FireControl");var k=f?.GetMethod("Kind",flags);
     auto=k!=null&&Convert.ToInt32(k.Invoke(null,new object[]{a}))>0&&f.GetField("enabled",flags)?.GetValue(null) is bool en&&en;
    }catch{}
    dimBlaster.IsVisible=!auto;
    bool hasJet=false;float ratio=0f;
    try{
     foreach(var behavior in Mission.MissionBehaviors){
      if(behavior.GetType().Name!="JetpackBehavior")continue;
      var jets=Field(behavior,"_jets") as IDictionary;
      if(jets!=null&&jets.Contains(a.Index)){
       var j=jets[a.Index];var amount=Convert.ToSingle(Field(j,"Fuel"));var max=Convert.ToSingle(Field(Field(behavior,"_t"),"FuelMax"));
       if(max>0){hasJet=true;ratio=Math.Max(0f,Math.Min(1f,amount/max));}
      }break;
     }
    }catch{}
    dimJet.IsVisible=!hasJet;fuelTrack.IsVisible=hasJet;fuel.IsVisible=hasJet&&ratio>0;fuel.SuggestedWidth=58f*ratio;
   }catch(Exception ex){failed=true;try{TaleWorlds.Library.Debug.Print("[SC Reference HUD] "+ex.ToString());}catch{}Close();}
  }
  void Close(){try{if(layer!=null){if(movie!=null)layer.ReleaseMovie(movie);screen?.RemoveLayer(layer);}}catch{}layer=null;movie=null;panel=null;screen=null;}
  public override void OnRemoveBehavior(){Close();base.OnRemoveBehavior();}
  public override void OnMissionStateFinalized(){Close();base.OnMissionStateFinalized();}
 }
}