using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("BannerEditor", "descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Crafting.Property.Name.Text']")]
internal class SC_CC14_BannerEditor_Crafting_Property_Name_Text : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC14_BannerEditor_Crafting_Property_Name_Text";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Text.Label";
}
