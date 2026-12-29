using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::ImageWidget[@Brush='FaceGenMaleButtonBrush']")]
internal class SC_CC_FaceGen_MaleCard : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_MaleCard";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.MaleCard";
}
