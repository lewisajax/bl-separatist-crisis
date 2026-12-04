using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    // The difficulty stage shares the wizard theme, but its option selector is
    // a nested prefab. Route only this screen to an SC-owned reusable selector;
    // changing Native's Standard selector would affect unrelated game screens.
    [PrefabExtension("CharacterCreationOptionsStage", "descendant::Standard.DropdownWithHorizontalControl")]
    internal sealed class SC_Difficulty_Selector : PrefabExtensionReplacePatch
    {
        public override string Id => "SC_Difficulty_Selector";
        public override XmlDocument GetPrefabExtension()
        {
            var document = new XmlDocument();
            document.LoadXml(@"<SC.Standard.DropdownWithHorizontalControl Id=""SelectionOption""
                VerticalAlignment=""Center"" IsVisible=""false"" HorizontalAlignment=""Center""
                Parameter.SelectorDataSource=""{SelectionSelector}""
                Parameter.HintDataSource=""{..\Hint}"" Parameter.IsEnabled=""@IsEnabled"" />");
            return document;
        }
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::Widget[@Id='RightPanel']")]
    internal sealed class SC_Difficulty_Panel : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_Panel";
        public override string Attribute => "Sprite";
        public override string Value => "sc_cc_panel";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::ButtonWidget[@Brush='Standard.BackButton']")]
    internal sealed class SC_Difficulty_Back : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_Back";
        public override string Attribute => "Brush";
        public override string Value => "SC.CC.BackButton";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::ButtonWidget[@Brush='Popup.Done.Button.NineGrid']")]
    internal sealed class SC_Difficulty_Start : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_Start";
        public override string Attribute => "Brush";
        public override string Value => "SC.CC.NextButton";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::Widget[@Sprite='General\\CharacterCreation\\character_creation_scroll_gradient']")]
    internal sealed class SC_Difficulty_RemoveParchmentGradient : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_RemoveParchmentGradient";
        public override string Attribute => "AlphaFactor";
        public override string Value => "0";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::ButtonWidget[@Brush='SPOptions.Checkbox.Empty.Button']")]
    internal sealed class SC_Difficulty_Checkbox : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_Checkbox";
        public override string Attribute => "Brush";
        public override string Value => "SC.UI.Checkbox";
    }

    // Keep ToggleIndicator as a control target; the SC checkbox's Selected style
    // draws its checked state, so the Native full-checkbox image is redundant.
    [PrefabExtension("CharacterCreationOptionsStage", "descendant::ImageWidget[@Id='ToggleIndicator']")]
    internal sealed class SC_Difficulty_CheckboxIndicator : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_CheckboxIndicator";
        public override string Attribute => "AlphaFactor";
        public override string Value => "0";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::Widget[@Sprite='SPGeneral\\SPOptions\\standart_slider_canvas']")]
    internal sealed class SC_Difficulty_SliderCanvas : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_SliderCanvas";
        public override string Attribute => "Sprite";
        public override string Value => "sc_ui_slider_canvas";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::Widget[@Sprite='SPGeneral\\SPOptions\\standart_slider_fill']")]
    internal sealed class SC_Difficulty_SliderFill : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_SliderFill";
        public override string Attribute => "Sprite";
        public override string Value => "sc_ui_slider_fill";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::Widget[@Sprite='SPGeneral\\SPOptions\\standart_slider_frame']")]
    internal sealed class SC_Difficulty_SliderFrame : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_SliderFrame";
        public override string Attribute => "Sprite";
        public override string Value => @"SPGeneral\SPOptions\standart_slider_frame";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::ImageWidget[@Brush='SPOptions.Slider.Handle']")]
    internal sealed class SC_Difficulty_SliderHandle : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_SliderHandle";
        public override string Attribute => "Brush";
        public override string Value => "SC.UI.Slider.Standard.Knob";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::ImageWidget[@Brush='FaceGen.Scrollbar.Handle']")]
    internal sealed class SC_Difficulty_Scrollbar : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_Scrollbar";
        public override string Attribute => "Brush";
        public override string Value => "SC.UI.Scrollbar.Simple.Thumb";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::ScrollbarWidget/Children/Widget[@Sprite='BlankWhiteSquare_9']")]
    internal sealed class SC_Difficulty_ScrollbarTrack : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_ScrollbarTrack";
        public override string Attribute => "Color";
        public override string Value => "#929CA8FF";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::BrushWidget[@Brush='SPOptions.GameKey.Button.Canvas']")]
    internal sealed class SC_Difficulty_ActionCanvas : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_ActionCanvas";
        public override string Attribute => "Brush";
        public override string Value => "SC.UI.Panel.Inset";
    }

    [PrefabExtension("CharacterCreationOptionsStage", "descendant::BrushWidget[@Brush='SPOptions.GameKey.Button.Frame']")]
    internal sealed class SC_Difficulty_ActionFrame : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Difficulty_ActionFrame";
        public override string Attribute => "Brush";
        public override string Value => "SPOptions.GameKey.Button.Frame";
    }
}
