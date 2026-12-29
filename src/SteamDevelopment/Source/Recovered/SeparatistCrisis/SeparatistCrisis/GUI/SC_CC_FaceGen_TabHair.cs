using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TabToggleWidget[@Brush='FaceGenHairButtonBrush']")]
internal class SC_CC_FaceGen_TabHair : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_TabHair";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Tab.Hair";
}
