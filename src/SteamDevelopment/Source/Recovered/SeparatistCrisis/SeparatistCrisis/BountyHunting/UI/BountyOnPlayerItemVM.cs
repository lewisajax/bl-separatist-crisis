using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;

namespace SeparatistCrisis.BountyHunting.UI;

public class BountyOnPlayerItemVM : ViewModel
{
	private readonly BountyTarget _bounty;

	private string _factionNameText;

	private string _rewardText;

	[DataSourceProperty]
	public string FactionNameText
	{
		get
		{
			return _factionNameText;
		}
		set
		{
			if (value != _factionNameText)
			{
				_factionNameText = value;
				OnPropertyChangedWithValue(value, "FactionNameText");
			}
		}
	}

	[DataSourceProperty]
	public string RewardText
	{
		get
		{
			return _rewardText;
		}
		set
		{
			if (value != _rewardText)
			{
				_rewardText = value;
				OnPropertyChangedWithValue(value, "RewardText");
			}
		}
	}

	public BountyOnPlayerItemVM(BountyTarget bounty)
	{
		_bounty = bounty;
		RefreshValues();
	}

	public new void RefreshValues()
	{
		FactionNameText = ResolveFactionDisplayName(_bounty.FactionId);
		RewardText = $"{_bounty.BountyValue} gold";
	}

	private static string ResolveFactionDisplayName(string factionId)
	{
		if (string.IsNullOrEmpty(factionId))
		{
			return "Unknown";
		}
		Kingdom kingdom = Kingdom.All.FirstOrDefault((Kingdom k) => k.StringId == factionId);
		if (kingdom != null)
		{
			return kingdom.Name.ToString();
		}
		Clan clan = Clan.All.FirstOrDefault((Clan c) => c.StringId == factionId);
		if (clan == null)
		{
			return factionId;
		}
		return clan.Name.ToString();
	}
}
