using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TabToggleWidget[@Brush='FaceGenFaceButtonBrush']")]
internal class SC_CC_FaceGen_TabFace : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_TabFace";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Tab.Face";
}
