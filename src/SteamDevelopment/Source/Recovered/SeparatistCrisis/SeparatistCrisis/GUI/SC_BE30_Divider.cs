using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("BannerEditor", "descendant::Widget[@Sprite='Clan\\stone_divider_thin']")]
internal sealed class SC_BE30_Divider : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_BE30_Divider";

	public override string Attribute => "Sprite";

	public override string Value => "sc_ui_section_divider";
}
