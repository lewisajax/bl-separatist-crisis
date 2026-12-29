using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("BannerEditor", "descendant::Widget[@Sprite='General\\CharacterCreation\\character_creation_scroll_gradient']")]
internal sealed class SC_BE30_RemoveBottomGradients : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_BE30_RemoveBottomGradients";

	public override string Attribute => "IsVisible";

	public override string Value => "false";
}
