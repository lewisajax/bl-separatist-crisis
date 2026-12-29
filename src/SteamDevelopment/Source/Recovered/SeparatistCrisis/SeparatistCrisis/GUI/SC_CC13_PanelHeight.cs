using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']")]
internal class SC_CC13_PanelHeight : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_PanelHeight";

	public override string Attribute => "SuggestedHeight";

	public override string Value => "1034";
}
