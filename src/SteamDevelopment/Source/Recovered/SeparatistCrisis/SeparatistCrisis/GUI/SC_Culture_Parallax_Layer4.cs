using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationCultureStage", "descendant::ParallaxItemBrushWidget[@Id='Layer4Widget']")]
internal sealed class SC_Culture_Parallax_Layer4 : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Culture_Parallax_Layer4";

	public override string Attribute => "Brush";

	public override string Value => "SC.Culture.Parallax.Layer.4";
}
