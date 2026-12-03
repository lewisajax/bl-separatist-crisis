using SandBox.View.Map.Navigation;
using SandBox.View.Map.Navigation.NavigationElements;
using SeparatistCrisis.Map.NavElements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace SeparatistCrisis.Map
{
    public class SCSecondaryMapNavigationHandler: MapNavigationHandler
    {
        protected override INavigationElement[] OnCreateElements()
        {
            return new INavigationElement[1]
            {
                (INavigationElement) new SpaceShipNavigationElement(this),
            };
        }

        // MapNavigationHandler uses extensions for the OpenX methods
        public void OpenShips()
        {
            this.GetElement("kingdom").OpenView(); // Temp use of kingdom
        }
    }
}
