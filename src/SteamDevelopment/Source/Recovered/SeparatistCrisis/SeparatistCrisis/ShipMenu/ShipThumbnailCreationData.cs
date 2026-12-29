using System;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace SeparatistCrisis.ShipMenu;

public class ShipThumbnailCreationData : ThumbnailCreationData
{
	public MetaMesh MeshObject { get; private set; }

	public string AdditionalArgs { get; private set; }

	public ShipThumbnailCreationData(MetaMesh meshObject, string additionalArgs, Action<Texture> setAction, Action cancelAction)
		: base(meshObject.GetName(), setAction, cancelAction)
	{
		MeshObject = meshObject;
		AdditionalArgs = additionalArgs;
	}
}
