using System.Xml;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs;

namespace SeparatistCrisis.GUI;

[PrefabExtension("InitialScreen", "descendant::InitialScreenAnnouncement")]
internal class SCMainMenuAnnouncementRemovePatch : PrefabExtensionReplacePatch
{
	private readonly XmlDocument _replacement = new XmlDocument();

	public override string Id => "SCMainMenuAnnouncementRemove";

	public SCMainMenuAnnouncementRemovePatch()
	{
		_replacement.LoadXml("<Widget WidthSizePolicy=\"Fixed\" HeightSizePolicy=\"Fixed\" SuggestedWidth=\"0\" SuggestedHeight=\"0\" IsVisible=\"false\" DoNotAcceptEvents=\"true\" />");
	}

	public override XmlDocument GetPrefabExtension()
	{
		return _replacement;
	}
}
