using SeparatistCrisis.Entities;
using SeparatistCrisis.ObjectTypes;

namespace SeparatistCrisis.Abilities
{
    [AbilityAttribute("abi_force_lightning")]
    public class ForceLightningAbility : ForcePulse
    {
        public ForceLightningAbility(AbilityAgent agent, Ability options) : base(agent, options) { }
    }
}