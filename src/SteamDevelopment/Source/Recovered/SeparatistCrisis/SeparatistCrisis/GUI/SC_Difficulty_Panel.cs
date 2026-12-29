using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::Widget[@Id='RightPanel']")]
internal sealed class SC_Difficulty_Panel : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_Panel";

	public override string Attribute => "Sprite";

	public override string Value => "sc_cc_panel";
}
