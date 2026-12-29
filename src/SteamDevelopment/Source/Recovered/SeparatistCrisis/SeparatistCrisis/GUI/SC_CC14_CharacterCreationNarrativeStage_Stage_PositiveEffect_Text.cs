using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationNarrativeStage", "descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.PositiveEffect.Text']")]
internal class SC_CC14_CharacterCreationNarrativeStage_Stage_PositiveEffect_Text : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_CharacterCreationNarrativeStage_Stage_PositiveEffect_Text";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Text.Positive";
}
