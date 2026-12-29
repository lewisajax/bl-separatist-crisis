using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationNarrativeStage", "descendant::TextWidget[@Text='@SelectionText']")]
internal class SC_CC14_CharacterCreationNarrativeStage_Stage_Title_Text : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_CharacterCreationNarrativeStage_Stage_Title_Text";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Title";
}
