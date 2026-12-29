using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("InitialScreen", "descendant::BrushWidget[@Brush='InitialMenu.Logo']")]
internal class SCMainMenuLogoPatch : PrefabExtensionReplacePatch
{
	private readonly XmlDocument _replacement = new XmlDocument();

	public override string Id => "SCMainMenuLogo";

	public SCMainMenuLogoPatch()
	{
		_replacement.LoadXml("\n<BrushWidget WidthSizePolicy=\"Fixed\" HeightSizePolicy=\"Fixed\"\n             SuggestedWidth=\"400\" SuggestedHeight=\"161\"\n             HorizontalAlignment=\"Center\" VerticalAlignment=\"Top\"\n             MarginTop=\"100\" Brush=\"SC.Menu.InitialMenu.Logo\"\n             IsVisible=\"true\"\n             ForcePixelPerfectRenderPlacement=\"true\" />");
	}

	public override XmlDocument GetPrefabExtension()
	{
		return _replacement;
	}
}
