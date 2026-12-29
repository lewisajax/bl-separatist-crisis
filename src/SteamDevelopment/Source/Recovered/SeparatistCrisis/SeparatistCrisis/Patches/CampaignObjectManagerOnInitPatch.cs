using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.Patches;

public class CampaignObjectManagerOnInitPatch : PatchClass<CampaignObjectManagerOnInitPatch, Campaign>
{
	public static MethodInfo InitAfterLoadMethod = AccessTools.Method(typeof(Campaign), "InitializeCampaignObjectsOnAfterLoad");

	public static MethodInfo InitNewGameMethod = AccessTools.Method(typeof(CampaignObjectManager), "InitializeOnNewGame");

	protected override IEnumerable<Patch> Prepare()
	{
		return new Patch[1]
		{
			new PatchClass<CampaignObjectManagerOnInitPatch, Campaign>.Transpiler("InitTranspiler", "OnInitialize")
		};
	}

	private static void CallInitOnLoadMethods()
	{
		MethodInfo method = typeof(Campaign).GetMethod("InitializeCampaignObjectsOnAfterLoad", BindingFlags.Instance | BindingFlags.NonPublic);
		if (method != null)
		{
			method.Invoke(Campaign.Current, null);
			SCCampaign.Current.CampaignObjectManager.InitializeOnLoad();
		}
	}

	private static void CallInitOnNewGameMethods()
	{
		MethodInfo method = typeof(CampaignObjectManager).GetMethod("InitializeOnNewGame", BindingFlags.Instance | BindingFlags.NonPublic);
		if (method != null)
		{
			method.Invoke(Campaign.Current.CampaignObjectManager, null);
			SCCampaign.Current.CampaignObjectManager.InitializeOnNewGame();
		}
	}

	private static IEnumerable<CodeInstruction> InitTranspiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatcher codeMatcher = new CodeMatcher(instructions);
		codeMatcher.MatchStartForward(CodeMatch.Calls(InitAfterLoadMethod)).ThrowIfInvalid("The init after load method call could not be found!").RemoveUntilBackward(CodeMatch.LoadsArgument())
			.RemoveInstruction()
			.Insert(new CodeInstruction(OpCodes.Nop), CodeInstruction.Call(typeof(CampaignObjectManagerOnInitPatch), "CallInitOnLoadMethods"));
		codeMatcher.MatchStartForward(CodeMatch.Calls(InitNewGameMethod)).ThrowIfInvalid("The init new game method call could not be found!").MatchEndBackwards(CodeMatch.LoadsArgument())
			.Insert(new CodeInstruction(OpCodes.Nop).MoveLabelsFrom(instructions.ElementAt(codeMatcher.Pos)), new CodeInstruction(OpCodes.Nop), CodeInstruction.Call(typeof(CampaignObjectManagerOnInitPatch), "CallInitOnNewGameMethods"))
			.MatchStartForward(CodeMatch.Calls(InitNewGameMethod))
			.RemoveUntilBackward(CodeMatch.LoadsArgument())
			.RemoveInstruction();
		return codeMatcher.Instructions();
	}
}
