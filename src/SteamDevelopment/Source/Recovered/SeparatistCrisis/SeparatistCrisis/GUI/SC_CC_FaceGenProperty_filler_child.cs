using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']/Children/Widget[@Sprite='SPGeneral\\SPOptions\\standart_slider_fill']")]
internal class SC_CC_FaceGenProperty_filler_child : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGenProperty_filler_child";

	public override string Attribute => "Sprite";

	public override string Value => "sc_cc_slider_fill";
}
