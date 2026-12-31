using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace SeparatistCrisis.NotableNames
{
	public sealed class Names : CampaignBehaviorBase
	{
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Apply);
			CampaignEvents.OnNewGameCreatedPartialFollowUpEndEvent.AddNonSerializedListener(this, Apply);
		}

		public override void SyncData(IDataStore dataStore)
		{
		}

		private void Apply(CampaignGameStarter starter)
		{
			VolunteerTierBalance.ResetAllSettlementVolsToTier1();
			foreach (Settlement item in Settlement.All)
			{
				if (item != null)
				{
					GameplayRepairs.Normalize(item);
				}
			}
		}
	}
}
