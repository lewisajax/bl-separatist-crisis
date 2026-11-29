using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;

namespace SeparatistCrisis.ShipMenu.ViewModels
{
    public class ShipImageIdentifierVM : ImageIdentifierVM
    {
        public ShipImageIdentifierVM(string meshName)
        {
            base.ImageIdentifier = new ShipImageIdentifier(meshName);
        }
    }
}
