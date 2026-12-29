using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;

namespace SeparatistCrisis.ShipMenu.ViewModels;

public class ShipImageIdentifierVM : ImageIdentifierVM
{
	public ShipImageIdentifierVM(string meshName)
	{
		ImageIdentifier = new ShipImageIdentifier(meshName);
	}
}
