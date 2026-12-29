using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenNose", "descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
internal sealed class SC_CC17_FaceGenNose_ThumbWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_FaceGenNose_ThumbWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "10";
}
