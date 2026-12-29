using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::SliderWidget[@Id='ScrollBar']/Children/ImageWidget[@Id='SliderHandle']")]
internal class SC_CC11_FaceGenBody_Handle_H : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenBody_Handle_H";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "20";
}
