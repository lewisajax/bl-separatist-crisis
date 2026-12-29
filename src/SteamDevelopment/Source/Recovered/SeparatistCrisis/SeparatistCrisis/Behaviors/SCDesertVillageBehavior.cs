using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Settlements.Locations;

namespace SeparatistCrisis.Behaviors;

internal sealed class SCDesertVillageBehavior : SCVillageSceneBehavior
{
	internal const string SceneName = "sc_village_desert_01";

	internal SCDesertVillageBehavior()
		: base("sc_village_desert_01", "sc_desert_village_assignments.xml")
	{
	}

	internal static HashSet<string> ReadTargets(string path)
	{
		return SCVillageSceneBehavior.ReadAssignmentTargets(path, "sc_village_desert_01");
	}

	internal static void ApplyLocation(Location location)
	{
		SCVillageSceneBehavior.ApplyScene(location, "sc_village_desert_01");
	}
}
