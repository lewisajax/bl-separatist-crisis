using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::ButtonWidget[@Brush='Standard.BackButton']")]
internal class SC_CC_FaceGen_Back : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_Back";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.BackButton";
}
