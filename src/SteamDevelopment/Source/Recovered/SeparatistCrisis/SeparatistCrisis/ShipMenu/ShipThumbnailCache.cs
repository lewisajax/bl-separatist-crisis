using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Tableaus;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace SeparatistCrisis.ShipMenu;

public class ShipThumbnailCache : ThumbnailCache<ShipThumbnailCreationData>
{
	private int _itemTableauGPUAllocationIndex;

	public ShipThumbnailCache(int capacity)
		: base(capacity)
	{
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		_itemTableauGPUAllocationIndex = Utilities.RegisterGPUAllocationGroup("ShipThumbnailCache");
	}

	protected override void OnFinalize()
	{
		base.OnFinalize();
	}

	protected override TextureCreationInfo OnCreateTexture(ShipThumbnailCreationData thumbnailCreationData)
	{
		MetaMesh meshObject = thumbnailCreationData.MeshObject;
		Action<Texture> setAction = thumbnailCreationData.SetAction;
		Action cancelAction = thumbnailCreationData.CancelAction;
		string name = meshObject.GetName();
		if (((IThumbnailCache)this).GetValue(name, out Texture texture))
		{
			if (_renderCallbacks.ContainsKey(name))
			{
				_renderCallbacks[name].SetActions.Add(setAction);
				_renderCallbacks[name].CancelActions.Add(cancelAction);
			}
			else
			{
				setAction?.Invoke(texture);
			}
			((IThumbnailCache)this).AddReference(name);
			return TextureCreationInfo.WithExistingTexture(texture);
		}
		Camera camera = null;
		int num = 2;
		int width = 512;
		int height = 360;
		GameEntity gameEntity = CreateShipBaseEntity(meshObject, BannerlordTableauManager.TableauCharacterScenes[num], ref camera);
		string debugName = ThumbnailCache<CraftingPieceCreationData>.CreateDebugIdFrom(name, "crf");
		ThumbnailRenderRequest request = ThumbnailRenderRequest.CreateWithoutTexture(BannerlordTableauManager.TableauCharacterScenes[num], camera, gameEntity, name, width, height, debugName, _itemTableauGPUAllocationIndex);
		_thumbnailCreatorView.RegisterRenderRequest(ref request);
		gameEntity.ManualInvalidate();
		((IThumbnailCache)this).Add(name, (Texture)null);
		((IThumbnailCache)this).AddReference(name);
		if (!_renderCallbacks.ContainsKey(name))
		{
			_renderCallbacks.Add(name, RenderCallbackCollection.CreateEmpty());
		}
		_renderCallbacks[name].SetActions.Add(setAction);
		_renderCallbacks[name].CancelActions.Add(cancelAction);
		return TextureCreationInfo.WithNewTexture();
	}

	protected override bool OnReleaseTexture(ShipThumbnailCreationData thumbnailCreationData)
	{
		return ((IThumbnailCache)this).RemoveReference(thumbnailCreationData.RenderId);
	}

	private GameEntity CreateShipBaseEntity(MetaMesh mesh, Scene scene, ref Camera camera)
	{
		MatrixFrame placementFrame = MatrixFrame.Identity;
		bool flag = false;
		bool flag2 = false;
		GameEntity gameEntity = scene.FindEntityWithTag("old_system_item_frame");
		if (gameEntity != null)
		{
			placementFrame = gameEntity.GetGlobalFrame();
			gameEntity.SetVisibilityExcludeParents(visible: false);
		}
		if (camera == null)
		{
			camera = Camera.CreateCamera();
			camera.SetViewVolume(perspective: true, -0.5f, 0.5f, -0.5f, 0.5f, 0.01f, 100f);
			MatrixFrame identity = MatrixFrame.Identity;
			if (camera != null)
			{
				camera.Frame = identity;
				camera.SetFovHorizontal(1f, 1f, 0.1f, 100f);
			}
		}
		MetaMesh copy = MetaMesh.GetCopy(mesh.GetName());
		GameEntity gameEntity2 = null;
		if (copy != null)
		{
			gameEntity2 = scene.AddItemEntity(ref placementFrame, copy);
		}
		else
		{
			MBDebug.ShowWarning("[DEBUG]craftingPiece with " + mesh.GetName() + "[DEBUG] string id cannot be found");
		}
		MatrixFrame frame = gameEntity2.GetFrame();
		frame.rotation.ApplyScaleLocal(gameEntity2.GetLocalScale() * 0.01f);
		frame.rotation.RotateAboutForward((float)Math.PI / 2f);
		gameEntity2.SetFrame(ref frame);
		gameEntity2.SetVisibilityExcludeParents(visible: false);
		return gameEntity2;
	}
}
