using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationGainedProperties", "descendant::Widget[@Sprite='General\\CharacterCreation\\increasing_icon']")]
internal class SC_CC14_Gained_SkillIncreaseArrowColor : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_Gained_SkillIncreaseArrowColor";

	public override string Attribute => "Color";

	public override string Value => "#FFFFFFFF";
}
