using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("BannerEditor", "descendant::ImageWidget[@Id='VerticalScrollbarHandle']")]
internal sealed class SC_BE30_ScrollbarThumb : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_BE30_ScrollbarThumb";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Scrollbar.Simple.Thumb";
}
