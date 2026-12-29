using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::TabControl[@Id='PropertyTab']")]
internal sealed class SC_CC17_Content_Height : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_Content_Height";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "738";
}
