using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.PartyVisuals;

public class ClanDefaults : DefaultAssignment<CharacterObject, AssignedSpaceShip>, IFactionAssignment
{
	public static string NodeName => "ClanSpaceShip";

	public Clan Clan { get; set; }

	public override SpaceShip? LordDefault { get; set; }
}
