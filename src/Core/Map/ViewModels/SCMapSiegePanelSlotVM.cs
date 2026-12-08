using SandBox.ViewModelCollection.MapSiege;
using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Map.ViewModels
{
    /// <summary>
    /// One card of the siege defence panel. It wraps a vanilla <see cref="MapSiegePOIVM"/> for the slot,
    /// so selecting the card goes through the same POI selection path as clicking a POI on the map.
    /// </summary>
    public class SCMapSiegePanelSlotVM : ViewModel
    {
        public SCMapSiegePanelSlotVM(MapSiegePOIVM poi, Action<SCMapSiegePanelSlotVM> onSelect)
        {
            this.POI = poi;
            this._onSelect = onSelect;
            this.RefreshValues();
        }

        public MapSiegePOIVM POI { get; }

        public override void RefreshValues()
        {
            base.RefreshValues();
            this.SlotText = new TextObject("{=SCSiegePanelSlot}Slot {NUMBER}").SetTextVariable("NUMBER", this.POI.MachineIndex + 1).ToString();
            this._lastState = -1;
            this.Refresh(this._canChangeSlots, Array.Empty<SiegeEvent.SiegeEngineConstructionProgress>());
        }

        /// <param name="canChangeSlots">Whether the player may change this slot (vanilla: leader of the siege side).</param>
        /// <param name="constructionQueue">Engines of this side that still need building, in the order the campaign builds them.</param>
        public void Refresh(bool canChangeSlots, IList<SiegeEvent.SiegeEngineConstructionProgress> constructionQueue)
        {
            this._canChangeSlots = canChangeSlots;
            SiegeEvent.SiegeEngineConstructionProgress? machine = this.POI.Machine;
            int state;
            int value = 0;
            int maxValue = 0;
            float barValue = 0f;
            if (machine == null)
            {
                state = canChangeSlots ? 0 : 1;
            }
            else if (machine.IsActive)
            {
                state = 2;
                value = (int)Math.Ceiling(machine.Hitpoints);
                maxValue = (int)Math.Ceiling(machine.MaxHitPoints);
                barValue = machine.MaxHitPoints > 0f ? MBMath.ClampFloat(machine.Hitpoints / machine.MaxHitPoints, 0f, 1f) : 0f;
            }
            else if (machine.IsBeingRedeployed)
            {
                state = 3;
                barValue = MBMath.ClampFloat(machine.RedeploymentProgress, 0f, 1f);
                value = (int)(barValue * 100f);
            }
            else
            {
                // SiegeEvent.ConstructionTick only advances the first engine in the queue; the rest wait.
                int queueIndex = constructionQueue.IndexOf(machine);
                state = queueIndex > 0 ? 4 : 5;
                barValue = MBMath.ClampFloat(machine.Progress, 0f, 1f);
                value = queueIndex > 0 ? queueIndex : (int)(barValue * 100f);
            }

            this.BarValue = barValue;
            if (state == this._lastState && value == this._lastValue && maxValue == this._lastMaxValue && machine == this._lastMachine)
            {
                return;
            }
            this._lastState = state;
            this._lastValue = value;
            this._lastMaxValue = maxValue;
            this._lastMachine = machine;

            this.HasMachine = machine != null;
            this.MachineID = machine?.SiegeEngine?.StringId ?? string.Empty;
            this.NameText = machine?.SiegeEngine?.Name?.ToString() ?? new TextObject("{=SCSiegePanelEmpty}Empty").ToString();
            switch (state)
            {
                case 0:
                    this.StatusText = new TextObject("{=SCSiegePanelClickToBuild}Click to build").ToString();
                    break;
                case 1:
                    this.StatusText = new TextObject("{=SCSiegePanelNoEngine}No engine").ToString();
                    break;
                case 2:
                    this.StatusText = new TextObject("{=SCSiegePanelReady}Ready {HP}/{MAX_HP} HP").SetTextVariable("HP", value).SetTextVariable("MAX_HP", maxValue).ToString();
                    this.BarColor = Color.Lerp(SCMapSiegePanelSlotVM.EmptyHitpointsColor, SCMapSiegePanelSlotVM.FullHitpointsColor, barValue);
                    break;
                case 3:
                    this.StatusText = new TextObject("{=SCSiegePanelRedeploying}Redeploying {PERCENT}%").SetTextVariable("PERCENT", value).ToString();
                    this.BarColor = SCMapSiegePanelSlotVM.RedeployColor;
                    break;
                case 4:
                    this.StatusText = new TextObject("{=SCSiegePanelQueued}Queued ({NUMBER} ahead)").SetTextVariable("NUMBER", value).ToString();
                    this.BarColor = SCMapSiegePanelSlotVM.ConstructionColor;
                    break;
                default:
                    this.StatusText = new TextObject("{=SCSiegePanelBuilding}Building {PERCENT}%").SetTextVariable("PERCENT", value).ToString();
                    this.BarColor = SCMapSiegePanelSlotVM.ConstructionColor;
                    break;
            }
        }

        public void ExecuteSelect()
        {
            this._onSelect(this);
        }

        public void ExecuteShowTooltip()
        {
            if (this.POI.Machine != null)
            {
                this.POI.ExecuteShowTooltip();
            }
        }

        public void ExecuteHideTooltip()
        {
            this.POI.ExecuteHideTooltip();
        }

        [DataSourceProperty]
        public string SlotText
        {
            get
            {
                return this._slotText;
            }
            set
            {
                if (value != this._slotText)
                {
                    this._slotText = value;
                    base.OnPropertyChangedWithValue<string>(value, "SlotText");
                }
            }
        }

        [DataSourceProperty]
        public string NameText
        {
            get
            {
                return this._nameText;
            }
            set
            {
                if (value != this._nameText)
                {
                    this._nameText = value;
                    base.OnPropertyChangedWithValue<string>(value, "NameText");
                }
            }
        }

        [DataSourceProperty]
        public string StatusText
        {
            get
            {
                return this._statusText;
            }
            set
            {
                if (value != this._statusText)
                {
                    this._statusText = value;
                    base.OnPropertyChangedWithValue<string>(value, "StatusText");
                }
            }
        }

        [DataSourceProperty]
        public string MachineID
        {
            get
            {
                return this._machineID;
            }
            set
            {
                if (value != this._machineID)
                {
                    this._machineID = value;
                    base.OnPropertyChangedWithValue<string>(value, "MachineID");
                }
            }
        }

        [DataSourceProperty]
        public bool HasMachine
        {
            get
            {
                return this._hasMachine;
            }
            set
            {
                if (value != this._hasMachine)
                {
                    this._hasMachine = value;
                    base.OnPropertyChangedWithValue(value, "HasMachine");
                }
            }
        }

        [DataSourceProperty]
        public bool IsSelected
        {
            get
            {
                return this._isSelected;
            }
            set
            {
                if (value != this._isSelected)
                {
                    this._isSelected = value;
                    base.OnPropertyChangedWithValue(value, "IsSelected");
                }
            }
        }

        [DataSourceProperty]
        public float BarValue
        {
            get
            {
                return this._barValue;
            }
            set
            {
                if (value != this._barValue)
                {
                    this._barValue = value;
                    base.OnPropertyChangedWithValue(value, "BarValue");
                }
            }
        }

        [DataSourceProperty]
        public Color BarColor
        {
            get
            {
                return this._barColor;
            }
            set
            {
                if (value != this._barColor)
                {
                    this._barColor = value;
                    base.OnPropertyChangedWithValue(value, "BarColor");
                }
            }
        }

        // Same colours as the vanilla MapSiegeOverlay hit point / construction bars.
        private static readonly Color FullHitpointsColor = new Color(0.2784314f, 0.9882353f, 0.44313726f, 1f);

        private static readonly Color EmptyHitpointsColor = new Color(0.9882353f, 0.2784314f, 0.2784314f, 1f);

        private static readonly Color ConstructionColor = Color.ConvertStringToColor("#F39C12FF");

        private static readonly Color RedeployColor = Color.ConvertStringToColor("#5DADE2FF");

        private readonly Action<SCMapSiegePanelSlotVM> _onSelect;

        private bool _canChangeSlots;

        private int _lastState = -1;

        private int _lastValue;

        private int _lastMaxValue;

        private SiegeEvent.SiegeEngineConstructionProgress? _lastMachine;

        private string _slotText = string.Empty;

        private string _nameText = string.Empty;

        private string _statusText = string.Empty;

        private string _machineID = string.Empty;

        private bool _hasMachine;

        private bool _isSelected;

        private float _barValue;

        private Color _barColor;
    }
}
