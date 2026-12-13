using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI
{
    // Additive Phase 2.1. Retain the Native culture-aware parallax widget,
    // its CurrentCultureId binding and movement settings.
    // Do not install the older ALL-CULTURES parallax template from Phase 2.0.

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer4Widget']")]
    internal sealed class SC_Culture_Parallax_Layer4 : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax_Layer4";
        public override string Attribute => "Brush";
        public override string Value => "SC.Culture.Parallax.Layer.4";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer3Widget']")]
    internal sealed class SC_Culture_Parallax_Layer3 : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax_Layer3";
        public override string Attribute => "Brush";
        public override string Value => "SC.Culture.Parallax.Layer.3";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer2Widget']")]
    internal sealed class SC_Culture_Parallax_Layer2 : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax_Layer2";
        public override string Attribute => "Brush";
        public override string Value => "SC.Culture.Parallax.Layer.2";
    }

    [PrefabExtension("CharacterCreationCultureStage", @"descendant::ParallaxItemBrushWidget[@Id='Layer1Widget']")]
    internal sealed class SC_Culture_Parallax_Layer1 : PrefabExtensionSetAttributePatch
    {
        public override string Id => "SC_Culture_Parallax_Layer1";
        public override string Attribute => "Brush";
        public override string Value => "SC.Culture.Parallax.Layer.1";
    }
}
