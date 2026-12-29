using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;
namespace SCRegionalClones {
 public static class PresentationHooks {
  static MethodInfo finalizeForce;static bool achievementHook;
  public static void Install(){InstallAchievementAndMessages();InstallForce();}
  public static void InstallForce(){
   try{
    var f=Type.GetType("SeparatistCrisis.Force.ForceHud, SeparatistCrisis.Force",false);
    finalizeForce=f==null?null:AccessTools.Method(f,"FinalizeScreen");
    var tick=f==null?null:AccessTools.Method(f,"ScreenTick");
    if(tick!=null&&finalizeForce!=null)new Harmony("sc.reference.presentation.v18").Patch(tick,prefix:new HarmonyMethod(typeof(PresentationHooks),nameof(ForcePrefix)));
   }catch{}
  }
  public static void InstallAchievementAndMessages(){
   var h=new Harmony("sc.reference.presentation.v18");
   try{
    var t=Type.GetType("SCCity.GalacticAchievements, SCCityServices",false);
    var check=t==null?null:AccessTools.DeclaredMethod(t,"Check",new[]{typeof(string)});
    if(check!=null){
     h.Patch(check,prefix:new HarmonyMethod(typeof(AchievementToast),nameof(AchievementToast.BeforeCheck)),postfix:new HarmonyMethod(typeof(AchievementToast),nameof(AchievementToast.AfterCheck)),finalizer:new HarmonyMethod(typeof(AchievementToast),nameof(AchievementToast.CheckFinalizer)));
     achievementHook=true;
    }
   }catch{}
   try{
    var message=AccessTools.Method(typeof(InformationManager),"DisplayMessage",new[]{typeof(InformationMessage)});
    if(message!=null)h.Patch(message,prefix:new HarmonyMethod(typeof(PresentationHooks),nameof(MessagePrefix)));
   }catch{}
  }
  public static bool ForcePrefix(object __0){
   try{
    if(Mission.Current?.GetMissionBehavior<CultureHudBehavior>()?.IsReady==true){
     finalizeForce.Invoke(null,new[]{__0});return false;
    }
   }catch{}
   return true;
  }
  internal static int FireNoticeKind(string text){
   if(text=="Rapid fire: ON"||text=="Rapid fire: OFF")return 2;
   if(text=="Rapid fire is available on eligible blasters.")return 1;
   return 0;
  }
  public static bool MessagePrefix(InformationMessage message){
   if(message==null)return true;
   int mode=FireNoticeKind(message.Information);
   if(mode>0){
    if(mode==2)try{SoundEvent.PlaySound2D("event:/ui/panels/siege/engine_click");}catch{}
    return false;
   }
   if(achievementHook&&AchievementToast.Capturing&&message.Information!=null&&message.Information.StartsWith("Achievement unlocked: ",StringComparison.Ordinal))return false;
   return true;
  }
 }
 public static class AchievementToast {
  sealed class Earned {public string Id,Name,Description,Category,Tier;}
  static readonly Queue<Earned> queue=new Queue<Earned>();
  static Earned current;static float elapsed; [ThreadStatic] static int captureDepth; internal static bool Capturing=>captureDepth>0;
  static GauntletLayer layer;static GauntletMovieIdentifier movie;static ScreenBase screen;static Widget panel;
  static TextWidget title,description;static Widget icon;
  static readonly BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
  static object Field(object o,string key)=>o?.GetType().GetField(key,flags)?.GetValue(o);
  static string Text(object o,string key)=>Convert.ToString(Field(o,key))??"";
  public static void BeforeCheck(object __instance,out HashSet<string> __state){
   __state=null;
   try{var unlocked=Field(__instance,"unlocked") as HashSet<string>;if(unlocked!=null){__state=new HashSet<string>(unlocked,StringComparer.Ordinal);captureDepth++;}}catch{}
  }
  public static void AfterCheck(object __instance,HashSet<string> __state){
   if(__state==null)return;
   try{
    var unlocked=Field(__instance,"unlocked") as HashSet<string>;var defs=Field(__instance,"definitions") as IEnumerable;
    if(unlocked==null||defs==null)return;
    foreach(var d in defs){
     string id=Text(d,"Id");
     if(!unlocked.Contains(id)||__state.Contains(id))continue;
     queue.Enqueue(new Earned{Id=id,Name=Text(d,"Name"),Description=Text(d,"Description"),Category=Text(d,"Category"),Tier=Text(d,"Tier")});
    }
   }catch{}
  }
  public static Exception CheckFinalizer(Exception __exception,HashSet<string> __state){if(__state!=null)captureDepth=Math.Max(0,captureDepth-1);return __exception;}
  internal static int PendingCount=>queue.Count;
  static void Open(ScreenBase target){
   screen=target;layer=new GauntletLayer("SC Achievement Toast",100,false);
   movie=layer.LoadMovie("SCAchievementToast",new CultureHudModel());
   panel=movie.Movie.RootWidget.FindChild("Toast",true);title=(TextWidget)panel.FindChild("Title",true);description=(TextWidget)panel.FindChild("Description",true);icon=panel.FindChild("Icon",true);
   screen.AddLayer(layer);
  }
  static void Draw(){
   title.Text=current.Name;description.Text=current.Description;
   var art=HudArt.Load("ach_"+current.Category+"_"+current.Tier)??HudArt.Load("ach_Secrets_Gold");
   icon.Sprite=art;icon.IsVisible=art!=null;
  }
  internal static void Tick(float dt){
   if(Campaign.Current==null)return;
   try{
    var top=ScreenManager.TopScreen;
    if(top==null||top.GetType().Name.IndexOf("Loading",StringComparison.OrdinalIgnoreCase)>=0){CloseLayer();return;}
    if(screen!=null&&!ReferenceEquals(screen,top))CloseLayer();
    if(current==null&&queue.Count>0){current=queue.Dequeue();elapsed=0;}
    if(current==null){CloseLayer();return;}
    if(layer==null){Open(top);Draw();}
    elapsed+=Math.Min(Math.Max(dt,0),.1f);
    float alpha=Math.Min(1f,Math.Min(elapsed/.25f,(5f-elapsed)/.45f));panel.AlphaFactor=Math.Max(0,alpha);panel.PositionYOffset=-20f*(1f-Math.Max(0,alpha));
    if(elapsed>=5f){current=null;elapsed=0;CloseLayer();}
   }catch{
    if(current!=null){try{InformationManager.DisplayMessage(new InformationMessage("Achievement earned: "+current.Name+" â€” "+current.Description));}catch{}}
    current=null;elapsed=0;CloseLayer();
   }
  }
  static void CloseLayer(){
   try{if(layer!=null){screen?.RemoveLayer(layer);if(movie!=null)layer.ReleaseMovie(movie);}}catch{}
   layer=null;movie=null;panel=null;screen=null;title=null;description=null;icon=null;
  }
  internal static void Reset(){CloseLayer();queue.Clear();current=null;elapsed=0;}
 }
}


