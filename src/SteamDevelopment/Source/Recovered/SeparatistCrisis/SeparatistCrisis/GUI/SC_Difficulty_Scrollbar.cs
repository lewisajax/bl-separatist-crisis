using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::ImageWidget[@Brush='FaceGen.Scrollbar.Handle']")]
internal sealed class SC_Difficulty_Scrollbar : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_Scrollbar";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Scrollbar.Simple.Thumb";
}
