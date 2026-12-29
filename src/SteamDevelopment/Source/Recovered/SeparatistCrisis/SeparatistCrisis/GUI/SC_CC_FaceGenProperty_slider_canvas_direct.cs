using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Sprite='SPGeneral\\SPOptions\\standart_slider_canvas']")]
internal class SC_CC_FaceGenProperty_slider_canvas_direct : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGenProperty_slider_canvas_direct";

	public override string Attribute => "Sprite";

	public override string Value => "sc_cc_slider_canvas";
}
