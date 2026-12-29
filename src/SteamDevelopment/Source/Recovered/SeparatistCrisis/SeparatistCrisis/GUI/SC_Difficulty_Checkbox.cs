using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::ButtonWidget[@Brush='SPOptions.Checkbox.Empty.Button']")]
internal sealed class SC_Difficulty_Checkbox : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_Checkbox";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Checkbox";
}
