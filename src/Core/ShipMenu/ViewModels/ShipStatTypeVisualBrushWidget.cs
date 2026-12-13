using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace SeparatistCrisis.ShipMenu.ViewModels
{
    public class ShipStatTypeVisualBrushWidget : BrushWidget
    {
        public ShipStatTypeVisualBrushWidget(UIContext context) : base(context)
        {
        }

        protected override void OnLateUpdate(float dt)
        {
            base.OnLateUpdate(dt);
            if (!_determinedVisual)
            {
                this.RegisterBrushStatesOfWidget();
                UpdateVisual(Type);
                _determinedVisual = true;
            }
        }

        private void UpdateVisual(int type)
        {
            switch (type)
            {
                case 0:
                    SetState("None");
                    return;
                case 1:
                    SetState("Health");
                    return;
                case 2:
                    SetState("Troops");
                    return;
                case 3:
                    SetState("Prisoners");
                    return;
                case 4:
                    SetState("Escape");
                    return;
                case 5:
                    SetState("Speed");
                    return;
                case 6:
                    SetState("Cargo");
                    return;
                case 7:
                    SetState("Fee");
                    return;
                default:
                    return;
            }
        }

        [Editor(false)]
        public int Type
        {
            get
            {
                return _type;
            }
            set
            {
                if (_type != value)
                {
                    _type = value;
                    OnPropertyChanged(value, "Type");
                }
            }
        }

        private bool _determinedVisual;
        private int _type = -1;
    }
}
