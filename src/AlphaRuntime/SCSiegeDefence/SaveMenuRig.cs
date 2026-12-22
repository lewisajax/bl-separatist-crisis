using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.MountAndBlade;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.View.Tableaus;

namespace SCSiegeDefence {
 internal static class SaveMenuRig {
  internal static void Install() {
   var h=new Harmony("sc.v16.human.tableau.rig");
   try {
    var target=AccessTools.Method(typeof(AnimationSystemData),nameof(AnimationSystemData.GetHardcodedAnimationSystemDataForHumanSkeleton));
    if(target==null) return;
    h.Patch(target,transpiler:new HarmonyMethod(typeof(SaveMenuRig),nameof(UseNamedHumanRig)));
    var preview=AccessTools.Method(typeof(BasicCharacterTableau),"RefreshCharacterTableau");
    if(preview!=null) h.Patch(preview,transpiler:new HarmonyMethod(typeof(SaveMenuRig),nameof(UseDirectPreviewClip)));
   } catch(Exception) { h.UnpatchAll(h.Id); }
  }
  public static IEnumerable<CodeInstruction> UseNamedHumanRig(IEnumerable<CodeInstruction> instructions) {
   var list=instructions.ToList();
   var old=AccessTools.Method(typeof(MBActionSet),nameof(MBActionSet.GetActionSetWithIndex),new[]{typeof(int)});
   var replacement=AccessTools.Method(typeof(SaveMenuRig),nameof(ResolveHuman));
   if(old==null||replacement==null) return list;
   var matches=list.Where(i=>i.Calls(old)).ToList();
   if(matches.Count==1) {matches[0].opcode=OpCodes.Call;matches[0].operand=replacement;}
   return list;
  }
  public static IEnumerable<CodeInstruction> UseDirectPreviewClip(IEnumerable<CodeInstruction> instructions) {
   var list=instructions.ToList();
   var old=AccessTools.Method(typeof(MBSkeletonExtensions),nameof(MBSkeletonExtensions.SetAgentActionChannel));
   var replacement=AccessTools.Method(typeof(SaveMenuRig),nameof(ApplyPreviewClip));
   if(old==null||replacement==null) return list;
   var matches=list.Where(i=>i.Calls(old)).ToList();
   if(matches.Count==1){matches[0].opcode=OpCodes.Call;matches[0].operand=replacement;}
   else TaleWorlds.Library.Debug.Print("[SC Save Preview] unexpected animation call count: "+matches.Count);
   return list;
  }
  public static void ApplyPreviewClip(Skeleton skeleton,int channel,in ActionIndexCache original,float parameter,float blend,bool restart,float next) {
   // This tableau uses a human skeleton. Bypass the native inventory action index
   // entirely: use the verified upright character-creation animation clip.
   try { MBSkeletonExtensions.SetAnimationAtChannel(skeleton,"anim_childhood_schooled",channel,1f,0f,0f); }
   catch(Exception ex) {
    TaleWorlds.Library.Debug.Print("[SC Save Preview] direct clip: "+ex.Message);
    MBSkeletonExtensions.SetAgentActionChannel(skeleton,channel,in original,parameter,blend,restart,next);
   }
  }
  public static MBActionSet ResolveHuman(int nativeIndex) {
   var human=MBActionSet.GetActionSet("as_human_warrior");
   if(human.IsValid && string.Equals(human.GetSkeletonName(),"human_skeleton",StringComparison.Ordinal))
    return human;
   return MBActionSet.GetActionSetWithIndex(nativeIndex);
  }
 }
}