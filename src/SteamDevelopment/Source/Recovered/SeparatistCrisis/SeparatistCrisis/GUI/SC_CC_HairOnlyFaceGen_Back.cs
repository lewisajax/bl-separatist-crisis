using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("HairOnlyFaceGen", "descendant::ButtonWidget[@Brush='Standard.BackButton']")]
internal class SC_CC_HairOnlyFaceGen_Back : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_HairOnlyFaceGen_Back";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.BackButton";
}
