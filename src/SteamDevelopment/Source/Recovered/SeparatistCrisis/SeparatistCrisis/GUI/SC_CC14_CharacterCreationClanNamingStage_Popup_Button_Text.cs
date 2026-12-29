using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationClanNamingStage", "descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Popup.Button.Text']")]
internal class SC_CC14_CharacterCreationClanNamingStage_Popup_Button_Text : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_CharacterCreationClanNamingStage_Popup_Button_Text";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Text.Action";
}
