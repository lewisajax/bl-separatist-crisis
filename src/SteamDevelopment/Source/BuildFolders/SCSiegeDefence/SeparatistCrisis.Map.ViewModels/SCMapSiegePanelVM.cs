using System;
using System.Collections.Generic;
using SandBox.ViewModelCollection.MapSiege;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Map.ViewModels;

public class SCMapSiegePanelVM : ViewModel
{
	private const float CardPitch = 158f;

	private readonly MapSiegeProductionVM _productionController;

	private readonly Func<bool> _isPlayerLeaderOfSiegeSide;

	private readonly List<SiegeEvent.SiegeEngineConstructionProgress> _constructionQueue;

	private bool _canChangeSlots;

	private MBBindingList<SCMapSiegePanelSlotVM> _slots;

	private string _titleText = string.Empty;

	private string _toggleText = string.Empty;

	private string _readOnlyText = string.Empty;

	private bool _isPanelVisible;

	private bool _isExpanded;

	private bool _isReadOnly;

	private bool _isPopupVisible;

	private float _popupPositionXOffset;

	[DataSourceProperty]
	public MBBindingList<SCMapSiegePanelSlotVM> Slots
	{
		get
		{
			return _slots;
		}
		set
		{
			if (value != _slots)
			{
				_slots = value;
				OnPropertyChangedWithValue(value, "Slots");
			}
		}
	}

	[DataSourceProperty]
	public MapSiegeProductionVM ProductionController => _productionController;

	[DataSourceProperty]
	public string TitleText
	{
		get
		{
			return _titleText;
		}
		set
		{
			if (value != _titleText)
			{
				_titleText = value;
				OnPropertyChangedWithValue(value, "TitleText");
			}
		}
	}

	[DataSourceProperty]
	public string ToggleText
	{
		get
		{
			return _toggleText;
		}
		set
		{
			if (value != _toggleText)
			{
				_toggleText = value;
				OnPropertyChangedWithValue(value, "ToggleText");
			}
		}
	}

	[DataSourceProperty]
	public string ReadOnlyText
	{
		get
		{
			return _readOnlyText;
		}
		set
		{
			if (value != _readOnlyText)
			{
				_readOnlyText = value;
				OnPropertyChangedWithValue(value, "ReadOnlyText");
			}
		}
	}

	[DataSourceProperty]
	public bool IsPanelVisible
	{
		get
		{
			return _isPanelVisible;
		}
		set
		{
			if (value != _isPanelVisible)
			{
				_isPanelVisible = value;
				OnPropertyChangedWithValue(value, "IsPanelVisible");
			}
		}
	}

	[DataSourceProperty]
	public bool IsExpanded
	{
		get
		{
			return _isExpanded;
		}
		set
		{
			if (value != _isExpanded)
			{
				_isExpanded = value;
				OnPropertyChangedWithValue(value, "IsExpanded");
			}
		}
	}

	[DataSourceProperty]
	public bool IsReadOnly
	{
		get
		{
			return _isReadOnly;
		}
		set
		{
			if (value != _isReadOnly)
			{
				_isReadOnly = value;
				OnPropertyChangedWithValue(value, "IsReadOnly");
			}
		}
	}

	[DataSourceProperty]
	public bool IsPopupVisible
	{
		get
		{
			return _isPopupVisible;
		}
		set
		{
			if (value != _isPopupVisible)
			{
				_isPopupVisible = value;
				OnPropertyChangedWithValue(value, "IsPopupVisible");
			}
		}
	}

	[DataSourceProperty]
	public float PopupPositionXOffset
	{
		get
		{
			return _popupPositionXOffset;
		}
		set
		{
			if (value != _popupPositionXOffset)
			{
				_popupPositionXOffset = value;
				OnPropertyChangedWithValue(value, "PopupPositionXOffset");
			}
		}
	}

	public static bool IsShownForSide(BattleSideEnum side)
	{
		return side == BattleSideEnum.Defender;
	}

	public SCMapSiegePanelVM(MapSiegePOIVM.POIType slotType, MatrixFrame[] slotFrames, Camera mapCamera, MapSiegeProductionVM productionController, Action<MapSiegePOIVM> onPOISelection, Func<bool> isPlayerLeaderOfSiegeSide)
	{
		_productionController = productionController;
		_isPlayerLeaderOfSiegeSide = isPlayerLeaderOfSiegeSide;
		_constructionQueue = new List<SiegeEvent.SiegeEngineConstructionProgress>();
		Slots = new MBBindingList<SCMapSiegePanelSlotVM>();
		for (int i = 0; i < slotFrames.Length; i++)
		{
			Slots.Add(new SCMapSiegePanelSlotVM(new MapSiegePOIVM(slotType, slotFrames[i], mapCamera, i, onPOISelection), OnSlotSelection));
		}
		IsExpanded = true;
		RefreshValues();
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		TitleText = new TextObject("{=SCSiegePanelTitle}Planet defences").ToString();
		ReadOnlyText = new TextObject("{=SCSiegePanelReadOnly}Only the leader of the defence can change siege engines.").ToString();
		ToggleText = (IsExpanded ? "-" : "+");
		Slots.ApplyActionOnAllItems((SCMapSiegePanelSlotVM x) =>
		{
			x.RefreshValues();
		});
	}

	public void Update()
	{
		SiegeEvent playerSiegeEvent = PlayerSiege.PlayerSiegeEvent;
		Settlement besiegedSettlement = PlayerSiege.BesiegedSettlement;
		_canChangeSlots = playerSiegeEvent != null && (besiegedSettlement == null || besiegedSettlement.CurrentSiegeState != Settlement.SiegeState.InTheLordsHall) && _isPlayerLeaderOfSiegeSide();
		IsPanelVisible = playerSiegeEvent != null && Slots.Count > 0;
		IsReadOnly = playerSiegeEvent != null && !_canChangeSlots;
		_constructionQueue.Clear();
		if (playerSiegeEvent != null)
		{
			SiegeEvent.SiegeEnginesContainer siegeEngines = playerSiegeEvent.GetSiegeEventSide(PlayerSiege.PlayerSide).SiegeEngines;
			if (siegeEngines != null)
			{
				if (siegeEngines.SiegePreparations != null && !siegeEngines.SiegePreparations.IsActive)
				{
					_constructionQueue.Add(siegeEngines.SiegePreparations);
				}
				foreach (SiegeEvent.SiegeEngineConstructionProgress deployedSiegeEngine in siegeEngines.DeployedSiegeEngines)
				{
					if (!deployedSiegeEngine.IsConstructed && !deployedSiegeEngine.IsBeingRedeployed)
					{
						_constructionQueue.Add(deployedSiegeEngine);
					}
				}
			}
		}
		int num = -1;
		for (int i = 0; i < Slots.Count; i++)
		{
			SCMapSiegePanelSlotVM sCMapSiegePanelSlotVM = Slots[i];
			sCMapSiegePanelSlotVM.POI.UpdateProperties();
			sCMapSiegePanelSlotVM.Refresh(_canChangeSlots, _constructionQueue);
			if (sCMapSiegePanelSlotVM.IsSelected = _productionController.IsEnabled && _productionController.LatestSelectedPOI == sCMapSiegePanelSlotVM.POI)
			{
				num = i;
			}
		}
		IsPopupVisible = num >= 0 && IsExpanded && IsPanelVisible;
		if (IsPopupVisible)
		{
			PopupPositionXOffset = ((float)num - (float)(Slots.Count - 1) / 2f) * 158f;
		}
	}

	private void OnSlotSelection(SCMapSiegePanelSlotVM slot)
	{
		if (_canChangeSlots)
		{
			if (_productionController.IsEnabled && _productionController.LatestSelectedPOI == slot.POI)
			{
				_productionController.ExecuteDisable();
			}
			else
			{
				slot.POI.ExecuteSelection();
			}
		}
	}

	public void ExecuteToggleExpanded()
	{
		IsExpanded = !IsExpanded;
		ToggleText = (IsExpanded ? "-" : "+");
		if (!IsExpanded && IsPopupVisible)
		{
			_productionController.ExecuteDisable();
			IsPopupVisible = false;
		}
	}
}
