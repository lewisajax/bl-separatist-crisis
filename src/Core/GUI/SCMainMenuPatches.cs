using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    // Replace the original logo widget, not just its brush. The vanilla widget uses
    // !Logo.Width and !Logo.Height, derived from Bannerlord's original logo brush.
    // Those dimensions distort our 1688 x 680 custom artwork.
    // Our chosen 400 x 161 is a 2.484:1 fit for its 2.482:1 aspect ratio.
    [PrefabExtension(
        "InitialScreen",
        "descendant::BrushWidget[@Brush='InitialMenu.Logo']"
    )]
    internal class SCMainMenuLogoPatch : PrefabExtensionReplacePatch
    {
        public override string Id => "SCMainMenuLogo";

        private readonly XmlDocument _replacement = new XmlDocument();

        public SCMainMenuLogoPatch()
        {
            _replacement.LoadXml(@"
<BrushWidget WidthSizePolicy=""Fixed"" HeightSizePolicy=""Fixed""
             SuggestedWidth=""400"" SuggestedHeight=""161""
             HorizontalAlignment=""Center"" VerticalAlignment=""Top""
             MarginTop=""100"" Brush=""SC.Menu.InitialMenu.Logo""
             IsVisible=""true""
             ForcePixelPerfectRenderPlacement=""true"" />");
        }

        public override XmlDocument GetPrefabExtension() => _replacement;
    }


    // The vanilla War Sails logo becomes visible when the DLC flag is enabled.
    // Hide it so the custom Separatist Crisis logo is the only logo displayed.
    [PrefabExtension(
        "InitialScreen",
        "descendant::BrushWidget[@Brush='InitialMenu.Logo.WarSails']"
    )]
    internal class SCMainMenuWarSailsLogoHidePatch : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SCMainMenuWarSailsLogoHide";
        public override string Attribute => "IsVisible";
        public override string Value => "false";
    }

    // Existing typography patch.
    [PrefabExtension(
        "InitialScreen",
        "descendant::TextWidget[@Brush='InitialMenuButtonBrush']"
    )]
    internal class SCMainMenuTypographyPatch : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SCMainMenuTypography";
        public override string Attribute => "Brush";
        public override string Value => "SC.Menu.InitialMenuButtonBrush.SansRegular";
    }

    // Replace the panel's sprite. The sprite must exist in the imported atlas
    // AND in the installed module's SpriteData.xml.
    [PrefabExtension(
        "InitialScreen",
        "descendant::Widget[@Sprite='General\\InitialMenu\\main_menu_texture']"
    )]
    internal class SCMainMenuPanelPatch : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SCMainMenuPanel";
        public override string Attribute => "Sprite";
        public override string Value => "sc_menu_panel";
    }

    // Replace the announcement prefab reference with a hidden placeholder.
    // This avoids relying on visibility settings inside the announcement prefab.
    [PrefabExtension(
        "InitialScreen",
        "descendant::InitialScreenAnnouncement"
    )]
    internal class SCMainMenuAnnouncementRemovePatch : PrefabExtensionReplacePatch
    {
        public override string Id => "SCMainMenuAnnouncementRemove";

        private readonly XmlDocument _replacement = new XmlDocument();

        public SCMainMenuAnnouncementRemovePatch()
        {
            _replacement.LoadXml(
                "<Widget WidthSizePolicy=\"Fixed\" HeightSizePolicy=\"Fixed\" " +
                "SuggestedWidth=\"0\" SuggestedHeight=\"0\" " +
                "IsVisible=\"false\" DoNotAcceptEvents=\"true\" />"
            );
        }

        public override XmlDocument GetPrefabExtension() => _replacement;
    }
    // Replace only the inner layout of each menu-action button.
    // The ButtonWidget (click action, hover propagation) and its HintWidget stay intact.
    // The vanilla left/right HoverIndicatorBrush image widgets are not copied into
    // this replacement, so neither side image will render.
    [PrefabExtension(
        "InitialScreen",
        "descendant::ButtonWidget[@Command.Click='ExecuteAction']/Children/ListPanel[@UpdateChildrenStates='true']"
    )]
    internal class SCMainMenuFixedHoverFramePatch : PrefabExtensionReplacePatch
    {
        public override string Id => "SCMainMenuFixedHoverFrame";

        private readonly XmlDocument _replacement = new XmlDocument();

        public SCMainMenuFixedHoverFramePatch()
        {
            _replacement.LoadXml(@"
<Widget WidthSizePolicy=""Fixed"" HeightSizePolicy=""Fixed""
        SuggestedWidth=""338"" SuggestedHeight=""54""
        HorizontalAlignment=""Center"" VerticalAlignment=""Center""
        UpdateChildrenStates=""true"">
  <Children>
    <ImageWidget WidthSizePolicy=""Fixed"" HeightSizePolicy=""Fixed""
                 SuggestedWidth=""338"" SuggestedHeight=""54""
                 HorizontalAlignment=""Center"" VerticalAlignment=""Center""
                 Brush=""SC.Menu.HoverFrame"" DoNotAcceptEvents=""true"" />
    <TextWidget WidthSizePolicy=""CoverChildren"" HeightSizePolicy=""CoverChildren""
                MaxWidth=""320"" HorizontalAlignment=""Center"" VerticalAlignment=""Center""
                Brush=""SC.Menu.InitialMenuButtonBrush.SansRegular""
                Text=""@NameText"" ClipContents=""false"" CanBreakWords=""false""
                DoNotAcceptEvents=""true"" />
  </Children>
</Widget>");
        }

        public override XmlDocument GetPrefabExtension() => _replacement;
    }

}
