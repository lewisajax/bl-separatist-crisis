using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem.GameComponents;

namespace SeparatistCrisis.Patches;

public class TradeBoundPatch : PatchClass<TradeBoundPatch, DefaultVillageTradeModel>
{
	protected override IEnumerable<Patch> Prepare()
	{
		return new Patch[1]
		{
			new PatchClass<TradeBoundPatch, DefaultVillageTradeModel>.Transpiler("TradeBoundTranspiler", "TradeBoundDistanceLimitAsDays")
		};
	}

	private static IEnumerable<CodeInstruction> TradeBoundTranspiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatcher codeMatcher = new CodeMatcher(instructions);
		codeMatcher.MatchStartForward(new CodeMatch(OpCodes.Ldc_R4)).ThrowIfInvalid("ldc.r4 could not be found").SetOperandAndAdvance(1000f);
		return codeMatcher.Instructions();
	}
}
