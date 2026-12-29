using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("BannerEditor", "descendant::Widget[@Sprite='SPGeneral\\SPOptions\\standart_slider_frame']")]
internal sealed class SC_BE30_SliderFrame : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_BE30_SliderFrame";

	public override string Attribute => "Sprite";

	public override string Value => "SPGeneral\\SPOptions\\standart_slider_frame";
}
