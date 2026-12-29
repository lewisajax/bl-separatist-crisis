using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationNarrativeStage", "descendant::ButtonWidget[@Brush='FaceGen.Generic.Button']")]
internal class SC_CC_Narrative_Choice : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_Narrative_Choice";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.SelectionButton";
}
