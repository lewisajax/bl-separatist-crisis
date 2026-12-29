using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/Widget[@Id='TextContainer']")]
internal class SC_CC11_Voice_NumberH : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_Voice_NumberH";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "35";
}
