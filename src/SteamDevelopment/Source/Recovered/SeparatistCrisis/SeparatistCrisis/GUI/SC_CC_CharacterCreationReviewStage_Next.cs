using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationReviewStage", "descendant::ButtonWidget[@Brush='Popup.Done.Button.NineGrid']")]
internal class SC_CC_CharacterCreationReviewStage_Next : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_CharacterCreationReviewStage_Next";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.NextButton";
}
