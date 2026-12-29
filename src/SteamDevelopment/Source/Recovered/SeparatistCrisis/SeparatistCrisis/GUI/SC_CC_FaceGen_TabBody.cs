using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TabToggleWidget[@Brush='FaceGenBodyButtonBrush']")]
internal class SC_CC_FaceGen_TabBody : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_TabBody";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Tab.Body";
}
