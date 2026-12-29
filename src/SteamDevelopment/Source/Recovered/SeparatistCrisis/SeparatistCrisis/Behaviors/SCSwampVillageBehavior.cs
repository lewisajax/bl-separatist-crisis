using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Settlements.Locations;

namespace SeparatistCrisis.Behaviors;

internal sealed class SCSwampVillageBehavior : SCVillageSceneBehavior
{
	internal const string SceneName = "sc_village_swamp_01";

	internal SCSwampVillageBehavior()
		: base("sc_village_swamp_01", "sc_swamp_village_assignments.xml")
	{
	}

	internal static HashSet<string> ReadTargets(string path)
	{
		return SCVillageSceneBehavior.ReadAssignmentTargets(path, "sc_village_swamp_01");
	}

	internal static void ApplyLocation(Location location)
	{
		SCVillageSceneBehavior.ApplyScene(location, "sc_village_swamp_01");
	}
}
