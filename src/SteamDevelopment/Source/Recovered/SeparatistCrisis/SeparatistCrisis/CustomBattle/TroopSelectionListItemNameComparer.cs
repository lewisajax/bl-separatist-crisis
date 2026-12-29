using TaleWorlds.CampaignSystem.Encyclopedia;

namespace SeparatistCrisis.CustomBattle;

public class TroopSelectionListItemNameComparer : EncyclopediaListItemComparerBase
{
	public override int Compare(EncyclopediaListItem x, EncyclopediaListItem y)
	{
		return ResolveEquality(x, y);
	}

	public override string GetComparedValueText(EncyclopediaListItem item)
	{
		return "";
	}
}
