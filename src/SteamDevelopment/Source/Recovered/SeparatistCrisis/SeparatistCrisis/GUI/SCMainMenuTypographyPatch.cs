using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("InitialScreen", "descendant::TextWidget[@Brush='InitialMenuButtonBrush']")]
internal class SCMainMenuTypographyPatch : PrefabExtensionSetAttributePatch
{
	public override string Id => "SCMainMenuTypography";

	public override string Attribute => "Brush";

	public override string Value => "SC.Menu.InitialMenuButtonBrush.SansRegular";
}
