using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::Widget[@Id='SliderParent']")]
internal class SC_CC11_FaceGenProperty_SliderParentW : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenProperty_SliderParentW";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "325";
}
