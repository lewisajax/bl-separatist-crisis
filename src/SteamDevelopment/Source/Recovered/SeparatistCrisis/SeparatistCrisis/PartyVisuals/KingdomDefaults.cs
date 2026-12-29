using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.PartyVisuals;

public class KingdomDefaults : DefaultAssignment<Clan, ClanDefaults>, IFactionAssignment
{
	public static string NodeName => "KingdomSpaceShip";

	public Kingdom Kingdom { get; set; }

	public override SpaceShip? LordDefault { get; set; }
}
