using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenEyes", "descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/ImageWidget[@Id='VerticalScrollbarHandle']")]
internal sealed class SC_CC17_FaceGenEyes_ThumbBrush : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_FaceGenEyes_ThumbBrush";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Scrollbar.Simple.Thumb";
}
