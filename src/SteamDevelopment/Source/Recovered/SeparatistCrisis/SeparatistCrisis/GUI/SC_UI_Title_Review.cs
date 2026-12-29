using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationReviewStage", "descendant::Widget[@Id='RightPanel']/Children/TextWidget[@Text='@Title' and @Brush='Stage.Title.Text']")]
internal sealed class SC_UI_Title_Review : PrefabExtensionReplacePatch
{
	public override string Id => "SC_UI_Title_Review";

	public override XmlDocument GetPrefabExtension()
	{
		return SCUIBorderedTitle.Create(24);
	}
}
