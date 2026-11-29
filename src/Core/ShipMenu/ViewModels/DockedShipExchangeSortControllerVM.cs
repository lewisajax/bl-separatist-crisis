using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Library;

namespace SeparatistCrisis.ShipMenu.ViewModels
{
    public class DockedShipExchangeSortControllerVM : ViewModel
    {
        public DockedShipExchangeSortControllerVM(MBBindingList<DockedShipsItemVM> listToControl)
        {
            _listToControl = listToControl;
            _nameComparer = new ItemNameComparer();
            _typeComparer = new ItemTypeComparer();
            _locationComparer = new ItemLocationComparer();
        }

        private void ExecuteSortByType()
        {
            int typeState = TypeState;
            this.SetAllStates(CampaignUIHelper.SortState.Default);
            TypeState = (typeState + 1) % 3;
            if (TypeState == 0)
            {
                TypeState++;
            }
            _typeComparer.SetSortMode(TypeState == 1);
            _listToControl.Sort(_typeComparer);
            IsTypeSelected = true;
        }

        private void ExecuteSortByName()
        {
            int nameState = NameState;
            this.SetAllStates(CampaignUIHelper.SortState.Default);
            NameState = (nameState + 1) % 3;
            if (NameState == 0)
            {
                NameState++;
            }
            _nameComparer.SetSortMode(NameState == 1);
            _listToControl.Sort(_nameComparer);
            IsNameSelected = true;
        }

        private void ExecuteSortByLocation()
        {
            int locationState = LocationState;
            this.SetAllStates(CampaignUIHelper.SortState.Default);
            LocationState = (locationState + 1) % 3;
            if (LocationState == 0)
            {
                LocationState++;
            }
            _locationComparer.SetSortMode(LocationState == 1);
            _listToControl.Sort(_locationComparer);
            IsLocationSelected = true;
        }

        private void SetAllStates(CampaignUIHelper.SortState state)
        {
            TypeState = (int)state;
            NameState = (int)state;
            LocationState = (int)state;
            IsTypeSelected = false;
            IsNameSelected = false;
            IsLocationSelected = false;
        }

        [DataSourceProperty]
        public int TypeState
        {
            get
            {
                return _typeState;
            }
            set
            {
                if (value != _typeState)
                {
                    _typeState = value;
                    base.OnPropertyChangedWithValue(value, "TypeState");
                }
            }
        }

        [DataSourceProperty]
        public int NameState
        {
            get
            {
                return _nameState;
            }
            set
            {
                if (value != _nameState)
                {
                    _nameState = value;
                    base.OnPropertyChangedWithValue(value, "NameState");
                }
            }
        }

        [DataSourceProperty]
        public int LocationState
        {
            get
            {
                return _locationState;
            }
            set
            {
                if (value != _locationState)
                {
                    _locationState = value;
                    base.OnPropertyChangedWithValue(value, "LocationState");
                }
            }
        }

        [DataSourceProperty]
        public bool IsTypeSelected
        {
            get
            {
                return _isTypeSelected;
            }
            set
            {
                if (value != _isTypeSelected)
                {
                    _isTypeSelected = value;
                    base.OnPropertyChangedWithValue(value, "IsTypeSelected");
                }
            }
        }

        [DataSourceProperty]
        public bool IsNameSelected
        {
            get
            {
                return _isNameSelected;
            }
            set
            {
                if (value != _isNameSelected)
                {
                    _isNameSelected = value;
                    base.OnPropertyChangedWithValue(value, "IsNameSelected");
                }
            }
        }

        [DataSourceProperty]
        public bool IsLocationSelected
        {
            get
            {
                return _isLocationSelected;
            }
            set
            {
                if (value != _isLocationSelected)
                {
                    _isLocationSelected = value;
                    base.OnPropertyChangedWithValue(value, "IsLocationSelected");
                }
            }
        }

        private readonly MBBindingList<DockedShipsItemVM> _listToControl;

        private readonly ItemTypeComparer _typeComparer;

        private readonly ItemNameComparer _nameComparer;

        private readonly ItemLocationComparer _locationComparer;

        private int _typeState;

        private int _nameState;

        private int _locationState;

        private bool _isTypeSelected;

        private bool _isNameSelected;

        private bool _isLocationSelected;

        public abstract class ItemComparerBase : IComparer<DockedShipsItemVM>
        {
            public void SetSortMode(bool isAscending)
            {
                _isAscending = isAscending;
            }

            public abstract int Compare(DockedShipsItemVM x, DockedShipsItemVM y);

            protected int ResolveEquality(DockedShipsItemVM x, DockedShipsItemVM y)
            {
                return x.NameText.CompareTo(y.NameText);
            }

            protected ItemComparerBase()
            {
            }

            protected bool _isAscending;
        }

        public class ItemNameComparer : ItemComparerBase
        {
            public override int Compare(DockedShipsItemVM x, DockedShipsItemVM y)
            {
                if (_isAscending)
                {
                    return y.NameText.CompareTo(x.NameText) * -1;
                }
                return y.NameText.CompareTo(x.NameText);
            }

            public ItemNameComparer()
            {
            }
        }

        public class ItemTypeComparer : ItemComparerBase
        {
            public override int Compare(DockedShipsItemVM x, DockedShipsItemVM y)
            {
                if (_isAscending)
                {
                    return y.TypeText.CompareTo(x.TypeText) * -1;
                }
                return y.TypeText.CompareTo(x.TypeText);
            }

            public ItemTypeComparer()
            {
            }
        }

        public class ItemLocationComparer : ItemComparerBase
        {
            public override int Compare(DockedShipsItemVM x, DockedShipsItemVM y)
            {
                if (_isAscending)
                {
                    return y.LocationText.CompareTo(x.LocationText) * -1;
                }
                return y.LocationText.CompareTo(x.LocationText);
            }

            public ItemLocationComparer()
            {
            }
        }
    }
}
