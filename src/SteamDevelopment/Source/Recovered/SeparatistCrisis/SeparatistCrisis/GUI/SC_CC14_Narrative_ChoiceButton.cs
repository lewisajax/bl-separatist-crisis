using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationNarrativeStage", "descendant::NavigatableListPanel[@Id='ItemList']//ButtonWidget[@Command.Click='ExecuteSelect']")]
internal class SC_CC14_Narrative_ChoiceButton : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_Narrative_ChoiceButton";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Selection";
}
