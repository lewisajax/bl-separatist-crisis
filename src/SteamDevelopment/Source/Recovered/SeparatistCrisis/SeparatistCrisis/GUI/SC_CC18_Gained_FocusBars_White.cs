using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationGainedProperties", "descendant::ListPanel[@Sprite='General\\CharacterCreation\\focus_amount_frame']//Widget[@Sprite='BlankWhiteSquare']")]
internal sealed class SC_CC18_Gained_FocusBars_White : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC18_Gained_FocusBars_White";

	public override string Attribute => "Color";

	public override string Value => "#FFFFFFFF";
}
