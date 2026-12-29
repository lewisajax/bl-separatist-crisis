using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::TextWidget[@Brush='FaceGen.Property.Text']")]
internal class SC_CC11_FaceGenBody_BodyLabels : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_FaceGenBody_BodyLabels";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.Text";
}
