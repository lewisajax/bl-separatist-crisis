using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationCultureStage", "descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Culture.Text']")]
internal class SC_CC14_CharacterCreationCultureStage_Culture_Text : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_CharacterCreationCultureStage_Culture_Text";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Text.Action";
}
