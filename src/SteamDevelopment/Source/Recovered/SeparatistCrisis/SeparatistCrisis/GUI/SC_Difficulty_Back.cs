using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::ButtonWidget[@Brush='Standard.BackButton']")]
internal sealed class SC_Difficulty_Back : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_Back";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.BackButton";
}
