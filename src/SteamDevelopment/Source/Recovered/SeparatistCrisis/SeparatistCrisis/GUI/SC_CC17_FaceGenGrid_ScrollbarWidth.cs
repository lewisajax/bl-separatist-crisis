using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenGrid", "descendant::ScrollbarWidget[@Id='VerticalScrollbar']")]
internal sealed class SC_CC17_FaceGenGrid_ScrollbarWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_FaceGenGrid_ScrollbarWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "12";
}
