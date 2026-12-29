using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::ButtonWidget[@Id='FemaleGenderButton']")]
internal class SC_CC14_GenderFemale_Background : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_GenderFemale_Background";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.GenderCard";
}
