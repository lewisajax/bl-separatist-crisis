using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationReviewStage", "descendant::ButtonWidget[@Brush='Standard.BackButton']")]
internal class SC_CC_CharacterCreationReviewStage_Back : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_CharacterCreationReviewStage_Back";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.BackButton";
}
