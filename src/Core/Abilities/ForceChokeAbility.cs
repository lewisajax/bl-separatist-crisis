using SeparatistCrisis.Entities;
using SeparatistCrisis.ObjectTypes;

namespace SeparatistCrisis.Abilities
{
    [AbilityAttribute("abi_force_choke")]
    public class ForceChokeAbility : ForcePulse
    {
        public ForceChokeAbility(AbilityAgent agent, Ability options) : base(agent, options) { }
    }
}