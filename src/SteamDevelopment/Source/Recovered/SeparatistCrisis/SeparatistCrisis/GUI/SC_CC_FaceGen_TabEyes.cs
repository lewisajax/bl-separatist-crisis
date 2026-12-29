using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TabToggleWidget[@Brush='FaceGenEyesButtonBrush']")]
internal class SC_CC_FaceGen_TabEyes : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_TabEyes";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Tab.Eyes";
}
