using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    // Phase 1.7 FaceGen polish. Each patch targets a stable widget identity,
    // not the Sprite or Brush that it changes (avoids selector-order failures).
    // Scrollbar style is shared via SC.UI.Scrollbar.Simple.Thumb in SCUIBasics.xml.
    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='0']")]
    internal sealed class SC_CC17_Tab0_Width : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab0_Width";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='0']")]
    internal sealed class SC_CC17_Tab0_Height : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab0_Height";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='1']")]
    internal sealed class SC_CC17_Tab1_Width : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab1_Width";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='1']")]
    internal sealed class SC_CC17_Tab1_Height : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab1_Height";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='2']")]
    internal sealed class SC_CC17_Tab2_Width : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab2_Width";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='2']")]
    internal sealed class SC_CC17_Tab2_Height : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab2_Height";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='3']")]
    internal sealed class SC_CC17_Tab3_Width : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab3_Width";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='3']")]
    internal sealed class SC_CC17_Tab3_Height : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab3_Height";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='4']")]
    internal sealed class SC_CC17_Tab4_Width : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab4_Width";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='4']")]
    internal sealed class SC_CC17_Tab4_Height : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab4_Height";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='5']")]
    internal sealed class SC_CC17_Tab5_Width : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab5_Width";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='5']")]
    internal sealed class SC_CC17_Tab5_Height : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab5_Height";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='6']")]
    internal sealed class SC_CC17_Tab6_Width : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab6_Width";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='6']")]
    internal sealed class SC_CC17_Tab6_Height : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tab6_Height";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"74";
    }

    [PrefabExtension("FaceGen", @"descendant::ListPanel[@GamepadNavigationIndex='1000']")]
    internal sealed class SC_CC17_Tabs_TopGap : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Tabs_TopGap";
        public override string Attribute => "MarginTop";
        public override string Value => @"12";
    }

    [PrefabExtension("FaceGen", @"descendant::TabControl[@Id='PropertyTab']")]
    internal sealed class SC_CC17_Content_TopGap : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Content_TopGap";
        public override string Attribute => "MarginTop";
        public override string Value => @"117";
    }

    [PrefabExtension("FaceGen", @"descendant::TabControl[@Id='PropertyTab']")]
    internal sealed class SC_CC17_Content_Height : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_Content_Height";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"738";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenBody_ThumbBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenBody_ThumbBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Scrollbar.Simple.Thumb";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenBody_ThumbWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenBody_ThumbWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"10";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']")]
    internal sealed class SC_CC17_FaceGenBody_ScrollbarWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenBody_ScrollbarWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"12";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenBody_TrackSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenBody_TrackSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_ui_scrollbar_track_simple";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenBody_TrackColor : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenBody_TrackColor";
        public override string Attribute => "Color";
        public override string Value => @"#FFFFFFFF";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenBody_TrackOpacity : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenBody_TrackOpacity";
        public override string Attribute => "AlphaFactor";
        public override string Value => @"1";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ScrollablePanel//Widget[@Sprite='General\CharacterCreation\character_creation_scroll_gradient'][@VerticalAlignment='Bottom']")]
    internal sealed class SC_CC17_FaceGenBody_HideGradient_Bottom : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenBody_HideGradient_Bottom";
        public override string Attribute => "IsVisible";
        public override string Value => @"false";
    }

    [PrefabExtension("FaceGenFace", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenFace_ThumbBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenFace_ThumbBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Scrollbar.Simple.Thumb";
    }

    [PrefabExtension("FaceGenFace", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenFace_ThumbWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenFace_ThumbWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"10";
    }

    [PrefabExtension("FaceGenFace", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']")]
    internal sealed class SC_CC17_FaceGenFace_ScrollbarWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenFace_ScrollbarWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"12";
    }

    [PrefabExtension("FaceGenFace", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenFace_TrackSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenFace_TrackSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_ui_scrollbar_track_simple";
    }

    [PrefabExtension("FaceGenFace", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenFace_TrackColor : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenFace_TrackColor";
        public override string Attribute => "Color";
        public override string Value => @"#FFFFFFFF";
    }

    [PrefabExtension("FaceGenFace", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenFace_TrackOpacity : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenFace_TrackOpacity";
        public override string Attribute => "AlphaFactor";
        public override string Value => @"1";
    }

    [PrefabExtension("FaceGenFace", @"descendant::ScrollablePanel//Widget[@Sprite='General\CharacterCreation\character_creation_scroll_gradient'][@VerticalAlignment='Top']")]
    internal sealed class SC_CC17_FaceGenFace_HideGradient_Top : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenFace_HideGradient_Top";
        public override string Attribute => "IsVisible";
        public override string Value => @"false";
    }

    [PrefabExtension("FaceGenFace", @"descendant::ScrollablePanel//Widget[@Sprite='General\CharacterCreation\character_creation_scroll_gradient'][@VerticalAlignment='Bottom']")]
    internal sealed class SC_CC17_FaceGenFace_HideGradient_Bottom : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenFace_HideGradient_Bottom";
        public override string Attribute => "IsVisible";
        public override string Value => @"false";
    }

    [PrefabExtension("FaceGenEyes", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenEyes_ThumbBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenEyes_ThumbBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Scrollbar.Simple.Thumb";
    }

    [PrefabExtension("FaceGenEyes", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenEyes_ThumbWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenEyes_ThumbWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"10";
    }

    [PrefabExtension("FaceGenEyes", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']")]
    internal sealed class SC_CC17_FaceGenEyes_ScrollbarWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenEyes_ScrollbarWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"12";
    }

    [PrefabExtension("FaceGenEyes", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenEyes_TrackSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenEyes_TrackSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_ui_scrollbar_track_simple";
    }

    [PrefabExtension("FaceGenEyes", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenEyes_TrackColor : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenEyes_TrackColor";
        public override string Attribute => "Color";
        public override string Value => @"#FFFFFFFF";
    }

    [PrefabExtension("FaceGenEyes", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenEyes_TrackOpacity : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenEyes_TrackOpacity";
        public override string Attribute => "AlphaFactor";
        public override string Value => @"1";
    }

    [PrefabExtension("FaceGenEyes", @"descendant::ScrollablePanel//Widget[@Sprite='General\CharacterCreation\character_creation_scroll_gradient'][@VerticalAlignment='Top']")]
    internal sealed class SC_CC17_FaceGenEyes_HideGradient_Top : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenEyes_HideGradient_Top";
        public override string Attribute => "IsVisible";
        public override string Value => @"false";
    }

    [PrefabExtension("FaceGenEyes", @"descendant::ScrollablePanel//Widget[@Sprite='General\CharacterCreation\character_creation_scroll_gradient'][@VerticalAlignment='Bottom']")]
    internal sealed class SC_CC17_FaceGenEyes_HideGradient_Bottom : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenEyes_HideGradient_Bottom";
        public override string Attribute => "IsVisible";
        public override string Value => @"false";
    }

    [PrefabExtension("FaceGenNose", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenNose_ThumbBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenNose_ThumbBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Scrollbar.Simple.Thumb";
    }

    [PrefabExtension("FaceGenNose", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenNose_ThumbWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenNose_ThumbWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"10";
    }

    [PrefabExtension("FaceGenNose", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']")]
    internal sealed class SC_CC17_FaceGenNose_ScrollbarWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenNose_ScrollbarWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"12";
    }

    [PrefabExtension("FaceGenNose", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenNose_TrackSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenNose_TrackSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_ui_scrollbar_track_simple";
    }

    [PrefabExtension("FaceGenNose", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenNose_TrackColor : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenNose_TrackColor";
        public override string Attribute => "Color";
        public override string Value => @"#FFFFFFFF";
    }

    [PrefabExtension("FaceGenNose", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenNose_TrackOpacity : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenNose_TrackOpacity";
        public override string Attribute => "AlphaFactor";
        public override string Value => @"1";
    }

    [PrefabExtension("FaceGenNose", @"descendant::ScrollablePanel//Widget[@Sprite='General\CharacterCreation\character_creation_scroll_gradient'][@VerticalAlignment='Top']")]
    internal sealed class SC_CC17_FaceGenNose_HideGradient_Top : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenNose_HideGradient_Top";
        public override string Attribute => "IsVisible";
        public override string Value => @"false";
    }

    [PrefabExtension("FaceGenNose", @"descendant::ScrollablePanel//Widget[@Sprite='General\CharacterCreation\character_creation_scroll_gradient'][@VerticalAlignment='Bottom']")]
    internal sealed class SC_CC17_FaceGenNose_HideGradient_Bottom : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenNose_HideGradient_Bottom";
        public override string Attribute => "IsVisible";
        public override string Value => @"false";
    }

    [PrefabExtension("FaceGenMouth", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenMouth_ThumbBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenMouth_ThumbBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Scrollbar.Simple.Thumb";
    }

    [PrefabExtension("FaceGenMouth", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenMouth_ThumbWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenMouth_ThumbWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"10";
    }

    [PrefabExtension("FaceGenMouth", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']")]
    internal sealed class SC_CC17_FaceGenMouth_ScrollbarWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenMouth_ScrollbarWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"12";
    }

    [PrefabExtension("FaceGenMouth", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenMouth_TrackSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenMouth_TrackSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_ui_scrollbar_track_simple";
    }

    [PrefabExtension("FaceGenMouth", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenMouth_TrackColor : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenMouth_TrackColor";
        public override string Attribute => "Color";
        public override string Value => @"#FFFFFFFF";
    }

    [PrefabExtension("FaceGenMouth", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenMouth_TrackOpacity : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenMouth_TrackOpacity";
        public override string Attribute => "AlphaFactor";
        public override string Value => @"1";
    }

    [PrefabExtension("FaceGenMouth", @"descendant::ScrollablePanel//Widget[@Sprite='General\CharacterCreation\character_creation_scroll_gradient'][@VerticalAlignment='Top']")]
    internal sealed class SC_CC17_FaceGenMouth_HideGradient_Top : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenMouth_HideGradient_Top";
        public override string Attribute => "IsVisible";
        public override string Value => @"false";
    }

    [PrefabExtension("FaceGenMouth", @"descendant::ScrollablePanel//Widget[@Sprite='General\CharacterCreation\character_creation_scroll_gradient'][@VerticalAlignment='Bottom']")]
    internal sealed class SC_CC17_FaceGenMouth_HideGradient_Bottom : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenMouth_HideGradient_Bottom";
        public override string Attribute => "IsVisible";
        public override string Value => @"false";
    }

    [PrefabExtension("FaceGenGrid", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenGrid_ThumbBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenGrid_ThumbBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Scrollbar.Simple.Thumb";
    }

    [PrefabExtension("FaceGenGrid", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
    internal sealed class SC_CC17_FaceGenGrid_ThumbWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenGrid_ThumbWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"10";
    }

    [PrefabExtension("FaceGenGrid", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']")]
    internal sealed class SC_CC17_FaceGenGrid_ScrollbarWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenGrid_ScrollbarWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"12";
    }

    [PrefabExtension("FaceGenGrid", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenGrid_TrackSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenGrid_TrackSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_ui_scrollbar_track_simple";
    }

    [PrefabExtension("FaceGenGrid", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenGrid_TrackColor : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenGrid_TrackColor";
        public override string Attribute => "Color";
        public override string Value => @"#FFFFFFFF";
    }

    [PrefabExtension("FaceGenGrid", @"descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
    internal sealed class SC_CC17_FaceGenGrid_TrackOpacity : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenGrid_TrackOpacity";
        public override string Attribute => "AlphaFactor";
        public override string Value => @"1";
    }

    [PrefabExtension("FaceGenGrid", @"descendant::ScrollablePanel//Widget[@Sprite='General\CharacterCreation\character_creation_scroll_gradient'][@VerticalAlignment='Bottom']")]
    internal sealed class SC_CC17_FaceGenGrid_HideGradient_Bottom : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC17_FaceGenGrid_HideGradient_Bottom";
        public override string Attribute => "IsVisible";
        public override string Value => @"false";
    }
}
