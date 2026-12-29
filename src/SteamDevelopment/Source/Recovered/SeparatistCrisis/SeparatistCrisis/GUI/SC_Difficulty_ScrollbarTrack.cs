using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::ScrollbarWidget/Children/Widget[@Sprite='BlankWhiteSquare_9']")]
internal sealed class SC_Difficulty_ScrollbarTrack : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_Difficulty_ScrollbarTrack";

	public override string Attribute => "Color";

	public override string Value => "#929CA8FF";
}
