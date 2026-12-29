using SandBox.View.Map.Navigation;
using SeparatistCrisis.Map.NavElements;
using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.Map;

public class SCSecondaryMapNavigationHandler : MapNavigationHandler
{
	protected override INavigationElement[] OnCreateElements()
	{
		return new INavigationElement[1]
		{
			new SpaceShipNavigationElement(this)
		};
	}

	public void OpenShips()
	{
		GetElement("kingdom").OpenView();
	}
}
