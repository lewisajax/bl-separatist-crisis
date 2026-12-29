using System.Xml;

namespace SeparatistCrisis.GUI;

internal static class SCUIBorderedTitle
{
	internal const string Brush = "SC.UI.Title";

	internal const string Sprite = "sc_ui_title_bar";

	internal static XmlDocument Create(int topMargin)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(string.Format("<Widget WidthSizePolicy=\"Fixed\" HeightSizePolicy=\"Fixed\"\n                SuggestedWidth=\"620\" SuggestedHeight=\"70\"\n                HorizontalAlignment=\"Center\" VerticalAlignment=\"Top\"\n                MarginTop=\"{0}\" Sprite=\"{1}\" DoNotAcceptEvents=\"true\">\n                <Children>\n                    <TextWidget WidthSizePolicy=\"StretchToParent\" HeightSizePolicy=\"StretchToParent\"\n                        HorizontalAlignment=\"Center\" VerticalAlignment=\"Center\"\n                        Brush=\"{2}\" Text=\"@Title\" DoNotAcceptEvents=\"true\" />\n                </Children>\n            </Widget>", topMargin, "sc_ui_title_bar", "SC.UI.Title"));
		return xmlDocument;
	}
}
