using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TextWidget[@Text='@DoneBtnLbl']")]
internal class SC_CC11_FaceGen_DoneText : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGen_DoneText";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Text";
}
