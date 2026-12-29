using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.Patches;

public class CampaignObjectManagerOnGameLoadedPatch : PatchClass<CampaignObjectManagerOnGameLoadedPatch, Campaign>
{
	public static MethodInfo PreLoadMethod = AccessTools.Method(typeof(CampaignObjectManager), "PreAfterLoad");

	public static MethodInfo AfterLoadMethod = AccessTools.Method(typeof(CampaignObjectManager), "AfterLoad");

	protected override IEnumerable<Patch> Prepare()
	{
		return new Patch[1]
		{
			new PatchClass<CampaignObjectManagerOnGameLoadedPatch, Campaign>.Transpiler("OnGameLoadedTranspiler", "OnGameLoaded")
		};
	}

	private static void CallPreLoadMethods()
	{
		MethodInfo method = typeof(CampaignObjectManager).GetMethod("PreAfterLoad", BindingFlags.Instance | BindingFlags.NonPublic);
		if (method != null)
		{
			method.Invoke(Campaign.Current.CampaignObjectManager, null);
			SCCampaign.Current.CampaignObjectManager.PreAfterLoad();
		}
	}

	private static void CallAfterLoadMethods()
	{
		MethodInfo method = typeof(CampaignObjectManager).GetMethod("AfterLoad", BindingFlags.Instance | BindingFlags.NonPublic);
		if (method != null)
		{
			method.Invoke(Campaign.Current.CampaignObjectManager, null);
			SCCampaign.Current.CampaignObjectManager.AfterLoad();
		}
	}

	private static IEnumerable<CodeInstruction> OnGameLoadedTranspiler(IEnumerable<CodeInstruction> instructions)
	{
		MethodInfo methodInfo = AccessTools.PropertyGetter(typeof(SCCampaignObjectManager), "Current");
		MethodInfo methodInfo2 = AccessTools.Method(typeof(SCCampaignObjectManager), "PreAfterLoad");
		MethodInfo methodInfo3 = AccessTools.Method(typeof(SCCampaignObjectManager), "AfterLoad");
		CodeMatcher codeMatcher = new CodeMatcher(instructions);
		codeMatcher.MatchStartForward(CodeMatch.Calls(PreLoadMethod)).ThrowIfInvalid("The pre load method call could not be found!").RemoveUntilBackward(CodeMatch.LoadsArgument())
			.RemoveInstruction()
			.Insert(new CodeInstruction(OpCodes.Nop), new CodeInstruction(OpCodes.Nop), CodeInstruction.Call(typeof(CampaignObjectManagerOnGameLoadedPatch), "CallPreLoadMethods"))
			.MatchStartForward(CodeMatch.Calls(AfterLoadMethod))
			.ThrowIfInvalid("The after load method call could not be found!")
			.RemoveUntilBackward(CodeMatch.LoadsArgument())
			.RemoveInstruction()
			.Insert(new CodeInstruction(OpCodes.Nop), new CodeInstruction(OpCodes.Nop), CodeInstruction.Call(typeof(CampaignObjectManagerOnGameLoadedPatch), "CallAfterLoadMethods"));
		return codeMatcher.Instructions();
	}
}
