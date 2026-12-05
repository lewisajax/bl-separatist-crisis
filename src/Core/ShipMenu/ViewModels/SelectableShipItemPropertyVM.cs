using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace SeparatistCrisis.ShipMenu.ViewModels
{
    public class SelectableShipItemPropertyVM : SelectableItemPropertyVM
    {
        public SelectableShipItemPropertyVM(string name, string value, int changeAmount, SelectableShipItemPropertyVM.PropertyType type, BasicTooltipViewModel hint = null, bool isWarning = false) : base(name, value, isWarning, hint)
        {
            this.ChangeAmount = changeAmount;
            base.Type = (int)type;
        }

        [DataSourceProperty]
        public int ChangeAmount
        {
            get
            {
                return this._changeAmount;
            }
            set
            {
                if (value != this._changeAmount)
                {
                    this._changeAmount = value;
                    base.OnPropertyChangedWithValue(value, "ChangeAmount");
                }
            }
        }

        private int _changeAmount;

        public enum PropertyType
        {
            None,
            Health,
            Troops,
            Prisoners,
            Escape,
            Speed,
            Cargo,
            Fee
        }
    }

}
