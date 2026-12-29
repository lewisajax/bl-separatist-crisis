using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::ImageWidget[@Brush='SPOptions.Slider.Handle']")]
internal sealed class SC_Difficulty_SliderHandle : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_SliderHandle";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Slider.Standard.Knob";
}
