using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace SeparatistCrisis.ShipMenu
{
    public class ShipThumbnailCreationData : ThumbnailCreationData
    {
        public MetaMesh MeshObject { get; private set; }

        public string AdditionalArgs { get; private set; }

        public ShipThumbnailCreationData(
          MetaMesh meshObject,
          string additionalArgs,
          Action<Texture> setAction,
          Action cancelAction)
          : base(meshObject.GetName(), setAction, cancelAction)
        {
            this.MeshObject = meshObject;
            this.AdditionalArgs = additionalArgs;
        }
    }
}
