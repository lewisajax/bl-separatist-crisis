using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationCultureStage", "descendant::ParallaxItemBrushWidget[@Id='Layer3Widget']")]
internal sealed class SC_Culture_Parallax24_Layer3_SuggestedHeight : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Culture_Parallax24_Layer3_SuggestedHeight";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "990";
}
