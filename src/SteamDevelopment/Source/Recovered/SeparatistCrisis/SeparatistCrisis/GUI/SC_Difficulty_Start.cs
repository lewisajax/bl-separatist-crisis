using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::ButtonWidget[@Brush='Popup.Done.Button.NineGrid']")]
internal sealed class SC_Difficulty_Start : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_Start";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.NextButton";
}
