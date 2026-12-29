using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::Widget[@Id='SliderParent']")]
internal class SC_CC11_FaceGenProperty_SliderParentH : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenProperty_SliderParentH";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "32";
}
