using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::ListPanel[@GamepadNavigationIndex='1000']/Children/TabToggleWidget[@CommandParameter.Click='0']")]
internal sealed class SC_CC17_Tab0_Width : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_Tab0_Width";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "74";
}
