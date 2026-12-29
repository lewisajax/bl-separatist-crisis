using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::SliderWidget[@Id='ScrollBar']")]
internal class SC_CC11_FaceGenBody_SliderBottom : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenBody_SliderBottom";

	public override string Attribute => "MarginBottom";

	public override string Value => "13";
}
