using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/Widget[@Id='TextContainer']/Children/TextWidget[@Id='NumericText']")]
internal class SC_CC11_Voice_NumberText : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_Voice_NumberText";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.VoiceNumberText";
}
