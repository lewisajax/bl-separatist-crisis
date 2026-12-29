using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace SeparatistCrisis.Behaviors;

internal sealed class SCRecruitmentBehavior : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
		CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, Refresh);
		CampaignEvents.BeforeSettlementEnteredEvent.AddNonSerializedListener(this, BeforeSettlementEntered);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	private void OnSessionLaunched(CampaignGameStarter starter)
	{
		foreach (Settlement item in Settlement.All)
		{
			Refresh(item);
		}
	}

	private void BeforeSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
	{
		if (party == MobileParty.MainParty)
		{
			Refresh(settlement);
		}
	}

	private void Refresh(Settlement settlement)
	{
		if (settlement == null || (!settlement.IsTown && !settlement.IsVillage))
		{
			return;
		}
		string text = SCMarketStockBehavior.MarketCulture(settlement);
		if (text != "republic" && text != "separatist")
		{
			return;
		}
		int num = 0;
		foreach (Hero notable in settlement.Notables)
		{
			SCRecruitmentPools.RefreshSlots(text, num, notable.VolunteerTypes, SCRecruitmentPools.Find, (CharacterObject troop) => troop.Tier);
			num++;
		}
	}
}
