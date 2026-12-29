using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationClanNamingStage", "descendant::*[self::TextWidget or self::RichTextWidget][@Brush='FaceGen.Input.Text']")]
internal class SC_CC14_CharacterCreationClanNamingStage_FaceGen_Input_Text : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_CharacterCreationClanNamingStage_FaceGen_Input_Text";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Text.Action";
}
