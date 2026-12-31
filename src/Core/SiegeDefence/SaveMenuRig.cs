using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Tableaus;

namespace SeparatistCrisis.SiegeDefence
{
	internal static class SaveMenuRig
	{
		internal static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected Obj, but got Unknown
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.v16.human.tableau.rig");
			try
			{
				MethodInfo methodInfo = AccessTools.Method(typeof(AnimationSystemData), "GetHardcodedAnimationSystemDataForHumanSkeleton", (Type[])null, (Type[])null);
				if (!(methodInfo == null))
				{
					val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(SaveMenuRig), "UseNamedHumanRig", (Type[])null), (HarmonyMethod)null);
					MethodInfo methodInfo2 = AccessTools.Method(typeof(BasicCharacterTableau), "RefreshCharacterTableau", (Type[])null, (Type[])null);
					if (methodInfo2 != null)
					{
						val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(SaveMenuRig), "UseDirectPreviewClip", (Type[])null), (HarmonyMethod)null);
					}
				}
			}
			catch (Exception)
			{
				val.UnpatchAll(val.Id);
			}
		}

		public static IEnumerable<CodeInstruction> UseNamedHumanRig(IEnumerable<CodeInstruction> instructions)
		{
			List<CodeInstruction> list = instructions.ToList();
			MethodInfo old = AccessTools.Method(typeof(MBActionSet), "GetActionSetWithIndex", new Type[1] { typeof(int) }, (Type[])null);
			MethodInfo methodInfo = AccessTools.Method(typeof(SaveMenuRig), "ResolveHuman", (Type[])null, (Type[])null);
			if (old == null || methodInfo == null)
			{
				return list;
			}
			List<CodeInstruction> list2 = list.Where((CodeInstruction i) => CodeInstructionExtensions.Calls(i, old)).ToList();
			if (list2.Count == 1)
			{
				list2[0].opcode = OpCodes.Call;
				list2[0].operand = methodInfo;
			}
			return list;
		}

		public static IEnumerable<CodeInstruction> UseDirectPreviewClip(IEnumerable<CodeInstruction> instructions)
		{
			List<CodeInstruction> list = instructions.ToList();
			MethodInfo old = AccessTools.Method(typeof(MBSkeletonExtensions), "SetAgentActionChannel", (Type[])null, (Type[])null);
			MethodInfo methodInfo = AccessTools.Method(typeof(SaveMenuRig), "ApplyPreviewClip", (Type[])null, (Type[])null);
			if (old == null || methodInfo == null)
			{
				return list;
			}
			List<CodeInstruction> list2 = list.Where((CodeInstruction i) => CodeInstructionExtensions.Calls(i, old)).ToList();
			if (list2.Count == 1)
			{
				list2[0].opcode = OpCodes.Call;
				list2[0].operand = methodInfo;
			}
			else
			{
				Debug.Print("[SC Save Preview] unexpected animation call count: " + list2.Count);
			}
			return list;
		}

		public static void ApplyPreviewClip(Skeleton skeleton, int channel, in ActionIndexCache original, float parameter, float blend, bool restart, float next)
		{
			try
			{
				skeleton.SetAnimationAtChannel("anim_childhood_schooled", channel, 1f, 0f);
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Save Preview] direct clip: " + ex.Message);
				skeleton.SetAgentActionChannel(channel, in original, parameter, blend, restart, next);
			}
		}

		public static MBActionSet ResolveHuman(int nativeIndex)
		{
			MBActionSet actionSet = MBActionSet.GetActionSet("as_human_warrior");
			if (actionSet.IsValid && string.Equals(actionSet.GetSkeletonName(), "human_skeleton", StringComparison.Ordinal))
			{
				return actionSet;
			}
			return MBActionSet.GetActionSetWithIndex(nativeIndex);
		}
	}
}
