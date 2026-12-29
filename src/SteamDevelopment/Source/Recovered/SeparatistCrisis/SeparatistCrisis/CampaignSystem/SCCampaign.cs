using TaleWorlds.CampaignSystem;
using TaleWorlds.SaveSystem;
using TaleWorlds.SaveSystem.Load;

namespace SeparatistCrisis.CampaignSystem;

public class SCCampaign
{
	private Campaign.GameLoadingType _gameLoadingType;

	[SaveableProperty(1)]
	public SCCampaignObjectManager CampaignObjectManager { get; private set; }

	public static SCCampaign Current { get; set; }

	public Campaign.GameLoadingType CampaignGameLoadingType => _gameLoadingType;

	public SCCampaign()
	{
		CampaignObjectManager = new SCCampaignObjectManager();
	}

	[LoadInitializationCallback]
	private void OnLoad(MetaData metaData, ObjectLoadData objectLoadData)
	{
	}

	public void SetLoadingParameters(Campaign.GameLoadingType gameLoadingType)
	{
		Current = this;
		_gameLoadingType = gameLoadingType;
	}

	public void OnDestroy()
	{
		Campaign.Current.WaitAsyncTasks();
		Current = null;
	}
}
