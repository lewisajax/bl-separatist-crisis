using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TabToggleWidget[@Brush='FaceGenMouthButtonBrush']")]
internal class SC_CC_FaceGen_TabMouth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_TabMouth";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Tab.Mouth";
}
