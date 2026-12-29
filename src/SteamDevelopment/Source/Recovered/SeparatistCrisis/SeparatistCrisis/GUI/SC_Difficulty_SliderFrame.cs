using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::Widget[@Sprite='SPGeneral\\SPOptions\\standart_slider_frame']")]
internal sealed class SC_Difficulty_SliderFrame : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_SliderFrame";

	public override string Attribute => "Sprite";

	public override string Value => "SPGeneral\\SPOptions\\standart_slider_frame";
}
