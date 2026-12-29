using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/ButtonWidget[@Id='NumericDown']")]
internal class SC_CC11_Voice_NumericDownWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_Voice_NumericDownWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "28";
}
