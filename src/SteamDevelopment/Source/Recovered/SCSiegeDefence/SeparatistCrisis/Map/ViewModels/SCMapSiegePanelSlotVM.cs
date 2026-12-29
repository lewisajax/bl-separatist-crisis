using System;
using System.Collections.Generic;
using SandBox.ViewModelCollection.MapSiege;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Map.ViewModels;

public class SCMapSiegePanelSlotVM : ViewModel
{
	private static readonly Color FullHitpointsColor = new Color(71f / 255f, 252f / 255f, 113f / 255f);

	private static readonly Color EmptyHitpointsColor = new Color(252f / 255f, 71f / 255f, 71f / 255f);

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

	public MapSiegePOIVM POI { get; }

	[DataSourceProperty]
	public string SlotText
	{
		get
		{
			return _slotText;
		}
		set
		{
			if (value != _slotText)
			{
				_slotText = value;
				OnPropertyChangedWithValue(value, "SlotText");
			}
		}
	}

	[DataSourceProperty]
	public string NameText
	{
		get
		{
			return _nameText;
		}
		set
		{
			if (value != _nameText)
			{
				_nameText = value;
				OnPropertyChangedWithValue(value, "NameText");
			}
		}
	}

	[DataSourceProperty]
	public string StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			if (value != _statusText)
			{
				_statusText = value;
				OnPropertyChangedWithValue(value, "StatusText");
			}
		}
	}

	[DataSourceProperty]
	public string MachineID
	{
		get
		{
			return _machineID;
		}
		set
		{
			if (value != _machineID)
			{
				_machineID = value;
				OnPropertyChangedWithValue(value, "MachineID");
			}
		}
	}

	[DataSourceProperty]
	public bool HasMachine
	{
		get
		{
			return _hasMachine;
		}
		set
		{
			if (value != _hasMachine)
			{
				_hasMachine = value;
				OnPropertyChangedWithValue(value, "HasMachine");
			}
		}
	}

	[DataSourceProperty]
	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (value != _isSelected)
			{
				_isSelected = value;
				OnPropertyChangedWithValue(value, "IsSelected");
			}
		}
	}

	[DataSourceProperty]
	public float BarValue
	{
		get
		{
			return _barValue;
		}
		set
		{
			if (value != _barValue)
			{
				_barValue = value;
				OnPropertyChangedWithValue(value, "BarValue");
			}
		}
	}

	[DataSourceProperty]
	public Color BarColor
	{
		get
		{
			return _barColor;
		}
		set
		{
			if (value != _barColor)
			{
				_barColor = value;
				OnPropertyChangedWithValue(value, "BarColor");
			}
		}
	}

	public SCMapSiegePanelSlotVM(MapSiegePOIVM poi, Action<SCMapSiegePanelSlotVM> onSelect)
	{
		POI = poi;
		_onSelect = onSelect;
		RefreshValues();
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		SlotText = new TextObject("{=SCSiegePanelSlot}Slot {NUMBER}").SetTextVariable("NUMBER", POI.MachineIndex + 1).ToString();
		_lastState = -1;
		Refresh(_canChangeSlots, Array.Empty<SiegeEvent.SiegeEngineConstructionProgress>());
	}

	public void Refresh(bool canChangeSlots, IList<SiegeEvent.SiegeEngineConstructionProgress> constructionQueue)
	{
		_canChangeSlots = canChangeSlots;
		SiegeEvent.SiegeEngineConstructionProgress machine = POI.Machine;
		int num = 0;
		int num2 = 0;
		float num3 = 0f;
		int num4;
		if (machine == null)
		{
			num4 = ((!canChangeSlots) ? 1 : 0);
		}
		else if (machine.IsActive)
		{
			num4 = 2;
			num = (int)Math.Ceiling(machine.Hitpoints);
			num2 = (int)Math.Ceiling(machine.MaxHitPoints);
			num3 = ((machine.MaxHitPoints > 0f) ? MBMath.ClampFloat(machine.Hitpoints / machine.MaxHitPoints, 0f, 1f) : 0f);
		}
		else if (machine.IsBeingRedeployed)
		{
			num4 = 3;
			num3 = MBMath.ClampFloat(machine.RedeploymentProgress, 0f, 1f);
			num = (int)(num3 * 100f);
		}
		else
		{
			int num5 = constructionQueue.IndexOf(machine);
			num4 = ((num5 > 0) ? 4 : 5);
			num3 = MBMath.ClampFloat(machine.Progress, 0f, 1f);
			num = ((num5 > 0) ? num5 : ((int)(num3 * 100f)));
		}
		BarValue = num3;
		if (num4 != _lastState || num != _lastValue || num2 != _lastMaxValue || machine != _lastMachine)
		{
			_lastState = num4;
			_lastValue = num;
			_lastMaxValue = num2;
			_lastMachine = machine;
			HasMachine = machine != null;
			MachineID = machine?.SiegeEngine?.StringId ?? string.Empty;
			NameText = machine?.SiegeEngine?.Name?.ToString() ?? new TextObject("{=SCSiegePanelEmpty}Empty").ToString();
			switch (num4)
			{
			case 0:
				StatusText = new TextObject("{=SCSiegePanelClickToBuild}Click to build").ToString();
				break;
			case 1:
				StatusText = new TextObject("{=SCSiegePanelNoEngine}No engine").ToString();
				break;
			case 2:
				StatusText = new TextObject("{=SCSiegePanelReady}Ready {HP}/{MAX_HP} HP").SetTextVariable("HP", num).SetTextVariable("MAX_HP", num2).ToString();
				BarColor = Color.Lerp(EmptyHitpointsColor, FullHitpointsColor, num3);
				break;
			case 3:
				StatusText = new TextObject("{=SCSiegePanelRedeploying}Redeploying {PERCENT}%").SetTextVariable("PERCENT", num).ToString();
				BarColor = RedeployColor;
				break;
			case 4:
				StatusText = new TextObject("{=SCSiegePanelQueued}Queued ({NUMBER} ahead)").SetTextVariable("NUMBER", num).ToString();
				BarColor = ConstructionColor;
				break;
			default:
				StatusText = new TextObject("{=SCSiegePanelBuilding}Building {PERCENT}%").SetTextVariable("PERCENT", num).ToString();
				BarColor = ConstructionColor;
				break;
			}
		}
	}

	public void ExecuteSelect()
	{
		_onSelect(this);
	}

	public void ExecuteShowTooltip()
	{
		if (POI.Machine != null)
		{
			POI.ExecuteShowTooltip();
		}
	}

	public void ExecuteHideTooltip()
	{
		POI.ExecuteHideTooltip();
	}
}
