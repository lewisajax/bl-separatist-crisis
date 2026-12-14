using System;
using System.IO;
using Path=System.IO.Path;
using System.Globalization;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
namespace SWScopedReticle {
 public sealed class DirectAudio : MissionBehavior {
  public override MissionBehaviorType BehaviorType {get{return MissionBehaviorType.Other;}}
  static DirectAudio current;
  DirectWave output;
  float volume=1f,checkTime;
  bool reported;
  int fireId=-1,logs;
  public override void AfterStart(){
   base.AfterStart();
   try{
    string bin=Path.GetDirectoryName(typeof(Entry).Assembly.Location);
    string root=Path.Combine(Directory.GetParent(bin).Parent.FullName,"ModuleSounds","hemp_private");
    volume=ReadVolume();
    fireId=SoundEvent.GetEventIdFromString("swsc/hemp/droideka");
    output=new DirectWave(root);
    current=this;
   }catch(Exception e){Debug.Print("[Hemp direct audio] initialization failed: "+e.Message);}
  }
  static float ReadVolume(){
   try{
    string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"Mount and Blade II Bannerlord","Configs","engine_config.txt");
    float master=1f,sound=1f;bool disabled=false;
    foreach(string line in File.ReadAllLines(path)){var pair=line.Split('=');if(pair.Length!=2)continue;string key=pair[0].Trim();float v;if(!float.TryParse(pair[1].Trim(),NumberStyles.Float,CultureInfo.InvariantCulture,out v))continue;if(key=="master_volume")master=v;else if(key=="sound_volume")sound=v;else if(key=="disable_sound")disabled=v!=0;}
    return disabled?0f:Math.Max(0f,Math.Min(1f,master*sound));
   }catch{return 1f;}
  }
  public override void OnMissionTick(float dt){
   if(output==null)return;
   checkTime+=dt;
   if(!reported&&output.Ready){reported=true;Debug.Print("[Hemp direct audio] Windows PCM ready; families="+output.FamilyCount+" volume="+volume);}
   else if(!reported&&checkTime>4f){reported=true;Debug.Print("[Hemp direct audio] output status="+output.Status);}
   if(checkTime>3f&&reported){checkTime=0;volume=ReadVolume();}
  }
  public static bool Route(Mission m,string family,Vec3 pos,bool local){
   DirectAudio a=current;
   if(a==null||!Object.ReferenceEquals(a.Mission,m)||a.output==null||!a.output.Ready)return false;
   Agent player=m.MainAgent;
   if(player==null||!player.IsActive())return true;
   float d=local?0f:(pos-player.Position).Length;
   if(d>100f)return true;
   float gain=a.volume*(local?.95f:.58f/(1f+d/12f+d*d/1000f));
   bool ok=a.output.Enqueue(family,gain,local);
   if(local&&a.logs++<16)Debug.Print("[Hemp direct audio] local "+family+" queued="+ok);
   return ok;
  }
  public static bool DroidekaPrefix(int __0,Vec3 __1){ try {
   DirectAudio a=current;
   if(a==null||a.fireId<0||__0!=a.fireId)return true;
   Mission m=Mission.Current; if(m==null)return true;
   Agent p=m.MainAgent;bool local=p!=null&&(p.Position-__1).Length<4f;
   return !Route(m,"droideka",__1,local); } catch(Exception) { return true; }
  }
  void Close(){if(Object.ReferenceEquals(current,this))current=null;if(output!=null){output.Dispose();output=null;}}
  protected override void OnEndMission(){Close();base.OnEndMission();}
  public override void OnRemoveBehavior(){Close();base.OnRemoveBehavior();}
 }
}
