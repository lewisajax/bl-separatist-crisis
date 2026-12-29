using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.TextureProviders.ImageIdentifiers;
using TaleWorlds.MountAndBlade.View.Tableaus;

namespace SeparatistCrisis.ShipMenu;

public class ShipImageTextureProvider : ImageIdentifierTextureProvider
{
	protected override void OnCreateImageWithId(string meshName, string additionalArgs)
	{
		if (string.IsNullOrEmpty(meshName))
		{
			OnTextureCreated(null);
			return;
		}
		MetaMesh multiMesh = MetaMesh.GetMultiMesh(meshName);
		Debug.Print("Render Requested: " + meshName);
		if (multiMesh == null)
		{
			Debug.FailedAssert("WRONG Item IMAGE IDENTIFIER ID", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI\\TextureProviders\\ImageIdentifiers\\ItemImageTextureProvider.cs", "OnCreateImageWithId", 27);
			OnTextureCreated(null);
		}
		else
		{
			ThumbnailCreationData = new ShipThumbnailCreationData(multiMesh, additionalArgs, OnTextureCreated, OnTextureCreationCancelled);
			ThumbnailCacheManager.Current.CreateTexture(ThumbnailCreationData);
		}
	}
}
