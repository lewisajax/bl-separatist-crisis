using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("FaceGen", "descendant::NavigatableListPanel[@Id='ExtensionButtons']/Children/ButtonWidget[@Command.Click='ExecuteRandomize']/Children/Widget[1]")]
internal class SC_CC13_RandomizeIconHeightSizePolicy : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_CC13_RandomizeIconHeightSizePolicy";

	public override string Attribute => "HeightSizePolicy";

	public override string Value => "Fixed";
}
