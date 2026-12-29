using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationGainedProperties", "descendant::ListPanel[@Sprite='General\\CharacterCreation\\focus_amount_frame']")]
internal class SC_CC14_Gained_FocusColor : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_Gained_FocusColor";

	public override string Attribute => "Color";

	public override string Value => "#FFFFFFFF";
}
