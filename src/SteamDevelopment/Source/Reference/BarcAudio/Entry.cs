using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
namespace SeparatistCrisis.BarcAudio {
 public sealed class Entry:MBSubModuleBase {
  public override void OnMissionBehaviorInitialize(Mission m){
   base.OnMissionBehaviorInitialize(m);
   MissionBehavior old=null;
   foreach(var b in m.MissionBehaviors)if(b.GetType().FullName=="SWScopedReticle.EngineAudio")old=b;
   if(old==null)return;
   m.RemoveMissionBehavior(old);
   m.AddMissionBehavior(new Engines());
   Debug.Print("[SC BARC] Event tracking enabled");
  }
 }
 public sealed class Engines:MissionLogic {
  readonly List<Agent> tracked=new List<Agent>();
  readonly Agent[] near=new Agent[8];
  readonly float[] distance=new float[8];
  readonly Agent[] owners=new Agent[8];
  readonly SoundEvent[] sounds=new SoundEvent[8];
  readonly int[] bands=new int[8], ids=new int[4];
  readonly float[] retry=new float[8], changed=new float[8];
  static readonly float[] borders={0.5f,4f,8f};
  float time,acc; bool initialized,failed;
  public override void OnAgentBuild(Agent a,Banner banner){
   if(a!=null && a.IsMount && a.Monster!=null && a.Monster.StringId=="swsc_barc_speeder_monster" && !tracked.Contains(a))tracked.Add(a);
  }
  void Forget(Agent a){
   if(tracked.Count==0||!tracked.Remove(a))return;
   for(int i=0;i<8;i++){if(owners[i]==a)Release(i);if(near[i]==a)near[i]=null;}
  }
  public override void OnAgentRemoved(Agent a,Agent killer,AgentState state,KillingBlow blow){Forget(a);}
  public override void OnAgentDeleted(Agent a){Forget(a);}
  void Release(int i){
   var sound=sounds[i];sounds[i]=null;owners[i]=null;
   try{if(sound!=null && sound.IsValid)sound.Release();}catch(Exception){}
  }
  void Clear(){for(int i=0;i<8;i++){Release(i);near[i]=null;}}
  public override void OnClearScene(){Clear();tracked.Clear();base.OnClearScene();}
  public override void OnRemoveBehavior(){Clear();tracked.Clear();base.OnRemoveBehavior();}
  protected override void OnEndMission(){Clear();tracked.Clear();base.OnEndMission();}
  public static int Band(float speed,int old){
   int n=old<0?0:old; float margin=old<0?0:0.5f;
   while(n<3 && speed>borders[n]+margin)n++;
   while(n>0 && speed<borders[n-1]-margin)n--;
   return n;
  }
  public override void OnMissionTick(float dt){
   if(failed||tracked.Count==0||dt<=0)return;
   time+=dt;acc+=dt;if(acc<0.2f)return;acc=0;
   try{UpdateSounds();}catch(Exception e){failed=true;Clear();Debug.Print("[SC BARC] "+e.Message);}
  }
  void UpdateSounds(){
   var player=Mission.MainAgent;
   if(player==null||!player.IsActive()){Clear();return;}
   if(!initialized){for(int i=0;i<4;i++)ids[i]=SoundEvent.GetEventIdFromString("swsc/barc/recorded_hum_"+i);initialized=true;}
   var origin=player.Position;int count=0;
   Array.Clear(near,0,8);
   foreach(var a in tracked){
    if(!a.IsActive())continue;
    var rider=a.RiderAgent;if(rider==null||!rider.IsActive())continue;
    float d=rider==player?-1f:(a.Position-origin).LengthSquared;
    if(d>=3600f)continue;
    int k=count;while(k>0 && d<distance[k-1]){if(k<8){near[k]=near[k-1];distance[k]=distance[k-1];}k--;}
    if(k<8){near[k]=a;distance[k]=d;if(count<8)count++;}
   }
   for(int i=0;i<8;i++)if(owners[i]!=null && Array.IndexOf(near,owners[i])<0)Release(i);
   for(int j=0;j<count;j++){
    var a=near[j];int i=Array.IndexOf(owners,a);
    bool fresh=i<0;if(fresh)i=Array.IndexOf(owners,null);
    int band=Band(a.GetCurrentVelocity().Length,fresh?-1:bands[i]);
    if(!fresh && time-changed[i]<0.35f)band=bands[i];
    if(fresh||band!=bands[i]){Release(i);owners[i]=a;bands[i]=band;changed[i]=retry[i]=time;}
    var pos=a.Position;pos.z++;
    var loop=sounds[i];
    if(loop!=null && (!loop.IsValid||!loop.IsPlaying())){Release(i);owners[i]=a;loop=null;}
    if(loop!=null){loop.SetPosition(pos);continue;}
    if(time<retry[i]||ids[band]<0)continue;
    retry[i]=time+0.6f;
    loop=sounds[i]=SoundEvent.CreateEvent(ids[band],Mission.Scene);
    if(loop==null||!loop.IsValid)continue;
    loop.SetPosition(pos);if(!loop.Play()){Release(i);owners[i]=a;}
   }
  }
 }
}
