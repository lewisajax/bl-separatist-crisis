using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    [PrefabExtension("BannerEditor", @"descendant::Widget[@Id='RightPanel']")]
    internal sealed class SC_BE30_Panel : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_Panel";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_panel";
    }

    [PrefabExtension("BannerEditor", @"descendant::ButtonWidget[@Brush='FaceGen.Card']")]
    internal sealed class SC_BE30_IconCards : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_IconCards";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Selection.Card";
    }

    [PrefabExtension("BannerEditor", @"descendant::Widget[@Sprite='General\CharacterCreation\character_creation_scroll_gradient']")]
    internal sealed class SC_BE30_RemoveBottomGradients : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_RemoveBottomGradients";
        public override string Attribute => "IsVisible";
        public override string Value => @"false";
    }

    [PrefabExtension("BannerEditor", @"descendant::ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_BE30_ScrollbarThumb : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_ScrollbarThumb";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Scrollbar.Simple.Thumb";
    }

    [PrefabExtension("BannerEditor", @"descendant::Widget[@Sprite='Clan\stone_divider_thin']")]
    internal sealed class SC_BE30_Divider : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_Divider";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_ui_section_divider";
    }

    [PrefabExtension("BannerEditor", @"descendant::Widget[@Sprite='SPGeneral\SPOptions\standart_slider_canvas']")]
    internal sealed class SC_BE30_SliderCanvas : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_SliderCanvas";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_ui_slider_canvas";
    }

    [PrefabExtension("BannerEditor", @"descendant::Widget[@Sprite='SPGeneral\SPOptions\standart_slider_fill']")]
    internal sealed class SC_BE30_SliderFills : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_SliderFills";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_ui_slider_fill";
    }

    [PrefabExtension("BannerEditor", @"descendant::Widget[@Sprite='SPGeneral\SPOptions\standart_slider_frame']")]
    internal sealed class SC_BE30_SliderFrame : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_SliderFrame";
        public override string Attribute => "Sprite";
        public override string Value => @"SPGeneral\SPOptions\standart_slider_frame";
    }

    [PrefabExtension("BannerEditor", @"descendant::BrushWidget[@Id='SliderHandle']")]
    internal sealed class SC_BE30_SliderKnob : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_SliderKnob";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Slider.Standard.Knob";
    }

    [PrefabExtension("BannerEditor", @"descendant::ColorButtonWidget[@Brush='Creation.ColorCard']")]
    internal sealed class SC_BE30_ColorCards : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_ColorCards";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Selection.Card";
    }

    [PrefabExtension("BannerEditor", @"descendant::ImageWidget[@Brush='Creation.ColorCard.Selection']")]
    internal sealed class SC_BE30_ColorCardSelection : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_ColorCardSelection";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Selection.Border";
    }

    [PrefabExtension("BannerEditor", @"descendant::ButtonWidget[@Brush='Standard.BackButton']")]
    internal sealed class SC_BE30_BackButton : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_BackButton";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Button.Back";
    }

    [PrefabExtension("BannerEditor", @"descendant::ButtonWidget[@Brush='Popup.Done.Button.NineGrid']")]
    internal sealed class SC_BE30_DoneButton : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_BE30_DoneButton";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Button.Primary";
    }
}
