using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenMouth", "descendant::ButtonWidget[@Brush='Creation.NumericLeftArrow']")]
internal class SC_CC_FaceGenMouth_ArrowLeft : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGenMouth_ArrowLeft";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.ArrowLeft";
}
