using System;
using System.IO;
using TaleWorlds.MountAndBlade;
namespace SWTC.Sound {
 public sealed class WalkerEntry : MBSubModuleBase {
  static void Register<T>(Mission m,string file,Func<Feature,Settings,T> create) where T:MissionBehavior {
   var f=new Feature(file,Path.Combine(Swtc.ModuleDir,file+".log"));
   try {
    var s=Swtc.ReadSettings(file+".txt");
    if(s!=null && s.B("enabled",false) && m.GetMissionBehavior<T>()==null) m.AddMissionBehavior(create(f,s));
   } catch(Exception e){f.Fail("Register",e);}
  }
  public override void OnMissionBehaviorInitialize(Mission m) {
   if(m==null || Swtc.InEditor())return;
   Register(m,"sw_walker_rig",(f,s)=>new WalkerRigBehavior(f,s));
   Register(m,"sw_atrt_gun",(f,s)=>new AtrtGunBehavior(f,s));
   Register(m,"sw_walker_hull",(f,s)=>new WalkerHullBehavior(f,s));
   if(File.Exists(Path.Combine(Swtc.ModuleDir,"ModuleData","sw_explosives.txt")) && m.GetMissionBehavior<ExplosiveBehavior>()==null) m.AddMissionBehavior(new ExplosiveBehavior());
  }
 }
}
