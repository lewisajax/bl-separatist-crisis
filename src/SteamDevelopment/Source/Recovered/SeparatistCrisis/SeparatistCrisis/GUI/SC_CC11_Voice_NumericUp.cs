using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/ButtonWidget[@Id='NumericUp']")]
internal class SC_CC11_Voice_NumericUp : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_Voice_NumericUp";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.ArrowRight";
}
