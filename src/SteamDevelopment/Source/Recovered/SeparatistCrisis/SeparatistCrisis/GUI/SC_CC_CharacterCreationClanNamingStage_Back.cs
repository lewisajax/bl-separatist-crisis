using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationClanNamingStage", "descendant::ButtonWidget[@Brush='Standard.BackButton']")]
internal class SC_CC_CharacterCreationClanNamingStage_Back : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_CharacterCreationClanNamingStage_Back";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.BackButton";
}
