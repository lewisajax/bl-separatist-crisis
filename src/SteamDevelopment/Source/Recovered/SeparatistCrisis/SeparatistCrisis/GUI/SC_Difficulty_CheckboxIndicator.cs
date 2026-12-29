using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::ImageWidget[@Id='ToggleIndicator']")]
internal sealed class SC_Difficulty_CheckboxIndicator : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_CheckboxIndicator";

	public override string Attribute => "AlphaFactor";

	public override string Value => "0";
}
