using System.Collections.Generic;
using System.Linq;
using SandBox.View.Map.Navigation;
using SeparatistCrisis.BountyHunting.UI;
using SeparatistCrisis.PatchTools;
using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.BountyHunting.Patches;

public sealed class MapBarBountyButtonPatch : PatchClass<MapBarBountyButtonPatch, MapNavigationHandler>
{
	protected override IEnumerable<Patch> Prepare()
	{
		yield return new PatchClass<MapBarBountyButtonPatch, MapNavigationHandler>.Postfix("OnCreateElementsPostfix", "OnCreateElements");
	}

	private static void OnCreateElementsPostfix(MapNavigationHandler __instance, ref INavigationElement[] __result)
	{
		List<INavigationElement> list = __result.ToList();
		int num = list.FindIndex((INavigationElement e) => e.StringId == "kingdom");
		BountyNavigationElement item = new BountyNavigationElement(__instance);
		if (num >= 0)
		{
			list.Insert(num, item);
		}
		else
		{
			list.Add(item);
		}
		__result = list.ToArray();
		BountyLogger.Log("[Harmony/MapBarBountyButtonPatch] Inserted BountyNavigationElement before Kingdom in the map nav bar.");
	}
}
