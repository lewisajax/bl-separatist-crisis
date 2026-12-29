using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenBody", "descendant::ScrollbarWidget[@Id='VerticalScrollbar']")]
internal sealed class SC_CC17_FaceGenBody_ScrollbarWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_FaceGenBody_ScrollbarWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "12";
}
