using TaleWorlds.CampaignSystem;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.CampaignSystem;

public class SCCampaignBehavior : CampaignBehaviorBase
{
	[SaveableField(1)]
	private SCCampaign _campaign;

	public SCCampaignBehavior()
	{
		_campaign = new SCCampaign();
		SCCampaign.Current = _campaign;
	}

	public override void RegisterEvents()
	{
	}

	public override void SyncData(IDataStore dataStore)
	{
		dataStore.SyncData("SCCampaign", ref _campaign);
		if (dataStore.IsLoading)
		{
			SCCampaign.Current = _campaign;
		}
	}
}
