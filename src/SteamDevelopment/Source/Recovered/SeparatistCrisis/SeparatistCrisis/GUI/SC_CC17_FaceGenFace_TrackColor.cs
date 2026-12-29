using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenFace", "descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
internal sealed class SC_CC17_FaceGenFace_TrackColor : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_FaceGenFace_TrackColor";

	public override string Attribute => "Color";

	public override string Value => "#FFFFFFFF";
}
