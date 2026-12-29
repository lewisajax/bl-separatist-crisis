using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[1]")]
internal class SC_CC11_FaceGenProperty_Canvas_W : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenProperty_Canvas_W";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "300";
}
