using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("BannerEditor", "descendant::Widget[@Sprite='SPGeneral\\SPOptions\\standart_slider_canvas']")]
internal sealed class SC_BE30_SliderCanvas : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_BE30_SliderCanvas";

	public override string Attribute => "Sprite";

	public override string Value => "sc_ui_slider_canvas";
}
