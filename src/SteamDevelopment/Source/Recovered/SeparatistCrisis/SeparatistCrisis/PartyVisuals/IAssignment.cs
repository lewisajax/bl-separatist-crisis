using SeparatistCrisis.ObjectTypes;

namespace SeparatistCrisis.PartyVisuals;

public interface IAssignment
{
	SpaceShip? LordDefault { get; set; }

	SpaceShip? PatrolDefault { get; set; }
}
