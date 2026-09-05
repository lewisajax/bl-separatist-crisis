using SeparatistCrisis.ObjectTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.SaveDefiners
{
    public class SpaceShipSaveDefiner: SaveableTypeDefiner
    {
        public SpaceShipSaveDefiner() : base(SubModule.SaveID) { }

        protected override void DefineClassTypes()
        {
            AddClassDefinition(typeof(SpaceShip), 1);
            AddClassDefinition(typeof(AssignedSpaceShip), 2);
        }
    }
}
