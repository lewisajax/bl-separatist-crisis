using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("BannerEditor", "descendant::BrushWidget[@Id='SliderHandle']")]
internal sealed class SC_BE30_SliderKnob : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_BE30_SliderKnob";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Slider.Standard.Knob";
}
