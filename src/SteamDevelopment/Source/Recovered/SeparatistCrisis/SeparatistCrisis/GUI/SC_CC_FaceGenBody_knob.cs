using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::SliderWidget[@Id='ScrollBar']//ImageWidget[@Brush='SPOptions.Slider.Handle']")]
internal class SC_CC_FaceGenBody_knob : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGenBody_knob";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.SliderKnob";
}
