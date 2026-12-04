using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    // Additive UIExtender patches; no Native prefab overrides or game logic replacements.
    [PrefabExtension("CharacterCreationCultureStage", @"descendant::Widget[@Id='RightPanel']")]
    internal class SC_CC_CharacterCreationCultureStage_Panel : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationCultureStage_Panel";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_panel";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ButtonWidget[@Brush='Standard.BackButton']")]
    internal class SC_CC_CharacterCreationCultureStage_Back : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationCultureStage_Back";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.BackButton";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ButtonWidget[@Brush='Popup.Done.Button.NineGrid']")]
    internal class SC_CC_CharacterCreationCultureStage_Next : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationCultureStage_Next";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.NextButton";
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::Widget[@Id='RightPanel']")]
    internal class SC_CC_CharacterCreationNarrativeStage_Panel : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationNarrativeStage_Panel";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_panel";
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::ButtonWidget[@Brush='Standard.BackButton']")]
    internal class SC_CC_CharacterCreationNarrativeStage_Back : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationNarrativeStage_Back";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.BackButton";
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::ButtonWidget[@Brush='Popup.Done.Button.NineGrid']")]
    internal class SC_CC_CharacterCreationNarrativeStage_Next : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationNarrativeStage_Next";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.NextButton";
    }

    [PrefabExtension("CharacterCreationClanNamingStage", @"descendant::Widget[@Id='RightPanel']")]
    internal class SC_CC_CharacterCreationClanNamingStage_Panel : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationClanNamingStage_Panel";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_panel";
    }

    [PrefabExtension("CharacterCreationClanNamingStage", @"descendant::ButtonWidget[@Brush='Standard.BackButton']")]
    internal class SC_CC_CharacterCreationClanNamingStage_Back : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationClanNamingStage_Back";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.BackButton";
    }

    [PrefabExtension("CharacterCreationClanNamingStage", @"descendant::ButtonWidget[@Brush='Popup.Done.Button.NineGrid']")]
    internal class SC_CC_CharacterCreationClanNamingStage_Next : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationClanNamingStage_Next";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.NextButton";
    }

    [PrefabExtension("CharacterCreationReviewStage", @"descendant::Widget[@Id='RightPanel']")]
    internal class SC_CC_CharacterCreationReviewStage_Panel : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationReviewStage_Panel";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_panel";
    }

    [PrefabExtension("CharacterCreationReviewStage", @"descendant::ButtonWidget[@Brush='Standard.BackButton']")]
    internal class SC_CC_CharacterCreationReviewStage_Back : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationReviewStage_Back";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.BackButton";
    }

    [PrefabExtension("CharacterCreationReviewStage", @"descendant::ButtonWidget[@Brush='Popup.Done.Button.NineGrid']")]
    internal class SC_CC_CharacterCreationReviewStage_Next : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_CharacterCreationReviewStage_Next";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.NextButton";
    }

    [PrefabExtension("FaceGen", @"descendant::Widget[@Sprite='General\CharacterCreation\character_creation_panel']")]
    internal class SC_CC_FaceGen_Panel : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_Panel";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_panel";
    }

    [PrefabExtension("FaceGen", @"descendant::ButtonWidget[@Brush='Standard.BackButton']")]
    internal class SC_CC_FaceGen_Back : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_Back";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.BackButton";
    }

    [PrefabExtension("FaceGen", @"descendant::ButtonWidget[@Brush='Popup.Done.Button.NineGrid']")]
    internal class SC_CC_FaceGen_Next : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_Next";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.NextButton";
    }

    [PrefabExtension("HairOnlyFaceGen", @"descendant::Widget[@Sprite='General\CharacterCreation\character_creation_panel']")]
    internal class SC_CC_HairOnlyFaceGen_Panel : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_HairOnlyFaceGen_Panel";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_panel";
    }

    [PrefabExtension("HairOnlyFaceGen", @"descendant::ButtonWidget[@Brush='Standard.BackButton']")]
    internal class SC_CC_HairOnlyFaceGen_Back : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_HairOnlyFaceGen_Back";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.BackButton";
    }

    [PrefabExtension("HairOnlyFaceGen", @"descendant::ButtonWidget[@Brush='Popup.Done.Button.NineGrid']")]
    internal class SC_CC_HairOnlyFaceGen_Next : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_HairOnlyFaceGen_Next";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.NextButton";
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::ButtonWidget[@Brush='FaceGen.Generic.Button']")]
    internal class SC_CC_Narrative_Choice : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_Narrative_Choice";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.SelectionButton";
    }

    [PrefabExtension("FaceGen", @"descendant::TabToggleWidget[@Brush='FaceGenBodyButtonBrush']")]
    internal class SC_CC_FaceGen_TabBody : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_TabBody";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Tab.Body";
    }

    [PrefabExtension("FaceGen", @"descendant::TabToggleWidget[@Brush='FaceGenFaceButtonBrush']")]
    internal class SC_CC_FaceGen_TabFace : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_TabFace";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Tab.Face";
    }

    [PrefabExtension("FaceGen", @"descendant::TabToggleWidget[@Brush='FaceGenEyesButtonBrush']")]
    internal class SC_CC_FaceGen_TabEyes : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_TabEyes";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Tab.Eyes";
    }

    [PrefabExtension("FaceGen", @"descendant::TabToggleWidget[@Brush='FaceGenNoseButtonBrush']")]
    internal class SC_CC_FaceGen_TabNose : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_TabNose";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Tab.Nose";
    }

    [PrefabExtension("FaceGen", @"descendant::TabToggleWidget[@Brush='FaceGenMouthButtonBrush']")]
    internal class SC_CC_FaceGen_TabMouth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_TabMouth";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Tab.Mouth";
    }

    [PrefabExtension("FaceGen", @"descendant::TabToggleWidget[@Brush='FaceGenHairButtonBrush']")]
    internal class SC_CC_FaceGen_TabHair : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_TabHair";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Tab.Hair";
    }

    [PrefabExtension("FaceGen", @"descendant::TabToggleWidget[@Brush='FaceGenTaintButtonBrush']")]
    internal class SC_CC_FaceGen_TabTaint : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_TabTaint";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Tab.Taint";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ImageWidget[@Brush='FaceGenMaleButtonBrush']")]
    internal class SC_CC_FaceGen_MaleCard : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_MaleCard";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.MaleCard";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ImageWidget[@Brush='FaceGenFemaleButtonBrush']")]
    internal class SC_CC_FaceGen_FemaleCard : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_FemaleCard";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.FemaleCard";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ButtonWidget[@Brush='FaceGen.VoiceSample.Button']")]
    internal class SC_CC_FaceGen_Voice : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGen_Voice";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.VoiceSample";
    }

    [PrefabExtension("FaceGenFace", @"descendant::ButtonWidget[@Brush='Creation.NumericLeftArrow']")]
    internal class SC_CC_FaceGenFace_ArrowLeft : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenFace_ArrowLeft";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.ArrowLeft";
    }

    [PrefabExtension("FaceGenFace", @"descendant::ButtonWidget[@Brush='Creation.NumericRightArrow']")]
    internal class SC_CC_FaceGenFace_ArrowRight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenFace_ArrowRight";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.ArrowRight";
    }

    [PrefabExtension("FaceGenEyes", @"descendant::ButtonWidget[@Brush='Creation.NumericLeftArrow']")]
    internal class SC_CC_FaceGenEyes_ArrowLeft : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenEyes_ArrowLeft";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.ArrowLeft";
    }

    [PrefabExtension("FaceGenEyes", @"descendant::ButtonWidget[@Brush='Creation.NumericRightArrow']")]
    internal class SC_CC_FaceGenEyes_ArrowRight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenEyes_ArrowRight";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.ArrowRight";
    }

    [PrefabExtension("FaceGenMouth", @"descendant::ButtonWidget[@Brush='Creation.NumericLeftArrow']")]
    internal class SC_CC_FaceGenMouth_ArrowLeft : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenMouth_ArrowLeft";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.ArrowLeft";
    }

    [PrefabExtension("FaceGenMouth", @"descendant::ButtonWidget[@Brush='Creation.NumericRightArrow']")]
    internal class SC_CC_FaceGenMouth_ArrowRight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenMouth_ArrowRight";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.ArrowRight";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Sprite='SPGeneral\SPOptions\standart_slider_canvas']")]
    internal class SC_CC_FaceGenProperty_slider_canvas_direct : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenProperty_slider_canvas_direct";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_slider_canvas";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Sprite='SPGeneral\SPOptions\standart_slider_fill']")]
    internal class SC_CC_FaceGenProperty_slider_fill_direct : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenProperty_slider_fill_direct";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_slider_fill";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']")]
    internal class SC_CC_FaceGenProperty_filler : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenProperty_filler";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_slider_fill";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']/Children/Widget[@Sprite='SPGeneral\SPOptions\standart_slider_fill']")]
    internal class SC_CC_FaceGenProperty_filler_child : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenProperty_filler_child";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_slider_fill";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Sprite='SPGeneral\SPOptions\standart_slider_frame']")]
    internal class SC_CC_FaceGenProperty_slider_frame_direct : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenProperty_slider_frame_direct";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_slider_frame";
    }

    [PrefabExtension("FaceGenProperty", @"descendant::SliderWidget[@Id='ScrollBar']//ImageWidget[@Brush='SPOptions.Slider.Handle']")]
    internal class SC_CC_FaceGenProperty_knob : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenProperty_knob";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.SliderKnob";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Sprite='SPGeneral\SPOptions\standart_slider_canvas']")]
    internal class SC_CC_FaceGenBody_slider_canvas_direct : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenBody_slider_canvas_direct";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_slider_canvas";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Sprite='SPGeneral\SPOptions\standart_slider_fill']")]
    internal class SC_CC_FaceGenBody_slider_fill_direct : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenBody_slider_fill_direct";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_slider_fill";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']")]
    internal class SC_CC_FaceGenBody_filler : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenBody_filler";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_slider_fill";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Id='Filler']/Children/Widget[@Sprite='SPGeneral\SPOptions\standart_slider_fill']")]
    internal class SC_CC_FaceGenBody_filler_child : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenBody_filler_child";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_slider_fill";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']/Children/Widget[@Sprite='SPGeneral\SPOptions\standart_slider_frame']")]
    internal class SC_CC_FaceGenBody_slider_frame_direct : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenBody_slider_frame_direct";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_slider_frame";
    }

    [PrefabExtension("FaceGenBody", @"descendant::SliderWidget[@Id='ScrollBar']//ImageWidget[@Brush='SPOptions.Slider.Handle']")]
    internal class SC_CC_FaceGenBody_knob : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC_FaceGenBody_knob";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.SliderKnob";
    }

}