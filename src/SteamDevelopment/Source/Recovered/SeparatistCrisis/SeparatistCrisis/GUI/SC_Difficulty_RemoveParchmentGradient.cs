using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::Widget[@Sprite='General\\CharacterCreation\\character_creation_scroll_gradient']")]
internal sealed class SC_Difficulty_RemoveParchmentGradient : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_RemoveParchmentGradient";

	public override string Attribute => "AlphaFactor";

	public override string Value => "0";
}
