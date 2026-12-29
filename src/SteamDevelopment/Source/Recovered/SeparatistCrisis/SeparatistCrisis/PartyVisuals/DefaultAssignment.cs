using System.Collections.Generic;
using SeparatistCrisis.ObjectTypes;

namespace SeparatistCrisis.PartyVisuals;

public abstract class DefaultAssignment<TObject, TAssignment> : IAssignment
{
	public TAssignment this[TObject obj] => Children[obj];

	public virtual SpaceShip? LordDefault { get; set; }

	public virtual SpaceShip? PatrolDefault { get; set; }

	public Dictionary<TObject, TAssignment> Children { get; } = new Dictionary<TObject, TAssignment>();

	public virtual TAssignment GetChild(TObject obj)
	{
		return Children[obj];
	}
}
