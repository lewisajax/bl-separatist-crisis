using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::SliderWidget[@Id='ScrollBar']")]
internal class SC_CC11_FaceGenProperty_Track_H : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenProperty_Track_H";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "24";
}
