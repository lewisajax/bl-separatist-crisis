using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SeparatistCrisis.PatchTools;
using SeparatistCrisis.SetOverride;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Patches;

public class SpawnAgentPatch : PatchClass<SpawnAgentPatch, Mission>
{
	public static MethodInfo AllEquipments = AccessTools.PropertyGetter(typeof(BasicCharacterObject), "AllEquipments");

	protected override IEnumerable<Patch> Prepare()
	{
		return new Patch[1]
		{
			new PatchClass<SpawnAgentPatch, Mission>.Transpiler("SpawnAgentTranspiler", "SpawnAgent")
		};
	}

	private static IEnumerable<CodeInstruction> SpawnAgentTranspiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatcher codeMatcher = new CodeMatcher(instructions);
		codeMatcher.MatchStartForward(CodeMatch.IsLdarg(1)).ThrowIfInvalid("Ldarg.1 could not be found").Insert(CodeInstruction.LoadArgument(1), CodeInstruction.Call(() => EquipmentSetOverride.AssignEquipment(null)));
		return codeMatcher.Instructions();
	}
}
