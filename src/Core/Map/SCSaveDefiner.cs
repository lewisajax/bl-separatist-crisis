using SeparatistCrisis.Components;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.Map
{
    // Stable save IDs: never reuse or renumber these after release.
    public sealed class SCSaveDefiner : SaveableTypeDefiner
    {
        public SCSaveDefiner() : base(927410000) { }

        protected override void DefineClassTypes()
        {
            AddClassDefinition(typeof(SettlementGroupComponent), 1);
        }
    }
}
