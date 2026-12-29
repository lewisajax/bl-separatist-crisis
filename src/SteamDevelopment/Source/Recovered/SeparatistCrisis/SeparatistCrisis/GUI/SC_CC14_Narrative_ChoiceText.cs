using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationNarrativeStage", "descendant::NavigatableListPanel[@Id='ItemList']//TextWidget[@Text='@ActionText']")]
internal class SC_CC14_Narrative_ChoiceText : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_Narrative_ChoiceText";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Text.Choice";
}
