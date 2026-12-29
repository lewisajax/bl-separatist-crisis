using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::*[self::TextWidget or self::RichTextWidget][@Brush='SPOptions.OptionName.Text']")]
internal class SC_CC14_CharacterCreationOptionsStage_SPOptions_OptionName_Text : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_CharacterCreationOptionsStage_SPOptions_OptionName_Text";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Text.Label";
}
