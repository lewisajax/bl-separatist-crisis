using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace SeparatistCrisis.BountyHunting.UI;

public class BountyBoardVM : ViewModel
{
	private const string FillerDescriptionText = "Wanted for banditry, extortion, and the murder of a local merchant caught refusing to pay tribute. Last reported moving through the borderlands with a small band of loyal followers, avoiding major roads and settlements. Known to be armed and unwilling to surrender without a fight — approach with caution. A bounty has been placed for their capture; delivering them alive is preferred, but proof of death will still be honored.";

	private readonly BountyHunterBehavior _behavior;

	private readonly Action _closeScreen;

	private BountyItemVM _selectedItem;

	private MBBindingList<BountyItemVM> _bounties;

	private string _titleText;

	private ImageIdentifierVM _detailVisual;

	private HeroViewModel _heroCharacter;

	private string _detailDescriptionText;

	private string _detailRewardText;

	private string _detailButtonText;

	private bool _isDetailVisible;

	private bool _isDetailVisibleNegated;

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
	public MBBindingList<BountyItemVM> Bounties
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

	[DataSourceProperty]
	public ImageIdentifierVM DetailVisual
	{
		get
		{
			return _detailVisual;
		}
		set
		{
			if (value != _detailVisual)
			{
				_detailVisual = value;
				OnPropertyChangedWithValue(value, "DetailVisual");
			}
		}
	}

	[DataSourceProperty]
	public HeroViewModel HeroCharacter
	{
		get
		{
			return _heroCharacter;
		}
		set
		{
			if (value != _heroCharacter)
			{
				_heroCharacter = value;
				OnPropertyChangedWithValue(value, "HeroCharacter");
			}
		}
	}

	[DataSourceProperty]
	public string DetailDescriptionText
	{
		get
		{
			return _detailDescriptionText;
		}
		set
		{
			if (value != _detailDescriptionText)
			{
				_detailDescriptionText = value;
				OnPropertyChangedWithValue(value, "DetailDescriptionText");
			}
		}
	}

	[DataSourceProperty]
	public string DetailRewardText
	{
		get
		{
			return _detailRewardText;
		}
		set
		{
			if (value != _detailRewardText)
			{
				_detailRewardText = value;
				OnPropertyChangedWithValue(value, "DetailRewardText");
			}
		}
	}

	[DataSourceProperty]
	public string DetailButtonText
	{
		get
		{
			return _detailButtonText;
		}
		set
		{
			if (value != _detailButtonText)
			{
				_detailButtonText = value;
				OnPropertyChangedWithValue(value, "DetailButtonText");
			}
		}
	}

	[DataSourceProperty]
	public bool IsDetailVisible
	{
		get
		{
			return _isDetailVisible;
		}
		set
		{
			if (value != _isDetailVisible)
			{
				_isDetailVisible = value;
				OnPropertyChangedWithValue(value, "IsDetailVisible");
			}
		}
	}

	[DataSourceProperty]
	public bool IsDetailVisibleNegated
	{
		get
		{
			return _isDetailVisibleNegated;
		}
		set
		{
			if (value != _isDetailVisibleNegated)
			{
				_isDetailVisibleNegated = value;
				OnPropertyChangedWithValue(value, "IsDetailVisibleNegated");
			}
		}
	}

	public BountyBoardVM(BountyHunterBehavior behavior, Action closeScreen)
	{
		_behavior = behavior;
		_closeScreen = closeScreen;
		_bounties = new MBBindingList<BountyItemVM>();
		TitleText = "Bounty Board";
		IsDetailVisible = false;
		IsDetailVisibleNegated = true;
		HeroCharacter = new HeroViewModel(CharacterViewModel.StanceTypes.EmphasizeFace);
		RefreshList();
	}

	public void Tick(float dt)
	{
	}

	private void RefreshList()
	{
		Bounties.Clear();
		string currentCultureId = Settlement.CurrentSettlement?.MapFaction?.Culture?.StringId;
		List<BountyTarget> list = _behavior.GetActiveBounties().Concat(_behavior.GetCapturedAwaitingTurnIn()).ToList();
		List<BountyTarget> list2 = new List<BountyTarget>();
		List<BountyTarget>.Enumerator enumerator = list.GetEnumerator();
		while (enumerator.MoveNext())
		{
			BountyTarget current = enumerator.Current;
			if (current.AssociatedQuest == null || current.Status == BountyStatus.Captured)
			{
				list2.Add(current);
			}
		}
		list = list2;
		list2 = list.Where((BountyTarget b) => string.IsNullOrEmpty(b.FactionId) || GetCultureIdForFaction(b.FactionId) == currentCultureId).ToList();
		BountyLogger.Log($"BountyBoardVM.RefreshList: {list2.Count}/{list.Count} bounty(ies) passed the faction filter.");
		foreach (BountyTarget item in list2)
		{
			Bounties.Add(new BountyItemVM(item, SelectBounty));
		}
	}

	private static string GetCultureIdForFaction(string factionId)
	{
		if (string.IsNullOrEmpty(factionId))
		{
			return null;
		}
		return Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == factionId)?.Culture?.StringId;
	}

	public void SelectBounty(BountyItemVM item)
	{
		if (_selectedItem != null)
		{
			_selectedItem.IsSelected = false;
		}
		_selectedItem = item;
		if (_selectedItem != null)
		{
			_selectedItem.IsSelected = true;
		}
		if (item?.Bounty?.TargetHero != null)
		{
			Hero targetHero = item.Bounty.TargetHero;
			targetHero.IsKnownToPlayer = true;
			HeroCharacter.FillFrom(targetHero, -1, targetHero.IsNotable, useCharacteristicIdleAction: true);
			HeroCharacter.SetEquipment(EquipmentIndex.ArmorItemEndSlot, default);
			HeroCharacter.SetEquipment(EquipmentIndex.HorseHarness, default);
		}
		DetailVisual = _selectedItem?.Visual;
		string detailDescriptionText;
		if (_selectedItem == null)
		{
			detailDescriptionText = string.Empty;
		}
		else
		{
			detailDescriptionText = ((!string.IsNullOrEmpty(_selectedItem.Bounty?.Description)) ? _selectedItem.Bounty.Description : "Wanted for banditry, extortion, and the murder of a local merchant caught refusing to pay tribute. Last reported moving through the borderlands with a small band of loyal followers, avoiding major roads and settlements. Known to be armed and unwilling to surrender without a fight — approach with caution. A bounty has been placed for their capture; delivering them alive is preferred, but proof of death will still be honored.");
		}
		DetailDescriptionText = detailDescriptionText;
		DetailRewardText = _selectedItem?.BountyValueText ?? string.Empty;
		DetailButtonText = ((_selectedItem != null && _selectedItem.IsCaptured) ? "Turn In" : "Accept Contract");
		IsDetailVisible = _selectedItem != null;
		IsDetailVisibleNegated = !IsDetailVisible;
	}

	public void ExecuteAcceptOrTurnIn()
	{
		if (_selectedItem == null)
		{
			return;
		}
		try
		{
			if (_selectedItem.Bounty.Status == BountyStatus.Captured)
			{
				_behavior.TurnInBounty(_selectedItem.Bounty);
			}
			else
			{
				_behavior.TrackBounty(_selectedItem.Bounty);
			}
			RefreshList();
			SelectBounty(null);
		}
		catch (Exception arg)
		{
			BountyLogger.Log($"[BountyBoardVM] ExecuteAcceptOrTurnIn THREW: {arg}");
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
			BountyLogger.Log($"[BountyBoardVM] ExecuteClose THREW: {arg}");
		}
	}

	public override void OnFinalize()
	{
		base.OnFinalize();
		HeroCharacter?.OnFinalize();
	}
}
