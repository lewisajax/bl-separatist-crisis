using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterCreationContent;

namespace SeparatistCrisis.Character;

internal sealed class SCCreationFallbackBehavior : CampaignBehaviorBase
{
	public override void RegisterEvents()
	{
		CampaignEvents.OnCharacterCreationInitializedEvent.AddNonSerializedListener(this, OnInitialized);
	}

	public override void SyncData(IDataStore store)
	{
	}

	private static void OnInitialized(CharacterCreationManager manager)
	{
		if (manager != null)
		{
			SCNarrativeInjector.ResetSession();
			SCNarrativeInjector.Install();
			manager.RegisterCharacterCreationContentHandler(new SCNarrativeHandler(), 1050);
		}
	}
}
