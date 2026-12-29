using System;
using System.Collections.Generic;
using HarmonyLib;
using SeparatistCrisis.PatchTools;
using SeparatistCrisis.Utils;
using TaleWorlds.MountAndBlade.Options;

namespace SeparatistCrisis.Patches;

public class GetGameKeyCategoriesListPatch : PatchClass<GetGameKeyCategoriesListPatch>
{
	protected override IEnumerable<Patch> Prepare()
	{
		return new Patch[1]
		{
			new PatchClass<GetGameKeyCategoriesListPatch>.Postfix("GetGameKeyCategoriesListPostfix", new Reflect.Method(typeof(OptionsProvider), "GetGameKeyCategoriesList", new Type[1] { typeof(bool) }))
		};
	}

	private static IEnumerable<string> GetGameKeyCategoriesListPostfix(IEnumerable<string> __result)
	{
		__result.AddItem("SeparatistCrisis");
		return __result;
	}
}
