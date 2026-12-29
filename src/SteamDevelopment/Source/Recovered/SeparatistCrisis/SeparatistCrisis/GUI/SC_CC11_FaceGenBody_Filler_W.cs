using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']")]
internal class SC_CC11_FaceGenBody_Filler_W : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenBody_Filler_W";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "294";
}
