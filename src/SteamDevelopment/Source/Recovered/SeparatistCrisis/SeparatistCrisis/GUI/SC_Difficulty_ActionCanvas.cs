using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::BrushWidget[@Brush='SPOptions.GameKey.Button.Canvas']")]
internal sealed class SC_Difficulty_ActionCanvas : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_ActionCanvas";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Panel.Inset";
}
