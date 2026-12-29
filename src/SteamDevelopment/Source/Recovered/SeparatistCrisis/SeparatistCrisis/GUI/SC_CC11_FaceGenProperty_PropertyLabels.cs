using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenProperty", "descendant::RichTextWidget[@Brush='FaceGen.Property.Text']")]
internal class SC_CC11_FaceGenProperty_PropertyLabels : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenProperty_PropertyLabels";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Text";
}
