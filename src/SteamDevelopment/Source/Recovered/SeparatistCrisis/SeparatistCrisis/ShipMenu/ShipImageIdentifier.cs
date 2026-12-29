using TaleWorlds.Core.ImageIdentifiers;

namespace SeparatistCrisis.ShipMenu;

public class ShipImageIdentifier : ImageIdentifier
{
	public ShipImageIdentifier(string meshName)
	{
		Id = ((meshName != null) ? meshName : null) ?? "";
		AdditionalArgs = "";
		TextureProviderName = "ShipImageTextureProvider";
	}
}
