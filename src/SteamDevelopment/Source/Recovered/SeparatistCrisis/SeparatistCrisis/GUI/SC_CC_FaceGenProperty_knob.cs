using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::SliderWidget[@Id='ScrollBar']//ImageWidget[@Brush='SPOptions.Slider.Handle']")]
internal class SC_CC_FaceGenProperty_knob : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGenProperty_knob";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.SliderKnob";
}
