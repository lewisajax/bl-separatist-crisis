using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationReviewStage", "descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Description.Text']")]
internal class SC_CC14_CharacterCreationReviewStage_Stage_Description_Text : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_CharacterCreationReviewStage_Stage_Description_Text";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Text.Description";
}
