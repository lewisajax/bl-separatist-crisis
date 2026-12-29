using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::ImageWidget[@Brush='FaceGenFemaleButtonBrush']")]
internal class SC_CC_FaceGen_FemaleCard : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_FemaleCard";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.FemaleCard";
}
