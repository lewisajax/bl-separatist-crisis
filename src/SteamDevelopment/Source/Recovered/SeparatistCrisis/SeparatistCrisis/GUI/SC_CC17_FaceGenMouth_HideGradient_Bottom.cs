using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenMouth", "descendant::ScrollablePanel//Widget[@Sprite='General\\CharacterCreation\\character_creation_scroll_gradient'][@VerticalAlignment='Bottom']")]
internal sealed class SC_CC17_FaceGenMouth_HideGradient_Bottom : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_FaceGenMouth_HideGradient_Bottom";

	public override string Attribute => "IsVisible";

	public override string Value => "false";
}
