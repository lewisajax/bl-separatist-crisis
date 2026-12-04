using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    // Culture portraits are already present in the ui_sc_character atlas.
    // A parent CharacterCreationCultureVisualBrushWidget chooses the culture style for the named child layer.
    [PrefabExtension("CharacterCreationCultureStage",
        @"descendant::NavigatableListPanel[@Id='ListPanel' and @DataSource='{Cultures}']")]
    internal sealed class SCCultureThreeColumnGrid : PrefabExtensionReplacePatch
    {
        public override string Id => "SC_Culture_ThreeColumnGrid_V27";

        private readonly XmlDocument _xml = CreateGrid();

        public override XmlDocument GetPrefabExtension() => _xml;

        private static XmlDocument CreateGrid()
        {
            var document = new XmlDocument();
            document.LoadXml(@"<NavigatableGridWidget Id=""ListPanel"" DataSource=""{Cultures}""
                WidthSizePolicy=""CoverChildren"" HeightSizePolicy=""CoverChildren""
                HorizontalAlignment=""Center"" ColumnCount=""3""
                DefaultCellWidth=""170"" DefaultCellHeight=""302""
                LayoutImp=""GridLayout"" MarginTop=""12"" MarginBottom=""12"">
                <ItemTemplate>
                    <ButtonWidget WidthSizePolicy=""Fixed"" HeightSizePolicy=""Fixed""
                        SuggestedWidth=""154"" SuggestedHeight=""282""
                        HorizontalAlignment=""Center"" VerticalAlignment=""Center""
                        DoNotPassEventsToChildren=""true"" UpdateChildrenStates=""true""
                        DoNotUseCustomScaleAndChildren=""true""
                        Command.Click=""ExecuteSelectCulture"" IsSelected=""@IsSelected""
                        Brush=""SC.Culture.Grid.Card"">
                        <Children>
                            <CharacterCreationCultureVisualBrushWidget
                                WidthSizePolicy=""StretchToParent"" HeightSizePolicy=""StretchToParent""
                                CurrentCultureId=""@CultureID"" Layer1Widget=""PortraitLayer"" Layer2Widget=""EmblemLayer""
                                UseSmallVisuals=""false"" DoNotAcceptEvents=""true"">
                                <Children>
                                    <ParallaxItemBrushWidget Id=""PortraitLayer""
                                        WidthSizePolicy=""StretchToParent"" HeightSizePolicy=""StretchToParent""
                                        Brush=""SC.Culture.Grid.Portrait""
                                        DoNotAcceptEvents=""true"" />
                                    <ParallaxItemBrushWidget Id=""EmblemLayer""
                                        WidthSizePolicy=""Fixed"" HeightSizePolicy=""Fixed""
                                        SuggestedWidth=""42"" SuggestedHeight=""42""
                                        HorizontalAlignment=""Center"" VerticalAlignment=""Top"" MarginTop=""8""
                                        Brush=""SC.Faction.Emblem"" DoNotAcceptEvents=""true"" />
                                </Children>
                            </CharacterCreationCultureVisualBrushWidget>
                        </Children>
                    </ButtonWidget>
                </ItemTemplate>
            </NavigatableGridWidget>");
            return document;
        }
    }
}
