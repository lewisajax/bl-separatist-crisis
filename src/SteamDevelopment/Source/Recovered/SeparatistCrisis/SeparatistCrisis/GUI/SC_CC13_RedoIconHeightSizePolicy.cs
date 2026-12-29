using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRedo']/Children/Widget[1]")]
internal class SC_CC13_RedoIconHeightSizePolicy : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_RedoIconHeightSizePolicy";

	public override string Attribute => "HeightSizePolicy";

	public override string Value => "Fixed";
}
