using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    // Parallax presentation only. Keep existing SCRepublicParallaxPatches.cs and SCCultureParallax.xml.
    // The Republic foreground needs a stronger zoom than the distant layers.
    // This is an initial in-game sizing adjustment, not an alpha-crop of the PNG.
    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer1Widget']")]
    internal sealed class SC_Culture_Parallax24_Layer1_SuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax24_Layer1_SuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => "1600";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer1Widget']")]
    internal sealed class SC_Culture_Parallax24_Layer1_SuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax24_Layer1_SuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => "1350";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer2Widget']")]
    internal sealed class SC_Culture_Parallax24_Layer2_SuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax24_Layer2_SuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => "1160";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer2Widget']")]
    internal sealed class SC_Culture_Parallax24_Layer2_SuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax24_Layer2_SuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => "990";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer3Widget']")]
    internal sealed class SC_Culture_Parallax24_Layer3_SuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax24_Layer3_SuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => "1160";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer3Widget']")]
    internal sealed class SC_Culture_Parallax24_Layer3_SuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax24_Layer3_SuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => "990";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer4Widget']")]
    internal sealed class SC_Culture_Parallax24_Layer4_SuggestedWidth : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax24_Layer4_SuggestedWidth";
        public override string Attribute => "SuggestedWidth";
        public override string Value => "1160";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer4Widget']")]
    internal sealed class SC_Culture_Parallax24_Layer4_SuggestedHeight : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax24_Layer4_SuggestedHeight";
        public override string Attribute => "SuggestedHeight";
        public override string Value => "990";
    }

}
