using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TabToggleWidget[@Brush='FaceGenNoseButtonBrush']")]
internal class SC_CC_FaceGen_TabNose : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_TabNose";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Tab.Nose";
}
