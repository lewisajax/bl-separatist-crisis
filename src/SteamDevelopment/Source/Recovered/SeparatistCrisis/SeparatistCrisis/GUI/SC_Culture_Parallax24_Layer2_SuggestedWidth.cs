using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationCultureStage", "descendant::ParallaxItemBrushWidget[@Id='Layer2Widget']")]
internal sealed class SC_Culture_Parallax24_Layer2_SuggestedWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Culture_Parallax24_Layer2_SuggestedWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "1160";
}
