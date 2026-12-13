using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    // Shared bordered title renderer for character creation screens.
    internal static class SCUIBorderedTitle
    {
        internal const string Brush = "SC.UI.Title";
        internal const string Sprite = "sc_ui_title_bar";

        internal static XmlDocument Create(int topMargin)
        {
            var document = new XmlDocument();
            document.LoadXml($@"<Widget WidthSizePolicy=""Fixed"" HeightSizePolicy=""Fixed""
                SuggestedWidth=""620"" SuggestedHeight=""70""
                HorizontalAlignment=""Center"" VerticalAlignment=""Top""
                MarginTop=""{topMargin}"" Sprite=""{Sprite}"" DoNotAcceptEvents=""true"">
                <Children>
                    <TextWidget WidthSizePolicy=""StretchToParent"" HeightSizePolicy=""StretchToParent""
                        HorizontalAlignment=""Center"" VerticalAlignment=""Center""
                        Brush=""{Brush}"" Text=""@Title"" DoNotAcceptEvents=""true"" />
                </Children>
            </Widget>");
            return document;
        }
    }

    // Narrative/culture/review/options screens: bring the title bar down so it breathes inside the frame.
    [PrefabExtension("CharacterCreationCultureStage", @"descendant::Widget[@Id='RightPanel']/Children/TextWidget[@Text='@Title' and @Brush='Stage.Title.Text']")]
    internal sealed class SC_UI_Title_Culture : PrefabExtensionReplacePatch
    {
        public override string Id => "SC_UI_Title_Culture";
        public override XmlDocument GetPrefabExtension() => SCUIBorderedTitle.Create(24);
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::Widget[@Id='RightPanel']/Children/TextWidget[@Text='@Title' and @Brush='Stage.Title.Text']")]
    internal sealed class SC_UI_Title_Narrative : PrefabExtensionReplacePatch
    {
        public override string Id => "SC_UI_Title_Narrative";
        public override XmlDocument GetPrefabExtension() => SCUIBorderedTitle.Create(24);
    }

    [PrefabExtension("CharacterCreationClanNamingStage", @"descendant::Widget[@Id='RightPanel']/Children/TextWidget[@Text='@Title' and @Brush='Stage.Title.Text']")]
    internal sealed class SC_UI_Title_ClanNaming : PrefabExtensionReplacePatch
    {
        public override string Id => "SC_UI_Title_ClanNaming";
        public override XmlDocument GetPrefabExtension() => SCUIBorderedTitle.Create(24);
    }

    [PrefabExtension("CharacterCreationReviewStage", @"descendant::Widget[@Id='RightPanel']/Children/TextWidget[@Text='@Title' and @Brush='Stage.Title.Text']")]
    internal sealed class SC_UI_Title_Review : PrefabExtensionReplacePatch
    {
        public override string Id => "SC_UI_Title_Review";
        public override XmlDocument GetPrefabExtension() => SCUIBorderedTitle.Create(24);
    }

    [PrefabExtension("CharacterCreationOptionsStage", @"descendant::Widget[@Id='RightPanel']/Children/TextWidget[@Text='@Title' and @Brush='Stage.Title.Text']")]
    internal sealed class SC_UI_Title_Options : PrefabExtensionReplacePatch
    {
        public override string Id => "SC_UI_Title_Options";
        public override XmlDocument GetPrefabExtension() => SCUIBorderedTitle.Create(24);
    }

    // FaceGen screens keep the slightly lower placement that was working well already.
    [PrefabExtension("FaceGen", @"descendant::TextWidget[@Text='@Title' and @Brush='Stage.Title.Text']")]
    internal sealed class SC_UI_Title_FaceGen : PrefabExtensionReplacePatch
    {
        public override string Id => "SC_UI_Title_FaceGen";
        public override XmlDocument GetPrefabExtension() => SCUIBorderedTitle.Create(28);
    }

    [PrefabExtension("HairOnlyFaceGen", @"descendant::RichTextWidget[@Text='@Title' and @Brush='Stage.Title.Text']")]
    internal sealed class SC_UI_Title_HairOnlyFaceGen : PrefabExtensionReplacePatch
    {
        public override string Id => "SC_UI_Title_HairOnlyFaceGen";
        public override XmlDocument GetPrefabExtension() => SCUIBorderedTitle.Create(28);
    }
}
