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

namespace SCSiegeDefence;

internal static class SaveMenuRig
{
	internal static void Install()
	{
		Harmony harmony = new Harmony("sc.v16.human.tableau.rig");
		try
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(AnimationSystemData), "GetHardcodedAnimationSystemDataForHumanSkeleton");
			if (!(methodInfo == null))
			{
				harmony.Patch(methodInfo, null, null, new HarmonyMethod(typeof(SaveMenuRig), "UseNamedHumanRig"));
				MethodInfo methodInfo2 = AccessTools.Method(typeof(BasicCharacterTableau), "RefreshCharacterTableau");
				if (methodInfo2 != null)
				{
					harmony.Patch(methodInfo2, null, null, new HarmonyMethod(typeof(SaveMenuRig), "UseDirectPreviewClip"));
				}
			}
		}
		catch (Exception)
		{
			harmony.UnpatchAll(harmony.Id);
		}
	}

	public static IEnumerable<CodeInstruction> UseNamedHumanRig(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> list = instructions.ToList();
		MethodInfo old = AccessTools.Method(typeof(MBActionSet), "GetActionSetWithIndex", new Type[1] { typeof(int) });
		MethodInfo methodInfo = AccessTools.Method(typeof(SaveMenuRig), "ResolveHuman");
		if (old == null || methodInfo == null)
		{
			return list;
		}
		List<CodeInstruction> list2 = list.Where((CodeInstruction i) => i.Calls(old)).ToList();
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
		MethodInfo old = AccessTools.Method(typeof(MBSkeletonExtensions), "SetAgentActionChannel");
		MethodInfo methodInfo = AccessTools.Method(typeof(SaveMenuRig), "ApplyPreviewClip");
		if (old == null || methodInfo == null)
		{
			return list;
		}
		List<CodeInstruction> list2 = list.Where((CodeInstruction i) => i.Calls(old)).ToList();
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
