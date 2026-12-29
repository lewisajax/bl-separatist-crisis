using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenFace", "descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
internal sealed class SC_CC17_FaceGenFace_ThumbWidth : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_FaceGenFace_ThumbWidth";

	public override string Attribute => "SuggestedWidth";

	public override string Value => "10";
}
