using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenNose", "descendant::ScrollablePanel//Widget[@Sprite='General\\CharacterCreation\\character_creation_scroll_gradient'][@VerticalAlignment='Top']")]
internal sealed class SC_CC17_FaceGenNose_HideGradient_Top : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_FaceGenNose_HideGradient_Top";

	public override string Attribute => "IsVisible";

	public override string Value => "false";
}
