using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("BannerEditor", "descendant::ButtonWidget[@Brush='Standard.BackButton']")]
internal sealed class SC_BE30_BackButton : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_BE30_BackButton";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Button.Back";
}
