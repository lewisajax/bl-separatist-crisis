using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']")]
internal class SC_CC13_PanelSprite : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_PanelSprite";

	public override string Attribute => "Sprite";

	public override string Value => "sc_cc_extension_panel";
}
