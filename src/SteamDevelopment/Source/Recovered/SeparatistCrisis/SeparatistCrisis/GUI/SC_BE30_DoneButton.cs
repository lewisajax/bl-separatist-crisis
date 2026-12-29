using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("BannerEditor", "descendant::ButtonWidget[@Brush='Popup.Done.Button.NineGrid']")]
internal sealed class SC_BE30_DoneButton : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_BE30_DoneButton";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Button.Primary";
}
