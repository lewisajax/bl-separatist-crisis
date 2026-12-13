using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    // Additive wizard-wide styling from culture through banner/flag selection.
    // Preserve Native data bindings, game actions, and selection navigation.


    // Culture has additional Stage.Title.Text subheadings outside the main @Title.
    [PrefabExtension("CharacterCreationCultureStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Title.Text' and not(@Text='@Title')]")]
    internal sealed class SC_UI_Culture_Subheading : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_UI_Culture_Subheading";
        public override string Attribute => "Brush";
        public override string Value => "SC.UI.Title";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Description.Text']")]
    internal class SC_CC14_CharacterCreationCultureStage_Stage_Description_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationCultureStage_Stage_Description_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Description";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Selection.Description.Text']")]
    internal class SC_CC14_CharacterCreationCultureStage_Stage_Selection_Description_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationCultureStage_Stage_Selection_Description_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Description";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Popup.Button.Text']")]
    internal class SC_CC14_CharacterCreationCultureStage_Popup_Button_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationCultureStage_Popup_Button_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Culture.Text']")]
    internal class SC_CC14_CharacterCreationCultureStage_Culture_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationCultureStage_Culture_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    // Applies to the selected-choice summary OUTSIDE RightPanel.
    // The RightPanel @Title is owned only by SCUIBorderedTitlePatches.cs.
    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::TextWidget[@Text='@SelectionText']")]
    internal class SC_CC14_CharacterCreationNarrativeStage_Stage_Title_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationNarrativeStage_Stage_Title_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Title";
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Description.Text']")]
    internal class SC_CC14_CharacterCreationNarrativeStage_Stage_Description_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationNarrativeStage_Stage_Description_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Description";
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Selection.Description.Text']")]
    internal class SC_CC14_CharacterCreationNarrativeStage_Stage_Selection_Description_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationNarrativeStage_Stage_Selection_Description_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Description";
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.PositiveEffect.Text']")]
    internal class SC_CC14_CharacterCreationNarrativeStage_Stage_PositiveEffect_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationNarrativeStage_Stage_PositiveEffect_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Positive";
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.NegativeEffect.Text']")]
    internal class SC_CC14_CharacterCreationNarrativeStage_Stage_NegativeEffect_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationNarrativeStage_Stage_NegativeEffect_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Negative";
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Popup.Button.Text']")]
    internal class SC_CC14_CharacterCreationNarrativeStage_Popup_Button_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationNarrativeStage_Popup_Button_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }



    [PrefabExtension("CharacterCreationClanNamingStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Description.Text']")]
    internal class SC_CC14_CharacterCreationClanNamingStage_Stage_Description_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationClanNamingStage_Stage_Description_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Description";
    }

    [PrefabExtension("CharacterCreationClanNamingStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Popup.Button.Text']")]
    internal class SC_CC14_CharacterCreationClanNamingStage_Popup_Button_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationClanNamingStage_Popup_Button_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    [PrefabExtension("CharacterCreationClanNamingStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='FaceGen.Input.Text']")]
    internal class SC_CC14_CharacterCreationClanNamingStage_FaceGen_Input_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationClanNamingStage_FaceGen_Input_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    [PrefabExtension("CharacterCreationClanNamingStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='ClanNaming.DisabledReason.Text']")]
    internal class SC_CC14_CharacterCreationClanNamingStage_ClanNaming_DisabledReason_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationClanNamingStage_ClanNaming_DisabledReason_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Description";
    }

    [PrefabExtension("CharacterCreationClanNamingStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='ClanNaming.Bottom.Hint.Text']")]
    internal class SC_CC14_CharacterCreationClanNamingStage_ClanNaming_Bottom_Hint_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationClanNamingStage_ClanNaming_Bottom_Hint_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Description";
    }



    [PrefabExtension("CharacterCreationReviewStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Description.Text']")]
    internal class SC_CC14_CharacterCreationReviewStage_Stage_Description_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationReviewStage_Stage_Description_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Description";
    }

    [PrefabExtension("CharacterCreationReviewStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Popup.Button.Text']")]
    internal class SC_CC14_CharacterCreationReviewStage_Popup_Button_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationReviewStage_Popup_Button_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    [PrefabExtension("CharacterCreationReviewStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='FaceGen.Input.Text']")]
    internal class SC_CC14_CharacterCreationReviewStage_FaceGen_Input_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationReviewStage_FaceGen_Input_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    [PrefabExtension("CharacterCreationReviewStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Review.Title.Text']")]
    internal class SC_CC14_CharacterCreationReviewStage_Review_Title_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationReviewStage_Review_Title_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Label";
    }

    [PrefabExtension("CharacterCreationReviewStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Review.Value.Text']")]
    internal class SC_CC14_CharacterCreationReviewStage_Review_Value_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationReviewStage_Review_Value_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Value";
    }

    [PrefabExtension("CharacterCreationReviewStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Review.Description.Text']")]
    internal class SC_CC14_CharacterCreationReviewStage_Review_Description_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationReviewStage_Review_Description_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Description";
    }



    [PrefabExtension("CharacterCreationOptionsStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Description.Text']")]
    internal class SC_CC14_CharacterCreationOptionsStage_Stage_Description_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationOptionsStage_Stage_Description_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Description";
    }

    [PrefabExtension("CharacterCreationOptionsStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Popup.Button.Text']")]
    internal class SC_CC14_CharacterCreationOptionsStage_Popup_Button_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationOptionsStage_Popup_Button_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    [PrefabExtension("CharacterCreationOptionsStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='FaceGen.Input.Text']")]
    internal class SC_CC14_CharacterCreationOptionsStage_FaceGen_Input_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationOptionsStage_FaceGen_Input_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    [PrefabExtension("CharacterCreationOptionsStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='SPOptions.OptionName.Text']")]
    internal class SC_CC14_CharacterCreationOptionsStage_SPOptions_OptionName_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationOptionsStage_SPOptions_OptionName_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Label";
    }

    [PrefabExtension("CharacterCreationOptionsStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='SPOptions.Slider.Value.Text']")]
    internal class SC_CC14_CharacterCreationOptionsStage_SPOptions_Slider_Value_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationOptionsStage_SPOptions_Slider_Value_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Value";
    }

    [PrefabExtension("CharacterCreationOptionsStage", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='SPOptions.Dropdown.Center.Text']")]
    internal class SC_CC14_CharacterCreationOptionsStage_SPOptions_Dropdown_Center_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_CharacterCreationOptionsStage_SPOptions_Dropdown_Center_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Value";
    }

    [PrefabExtension("BannerEditor", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Title.Text']")]
    internal class SC_CC14_BannerEditor_Stage_Title_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_BannerEditor_Stage_Title_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Title";
    }

    [PrefabExtension("BannerEditor", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Stage.Description.Text']")]
    internal class SC_CC14_BannerEditor_Stage_Description_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_BannerEditor_Stage_Description_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Description";
    }

    [PrefabExtension("BannerEditor", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Popup.Button.Text']")]
    internal class SC_CC14_BannerEditor_Popup_Button_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_BannerEditor_Popup_Button_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    [PrefabExtension("BannerEditor", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='FaceGen.Input.Text']")]
    internal class SC_CC14_BannerEditor_FaceGen_Input_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_BannerEditor_FaceGen_Input_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    [PrefabExtension("BannerEditor", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Crafting.Property.Name.Text']")]
    internal class SC_CC14_BannerEditor_Crafting_Property_Name_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_BannerEditor_Crafting_Property_Name_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Label";
    }

    [PrefabExtension("BannerBuilderScreen", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Popup.Button.Text']")]
    internal class SC_CC14_BannerBuilderScreen_Popup_Button_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_BannerBuilderScreen_Popup_Button_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    [PrefabExtension("BannerBuilderScreen", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='BannerBuilder.Title.Text']")]
    internal class SC_CC14_BannerBuilderScreen_BannerBuilder_Title_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_BannerBuilderScreen_BannerBuilder_Title_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Title";
    }

    [PrefabExtension("BannerBuilderScreen", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='BannerBuilder.Collapsible.Text']")]
    internal class SC_CC14_BannerBuilderScreen_BannerBuilder_Collapsible_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_BannerBuilderScreen_BannerBuilder_Collapsible_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Label";
    }

    [PrefabExtension("BannerBuilderScreen", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='BannerBuilder.BannerCode.Text']")]
    internal class SC_CC14_BannerBuilderScreen_BannerBuilder_BannerCode_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_BannerBuilderScreen_BannerBuilder_BannerCode_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Value";
    }
    // FaceGen Done button is styled by SC_CC11_FaceGen_DoneText in Phase 1.1.


    [PrefabExtension("FaceGen", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='FaceGen.Input.Text']")]
    internal class SC_CC14_FaceGen_FaceGen_Input_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_FaceGen_FaceGen_Input_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }



    [PrefabExtension("HairOnlyFaceGen", @"descendant::*[self::TextWidget or self::RichTextWidget][@Brush='Popup.Button.Text']")]
    internal class SC_CC14_HairOnlyFaceGen_Popup_Button_Text : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_HairOnlyFaceGen_Popup_Button_Text";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Action";
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::NavigatableListPanel[@Id='ItemList']//ButtonWidget[@Command.Click='ExecuteSelect']")]
    internal class SC_CC14_Narrative_ChoiceButton : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_Narrative_ChoiceButton";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Selection";
    }

    [PrefabExtension("CharacterCreationNarrativeStage", @"descendant::NavigatableListPanel[@Id='ItemList']//TextWidget[@Text='@ActionText']")]
    internal class SC_CC14_Narrative_ChoiceText : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_Narrative_ChoiceText";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Choice";
    }

    [PrefabExtension("CharacterCreationGainedProperties", @"descendant::TextWidget[@Text='@NameText']")]
    internal class SC_CC14_Gained_AttributeName : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_Gained_AttributeName";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.Text.Label";
    }

    [PrefabExtension("CharacterCreationGainedProperties", @"descendant::TextWidget[@Text='@NameText']")]
    internal class SC_CC14_Gained_AttributeName_NoYellow : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_Gained_AttributeName_NoYellow";
        public override string Attribute => "Brush.FontColor";
        public override string Value => @"#FFFFFFFF";
    }

    [PrefabExtension("CharacterCreationGainedProperties", @"descendant::ListPanel[@Sprite='General\CharacterCreation\focus_amount_frame']")]
    internal class SC_CC14_Gained_FocusFrame : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_Gained_FocusFrame";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_focus_frame_9";
    }

    [PrefabExtension("CharacterCreationGainedProperties", @"descendant::ListPanel[@Sprite='General\CharacterCreation\focus_amount_frame']")]
    internal class SC_CC14_Gained_FocusColor : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_Gained_FocusColor";
        public override string Attribute => "Color";
        public override string Value => @"#FFFFFFFF";
    }

    [PrefabExtension("CharacterCreationGainedProperties", @"descendant::Widget[@Sprite='General\CharacterCreation\increasing_icon']")]
    internal class SC_CC14_Gained_SkillIncreaseArrowColor : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_Gained_SkillIncreaseArrowColor";
        public override string Attribute => "Color";
        public override string Value => @"#FFFFFFFF";
    }

    [PrefabExtension("CharacterCreationGainedProperties", @"descendant::Widget[@Sprite='BlankWhiteSquare'][@Color='#99DC30FF']")]
    internal class SC_CC14_Gained_FocusBarColor : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_Gained_FocusBarColor";
        public override string Attribute => "Color";
        public override string Value => @"#FFFFFFFF";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ButtonWidget[@Id='MaleGenderButton']")]
    internal class SC_CC14_GenderMale_Background : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_GenderMale_Background";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.GenderCard";
    }

    [PrefabExtension("FaceGenBody", @"descendant::ButtonWidget[@Id='FemaleGenderButton']")]
    internal class SC_CC14_GenderFemale_Background : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC14_GenderFemale_Background";
        public override string Attribute => "Brush";
        public override string Value => @"SC.UI.GenderCard";
    }

    

}
