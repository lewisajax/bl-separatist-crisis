using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::Widget[@Sprite='SPGeneral\\SPOptions\\standart_slider_canvas']")]
internal sealed class SC_Difficulty_SliderCanvas : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_SliderCanvas";

	public override string Attribute => "Sprite";

	public override string Value => "sc_ui_slider_canvas";
}
