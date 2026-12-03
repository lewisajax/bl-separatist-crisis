using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Engine;

namespace SeparatistCrisis.ShipMenu
{
    public class ShipImageIdentifier : ImageIdentifier
    {
        public ShipImageIdentifier(string meshName)
        {
            base.Id = (((meshName != null) ? meshName : null) ?? "");
            base.AdditionalArgs = "";
            base.TextureProviderName = "ShipImageTextureProvider";
        }
    }
}
