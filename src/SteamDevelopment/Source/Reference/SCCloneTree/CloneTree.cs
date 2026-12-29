using HarmonyLib;
using TaleWorlds.MountAndBlade;
using System;
namespace SCCloneTree{
 public class Entry:MBSubModuleBase{
  static readonly string[] ranks={"sc_clone_fresh_recruit","republic_clone_recruit","republic_clone_trooper","republic_clone_corporal","republic_clone_sergeant","republic_clone_veteran"};
  protected override void OnSubModuleLoad(){
   base.OnSubModuleLoad();
   if(typeof(Entry).Assembly.Location.IndexOf("wEditor",StringComparison.OrdinalIgnoreCase)>=0)return;
   try{
    var t=AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCRecruitmentPools");
    var m=AccessTools.Method(t,"SelectId",new[]{typeof(string),typeof(int),typeof(int)});
    new Harmony("sc.clone.tree").Patch(m,postfix:new HarmonyMethod(typeof(Entry),"Rank"));
    TaleWorlds.Library.Debug.Print("[SCCloneTree] ready");
   }catch(Exception e){TaleWorlds.Library.Debug.Print("[SCCloneTree] "+e.Message);}
  }
  static void Rank(string __0,int __1,int __2,ref string __result){
   if(__0=="republic" && __1%3!=1 && Array.IndexOf(ranks,__result)>=0)
    __result=ranks[Math.Max(1,Math.Min(6,__2))-1];
  }
 }
}