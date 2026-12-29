using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.JediSabers {
 public sealed class Entry : MBSubModuleBase {
  protected override void OnSubModuleLoad() {
   base.OnSubModuleLoad();
   foreach(var a in AppDomain.CurrentDomain.GetAssemblies())
    if(a.GetName().Name=="SeparatistCrisis"){Register(a);return;}
   SaberAudioSafety.Log("Core not loaded");
  }
  public static bool Register(Assembly core){
   var t=core.GetType("SeparatistCrisis.Behaviors.SCEquipmentCatalog");
   var f=t?.GetField("ConversionItems",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic);
   if(!(f?.GetValue(null) is HashSet<string> ids))return false;
   ids.Add("sc_force_saber_blue");ids.Add("sc_force_saber_green");ids.Add("sc_force_saber_yellow");
   SaberAudioSafety.Install(core);return true;
  }
  public override void OnMissionBehaviorInitialize(Mission mission){
   base.OnMissionBehaviorInitialize(mission);
   if(mission!=null && SaberAudioSafety.Installed && mission.GetMissionBehavior<SaberLifetime>()==null)
    mission.AddMissionBehavior(new SaberLifetime());
  }
 }
 internal sealed class SaberLifetime : MissionLogic {
  public override void OnEarlyAgentRemoved(Agent affectedAgent,Agent affectorAgent,AgentState agentState,KillingBlow blow){
   SaberAudioSafety.RemoveAgent(Mission,affectedAgent);
   base.OnEarlyAgentRemoved(affectedAgent,affectorAgent,agentState,blow);
  }
  public override void OnEndMissionInternal(){SaberAudioSafety.End(Mission);base.OnEndMissionInternal();}
  public override void OnRemoveBehavior(){SaberAudioSafety.End(Mission);base.OnRemoveBehavior();}
  public override void OnMissionStateFinalized(){SaberAudioSafety.End(Mission);base.OnMissionStateFinalized();}
 }
 internal static class SaberAudioSafety {
  private static FieldInfo idleField,soundField,humField;
  private static MethodInfo delayedReset,wielding;
  private static Type saberType;
  internal static bool Installed{get;private set;}
  private sealed class State {
   public State(){}
   public bool Closed;
   public readonly Dictionary<Agent,Action> Handlers=new Dictionary<Agent,Action>();
  }
  private static readonly ConditionalWeakTable<object,State> states=new ConditionalWeakTable<object,State>();
  internal static void Log(string s){Debug.Print("[SC Saber Audio] "+s,0,(Debug.DebugColor)12,17592186044416uL);}
  internal static void Install(Assembly core){
   if(Installed)return;
   var h=new Harmony("separatistcrisis.saber.audio-lifetime");
   try{
    saberType=core.GetType("SeparatistCrisis.Behaviors.LightsaberBehavior",true);
    idleField=AccessTools.Field(saberType,"idleSaberSoundsAgents");
    soundField=AccessTools.Field(saberType,"ls");
    humField=soundField==null?null:AccessTools.Field(soundField.FieldType,"saberHum");
    delayedReset=AccessTools.Method(saberType,"DelayedStop2");
    wielding=AccessTools.Method(saberType,"IsWieldingLightsaber");
    if(idleField==null||humField==null||delayedReset==null||wielding==null)throw new InvalidOperationException("Saber audio fields changed");
    Patch(h,"DelayedStop",nameof(NoDelayedNativeStop));
    Patch(h,"PlaySound",nameof(OneShot));
    Patch(h,"PlaySoundWithDelay",nameof(OneShotWithDelay));
    Patch(h,"SaberIdleHumHandler",nameof(HumTick));
    Patch(h,"OnAgentBuild",nameof(BuildBefore),nameof(BuildAfter));
    Installed=true;Log("V15 mission-scoped audio cleanup installed");
   }catch(Exception e){h.UnpatchAll(h.Id);Log("Patch failed: "+e);}
  }
  private static void Patch(Harmony h,string original,string pre,string post=null){
   var target=AccessTools.Method(saberType,original);
   var pm=AccessTools.Method(typeof(SaberAudioSafety),pre);
   var qm=post==null?null:AccessTools.Method(typeof(SaberAudioSafety),post);
   if(target==null||pm==null||(post!=null&&qm==null))throw new MissingMethodException(original);
   h.Patch(target,new HarmonyMethod(pm),qm==null?null:new HarmonyMethod(qm));
  }
  private static Dictionary<Agent,SoundEvent> Sounds(object instance)=>(Dictionary<Agent,SoundEvent>)idleField.GetValue(instance);
  private static void StopHum(SoundEvent ev){
   if(ev==null)return;
   try{
    if(!ev.IsValid)return;
    // Stop invalidates the native ID; do not call Release on that invalid ID.
    if(ev.IsPlaying()||ev.IsPaused())ev.Stop();else ev.Release();
   }catch(Exception e){Log("Hum cleanup: "+e.Message);}
  }
  public static bool BuildBefore(object __instance,Agent agent,out Action __state){
   __state=agent?.OnAgentWieldedItemChange;
   return agent!=null&&!states.GetOrCreateValue(__instance).Closed;
  }
  public static void BuildAfter(object __instance,Agent agent,Action __state){
   if(agent==null)return;
   var st=states.GetOrCreateValue(__instance);if(st.Closed)return;
   var before=new List<Delegate>(__state?.GetInvocationList()??Array.Empty<Delegate>());
   Action added=null;
   foreach(var d in agent.OnAgentWieldedItemChange?.GetInvocationList()??Array.Empty<Delegate>()){
    int idx=before.IndexOf(d);if(idx>=0){before.RemoveAt(idx);continue;}
    added+=(Action)d;
   }
   if(added!=null){st.Handlers.TryGetValue(agent,out var prior);st.Handlers[agent]=prior+added;}
  }
  private static void Remove(object instance,Agent agent){
   if(agent==null)return;
   var st=states.GetOrCreateValue(instance);
   if(st.Handlers.TryGetValue(agent,out var handler)){
    st.Handlers.Remove(agent);
    try{agent.OnAgentWieldedItemChange-=handler;}catch(Exception e){Log("Wield callback cleanup: "+e.Message);}
   }
   var sounds=Sounds(instance);
   if(sounds!=null&&sounds.TryGetValue(agent,out var ev)){sounds.Remove(agent);StopHum(ev);}
  }
  private static List<MissionBehavior> Behaviors(Mission mission){
   var list=new List<MissionBehavior>();
   if(mission?.MissionBehaviors!=null&&saberType!=null)
    foreach(var b in mission.MissionBehaviors)if(b!=null&&saberType.IsInstanceOfType(b))list.Add(b);
   return list;
  }
  internal static void RemoveAgent(Mission mission,Agent agent){foreach(var b in Behaviors(mission))Remove(b,agent);}
  internal static void End(Mission mission){
   foreach(var b in Behaviors(mission)){
    var st=states.GetOrCreateValue(b);if(st.Closed)continue;st.Closed=true;
    foreach(var agent in new List<Agent>(st.Handlers.Keys))Remove(b,agent);
    var sounds=Sounds(b);
    if(sounds!=null){foreach(var ev in new List<SoundEvent>(sounds.Values))StopHum(ev);sounds.Clear();}
    Log("V15 mission saber hum stopped");
   }
  }
  public static bool NoDelayedNativeStop()=>false;
  private static void Emit(string soundID,Mission m,Agent a){
   if(m!=null&&m==Mission.Current&&a!=null&&a.IsActive()){
    int id=SoundEvent.GetEventIdFromString(soundID);if(id>=0)m.MakeSound(id,a.Position,false,false,-1,-1);
   }
  }
  public static bool OneShot(object __instance,string soundID,Mission m,Agent targetAgent){if(!states.GetOrCreateValue(__instance).Closed)Emit(soundID,m,targetAgent);return false;}
  public static bool OneShotWithDelay(object __instance,string soundID,Mission m,Agent targetAgent,int delaySeconds,bool saberState){
   if(!states.GetOrCreateValue(__instance).Closed){Emit(soundID,m,targetAgent);delayedReset.Invoke(__instance,new object[]{delaySeconds,saberState});}return false;
  }
  public static bool HumTick(object __instance){
   var st=states.GetOrCreateValue(__instance);if(st.Closed)return false;
   var mission=((MissionBehavior)__instance).Mission;
   if(mission==null||mission!=Mission.Current)return false;
   var sounds=Sounds(__instance);if(sounds==null||sounds.Count==0)return false;
   string hum=(string)humField.GetValue(soundField.GetValue(__instance));
   foreach(var a in new List<Agent>(sounds.Keys)){
    var ev=sounds[a];
    if(a==null||!a.IsActive()||!(bool)wielding.Invoke(__instance,new object[]{a})){
     sounds.Remove(a);StopHum(ev);continue;
    }
    if(ev==null||!ev.IsValid){
     int id=SoundEvent.GetEventIdFromString(hum);
     if(id<0){sounds.Remove(a);continue;}
     ev=sounds[a]=SoundEvent.CreateEvent(id,mission.Scene);
    }
    if(ev!=null&&ev.IsValid){
     ev.SetPosition(a.Position);
     if(ev.IsPaused())ev.Resume();else if(!ev.IsPlaying())ev.Play();
    }
   }
   return false;
  }
 }
}

