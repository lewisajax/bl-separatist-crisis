using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::ButtonWidget[@Id='MaleGenderButton']")]
internal class SC_CC14_GenderMale_Background : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_GenderMale_Background";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.GenderCard";
}
