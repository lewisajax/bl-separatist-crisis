using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenEyes", "descendant::ButtonWidget[@Brush='Creation.NumericRightArrow']")]
internal class SC_CC_FaceGenEyes_ArrowRight : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGenEyes_ArrowRight";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.ArrowRight";
}
