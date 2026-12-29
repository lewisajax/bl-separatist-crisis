using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("InitialScreen", "descendant::Widget[@Sprite='General\\InitialMenu\\main_menu_texture']")]
internal class SCMainMenuPanelPatch : PrefabExtensionSetAttributePatch
{
	public override string Id => "SCMainMenuPanel";

	public override string Attribute => "Sprite";

	public override string Value => "sc_menu_panel";
}
