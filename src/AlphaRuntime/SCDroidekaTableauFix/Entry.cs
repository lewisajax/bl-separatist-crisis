using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Tableaus;

namespace SCDroidekaTableauFix {
 public sealed class Entry : MBSubModuleBase {
  protected override void OnSubModuleLoad(){
   base.OnSubModuleLoad();
   var h=new Harmony("sc.droideka.independent.tableau");
   try{
    var legacy=AccessTools.TypeByName("SCDroidekaPreview.Entry");
    if(legacy==null)throw new TypeLoadException("SCDroidekaPreview.Entry");
    Render.Attach=(Action<GameEntity,Scene,float>)Delegate.CreateDelegate(typeof(Action<GameEntity,Scene,float>),AccessTools.Method(legacy,"Attach",new[]{typeof(GameEntity),typeof(Scene),typeof(float)}));
    var tick=AccessTools.Method(typeof(CharacterTableau),"OnTick",new[]{typeof(float)});
    var finish=AccessTools.Method(typeof(CharacterTableau),"OnFinalize",Type.EmptyTypes);
    var create=AccessTools.Method(typeof(AgentVisuals),"Create",new[]{typeof(AgentVisualsData),typeof(string),typeof(bool),typeof(bool),typeof(bool)});
    var refresh=AccessTools.Method(typeof(AgentVisuals),"Refresh",new[]{typeof(bool),typeof(AgentVisualsData),typeof(bool)});
    var oldCreate=AccessTools.Method(legacy,"VisualPostfix");
    var oldRefresh=AccessTools.Method(legacy,"RefreshPostfix");
    if(tick==null||finish==null||create==null||refresh==null||oldCreate==null||oldRefresh==null)throw new MissingMethodException("Droideka tableau hooks");
    foreach(string field in new[]{"_equipment","_tableauScene","_initialSpawnFrame","_mainCharacterRotation","_charStringId","_agentVisuals","_oldAgentVisuals","_isFinalized"})
     if(AccessTools.Field(typeof(CharacterTableau),field)==null)throw new MissingFieldException(field);
    h.Patch(tick,postfix:new HarmonyMethod(typeof(Render),nameof(Render.Tick)));
    h.Patch(finish,prefix:new HarmonyMethod(typeof(Render),nameof(Render.FinalizeTableau)));
    // Suppress only the obsolete full-size paths; leave thumbnail and banner hooks intact.
    h.Patch(oldCreate,prefix:new HarmonyMethod(typeof(Render),nameof(Render.SkipLegacy)));
    h.Patch(oldRefresh,prefix:new HarmonyMethod(typeof(Render),nameof(Render.SkipLegacy)));
    Debug.Print("[SC Droideka Tableau] Independent scene preview installed.");
   }catch(Exception ex){h.UnpatchAll(h.Id);Debug.Print("[SC Droideka Tableau] Installation rolled back: "+ex);}
  }
 }
 public static class Render {
  internal static Action<GameEntity,Scene,float> Attach;
  sealed class State { public GameEntity Root; public WeakGameEntity Weak; public Scene Scene; public bool Failed; }
  static readonly ConditionalWeakTable<CharacterTableau,State> States=new ConditionalWeakTable<CharacterTableau,State>();
  static bool logged;
  public static bool SkipLegacy()=>false;
  static void Error(Exception ex){if(!logged){logged=true;Debug.Print("[SC Droideka Tableau] "+ex);}}
  static bool Match(Equipment equipment,string id){
   return string.Equals(id,"separatist_droideka_test",StringComparison.OrdinalIgnoreCase)||
    equipment!=null&&equipment[EquipmentIndex.Body].Item?.StringId=="dka_frame";
  }
  static void Remove(State s){
   if(s.Root!=null&&s.Weak.IsValid){s.Root.SetVisibilityExcludeParents(false);s.Root.Remove(100);}
   s.Root=null;s.Weak=default;s.Scene=null;s.Failed=false;
  }
  static void ShowTree(GameEntity e){
   e.SetVisibilityExcludeParents(true);
   for(int i=0;i<e.ChildCount;i++){var c=e.GetChild(i);if(c!=null)ShowTree(c);}
  }
  public static void Tick(CharacterTableau __instance,Equipment ____equipment,Scene ____tableauScene,MatrixFrame ____initialSpawnFrame,float ____mainCharacterRotation,string ____charStringId,AgentVisuals ____agentVisuals,AgentVisuals ____oldAgentVisuals,bool ____isFinalized){
   if(____isFinalized)return;
   if(!Match(____equipment,____charStringId)){
    if(States.TryGetValue(__instance,out var previous)){try{Remove(previous);}catch(Exception ex){Error(ex);}States.Remove(__instance);}
    return;
   }
   if(____tableauScene==null||____agentVisuals==null)return;
   var s=States.GetValue(__instance,_=>new State());
   try{
    if(s.Scene!=null&&s.Scene!=____tableauScene)Remove(s);
    if(s.Failed)return; if(s.Root!=null&&!s.Weak.IsValid){s.Root=null;s.Scene=null;s.Failed=true;return;}
    if(s.Root==null){
     s.Scene=____tableauScene;
     s.Root=GameEntity.CreateEmpty(____tableauScene,false,false,false);
     s.Weak=s.Root.WeakEntity;s.Root.Name="sc_droideka_independent_preview";
     Attach(s.Root,____tableauScene,1.05f);
     if(s.Root.ChildCount==0)throw new InvalidOperationException("Droideka pose returned no meshes");
     ShowTree(s.Root);
     s.Root.CheckResources(true,true);
     Debug.Print("[SC Droideka Tableau] Independent full-size preview created.");
    }
    var frame=____initialSpawnFrame;
    frame.rotation.RotateAboutUp(____mainCharacterRotation);
    s.Root.SetGlobalFrame(in frame,true);
    s.Root.SetVisibilityExcludeParents(true);
    // Original body is only suppressed when a replacement has been created successfully.
    ____agentVisuals.SetVisible(false);
    ____oldAgentVisuals?.SetVisible(false);
   }catch(Exception ex){
    try{Remove(s);}catch(Exception cleanup){Error(cleanup);}
    s.Failed=true;Error(ex);
   }
  }
  public static void FinalizeTableau(CharacterTableau __instance){
   // Native CharacterTableau.OnFinalize owns scene destruction; never remove native entities during teardown.
   States.Remove(__instance);
  }
 }
}