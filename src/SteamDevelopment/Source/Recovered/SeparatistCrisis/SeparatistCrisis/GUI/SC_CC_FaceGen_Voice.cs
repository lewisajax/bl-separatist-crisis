using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::ButtonWidget[@Brush='FaceGen.VoiceSample.Button']")]
internal class SC_CC_FaceGen_Voice : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC_FaceGen_Voice";

	public override string Attribute => "Brush";

	public override string Value => "SC.CC.VoiceSample";
}
