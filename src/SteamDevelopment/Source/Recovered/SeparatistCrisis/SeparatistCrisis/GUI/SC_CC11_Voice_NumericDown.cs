using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/ButtonWidget[@Id='NumericDown']")]
internal class SC_CC11_Voice_NumericDown : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_Voice_NumericDown";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.ArrowLeft";
}
