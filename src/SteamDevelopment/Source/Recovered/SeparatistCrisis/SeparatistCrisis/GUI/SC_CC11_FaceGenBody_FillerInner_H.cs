using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']/Children/Widget")]
internal class SC_CC11_FaceGenBody_FillerInner_H : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenBody_FillerInner_H";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "18";
}
