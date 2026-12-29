using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TabControl[@Id='PropertyTab']")]
internal sealed class SC_CC17_Content_TopGap : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_Content_TopGap";

	public override string Attribute => "MarginTop";

	public override string Value => "117";
}
