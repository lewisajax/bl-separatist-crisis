using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationOptionsStage", "descendant::Standard.DropdownWithHorizontalControl")]
internal sealed class SC_Difficulty_Selector : PrefabExtensionReplacePatch
{
	public override string Id => "SC_Difficulty_Selector";

	public override XmlDocument GetPrefabExtension()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml("<SC.Standard.DropdownWithHorizontalControl Id=\"SelectionOption\"\n                VerticalAlignment=\"Center\" IsVisible=\"false\" HorizontalAlignment=\"Center\"\n                Parameter.SelectorDataSource=\"{SelectionSelector}\"\n                Parameter.HintDataSource=\"{..\\Hint}\" Parameter.IsEnabled=\"@IsEnabled\" />");
		return xmlDocument;
	}
}
