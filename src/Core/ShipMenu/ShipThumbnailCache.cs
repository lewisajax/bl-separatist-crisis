using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Tableaus;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace SeparatistCrisis.ShipMenu
{
    public class ShipThumbnailCache: ThumbnailCache<ShipThumbnailCreationData>
    {
        public ShipThumbnailCache(int capacity) : base(capacity) { }

        private int _itemTableauGPUAllocationIndex;

        protected override void OnInitialize()
        {
            base.OnInitialize();
            this._itemTableauGPUAllocationIndex = Utilities.RegisterGPUAllocationGroup(nameof(ShipThumbnailCache));
        }

        protected override void OnFinalize() => base.OnFinalize();

        protected override TextureCreationInfo OnCreateTexture(ShipThumbnailCreationData thumbnailCreationData)
        {
            MetaMesh mesh = thumbnailCreationData.MeshObject;
            Action<Texture> setAction = thumbnailCreationData.SetAction;
            Action cancelAction = thumbnailCreationData.CancelAction;
            string str = mesh.GetName();

            Texture texture;
            if (((IThumbnailCache)this).GetValue(str, out texture))
            {
                if (this._renderCallbacks.ContainsKey(str))
                {
                    RenderCallbackCollection renderCallback = this._renderCallbacks[str];
                    renderCallback.SetActions.Add(setAction);
                    renderCallback = this._renderCallbacks[str];
                    renderCallback.CancelActions.Add(cancelAction);
                }
                else if (setAction != null)
                    setAction(texture);
                ((IThumbnailCache)this).AddReference(str);
                return TextureCreationInfo.WithExistingTexture(texture);
            }

            Camera camera = (Camera)null;
            int index = 2;
            int width = 512;
            int height = 360;

            GameEntity shipBaseEntity = this.CreateShipBaseEntity(mesh, BannerlordTableauManager.TableauCharacterScenes[index], ref camera);
            string debugIdFrom = ThumbnailCache<CraftingPieceCreationData>.CreateDebugIdFrom(str, "crf");
            ThumbnailRenderRequest withoutTexture = ThumbnailRenderRequest.CreateWithoutTexture(
                BannerlordTableauManager.TableauCharacterScenes[index], 
                camera, shipBaseEntity, str, width, height, debugIdFrom, 
                this._itemTableauGPUAllocationIndex);
            
            this._thumbnailCreatorView.RegisterRenderRequest(ref withoutTexture);
            shipBaseEntity.ManualInvalidate();

            ((IThumbnailCache)this).Add(str, (Texture)null);
            ((IThumbnailCache)this).AddReference(str);

            if (!this._renderCallbacks.ContainsKey(str))
                this._renderCallbacks.Add(str, RenderCallbackCollection.CreateEmpty());

            RenderCallbackCollection renderCallback1 = this._renderCallbacks[str];
            renderCallback1.SetActions.Add(setAction);
            renderCallback1 = this._renderCallbacks[str];
            renderCallback1.CancelActions.Add(cancelAction);
            return TextureCreationInfo.WithNewTexture();
        }

        protected override bool OnReleaseTexture(ShipThumbnailCreationData thumbnailCreationData)
        {
            return ((IThumbnailCache)this).RemoveReference(thumbnailCreationData.RenderId);
        }

        private GameEntity CreateShipBaseEntity(
          MetaMesh mesh,
          Scene scene,
          ref Camera camera)
        {
            MatrixFrame placementFrame = MatrixFrame.Identity;
            bool flag1 = false;
            bool flag2 = false;

            GameEntity entityWithTag = scene.FindEntityWithTag("old_system_item_frame");
            if (entityWithTag != (GameEntity)null)
            {
                placementFrame = entityWithTag.GetGlobalFrame();
                entityWithTag.SetVisibilityExcludeParents(false);
            }

            if ((NativeObject)camera == (NativeObject)null)
            {
                camera = Camera.CreateCamera();
                //camera.SetViewVolume(false, -1f, 1f, -0.5f, 0.5f, 0.01f, 100f);
                camera.SetViewVolume(true, -0.5f, 0.5f, -0.5f, 0.5f, 0.01f, 100f);
                MatrixFrame identity = MatrixFrame.Identity;
                // identity.origin -= identity.rotation.u * 7f;
                // identity.rotation.u *= -1f;

                if (camera != null)
                {
                    camera.Frame = identity;
                    camera.SetFovHorizontal(1f, 1f, 0.1f, 100f);
                    
                    //this.MakeCameraLookMidPoint();
                    //Vec3 v = camera.Frame.rotation.TransformToParent(Vec3.Zero);
                    //Vec3 v2 = this._midPoint + v;
                    //float f = this._midPoint.Length * 0.5263158f;
                    //Vec3 position = v2 - this._camera.Direction * f;
                    //this._camera.Position = position;
                }

            }

            //if (!flag2)
            //    placementFrame = mesh.GetCraftingPieceFrameForInventory();

            MetaMesh copy = MetaMesh.GetCopy(mesh.GetName());

            GameEntity shipBaseEntity = (GameEntity)null;
            if ((NativeObject)copy != (NativeObject)null)
                shipBaseEntity = scene.AddItemEntity(ref placementFrame, copy);
            else
                MBDebug.ShowWarning("[DEBUG]craftingPiece with " + mesh.GetName() + "[DEBUG] string id cannot be found");

            MatrixFrame m = shipBaseEntity.GetFrame();
            m.rotation.ApplyScaleLocal(shipBaseEntity.GetLocalScale() * 0.01f);
            //m.rotation.RotateAboutSide(3f);
            m.rotation.RotateAboutForward(TaleWorlds.Library.MathF.PI / 2.0f);
            shipBaseEntity.SetFrame(ref m);
            shipBaseEntity.SetVisibilityExcludeParents(false);
            return shipBaseEntity;
        }
    }
}
