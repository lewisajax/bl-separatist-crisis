using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace SeparatistCrisis.BountyHunting.UI;

public class BountyItemVM : ViewModel
{
	private readonly BountyTarget _bounty;

	private readonly Action<BountyItemVM> _onSelected;

	private string _heroName;

	private string _bountyValueText;

	private string _statusText;

	private bool _isCaptured;

	private bool _isSelected;

	private ImageIdentifierVM _visual;

	public BountyTarget Bounty => _bounty;

	[DataSourceProperty]
	public string HeroName
	{
		get
		{
			return _heroName;
		}
		set
		{
			if (value != _heroName)
			{
				_heroName = value;
				OnPropertyChangedWithValue(value, "HeroName");
			}
		}
	}

	[DataSourceProperty]
	public string BountyValueText
	{
		get
		{
			return _bountyValueText;
		}
		set
		{
			if (value != _bountyValueText)
			{
				_bountyValueText = value;
				OnPropertyChangedWithValue(value, "BountyValueText");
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
	public bool IsCaptured
	{
		get
		{
			return _isCaptured;
		}
		set
		{
			if (value != _isCaptured)
			{
				_isCaptured = value;
				OnPropertyChangedWithValue(value, "IsCaptured");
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
	public ImageIdentifierVM Visual
	{
		get
		{
			return _visual;
		}
		set
		{
			if (value != _visual)
			{
				_visual = value;
				OnPropertyChangedWithValue(value, "Visual");
			}
		}
	}

	public BountyItemVM(BountyTarget bounty, Action<BountyItemVM> onSelected)
	{
		_bounty = bounty;
		_onSelected = onSelected;
		if (_bounty.TargetHero != null)
		{
			Visual = new CharacterImageIdentifierVM(CharacterCode.CreateFrom(_bounty.TargetHero.CharacterObject));
		}
		RefreshValues();
	}

	public new void RefreshValues()
	{
		HeroName = _bounty.TargetHero?.Name?.ToString() ?? "Unknown";
		BountyValueText = $"{_bounty.BountyValue} gold";
		IsCaptured = _bounty.Status == BountyStatus.Captured;
		StatusText = (IsCaptured ? "Captured — awaiting turn-in" : $"Expires in {_bounty.ExpiryDate.RemainingDaysFromNow:0} days");
	}

	public void ExecuteSelection()
	{
		_onSelected?.Invoke(this);
	}
}
