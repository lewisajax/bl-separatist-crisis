using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationGainedProperties", "descendant::Widget[@Sprite='BlankWhiteSquare'][@Color='#99DC30FF']")]
internal class SC_CC14_Gained_FocusBarColor : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_Gained_FocusBarColor";

	public override string Attribute => "Color";

	public override string Value => "#FFFFFFFF";
}
