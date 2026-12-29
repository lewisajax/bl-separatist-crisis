using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/ButtonWidget[@Id='NumericDown']")]
internal class SC_CC11_Voice_NumericDownHeight : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_Voice_NumericDownHeight";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "28";
}
