using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("InitialScreen", "descendant::BrushWidget[@Brush='InitialMenu.Logo.WarSails']")]
internal class SCMainMenuWarSailsLogoHidePatch : PrefabExtensionSetAttributePatch
{
	public override string Id => "SCMainMenuWarSailsLogoHide";

	public override string Attribute => "IsVisible";

	public override string Value => "false";
}
