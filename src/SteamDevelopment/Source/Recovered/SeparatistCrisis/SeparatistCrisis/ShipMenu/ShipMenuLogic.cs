using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace SeparatistCrisis.ShipMenu;

public class ShipMenuLogic
{
	public MobileParty Party { get; private set; }

	public Settlement Settlement { get; private set; }

	public void Initialize(ShipMenuHelper.MenuMode menuMode, MobileParty party)
	{
		Party = party;
	}

	public void Initialize(ShipMenuHelper.MenuMode menuMode, MobileParty party, Settlement settlement)
	{
		Party = party;
		Settlement = settlement;
	}
}
