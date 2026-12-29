using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TextWidget[@Text='@Title' and @Brush='Stage.Title.Text']")]
internal sealed class SC_UI_Title_FaceGen : PrefabExtensionReplacePatch
{
	public override string Id => "SC_UI_Title_FaceGen";

	public override XmlDocument GetPrefabExtension()
	{
		return SCUIBorderedTitle.Create(28);
	}
}
