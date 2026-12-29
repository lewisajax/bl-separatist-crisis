using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[1]")]
internal class SC_CC11_FaceGenProperty_Canvas_H : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenProperty_Canvas_H";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "19";
}
