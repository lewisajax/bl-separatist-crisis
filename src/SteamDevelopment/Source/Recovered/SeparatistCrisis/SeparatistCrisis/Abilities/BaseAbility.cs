using SeparatistCrisis.Entities;
using SeparatistCrisis.ObjectTypes;

namespace SeparatistCrisis.Abilities;

public class BaseAbility
{
	private Ability _options;

	private AbilityAgent _abilityAgent;

	public Ability Options => _options;

	public AbilityAgent AbilityAgent => _abilityAgent;

	public bool IsActive { get; set; }

	public virtual void OnTick(float dt)
	{
	}

	public BaseAbility(AbilityAgent abilityAgent, Ability options)
	{
		_abilityAgent = abilityAgent;
		_options = options;
	}

	public virtual void Dispose()
	{
		_options = null;
		_abilityAgent = null;
		IsActive = false;
	}
}
