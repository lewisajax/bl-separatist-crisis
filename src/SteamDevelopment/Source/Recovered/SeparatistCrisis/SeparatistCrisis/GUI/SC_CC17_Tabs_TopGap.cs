using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::ListPanel[@GamepadNavigationIndex='1000']")]
internal sealed class SC_CC17_Tabs_TopGap : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_Tabs_TopGap";

	public override string Attribute => "MarginTop";

	public override string Value => "12";
}
