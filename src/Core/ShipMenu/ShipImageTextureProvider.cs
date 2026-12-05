using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.TextureProviders.ImageIdentifiers;
using TaleWorlds.MountAndBlade.View.Tableaus;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.ShipMenu
{
    public class ShipImageTextureProvider : ImageIdentifierTextureProvider
    {
        protected override void OnCreateImageWithId(string meshName, string additionalArgs)
        {
            if (string.IsNullOrEmpty(meshName))
            {
                base.OnTextureCreated(null);
                return;
            }
            //ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(id);
            MetaMesh @object = MetaMesh.GetMultiMesh(meshName);
            Debug.Print("Render Requested: " + meshName, 0, Debug.DebugColor.White, 17592186044416UL);
            if (@object == null)
            {
                Debug.FailedAssert("WRONG Item IMAGE IDENTIFIER ID", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI\\TextureProviders\\ImageIdentifiers\\ItemImageTextureProvider.cs", "OnCreateImageWithId", 27);
                base.OnTextureCreated(null);
                return;
            }
            base.ThumbnailCreationData = new ShipThumbnailCreationData(@object, additionalArgs, new Action<Texture>(base.OnTextureCreated), new Action(base.OnTextureCreationCancelled));
            ThumbnailCacheManager.Current.CreateTexture(base.ThumbnailCreationData);
        }

        public ShipImageTextureProvider()
        {
        }
    }
}
