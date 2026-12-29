using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Force;

internal sealed class ForceStudy : CampaignBehaviorBase
{
	internal static ForceStudy Current;

	private int _learned;

	internal bool Knows(int i)
	{
		return (_learned & (1 << i)) != 0;
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSession);
		CampaignEvents.SettlementEntered.AddNonSerializedListener(this, Entered);
	}

	public override void SyncData(IDataStore store)
	{
		store.SyncData("sc_force_books_learned_v1", ref _learned);
	}

	private static ItemObject Book(int i)
	{
		return MBObjectManager.Instance.GetObject<ItemObject>(Powers.Book[i]);
	}

	private static int Count(ItemRoster roster, ItemObject item)
	{
		if (roster == null || item == null)
		{
			return 0;
		}
		int num = 0;
		foreach (ItemRosterElement item2 in roster)
		{
			if (item2.EquipmentElement.Item == item)
			{
				num += item2.Amount;
			}
		}
		return num;
	}

	private void Stock(Settlement settlement)
	{
	}

	private void Entered(MobileParty party, Settlement settlement, Hero hero)
	{
		if (party == MobileParty.MainParty)
		{
			Stock(settlement);
		}
	}

	private void OnSession(CampaignGameStarter starter)
	{
		ForcePerks.Configure();
	}
}
