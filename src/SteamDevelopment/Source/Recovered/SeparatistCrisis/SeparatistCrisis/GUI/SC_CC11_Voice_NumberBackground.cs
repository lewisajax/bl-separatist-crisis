using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/Widget[@Id='TextContainer']")]
internal class SC_CC11_Voice_NumberBackground : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_Voice_NumberBackground";

	public override string Attribute => "Sprite";

	public override string Value => "sc_cc_switcher_9";
}
