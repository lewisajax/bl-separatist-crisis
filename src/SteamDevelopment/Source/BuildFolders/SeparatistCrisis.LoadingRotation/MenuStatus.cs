using System;
using HarmonyLib;
using TaleWorlds.Core;
namespace SeparatistCrisis.LoadingRotation {
 internal static class MenuStatus {
  static bool checking,cleared;
  static HarmonyMethod Hook(string name){return new HarmonyMethod(typeof(MenuStatus),name);}
  internal static void Install(Harmony harmony){
   var vm=AccessTools.TypeByName("SeparatistCrisis.ShaderSync.ShaderStatusVM");
   var entry=AccessTools.TypeByName("SeparatistCrisis.ShaderSync.Entry");
   if(vm==null||entry==null)throw new TypeLoadException("ShaderSync status types");
   harmony.Patch(AccessTools.Constructor(vm,Type.EmptyTypes),postfix:Hook("Blank"));
   harmony.Patch(AccessTools.PropertySetter(vm,"Status"),prefix:Hook("AllowStatus"));
   harmony.Patch(AccessTools.DeclaredMethod(entry,"CheckBarc"),prefix:Hook("Begin"),finalizer:Hook("End"));
   harmony.Patch(AccessTools.DeclaredMethod(entry,"OnApplicationTick"),prefix:Hook("Initial"));
   harmony.Patch(AccessTools.DeclaredMethod(typeof(TaleWorlds.MountAndBlade.Module),"AddInitialStateOption"),prefix:Hook("Button"));
  }
  static bool AllowStatus(string value){return checking||String.IsNullOrEmpty(value);}
  static void Blank(object __instance){try{__instance.GetType().GetProperty("Status").SetValue(__instance,"",null);}catch{}}
  static void Initial(object __instance){if(cleared)return;cleared=true;try{var vm=AccessTools.Field(__instance.GetType(),"_vm").GetValue(__instance);if(vm!=null)Blank(vm);}catch{}}
  static void Begin(){checking=true;}
  static Exception End(Exception __exception){checking=false;return __exception;}
  static bool Button(object __0){return __0==null||(string)AccessTools.Property(__0.GetType(),"Id").GetValue(__0,null)!="sc_shader_status";}
 }
}


