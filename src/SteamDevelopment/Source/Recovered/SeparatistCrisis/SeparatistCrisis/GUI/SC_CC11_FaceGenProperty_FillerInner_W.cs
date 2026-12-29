using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']/Children/Widget")]
internal class SC_CC11_FaceGenProperty_FillerInner_W : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenProperty_FillerInner_W";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "294";
}
