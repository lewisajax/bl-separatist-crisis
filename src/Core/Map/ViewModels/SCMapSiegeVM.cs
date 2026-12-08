using SandBox.ViewModelCollection.MapSiege;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SeparatistCrisis.Map.ViewModels
{
    public class SCMapSiegeVM: ViewModel
    {
        internal bool IsPlayerLeaderOfSiegeEvent
        {
            get
            {
                SiegeEvent playerSiegeEvent = PlayerSiege.PlayerSiegeEvent;
                return playerSiegeEvent != null && playerSiegeEvent.IsPlayerSiegeEvent && Campaign.Current.Models.EncounterModel.GetLeaderOfSiegeEvent(PlayerSiege.PlayerSiegeEvent, PlayerSiege.PlayerSide) == Hero.MainHero;
            }
        }

        public SCMapSiegeVM(Camera mapCamera, MatrixFrame[] batteringRamFrames, MatrixFrame[] rangedSiegeEngineFrames, MatrixFrame[] towerSiegeEngineFrames, MatrixFrame[] defenderSiegeEngineFrames, MatrixFrame[] breachableWallFrames)
        {
            this._mapCamera = mapCamera;
            this.PointsOfInterest = new MBBindingList<MapSiegePOIVM>();
            this._poiDistanceComparer = new MapSiegeVM.SiegePOIDistanceComparer();
            
            // Omit the battering ram and siege POIs so that we can't click where the invisible siege decal is to open the production popup
            
            //for (int i = 0; i < batteringRamFrames.Length; i++)
            //{
            //    this.PointsOfInterest.Add(new MapSiegePOIVM(MapSiegePOIVM.POIType.AttackerRamSiegeMachine, batteringRamFrames[i], this._mapCamera, i, new Action<MapSiegePOIVM>(this.OnPOISelection)));
            //}
            for (int j = 0; j < rangedSiegeEngineFrames.Length; j++)
            {
                this.PointsOfInterest.Add(new MapSiegePOIVM(MapSiegePOIVM.POIType.AttackerRangedSiegeMachine, rangedSiegeEngineFrames[j], this._mapCamera, j, new Action<MapSiegePOIVM>(this.OnPOISelection)));
            }
            //for (int k = 0; k < towerSiegeEngineFrames.Length; k++)
            //{
            //    this.PointsOfInterest.Add(new MapSiegePOIVM(MapSiegePOIVM.POIType.AttackerTowerSiegeMachine, towerSiegeEngineFrames[k], this._mapCamera, batteringRamFrames.Length + k, new Action<MapSiegePOIVM>(this.OnPOISelection)));
            //}
            for (int l = 0; l < defenderSiegeEngineFrames.Length; l++)
            {
                this.PointsOfInterest.Add(new MapSiegePOIVM(MapSiegePOIVM.POIType.DefenderSiegeMachine, defenderSiegeEngineFrames[l], this._mapCamera, l, new Action<MapSiegePOIVM>(this.OnPOISelection)));
            }
            for (int m = 0; m < breachableWallFrames.Length; m++)
            {
                this.PointsOfInterest.Add(new MapSiegePOIVM(MapSiegePOIVM.POIType.WallSection, breachableWallFrames[m], this._mapCamera, m, new Action<MapSiegePOIVM>(this.OnPOISelection)));
            }
            this.ProductionController = new MapSiegeProductionVM();

            // The slot spots are inside the planet model, so the player's side also gets a screen-space panel (movie "SCMapSiegePanel").
            if (SCMapSiegePanelVM.IsShownForSide(PlayerSiege.PlayerSide))
            {
                this.DefencePanel = new SCMapSiegePanelVM(MapSiegePOIVM.POIType.DefenderSiegeMachine, defenderSiegeEngineFrames, this._mapCamera, this.ProductionController, new Action<MapSiegePOIVM>(this.OnPOISelection), () => this.IsPlayerLeaderOfSiegeEvent);
            }
            this.RefreshValues();
        }

        /// <summary>
        /// Siege engine panel for the player's side, or null when the panel is not shown for that side.
        /// </summary>
        public SCMapSiegePanelVM? DefencePanel { get; }

        public override void RefreshValues()
        {
            base.RefreshValues();
            this.PreparationTitleText = GameTexts.FindText("str_building_siege_camp", null).ToString();
            SiegeEvent playerSiegeEvent = PlayerSiege.PlayerSiegeEvent;
            this.IsPreparationsCompleted = ((playerSiegeEvent != null && playerSiegeEvent.BesiegerCamp.IsPreparationComplete) || PlayerSiege.PlayerSide == BattleSideEnum.Defender);
            this.ProductionController.RefreshValues();
            this.PointsOfInterest.ApplyActionOnAllItems(delegate (MapSiegePOIVM x)
            {
                x.RefreshValues();
            });
            this.DefencePanel?.RefreshValues();
        }

        private void OnPOISelection(MapSiegePOIVM poi)
        {
            if (this.ProductionController.LatestSelectedPOI != null)
            {
                this.ProductionController.LatestSelectedPOI.IsSelected = false;
            }
            if (this.IsPlayerLeaderOfSiegeEvent)
            {
                this.ProductionController.OnMachineSelection(poi);
            }
        }

        public void OnSelectionFromScene(MatrixFrame frameOfEngine)
        {
            if (PlayerSiege.PlayerSiegeEvent != null)
            {
                Settlement besiegedSettlement = PlayerSiege.BesiegedSettlement;
                if ((besiegedSettlement == null || besiegedSettlement.CurrentSiegeState != Settlement.SiegeState.InTheLordsHall) && this.IsPlayerLeaderOfSiegeEvent)
                {
                    IEnumerable<MapSiegePOIVM> enumerable = from poi in this.PointsOfInterest
                                                            where frameOfEngine.NearlyEquals(poi.MapSceneLocationFrame, 1E-05f)
                                                            select poi;
                    if (enumerable == null)
                    {
                        return;
                    }
                    MapSiegePOIVM mapSiegePOIVM = enumerable.FirstOrDefault<MapSiegePOIVM>();
                    if (mapSiegePOIVM == null)
                    {
                        return;
                    }
                    mapSiegePOIVM.ExecuteSelection();
                }
            }
        }

        public void Update(float mapCameraDistanceValue)
        {
            SiegeEvent playerSiegeEvent = PlayerSiege.PlayerSiegeEvent;
            this.IsPreparationsCompleted = ((playerSiegeEvent != null && playerSiegeEvent.BesiegerCamp.IsPreparationComplete) || PlayerSiege.PlayerSide == BattleSideEnum.Defender);
            SiegeEvent playerSiegeEvent2 = PlayerSiege.PlayerSiegeEvent;
            float? num;
            if (playerSiegeEvent2 == null)
            {
                num = null;
            }
            else
            {
                SiegeEvent.SiegeEnginesContainer siegeEngines = playerSiegeEvent2.BesiegerCamp.SiegeEngines;
                if (siegeEngines == null)
                {
                    num = null;
                }
                else
                {
                    SiegeEvent.SiegeEngineConstructionProgress siegePreparations = siegeEngines.SiegePreparations;
                    num = ((siegePreparations != null) ? new float?(siegePreparations.Progress) : null);
                }
            }
            this.PreparationProgress = (num ?? 0f);
            TWParallel.For(0, this.PointsOfInterest.Count, delegate (int startInclusive, int endExclusive)
            {
                for (int i = startInclusive; i < endExclusive; i++)
                {
                    this.PointsOfInterest[i].RefreshDistanceValue(mapCameraDistanceValue);
                    this.PointsOfInterest[i].RefreshPosition();
                    this.PointsOfInterest[i].UpdateProperties();
                }
            }, 16);
            foreach (MapSiegePOIVM mapSiegePOIVM in this.PointsOfInterest)
            {
                mapSiegePOIVM.RefreshBinding();
            }
            this.DefencePanel?.Update();
            this.ProductionController.Update();
            this.PointsOfInterest.Sort(this._poiDistanceComparer);
        }

        [DataSourceProperty]
        public float PreparationProgress
        {
            get
            {
                return this._preparationProgress;
            }
            set
            {
                if (value != this._preparationProgress)
                {
                    this._preparationProgress = value;
                    base.OnPropertyChangedWithValue(value, "PreparationProgress");
                }
            }
        }

        [DataSourceProperty]
        public bool IsPreparationsCompleted
        {
            get
            {
                return this._isPreparationsCompleted;
            }
            set
            {
                if (value != this._isPreparationsCompleted)
                {
                    this._isPreparationsCompleted = value;
                    base.OnPropertyChangedWithValue(value, "IsPreparationsCompleted");
                }
            }
        }

        [DataSourceProperty]
        public string PreparationTitleText
        {
            get
            {
                return this._preparationTitleText;
            }
            set
            {
                if (value != this._preparationTitleText)
                {
                    this._preparationTitleText = value;
                    base.OnPropertyChangedWithValue<string>(value, "PreparationTitleText");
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
            set
            {
                if (value != this._productionController)
                {
                    this._productionController = value;
                    base.OnPropertyChangedWithValue<MapSiegeProductionVM>(value, "ProductionController");
                }
            }
        }

        [DataSourceProperty]
        public MBBindingList<MapSiegePOIVM> PointsOfInterest
        {
            get
            {
                return this._pointsOfInterest;
            }
            set
            {
                if (value != this._pointsOfInterest)
                {
                    this._pointsOfInterest = value;
                    base.OnPropertyChangedWithValue<MBBindingList<MapSiegePOIVM>>(value, "PointsOfInterest");
                }
            }
        }

        private readonly Camera _mapCamera;

        private readonly MapSiegeVM.SiegePOIDistanceComparer _poiDistanceComparer;

        private MBBindingList<MapSiegePOIVM> _pointsOfInterest;

        private MapSiegeProductionVM _productionController;

        private float _preparationProgress;

        private string _preparationTitleText;

        private bool _isPreparationsCompleted;

        public class SiegePOIDistanceComparer : IComparer<MapSiegePOIVM>
        {
            public int Compare(MapSiegePOIVM x, MapSiegePOIVM y)
            {
                return y.LatestW.CompareTo(x.LatestW);
            }
        }
    }
}
