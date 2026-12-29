using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationGainedProperties", "descendant::ListPanel[@Sprite='General\\CharacterCreation\\focus_amount_frame']")]
internal class SC_CC14_Gained_FocusFrame : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_Gained_FocusFrame";

	public override string Attribute => "Sprite";

	public override string Value => "sc_cc_focus_frame_9";
}
