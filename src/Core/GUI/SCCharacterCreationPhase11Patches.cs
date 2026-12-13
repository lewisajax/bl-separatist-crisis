using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    // Additive geometry and styling corrections. Keep SCCharacterCreationPatches.cs (Phase 1) installed.
    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']")]
    internal class SC_CC11_FaceGenProperty_Track_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_Track_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"296";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']")]
    internal class SC_CC11_FaceGenProperty_Track_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_Track_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"24";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[1]")]
    internal class SC_CC11_FaceGenProperty_Canvas_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_Canvas_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"300";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[1]")]
    internal class SC_CC11_FaceGenProperty_Canvas_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_Canvas_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"19";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']")]
    internal class SC_CC11_FaceGenProperty_Filler_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_Filler_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"294";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']")]
    internal class SC_CC11_FaceGenProperty_Filler_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_Filler_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"18";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']/Children/Widget")]
    internal class SC_CC11_FaceGenProperty_FillerInner_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_FillerInner_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"294";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']/Children/Widget")]
    internal class SC_CC11_FaceGenProperty_FillerInner_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_FillerInner_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"18";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[3]")]
    internal class SC_CC11_FaceGenProperty_Frame_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_Frame_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"308";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[3]")]
    internal class SC_CC11_FaceGenProperty_Frame_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_Frame_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"24";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/ImageWidget[@Id='SliderHandle']")]
    internal class SC_CC11_FaceGenProperty_Handle_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_Handle_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"10";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/ImageWidget[@Id='SliderHandle']")]
    internal class SC_CC11_FaceGenProperty_Handle_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_Handle_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"20";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::Widget[@Id='SliderParent']")]
    internal class SC_CC11_FaceGenProperty_SliderParentW : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_SliderParentW";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"325";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::Widget[@Id='SliderParent']")]
    internal class SC_CC11_FaceGenProperty_SliderParentH : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_SliderParentH";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"32";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']")]
    internal class SC_CC11_FaceGenBody_Track_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_Track_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"296";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']")]
    internal class SC_CC11_FaceGenBody_Track_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_Track_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"24";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[1]")]
    internal class SC_CC11_FaceGenBody_Canvas_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_Canvas_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"300";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[1]")]
    internal class SC_CC11_FaceGenBody_Canvas_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_Canvas_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"19";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']")]
    internal class SC_CC11_FaceGenBody_Filler_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_Filler_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"294";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']")]
    internal class SC_CC11_FaceGenBody_Filler_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_Filler_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"18";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']/Children/Widget")]
    internal class SC_CC11_FaceGenBody_FillerInner_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_FillerInner_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"294";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']/Children/Widget")]
    internal class SC_CC11_FaceGenBody_FillerInner_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_FillerInner_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"18";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[3]")]
    internal class SC_CC11_FaceGenBody_Frame_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_Frame_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"308";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[3]")]
    internal class SC_CC11_FaceGenBody_Frame_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_Frame_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"24";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/ImageWidget[@Id='SliderHandle']")]
    internal class SC_CC11_FaceGenBody_Handle_W : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_Handle_W";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"10";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/ImageWidget[@Id='SliderHandle']")]
    internal class SC_CC11_FaceGenBody_Handle_H : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_Handle_H";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"20";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']")]
    internal class SC_CC11_FaceGenBody_SliderBottom : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_SliderBottom";
        public override string Attribute => "MarginBottom";
        public override string Value => @"13";
    }

    [PrefabExtension("FaceGenBody", @"descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/ButtonWidget[@Id='NumericDown']")]
    internal class SC_CC11_Voice_NumericDown : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Voice_NumericDown";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.ArrowLeft";
    }

    [PrefabExtension("FaceGenBody", @"descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/ButtonWidget[@Id='NumericDown']")]
    internal class SC_CC11_Voice_NumericDownWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Voice_NumericDownWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"28";
    }

    [PrefabExtension("FaceGenBody", @"descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/ButtonWidget[@Id='NumericDown']")]
    internal class SC_CC11_Voice_NumericDownHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Voice_NumericDownHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"28";
    }

    [PrefabExtension("FaceGenBody", @"descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/ButtonWidget[@Id='NumericUp']")]
    internal class SC_CC11_Voice_NumericUp : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Voice_NumericUp";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.ArrowRight";
    }

    [PrefabExtension("FaceGenBody", @"descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/ButtonWidget[@Id='NumericUp']")]
    internal class SC_CC11_Voice_NumericUpWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Voice_NumericUpWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"28";
    }

    [PrefabExtension("FaceGenBody", @"descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/ButtonWidget[@Id='NumericUp']")]
    internal class SC_CC11_Voice_NumericUpHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Voice_NumericUpHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"28";
    }

    [PrefabExtension("FaceGenBody", @"descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/Widget[@Id='TextContainer']")]
    internal class SC_CC11_Voice_NumberBackground : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Voice_NumberBackground";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_switcher_9";
    }

    [PrefabExtension("FaceGenBody", @"descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/Widget[@Id='TextContainer']")]
    internal class SC_CC11_Voice_NumberW : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Voice_NumberW";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"46";
    }

    [PrefabExtension("FaceGenBody", @"descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/Widget[@Id='TextContainer']")]
    internal class SC_CC11_Voice_NumberH : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Voice_NumberH";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"35";
    }



    [PrefabExtension("FaceGen", @"descendant::TextWidget[@Text='@DoneBtnLbl']")]
    internal class SC_CC11_FaceGen_DoneText : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGen_DoneText";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Text";
    }

    [PrefabExtension("FaceGenBody", @"descendant::TextWidget[@Brush='FaceGen.Property.Text']")]
    internal class SC_CC11_FaceGenBody_BodyLabels : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_BodyLabels";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Text";
    }

    [PrefabExtension("FaceGenBody", @"descendant::RichTextWidget[@Brush='FaceGen.Property.Text']")]
    internal class SC_CC11_FaceGenBody_BodySliderLabels : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenBody_BodySliderLabels";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Text";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::RichTextWidget[@Brush='FaceGen.Property.Text']")]
    internal class SC_CC11_FaceGenProperty_PropertyLabels : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_FaceGenProperty_PropertyLabels";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Text";
    }













    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']")]
    internal class SC_CC11_Extension_MoveLeft : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Extension_MoveLeft";
        public override string Attribute => "MarginRight";
        public override string Value => @"705";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ButtonWidget[@Id='MaleGenderButton']/Children/ImageWidget")]
    internal class SC_CC11_Male_Image_SuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Male_Image_SuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"94";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ButtonWidget[@Id='MaleGenderButton']/Children/ImageWidget")]
    internal class SC_CC11_Male_Image_SuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Male_Image_SuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"94";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ButtonWidget[@Id='MaleGenderButton']/Children/ImageWidget")]
    internal class SC_CC11_Male_Image_PositionYOffset : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Male_Image_PositionYOffset";
        public override string Attribute => "PositionYOffset";
        public override string Value => @"0";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ButtonWidget[@Id='FemaleGenderButton']/Children/ImageWidget")]
    internal class SC_CC11_Female_Image_SuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Female_Image_SuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"94";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ButtonWidget[@Id='FemaleGenderButton']/Children/ImageWidget")]
    internal class SC_CC11_Female_Image_SuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Female_Image_SuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"94";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ButtonWidget[@Id='FemaleGenderButton']/Children/ImageWidget")]
    internal class SC_CC11_Female_Image_PositionYOffset : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Female_Image_PositionYOffset";
        public override string Attribute => "PositionYOffset";
        public override string Value => @"0";
    }

    [PrefabExtension("FaceGen", @"descendant::TabControl[@Id='PropertyTab']")]
    internal class SC_CC11_InnerPanel_Art : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_InnerPanel_Art";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_inner_panel";
    }

    [PrefabExtension("FaceGenBody", @"descendant::NumericUpDownWidget[@Id='VoiceTypeSelection']/Children/Widget[@Id='TextContainer']/Children/TextWidget[@Id='NumericText']")]
    internal class SC_CC11_Voice_NumberText : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC11_Voice_NumberText";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.VoiceNumberText";
    }

}
