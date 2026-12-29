using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace SeparatistCrisis.ShipMenu.ViewModels;

public class SelectableShipItemPropertyVM : SelectableItemPropertyVM
{
	public new enum PropertyType
	{
		None,
		Health,
		Troops,
		Prisoners,
		Escape,
		Speed,
		Cargo,
		Fee
	}

	private int _changeAmount;

	[DataSourceProperty]
	public int ChangeAmount
	{
		get
		{
			return _changeAmount;
		}
		set
		{
			if (value != _changeAmount)
			{
				_changeAmount = value;
				OnPropertyChangedWithValue(value, "ChangeAmount");
			}
		}
	}

	public SelectableShipItemPropertyVM(string name, string value, int changeAmount, PropertyType type, BasicTooltipViewModel hint = null, bool isWarning = false)
		: base(name, value, isWarning, hint)
	{
		ChangeAmount = changeAmount;
		Type = (int)type;
	}
}
