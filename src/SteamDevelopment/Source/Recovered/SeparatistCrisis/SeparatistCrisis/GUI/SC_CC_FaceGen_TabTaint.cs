using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TabToggleWidget[@Brush='FaceGenTaintButtonBrush']")]
internal class SC_CC_FaceGen_TabTaint : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_TabTaint";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Tab.Taint";
}
