using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGenEyes", "descendant::ScrollbarWidget[@Id='VerticalScrollbar']/Children/Widget[1]")]
internal sealed class SC_CC17_FaceGenEyes_TrackOpacity : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC17_FaceGenEyes_TrackOpacity";

	public override string Attribute => "AlphaFactor";

	public override string Value => "1";
}
