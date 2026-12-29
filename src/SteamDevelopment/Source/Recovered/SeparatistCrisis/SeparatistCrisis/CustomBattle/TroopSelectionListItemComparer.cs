using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Encyclopedia;

namespace SeparatistCrisis.CustomBattle;

public class TroopSelectionListItemComparer : IComparer<SCTroopSelectionListItemVM>
{
	public EncyclopediaSortController SortController { get; }

	public TroopSelectionListItemComparer(EncyclopediaSortController sortController)
	{
		SortController = sortController;
	}

	private int GetBookmarkComparison(SCTroopSelectionListItemVM x, SCTroopSelectionListItemVM y)
	{
		return -x.IsBookmarked.CompareTo(y.IsBookmarked);
	}

	public int Compare(SCTroopSelectionListItemVM? x, SCTroopSelectionListItemVM? y)
	{
		int bookmarkComparison = GetBookmarkComparison(x, y);
		if (bookmarkComparison != 0)
		{
			return bookmarkComparison;
		}
		return SortController.Comparer.Compare(x.ListItem, y.ListItem);
	}
}
