using System;

namespace SeparatistCrisis.Abilities;

[AttributeUsage(AttributeTargets.Class)]
public sealed class AbilityAttribute : Attribute
{
	public string StringId { get; private set; }

	public AbilityAttribute(string stringId)
	{
		StringId = stringId;
	}
}
