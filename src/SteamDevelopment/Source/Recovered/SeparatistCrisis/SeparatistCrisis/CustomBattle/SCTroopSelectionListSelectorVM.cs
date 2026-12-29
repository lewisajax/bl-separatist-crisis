using System;
using TaleWorlds.Core.ViewModelCollection.Selector;

namespace SeparatistCrisis.CustomBattle;

public class SCTroopSelectionListSelectorVM : SelectorVM<SCTroopSelectionListSelectorItemVM>
{
	private Action _onActivate;

	public SCTroopSelectionListSelectorVM(int selectedIndex, Action<SelectorVM<SCTroopSelectionListSelectorItemVM>> onChange, Action onActivate)
		: base(selectedIndex, onChange)
	{
		_onActivate = onActivate;
	}

	public void ExecuteOnDropdownActivated()
	{
		_onActivate?.Invoke();
	}
}
