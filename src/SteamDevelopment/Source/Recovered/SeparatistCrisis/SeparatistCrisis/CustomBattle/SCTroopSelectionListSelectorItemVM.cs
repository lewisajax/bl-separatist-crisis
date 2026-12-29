using TaleWorlds.Core.ViewModelCollection.Selector;

namespace SeparatistCrisis.CustomBattle;

public class SCTroopSelectionListSelectorItemVM : SelectorItemVM
{
	public TroopSelectionListItemComparer? Comparer { get; set; }

	public SCTroopSelectionListSelectorItemVM(TroopSelectionListItemComparer comparer)
		: base(comparer?.SortController.Name.ToString())
	{
		Comparer = comparer;
	}
}
