using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::Widget[@Id='RightPanel']/Children/TextWidget[@Text='@Title' and @Brush='Stage.Title.Text']")]
internal sealed class SC_UI_Title_Options : PrefabExtensionReplacePatch
{
	public override string Id => "SC_UI_Title_Options";

	public override XmlDocument GetPrefabExtension()
	{
		return SCUIBorderedTitle.Create(24);
	}
}
