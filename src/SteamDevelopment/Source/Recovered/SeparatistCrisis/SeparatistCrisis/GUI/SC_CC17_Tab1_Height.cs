using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='1']")]
internal sealed class SC_CC17_Tab1_Height : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_Tab1_Height";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "74";
}
