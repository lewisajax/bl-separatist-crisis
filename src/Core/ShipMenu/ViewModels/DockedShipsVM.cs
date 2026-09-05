using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement;
using TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.Categories;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.ShipMenu.ViewModels
{
    public class DockedShipsVM : ViewModel
    {
        private readonly Clan _faction;
        private readonly Action _onRefresh;
        private bool _isSelected;
        private string _nameText;
        private string _locationText;

        public DockedShipsVM(Action onRefresh)
        {
            this._onRefresh = onRefresh;
            this._faction = Hero.MainHero.Clan;
            this.RefreshValues();
        }

        public override void RefreshValues()
        {
            base.RefreshValues();
            this.NameText = GameTexts.FindText("str_sort_by_name_label").ToString();
            this.LocationText = GameTexts.FindText("str_tooltip_label_location").ToString();
        }

        private void ExecuteLink(string link) => Campaign.Current.EncyclopediaManager.GoToLink(link);

        public override void OnFinalize()
        {
            base.OnFinalize();
        }

        [DataSourceProperty]
        public bool IsSelected
        {
            get => this._isSelected;
            set
            {
                if (value == this._isSelected)
                    return;
                this._isSelected = value;
                this.OnPropertyChangedWithValue(value, nameof(IsSelected));
            }
        }

        [DataSourceProperty]
        public string NameText
        {
            get => this._nameText;
            set
            {
                if (!(value != this._nameText))
                    return;
                this._nameText = value;
                this.OnPropertyChangedWithValue<string>(value, nameof(NameText));
            }
        }

        [DataSourceProperty]
        public string LocationText
        {
            get => this._locationText;
            set
            {
                if (!(value != this._locationText))
                    return;
                this._locationText = value;
                this.OnPropertyChangedWithValue<string>(value, nameof(LocationText));
            }
        }
    }
}
