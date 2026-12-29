using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationCultureStage", "descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Title.Text' and not(@Text='@Title')]")]
internal sealed class SC_UI_Culture_Subheading : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_UI_Culture_Subheading";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Title";
}
