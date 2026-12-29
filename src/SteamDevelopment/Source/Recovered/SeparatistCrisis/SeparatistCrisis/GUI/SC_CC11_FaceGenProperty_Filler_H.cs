using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']")]
internal class SC_CC11_FaceGenProperty_Filler_H : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenProperty_Filler_H";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "18";
}
