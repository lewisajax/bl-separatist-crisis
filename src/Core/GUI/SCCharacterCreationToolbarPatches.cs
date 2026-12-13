using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    // Phase 1.3: selectors anchored by stable Command.Click values.
    // Do not use sprite/brush-based selectors here: the same patch family changes those attributes.
    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']")]
    internal class SC_CC13_PanelSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_PanelSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_extension_panel";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']")]
    internal class SC_CC13_PanelWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_PanelWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"168";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']")]
    internal class SC_CC13_PanelHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_PanelHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"1034";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomize']")]
    internal class SC_CC13_RandomizeButtonBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeButtonBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Extension.Button";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomize']")]
    internal class SC_CC13_RandomizeButtonSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeButtonSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomize']")]
    internal class SC_CC13_RandomizeButtonSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeButtonSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomize']/Children/Widget[1]")]
    internal class SC_CC13_RandomizeIconSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeIconSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_randomize";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomize']/Children/Widget[1]")]
    internal class SC_CC13_RandomizeIconSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeIconSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"64";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomize']/Children/Widget[1]")]
    internal class SC_CC13_RandomizeIconSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeIconSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"70";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomize']/Children/Widget[1]")]
    internal class SC_CC13_RandomizeIconWidthSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeIconWidthSizePolicy";
        public override string Attribute => "WidthSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomize']/Children/Widget[1]")]
    internal class SC_CC13_RandomizeIconHeightSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeIconHeightSizePolicy";
        public override string Attribute => "HeightSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomizeAll']")]
    internal class SC_CC13_RandomizeAllButtonBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeAllButtonBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Extension.Button";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomizeAll']")]
    internal class SC_CC13_RandomizeAllButtonSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeAllButtonSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomizeAll']")]
    internal class SC_CC13_RandomizeAllButtonSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeAllButtonSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomizeAll']/Children/Widget[1]")]
    internal class SC_CC13_RandomizeAllIconSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeAllIconSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_randomize_all";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomizeAll']/Children/Widget[1]")]
    internal class SC_CC13_RandomizeAllIconSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeAllIconSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"64";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomizeAll']/Children/Widget[1]")]
    internal class SC_CC13_RandomizeAllIconSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeAllIconSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"72";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomizeAll']/Children/Widget[1]")]
    internal class SC_CC13_RandomizeAllIconWidthSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeAllIconWidthSizePolicy";
        public override string Attribute => "WidthSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomizeAll']/Children/Widget[1]")]
    internal class SC_CC13_RandomizeAllIconHeightSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RandomizeAllIconHeightSizePolicy";
        public override string Attribute => "HeightSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteReset']")]
    internal class SC_CC13_ResetButtonBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetButtonBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Extension.Button";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteReset']")]
    internal class SC_CC13_ResetButtonSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetButtonSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteReset']")]
    internal class SC_CC13_ResetButtonSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetButtonSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteReset']/Children/Widget[1]")]
    internal class SC_CC13_ResetIconSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetIconSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_reset";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteReset']/Children/Widget[1]")]
    internal class SC_CC13_ResetIconSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetIconSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"70";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteReset']/Children/Widget[1]")]
    internal class SC_CC13_ResetIconSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetIconSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"70";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteReset']/Children/Widget[1]")]
    internal class SC_CC13_ResetIconWidthSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetIconWidthSizePolicy";
        public override string Attribute => "WidthSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteReset']/Children/Widget[1]")]
    internal class SC_CC13_ResetIconHeightSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetIconHeightSizePolicy";
        public override string Attribute => "HeightSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteResetAll']")]
    internal class SC_CC13_ResetAllButtonBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetAllButtonBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Extension.Button";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteResetAll']")]
    internal class SC_CC13_ResetAllButtonSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetAllButtonSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteResetAll']")]
    internal class SC_CC13_ResetAllButtonSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetAllButtonSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteResetAll']/Children/Widget[1]")]
    internal class SC_CC13_ResetAllIconSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetAllIconSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_reset_all";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteResetAll']/Children/Widget[1]")]
    internal class SC_CC13_ResetAllIconSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetAllIconSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"70";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteResetAll']/Children/Widget[1]")]
    internal class SC_CC13_ResetAllIconSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetAllIconSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"70";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteResetAll']/Children/Widget[1]")]
    internal class SC_CC13_ResetAllIconWidthSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetAllIconWidthSizePolicy";
        public override string Attribute => "WidthSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteResetAll']/Children/Widget[1]")]
    internal class SC_CC13_ResetAllIconHeightSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ResetAllIconHeightSizePolicy";
        public override string Attribute => "HeightSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']")]
    internal class SC_CC13_UndoButtonBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_UndoButtonBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Extension.Button";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']")]
    internal class SC_CC13_UndoButtonSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_UndoButtonSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']")]
    internal class SC_CC13_UndoButtonSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_UndoButtonSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']/Children/Widget[1]")]
    internal class SC_CC13_UndoIconSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_UndoIconSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_undo";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']/Children/Widget[1]")]
    internal class SC_CC13_UndoIconSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_UndoIconSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"72";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']/Children/Widget[1]")]
    internal class SC_CC13_UndoIconSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_UndoIconSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"60";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']/Children/Widget[1]")]
    internal class SC_CC13_UndoIconWidthSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_UndoIconWidthSizePolicy";
        public override string Attribute => "WidthSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteUndo']/Children/Widget[1]")]
    internal class SC_CC13_UndoIconHeightSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_UndoIconHeightSizePolicy";
        public override string Attribute => "HeightSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']")]
    internal class SC_CC13_RedoButtonBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RedoButtonBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Extension.Button";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']")]
    internal class SC_CC13_RedoButtonSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RedoButtonSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']")]
    internal class SC_CC13_RedoButtonSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RedoButtonSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']/Children/Widget[1]")]
    internal class SC_CC13_RedoIconSprite : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RedoIconSprite";
        public override string Attribute => "Sprite";
        public override string Value => @"sc_cc_redo";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']/Children/Widget[1]")]
    internal class SC_CC13_RedoIconSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RedoIconSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"72";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']/Children/Widget[1]")]
    internal class SC_CC13_RedoIconSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RedoIconSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"56";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']/Children/Widget[1]")]
    internal class SC_CC13_RedoIconWidthSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RedoIconWidthSizePolicy";
        public override string Attribute => "WidthSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']/Children/Widget[1]")]
    internal class SC_CC13_RedoIconHeightSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RedoIconHeightSizePolicy";
        public override string Attribute => "HeightSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']/Children/Widget[1]")]
    internal class SC_CC13_RedoIconHorizontalFlip : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RedoIconHorizontalFlip";
        public override string Attribute => "HorizontalFlip";
        public override string Value => @"false";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']/Children/Widget[1]")]
    internal class SC_CC13_RedoIconVerticalFlip : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_RedoIconVerticalFlip";
        public override string Attribute => "VerticalFlip";
        public override string Value => @"false";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']")]
    internal class SC_CC13_ClothesButtonBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ClothesButtonBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Extension.Button";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']")]
    internal class SC_CC13_ClothesButtonSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ClothesButtonSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']")]
    internal class SC_CC13_ClothesButtonSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ClothesButtonSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"92";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']/Children/ButtonWidget[1]")]
    internal class SC_CC13_ClothesIconBrush : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ClothesIconBrush";
        public override string Attribute => "Brush";
        public override string Value => @"SC.CC.Extension.ClothesButton";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']/Children/ButtonWidget[1]")]
    internal class SC_CC13_ClothesIconSuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ClothesIconSuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => @"50";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']/Children/ButtonWidget[1]")]
    internal class SC_CC13_ClothesIconSuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ClothesIconSuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => @"70";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']/Children/ButtonWidget[1]")]
    internal class SC_CC13_ClothesIconWidthSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ClothesIconWidthSizePolicy";
        public override string Attribute => "WidthSizePolicy";
        public override string Value => @"Fixed";
    }

    [PrefabExtension("FaceGen", @"descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteChangeClothing']/Children/ButtonWidget[1]")]
    internal class SC_CC13_ClothesIconHeightSizePolicy : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_CC13_ClothesIconHeightSizePolicy";
        public override string Attribute => "HeightSizePolicy";
        public override string Value => @"Fixed";
    }
}
