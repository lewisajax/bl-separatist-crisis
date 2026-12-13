using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace SeparatistCrisis.Map.ViewModels
{
    public class SCSecondaryMapNavigationVM: ViewModel
    {
        protected SCSecondaryMapNavigationHandler _navigationHandler;
        protected Func<MapBarShortcuts> _getMapBarShortcuts;
        protected MapBarShortcuts _shortcuts;
        protected readonly IViewDataTracker _viewDataTracker;
        private MBBindingList<MapNavigationItemVM> _navigationItems;
        private HintViewModel _shipsHint;

        public SCSecondaryMapNavigationVM(
          SCSecondaryMapNavigationHandler navigationHandler,
          Func<MapBarShortcuts> getMapBarShortcuts)
        {
            this._navigationHandler = navigationHandler;
            this._getMapBarShortcuts = getMapBarShortcuts;
            this._viewDataTracker = Campaign.Current.GetCampaignBehavior<IViewDataTracker>();
            this.NavigationItems = new MBBindingList<MapNavigationItemVM>();
            foreach (INavigationElement element in navigationHandler.GetElements())
                this.NavigationItems.Add(new MapNavigationItemVM(element));
            this.RefreshValues();
        }

        public override void RefreshValues()
        {
            base.RefreshValues();
            this._shortcuts = this._getMapBarShortcuts();
            this.ShipsHint = new HintViewModel(new TaleWorlds.Localization.TextObject("Opens the ship tab"));
            this.Refresh();
            this.NavigationItems.ApplyActionOnAllItems((Action<MapNavigationItemVM>)(n => n.RefreshValues()));
        }

        public override void OnFinalize()
        {
            base.OnFinalize();
            this._navigationHandler = (SCSecondaryMapNavigationHandler)null;
            this._getMapBarShortcuts = (Func<MapBarShortcuts>)null;
            this.NavigationItems.ApplyActionOnAllItems((Action<MapNavigationItemVM>)(n => n.OnFinalize()));
        }

        public virtual void Refresh()
        {
            this.RefreshStates();
            this._viewDataTracker.UpdatePartyNotification();
        }

        public void Tick() => this.RefreshStates();

        protected void RefreshStates()
        {
            this.NavigationItems.ApplyActionOnAllItems((Action<MapNavigationItemVM>)(n => n.RefreshStates()));
        }

        public void ExecuteOpenShips() => this._navigationHandler.OpenShips();

        [DataSourceProperty]
        public MBBindingList<MapNavigationItemVM> NavigationItems
        {
            get => this._navigationItems;
            set
            {
                if (value == this._navigationItems)
                    return;
                this._navigationItems = value;
                this.OnPropertyChangedWithValue<MBBindingList<MapNavigationItemVM>>(value, nameof(NavigationItems));
            }
        }

        [DataSourceProperty]
        public HintViewModel ShipsHint
        {
            get => this._shipsHint;
            set
            {
                if (value == this._shipsHint)
                    return;
                this._shipsHint = value;
                this.OnPropertyChangedWithValue<HintViewModel>(value, nameof(_shipsHint));
            }
        }
    }
}
