using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::SliderWidget[@Id='ScrollBar']")]
internal class SC_CC11_FaceGenProperty_Track_W : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenProperty_Track_W";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "296";
}
