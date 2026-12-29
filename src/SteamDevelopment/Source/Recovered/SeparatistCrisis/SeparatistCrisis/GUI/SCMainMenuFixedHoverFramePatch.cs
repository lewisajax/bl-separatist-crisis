using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("InitialScreen", "descendant::ButtonWidget[@Command.Click='ExecuteAction']/Children/ListPanel[@UpdateChildrenStates='true']")]
internal class SCMainMenuFixedHoverFramePatch : PrefabExtensionReplacePatch
{
	private readonly XmlDocument _replacement = new XmlDocument();

	public override string Id => "SCMainMenuFixedHoverFrame";

	public SCMainMenuFixedHoverFramePatch()
	{
		_replacement.LoadXml("\n<Widget WidthSizePolicy=\"Fixed\" HeightSizePolicy=\"Fixed\"\n        SuggestedWidth=\"338\" SuggestedHeight=\"54\"\n        HorizontalAlignment=\"Center\" VerticalAlignment=\"Center\"\n        UpdateChildrenStates=\"true\">\n  <Children>\n    <ImageWidget WidthSizePolicy=\"Fixed\" HeightSizePolicy=\"Fixed\"\n                 SuggestedWidth=\"338\" SuggestedHeight=\"54\"\n                 HorizontalAlignment=\"Center\" VerticalAlignment=\"Center\"\n                 Brush=\"SC.Menu.HoverFrame\" DoNotAcceptEvents=\"true\" />\n    <TextWidget WidthSizePolicy=\"CoverChildren\" HeightSizePolicy=\"CoverChildren\"\n                MaxWidth=\"320\" HorizontalAlignment=\"Center\" VerticalAlignment=\"Center\"\n                Brush=\"SC.Menu.InitialMenuButtonBrush.SansRegular\"\n                Text=\"@NameText\" ClipContents=\"false\" CanBreakWords=\"false\"\n                DoNotAcceptEvents=\"true\" />\n  </Children>\n</Widget>");
	}

	public override XmlDocument GetPrefabExtension()
	{
		return _replacement;
	}
}
