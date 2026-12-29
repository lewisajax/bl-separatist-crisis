using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationCultureStage", "descendant::ParallaxItemBrushWidget[@Id='Layer1Widget']")]
internal sealed class SC_Culture_Parallax_Layer1 : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Culture_Parallax_Layer1";

	public override string Attribute => "Brush";

	public override string Value => "SC.Culture.Parallax.Layer.1";
}
