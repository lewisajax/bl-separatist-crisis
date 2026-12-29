using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::BrushWidget[@Brush='SPOptions.GameKey.Button.Frame']")]
internal sealed class SC_Difficulty_ActionFrame : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_ActionFrame";

	public override string Attribute => "Brush";

	public override string Value => "SPOptions.GameKey.Button.Frame";
}
