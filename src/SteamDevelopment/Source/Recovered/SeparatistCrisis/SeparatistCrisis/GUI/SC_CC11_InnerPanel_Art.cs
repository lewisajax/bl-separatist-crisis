using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TabControl[@Id='PropertyTab']")]
internal class SC_CC11_InnerPanel_Art : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC11_InnerPanel_Art";

	public override string Attribute => "Sprite";

	public override string Value => "sc_cc_inner_panel";
}
