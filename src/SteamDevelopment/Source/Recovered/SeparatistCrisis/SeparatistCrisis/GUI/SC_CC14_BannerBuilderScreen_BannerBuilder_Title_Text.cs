using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("BannerBuilderScreen", "descendant::*[self::TextWidget or self::RichTextWidget][@Brush='BannerBuilder.Title.Text']")]
internal class SC_CC14_BannerBuilderScreen_BannerBuilder_Title_Text : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_BannerBuilderScreen_BannerBuilder_Title_Text";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Title";
}
