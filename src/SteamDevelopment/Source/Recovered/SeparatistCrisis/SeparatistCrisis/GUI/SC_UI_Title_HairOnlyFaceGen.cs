using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("HairOnlyFaceGen", "descendant::RichTextWidget[@Text='@Title' and @Brush='Stage.Title.Text']")]
internal sealed class SC_UI_Title_HairOnlyFaceGen : PrefabExtensionReplacePatch
{
	public override string Id => "SC_UI_Title_HairOnlyFaceGen";

	public override XmlDocument GetPrefabExtension()
	{
		return SCUIBorderedTitle.Create(28);
	}
}
