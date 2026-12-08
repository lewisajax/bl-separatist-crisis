using SandBox.ViewModelCollection.MapSiege;
using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Map.ViewModels
{
    /// <summary>
    /// Screen-space siege engine panel (movie "SCMapSiegePanel"). The settlement sits inside the planet model, so the
    /// vanilla siege POIs cannot be seen or clicked. This panel lists the player's side slots as cards and opens the
    /// vanilla <see cref="MapSiegeProductionVM"/> popup for the clicked slot, positioned above the panel.
    /// </summary>
    public class SCMapSiegePanelVM : ViewModel
    {
        /// <summary>
        /// Card width plus its horizontal margins in SCMapSiegePanel.xml. Used to place the production popup over the clicked card.
        /// </summary>
        private const float CardPitch = 158f;

        /// <summary>
        /// Which siege sides get the panel. Only the defender for now; the attacker would need its ram/tower/ranged frames passed in.
        /// </summary>
        public static bool IsShownForSide(BattleSideEnum side)
        {
            return side == BattleSideEnum.Defender;
        }

        public SCMapSiegePanelVM(MapSiegePOIVM.POIType slotType, MatrixFrame[] slotFrames, Camera mapCamera, MapSiegeProductionVM productionController, Action<MapSiegePOIVM> onPOISelection, Func<bool> isPlayerLeaderOfSiegeSide)
        {
            this._productionController = productionController;
            this._isPlayerLeaderOfSiegeSide = isPlayerLeaderOfSiegeSide;
            this._constructionQueue = new List<SiegeEvent.SiegeEngineConstructionProgress>();
            this.Slots = new MBBindingList<SCMapSiegePanelSlotVM>();
            for (int i = 0; i < slotFrames.Length; i++)
            {
                this.Slots.Add(new SCMapSiegePanelSlotVM(new MapSiegePOIVM(slotType, slotFrames[i], mapCamera, i, onPOISelection), new Action<SCMapSiegePanelSlotVM>(this.OnSlotSelection)));
            }
            this.IsExpanded = true;
            this.RefreshValues();
        }

        public override void RefreshValues()
        {
            base.RefreshValues();
            this.TitleText = new TextObject("{=SCSiegePanelTitle}Planet defences").ToString();
            this.ReadOnlyText = new TextObject("{=SCSiegePanelReadOnly}Only the leader of the defence can change siege engines.").ToString();
            this.ToggleText = this.IsExpanded ? "-" : "+";
            this.Slots.ApplyActionOnAllItems(delegate (SCMapSiegePanelSlotVM x)
            {
                x.RefreshValues();
            });
        }

        /// <summary>
        /// Called every frame from SCMapSiegeVM.Update, before the production controller's own Update.
        /// </summary>
        public void Update()
        {
            SiegeEvent playerSiegeEvent = PlayerSiege.PlayerSiegeEvent;
            Settlement besiegedSettlement = PlayerSiege.BesiegedSettlement;
            this._canChangeSlots = playerSiegeEvent != null
                && (besiegedSettlement == null || besiegedSettlement.CurrentSiegeState != Settlement.SiegeState.InTheLordsHall)
                && this._isPlayerLeaderOfSiegeSide();
            this.IsPanelVisible = playerSiegeEvent != null && this.Slots.Count > 0;
            this.IsReadOnly = playerSiegeEvent != null && !this._canChangeSlots;

            // Same order SiegeEvent.ConstructionTick builds in: preparations first, then deployed engines in list order.
            this._constructionQueue.Clear();
            if (playerSiegeEvent != null)
            {
                SiegeEvent.SiegeEnginesContainer siegeEngines = playerSiegeEvent.GetSiegeEventSide(PlayerSiege.PlayerSide).SiegeEngines;
                if (siegeEngines != null)
                {
                    if (siegeEngines.SiegePreparations != null && !siegeEngines.SiegePreparations.IsActive)
                    {
                        this._constructionQueue.Add(siegeEngines.SiegePreparations);
                    }
                    foreach (SiegeEvent.SiegeEngineConstructionProgress deployedSiegeEngine in siegeEngines.DeployedSiegeEngines)
                    {
                        if (!deployedSiegeEngine.IsConstructed && !deployedSiegeEngine.IsBeingRedeployed)
                        {
                            this._constructionQueue.Add(deployedSiegeEngine);
                        }
                    }
                }
            }

            int selectedIndex = -1;
            for (int i = 0; i < this.Slots.Count; i++)
            {
                SCMapSiegePanelSlotVM slot = this.Slots[i];
                slot.POI.UpdateProperties();
                slot.Refresh(this._canChangeSlots, this._constructionQueue);
                bool isSelected = this._productionController.IsEnabled && this._productionController.LatestSelectedPOI == slot.POI;
                slot.IsSelected = isSelected;
                if (isSelected)
                {
                    selectedIndex = i;
                }
            }

            this.IsPopupVisible = selectedIndex >= 0 && this.IsExpanded && this.IsPanelVisible;
            if (this.IsPopupVisible)
            {
                this.PopupPositionXOffset = ((float)selectedIndex - (float)(this.Slots.Count - 1) / 2f) * SCMapSiegePanelVM.CardPitch;
            }
        }

        private void OnSlotSelection(SCMapSiegePanelSlotVM slot)
        {
            // Vanilla: only the leader of the player's siege side can change siege engines.
            // The click sound (panels/siege/engine_click, as in SCMapSiegeOverlayView.OnSiegeEngineClick) is on the card brush.
            if (!this._canChangeSlots)
            {
                return;
            }
            if (this._productionController.IsEnabled && this._productionController.LatestSelectedPOI == slot.POI)
            {
                this._productionController.ExecuteDisable();
                return;
            }
            // Same path as clicking a POI: SCMapSiegeVM.OnPOISelection -> MapSiegeProductionVM.OnMachineSelection(poi).
            slot.POI.ExecuteSelection();
        }

        public void ExecuteToggleExpanded()
        {
            this.IsExpanded = !this.IsExpanded;
            this.ToggleText = this.IsExpanded ? "-" : "+";
            if (!this.IsExpanded && this.IsPopupVisible)
            {
                this._productionController.ExecuteDisable();
                this.IsPopupVisible = false;
            }
        }

        [DataSourceProperty]
        public MBBindingList<SCMapSiegePanelSlotVM> Slots
        {
            get
            {
                return this._slots;
            }
            set
            {
                if (value != this._slots)
                {
                    this._slots = value;
                    base.OnPropertyChangedWithValue<MBBindingList<SCMapSiegePanelSlotVM>>(value, "Slots");
                }
            }
        }

        [DataSourceProperty]
        public MapSiegeProductionVM ProductionController
        {
            get
            {
                return this._productionController;
            }
        }

        [DataSourceProperty]
        public string TitleText
        {
            get
            {
                return this._titleText;
            }
            set
            {
                if (value != this._titleText)
                {
                    this._titleText = value;
                    base.OnPropertyChangedWithValue<string>(value, "TitleText");
                }
            }
        }

        [DataSourceProperty]
        public string ToggleText
        {
            get
            {
                return this._toggleText;
            }
            set
            {
                if (value != this._toggleText)
                {
                    this._toggleText = value;
                    base.OnPropertyChangedWithValue<string>(value, "ToggleText");
                }
            }
        }

        [DataSourceProperty]
        public string ReadOnlyText
        {
            get
            {
                return this._readOnlyText;
            }
            set
            {
                if (value != this._readOnlyText)
                {
                    this._readOnlyText = value;
                    base.OnPropertyChangedWithValue<string>(value, "ReadOnlyText");
                }
            }
        }

        [DataSourceProperty]
        public bool IsPanelVisible
        {
            get
            {
                return this._isPanelVisible;
            }
            set
            {
                if (value != this._isPanelVisible)
                {
                    this._isPanelVisible = value;
                    base.OnPropertyChangedWithValue(value, "IsPanelVisible");
                }
            }
        }

        [DataSourceProperty]
        public bool IsExpanded
        {
            get
            {
                return this._isExpanded;
            }
            set
            {
                if (value != this._isExpanded)
                {
                    this._isExpanded = value;
                    base.OnPropertyChangedWithValue(value, "IsExpanded");
                }
            }
        }

        [DataSourceProperty]
        public bool IsReadOnly
        {
            get
            {
                return this._isReadOnly;
            }
            set
            {
                if (value != this._isReadOnly)
                {
                    this._isReadOnly = value;
                    base.OnPropertyChangedWithValue(value, "IsReadOnly");
                }
            }
        }

        [DataSourceProperty]
        public bool IsPopupVisible
        {
            get
            {
                return this._isPopupVisible;
            }
            set
            {
                if (value != this._isPopupVisible)
                {
                    this._isPopupVisible = value;
                    base.OnPropertyChangedWithValue(value, "IsPopupVisible");
                }
            }
        }

        [DataSourceProperty]
        public float PopupPositionXOffset
        {
            get
            {
                return this._popupPositionXOffset;
            }
            set
            {
                if (value != this._popupPositionXOffset)
                {
                    this._popupPositionXOffset = value;
                    base.OnPropertyChangedWithValue(value, "PopupPositionXOffset");
                }
            }
        }

        private readonly MapSiegeProductionVM _productionController;

        private readonly Func<bool> _isPlayerLeaderOfSiegeSide;

        private readonly List<SiegeEvent.SiegeEngineConstructionProgress> _constructionQueue;

        private bool _canChangeSlots;

        private MBBindingList<SCMapSiegePanelSlotVM> _slots = null!;

        private string _titleText = string.Empty;

        private string _toggleText = string.Empty;

        private string _readOnlyText = string.Empty;

        private bool _isPanelVisible;

        private bool _isExpanded;

        private bool _isReadOnly;

        private bool _isPopupVisible;

        private float _popupPositionXOffset;
    }
}
