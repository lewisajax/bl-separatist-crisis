using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::Widget[@Sprite='General\\CharacterCreation\\character_creation_panel']")]
internal class SC_CC_FaceGen_Panel : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_Panel";

	public override string Attribute => "Sprite";

	public override string Value => "sc_cc_panel";
}
