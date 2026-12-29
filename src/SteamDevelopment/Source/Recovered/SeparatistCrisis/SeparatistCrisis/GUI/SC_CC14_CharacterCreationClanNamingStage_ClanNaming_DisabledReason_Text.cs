using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationClanNamingStage", "descendant::*[self::TextWidget or self::RichTextWidget][@Brush='ClanNaming.DisabledReason.Text']")]
internal class SC_CC14_CharacterCreationClanNamingStage_ClanNaming_DisabledReason_Text : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_CharacterCreationClanNamingStage_ClanNaming_DisabledReason_Text";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Text.Description";
}
