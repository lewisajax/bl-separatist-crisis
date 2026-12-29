using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("BannerEditor", "descendant::ButtonWidget[@Brush='FaceGen.Card']")]
internal sealed class SC_BE30_IconCards : PrefabExtensionSetAttributePatch
{
	public override string Id => "SC_BE30_IconCards";

	public override string Attribute => "Brush";

	public override string Value => "SC.UI.Selection.Card";
}
