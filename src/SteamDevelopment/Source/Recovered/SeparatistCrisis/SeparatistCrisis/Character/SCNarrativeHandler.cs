using TaleWorlds.CampaignSystem.CharacterCreationContent;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Character;

internal sealed class SCNarrativeHandler : ICharacterCreationContentHandler
{
	public void InitializeContent(CharacterCreationManager manager)
	{
	}

	public void AfterInitializeContent(CharacterCreationManager manager)
	{
		SCNarrativeInjector.Ensure(manager);
		manager.CharacterCreationContent.ChangeReviewPageDescription(new TextObject("{=!}The galaxy awaits. Review your history and prepare to set out among the stars."));
	}

	public void OnStageCompleted(CharacterCreationStageBase stage)
	{
	}

	public void OnCharacterCreationFinalize(CharacterCreationManager manager)
	{
	}
}
