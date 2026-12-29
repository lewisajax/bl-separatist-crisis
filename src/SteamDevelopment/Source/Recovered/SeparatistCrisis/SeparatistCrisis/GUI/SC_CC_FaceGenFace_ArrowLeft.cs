using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenFace", "descendant::ButtonWidget[@Brush='Creation.NumericLeftArrow']")]
internal class SC_CC_FaceGenFace_ArrowLeft : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGenFace_ArrowLeft";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.ArrowLeft";
}
