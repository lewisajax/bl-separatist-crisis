using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationClanNamingStage", "descendant::Widget[@Id='RightPanel']")]
internal class SC_CC_CharacterCreationClanNamingStage_Panel : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_CharacterCreationClanNamingStage_Panel";

	public override string Attribute => "Sprite";

	public override string Value => "sc_cc_panel";
}
