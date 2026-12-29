using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::ButtonWidget[@Id='FemaleGenderButton']/Children/ImageWidget")]
internal class SC_CC11_Female_Image_SuggestedWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_Female_Image_SuggestedWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "94";
}
