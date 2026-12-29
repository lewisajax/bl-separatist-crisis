using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("CharacterCreationCultureStage", "descendant::NavigatableListPanel[@Id='ListPanel' and @DataSource='{Cultures}']")]
internal sealed class SCCultureThreeColumnGrid : PrefabExtensionReplacePatch
{
	private readonly XmlDocument _xml = CreateGrid();

	public override string Id => "SC_Culture_ThreeColumnGrid_V27";

	public override XmlDocument GetPrefabExtension()
	{
		return _xml;
	}

	private static XmlDocument CreateGrid()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml("<NavigatableGridWidget Id=\"ListPanel\" DataSource=\"{Cultures}\"\n                WidthSizePolicy=\"CoverChildren\" HeightSizePolicy=\"CoverChildren\"\n                HorizontalAlignment=\"Center\" ColumnCount=\"3\"\n                DefaultCellWidth=\"170\" DefaultCellHeight=\"302\"\n                LayoutImp=\"GridLayout\" MarginTop=\"12\" MarginBottom=\"12\">\n                <ItemTemplate>\n                    <ButtonWidget WidthSizePolicy=\"Fixed\" HeightSizePolicy=\"Fixed\"\n                        SuggestedWidth=\"154\" SuggestedHeight=\"282\"\n                        HorizontalAlignment=\"Center\" VerticalAlignment=\"Center\"\n                        DoNotPassEventsToChildren=\"true\" UpdateChildrenStates=\"true\"\n                        DoNotUseCustomScaleAndChildren=\"true\"\n                        Command.Click=\"ExecuteSelectCulture\" IsSelected=\"@IsSelected\"\n                        Brush=\"SC.Culture.Grid.Card\">\n                        <Children>\n                            <CharacterCreationCultureVisualBrushWidget\n                                WidthSizePolicy=\"StretchToParent\" HeightSizePolicy=\"StretchToParent\"\n                                CurrentCultureId=\"@CultureID\" Layer1Widget=\"PortraitLayer\" Layer2Widget=\"EmblemLayer\"\n                                UseSmallVisuals=\"false\" DoNotAcceptEvents=\"true\">\n                                <Children>\n                                    <ParallaxItemBrushWidget Id=\"PortraitLayer\"\n                                        WidthSizePolicy=\"StretchToParent\" HeightSizePolicy=\"StretchToParent\"\n                                        Brush=\"SC.Culture.Grid.Portrait\"\n                                        DoNotAcceptEvents=\"true\" />\n                                    <ParallaxItemBrushWidget Id=\"EmblemLayer\"\n                                        WidthSizePolicy=\"Fixed\" HeightSizePolicy=\"Fixed\"\n                                        SuggestedWidth=\"42\" SuggestedHeight=\"42\"\n                                        HorizontalAlignment=\"Center\" VerticalAlignment=\"Top\" MarginTop=\"8\"\n                                        Brush=\"SC.Faction.Emblem\" DoNotAcceptEvents=\"true\" />\n                                </Children>\n                            </CharacterCreationCultureVisualBrushWidget>\n                        </Children>\n                    </ButtonWidget>\n                </ItemTemplate>\n            </NavigatableGridWidget>");
		return xmlDocument;
	}
}
