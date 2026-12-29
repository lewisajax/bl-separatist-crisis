using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenMouth", "descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
internal sealed class SC_CC17_FaceGenMouth_TrackSprite : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_FaceGenMouth_TrackSprite";

	public override string Attribute => "Sprite";

	public override string Value => "sc_ui_scrollbar_track_simple";
}
