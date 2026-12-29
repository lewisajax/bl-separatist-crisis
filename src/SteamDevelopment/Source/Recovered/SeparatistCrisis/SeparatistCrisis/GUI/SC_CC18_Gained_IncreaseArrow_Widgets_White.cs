using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationGainedProperties", "descendant::Widget[@Sprite='General\\CharacterCreation\\increasing_icon']")]
internal sealed class SC_CC18_Gained_IncreaseArrow_Widgets_White : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC18_Gained_IncreaseArrow_Widgets_White";

	public override string Attribute => "Color";

	public override string Value => "#FFFFFFFF";
}
