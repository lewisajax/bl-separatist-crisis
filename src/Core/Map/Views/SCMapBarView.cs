using SandBox.GauntletUI.Map;
using SandBox.View.Map;
using SandBox.View.Map.Navigation;
using SeparatistCrisis.Map.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.Map.Views
{
    [OverrideView(typeof(MapBarView))]
    public class SCMapBarView: MapView
    {
        protected SCMapBarGlobalLayer _mapBarGlobalLayer;

        public SCMapBarView()
        {
        }

        protected override void OnMapConversationStart()
        {
            base.OnMapConversationStart();
            this._mapBarGlobalLayer.OnMapConversationStarted();
        }

        protected override void OnMapConversationOver()
        {
            base.OnMapConversationOver();
            this._mapBarGlobalLayer.OnMapConversationOver();
        }

        protected override void CreateLayout()
        {
            base.CreateLayout();
            this._mapBarGlobalLayer = new SCMapBarGlobalLayer(base.MapScreen, new MapNavigationHandler(), new SCSecondaryMapNavigationHandler(), 8.5f);
            this._mapBarGlobalLayer.Initialize(new SCMapBarVM());
            ScreenManager.AddGlobalLayer(this._mapBarGlobalLayer, true);
        }

        protected override void OnFinalize()
        {
            this._mapBarGlobalLayer.OnFinalize();
            ScreenManager.RemoveGlobalLayer(this._mapBarGlobalLayer);
            base.OnFinalize();
        }

        protected override void OnResume()
        {
            base.OnResume();
            this._mapBarGlobalLayer.Refresh();
        }

        protected override bool IsEscaped()
        {
            return this._mapBarGlobalLayer.IsEscaped();
        }

        protected override TutorialContexts GetTutorialContext()
        {
            if (this._mapBarGlobalLayer.IsInArmyManagement)
            {
                return TutorialContexts.ArmyManagement;
            }
            return base.GetTutorialContext();
        }
    }
}
