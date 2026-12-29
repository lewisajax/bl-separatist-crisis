using System;
using TaleWorlds.Library;

namespace SeparatistCrisis.BountyHunting.UI;

public class BountiesOnPlayerVM : ViewModel
{
	private readonly BountyHunterBehavior _behavior;

	private readonly Action _closeScreen;

	private MBBindingList<BountyOnPlayerItemVM> _bounties;

	private string _titleText;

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
	public MBBindingList<BountyOnPlayerItemVM> Bounties
	{
		get
		{
			return _bounties;
		}
		set
		{
			if (value != _bounties)
			{
				_bounties = value;
				OnPropertyChangedWithValue(value, "Bounties");
			}
		}
	}

	public BountiesOnPlayerVM(BountyHunterBehavior behavior, Action closeScreen)
	{
		_behavior = behavior;
		_closeScreen = closeScreen;
		_bounties = new MBBindingList<BountyOnPlayerItemVM>();
		TitleText = "Bounties on you";
		RefreshList();
	}

	public void Tick(float dt)
	{
	}

	private void RefreshList()
	{
		Bounties.Clear();
		foreach (BountyTarget item in _behavior.GetActiveBountiesOnPlayer())
		{
			Bounties.Add(new BountyOnPlayerItemVM(item));
		}
	}

	public void ExecuteClose()
	{
		try
		{
			_closeScreen?.Invoke();
		}
		catch (Exception arg)
		{
			BountyLogger.Log($"[BountiesOnPlayerVM] ExecuteClose THREW: {arg}");
		}
	}
}
