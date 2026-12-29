using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.PartyVisuals;

public class CultureDefaults : DefaultAssignment<IFaction, IFactionAssignment>
{
	public static string NodeName => "CultureSpaceShip";

	public CultureObject Culture { get; set; }

	public override SpaceShip? LordDefault { get; set; }

	public override SpaceShip? PatrolDefault { get; set; }
}
