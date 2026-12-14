using SeparatistCrisis.Entities;
using SeparatistCrisis.ObjectTypes;

namespace SeparatistCrisis.Abilities
{
    [AbilityAttribute("abi_force_push")]
    public class ForcePushAbility : ForcePulse
    {
        public ForcePushAbility(AbilityAgent agent, Ability options) : base(agent, options) { }
    }
}