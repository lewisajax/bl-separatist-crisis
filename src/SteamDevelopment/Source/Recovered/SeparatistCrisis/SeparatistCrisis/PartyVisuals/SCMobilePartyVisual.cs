using System;
using System.Threading;
using Helpers;
using SandBox;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using SandBox.View.Map.Visuals;
using SeparatistCrisis.Map;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace SeparatistCrisis.PartyVisuals;

public class SCMobilePartyVisual : MapEntityVisual<PartyBase>
{
	private const float PartyScale = 0.3f;

	private const float HorseAnimationSpeedFactor = 1.3f;

	private float _speed;

	private float _entityAlpha;

	private float _transitionStartRotation;

	private Vec2 _lastFrameVisualPositionWithoutError;

	private bool _isEntityMovingCache;

	private bool _isInTransitionProgressCached;

	private float _bearingRotation;

	private (string, GameEntityComponent) _cachedBannerComponent;

	private (string, GameEntity) _cachedBannerEntity;

	private Scene _mapScene;

	public override float BearingRotation => _bearingRotation;

	private Scene MapScene
	{
		get
		{
			if (_mapScene == null && Campaign.Current != null && Campaign.Current.MapSceneWrapper != null)
			{
				_mapScene = ((MapScene)Campaign.Current.MapSceneWrapper).Scene;
			}
			return _mapScene;
		}
	}

	public override MapEntityVisual AttachedTo
	{
		get
		{
			if (MapEntity.MobileParty?.AttachedTo == null)
			{
				return null;
			}
			return SCMobilePartyVisualManager.Current.GetVisualOfEntity(MapEntity.MobileParty.AttachedTo.Party);
		}
	}

	public override CampaignVec2 InteractionPositionForPlayer => ((IInteractablePoint)MapEntity).GetInteractionPosition(MobileParty.MainParty);

	public override bool IsMobileEntity => MapEntity.IsMobile;

	public override bool IsMainEntity => MapEntity == PartyBase.MainParty;

	public GameEntity StrategicEntity { get; private set; }

	public GameEntity ShipVisuals { get; private set; }

	public AgentVisuals HumanAgentVisuals { get; private set; }

	public AgentVisuals MountAgentVisuals { get; private set; }

	public AgentVisuals CaravanMountAgentVisuals { get; private set; }

	public SCMobilePartyVisual(PartyBase partyBase)
		: base(partyBase)
	{
		CircleLocalFrame = MatrixFrame.Identity;
	}

	public override bool IsEnemyOf(IFaction faction)
	{
		return FactionManager.IsAtWarAgainstFaction(MapEntity.MapFaction, Hero.MainHero.MapFaction);
	}

	public override bool IsAllyOf(IFaction faction)
	{
		return DiplomacyHelper.IsSameFactionAndNotEliminated(MapEntity.MapFaction, Hero.MainHero.MapFaction);
	}

	public void OnPartyRemoved()
	{
		if (StrategicEntity != null)
		{
			RemoveVisualFromVisualsOfEntities();
			ReleaseResources();
			StrategicEntity.Remove(111);
		}
	}

	public override void OnTrackAction()
	{
		MobileParty mobileParty = MapEntity.MobileParty;
		if (mobileParty != null)
		{
			if (Campaign.Current.VisualTrackerManager.CheckTracked(mobileParty))
			{
				Campaign.Current.VisualTrackerManager.RemoveTrackedObject(mobileParty);
			}
			else
			{
				Campaign.Current.VisualTrackerManager.RegisterObject(mobileParty);
			}
		}
	}

	public override bool OnMapClick(bool followModifierUsed)
	{
		MobileParty.NavigationType navigationType;
		if (IsMainEntity)
		{
			MobileParty.MainParty.SetMoveModeHold();
		}
		else if (MapEntity.MobileParty.IsCurrentlyAtSea == MobileParty.MainParty.IsCurrentlyAtSea && NavigationHelper.CanPlayerNavigateToPosition(MapEntity.MobileParty.Position, out navigationType))
		{
			if (followModifierUsed)
			{
				MobileParty.MainParty.SetMoveEscortParty(MapEntity.MobileParty, navigationType, isTargetingPort: false);
			}
			else
			{
				MobileParty.MainParty.SetMoveEngageParty(MapEntity.MobileParty, navigationType);
			}
		}
		return true;
	}

	public override void OnHover()
	{
		if (MapEntity.MapEvent != null)
		{
			InformationManager.ShowTooltip(typeof(MapEvent), MapEntity.MapEvent);
		}
		else
		{
			if (!MapEntity.IsMobile || !MapEntity.IsVisible)
			{
				return;
			}
			if (MapEntity.MobileParty.Army != null && MapEntity.MobileParty.Army.DoesLeaderPartyAndAttachedPartiesContain(MapEntity.MobileParty))
			{
				if (MapEntity.MobileParty.Army.LeaderParty.SiegeEvent != null)
				{
					InformationManager.ShowTooltip(typeof(SiegeEvent), MapEntity.MobileParty.Army.LeaderParty.SiegeEvent);
					return;
				}
				InformationManager.ShowTooltip(typeof(Army), MapEntity.MobileParty.Army, false, true);
			}
			else if (MapEntity.MobileParty.SiegeEvent != null)
			{
				InformationManager.ShowTooltip(typeof(SiegeEvent), MapEntity.MobileParty.SiegeEvent);
			}
			else
			{
				InformationManager.ShowTooltip(typeof(MobileParty), MapEntity.MobileParty, false, true);
			}
		}
	}

	public override Vec3 GetVisualPosition()
	{
		return MapEntity.MobileParty.VisualPosition2DWithoutError.ToVec3(MapEntity.Position.AsVec3().Z);
	}

	public override void ReleaseResources()
	{
		ResetPartyIcon();
	}

	public override bool IsVisibleOrFadingOut()
	{
		return (double)_entityAlpha > 0.0;
	}

	public override void OnOpenEncyclopedia()
	{
		if (MapEntity.MobileParty.IsLordParty && MapEntity.MobileParty.LeaderHero != null)
		{
			Campaign.Current.EncyclopediaManager.GoToLink(MapEntity.MobileParty.LeaderHero.EncyclopediaLink);
		}
	}

	public void Tick(float dt, float realDt, ref int dirtyPartiesCount, ref SCMobilePartyVisual[] dirtyPartiesList)
	{
		if (StrategicEntity == null)
		{
			return;
		}
		if (MapEntity.IsVisualDirty && ((double)_entityAlpha > 0.0 || MapEntity.IsVisible))
		{
			int num = Interlocked.Increment(ref dirtyPartiesCount);
			dirtyPartiesList[num] = this;
		}
		if (!IsVisibleOrFadingOut() || !(StrategicEntity != null) || (MapEntity.MobileParty.IsCurrentlyAtSea && !MapEntity.MobileParty.IsTransitionInProgress))
		{
			return;
		}
		UpdateBearingRotation(realDt, dt);
		_speed = (MapEntity.MobileParty.IsActive ? MapEntity.MobileParty.Speed : 0f);
		float speed = MathF.Min((float)(0.25 * ((MountAgentVisuals != null) ? 1.2999999523162842 : 1.0) * (double)_speed / 0.30000001192092896), 20f);
		bool isEntityMoving = IsEntityMovingVisually();
		HumanAgentVisuals?.Tick(MountAgentVisuals, dt, isEntityMoving, speed);
		MountAgentVisuals?.Tick(null, dt, isEntityMoving, speed);
		CaravanMountAgentVisuals?.Tick(null, dt, isEntityMoving, speed);
		MobileParty mobileParty = MapEntity.MobileParty;
		MatrixFrame frame = MatrixFrame.Identity;
		frame.origin = GetVisualPosition();
		if (mobileParty.Army != null && mobileParty.AttachedTo == mobileParty.Army.LeaderParty && (MapEntity.MapEvent == null || !MapEntity.MapEvent.IsFieldBattle))
		{
			MatrixFrame frame2 = StrategicEntity.GetFrame();
			Vec2 vec = frame.origin.AsVec2 - frame2.origin.AsVec2;
			if ((double)vec.Length / (double)dt > 20.0)
			{
				frame.rotation.RotateAboutUp(_bearingRotation);
			}
			else if (mobileParty.CurrentSettlement == null)
			{
				double num2 = frame2.rotation.f.AsVec2.RotationInRadians;
				double num3 = (vec + Vec2.FromRotation(_bearingRotation) * 0.01f).RotationInRadians;
				double num4 = Math.Min(6f * dt, 1f);
				double num5 = 0.029999999329447746 * (double)dt;
				double num6 = 10.0 * (double)dt;
				float a = MBMath.LerpRadians((float)num2, (float)num3, (float)num4, (float)num5, (float)num6);
				frame.rotation.RotateAboutUp(a);
			}
			else
			{
				float rotationInRadians = frame2.rotation.f.AsVec2.RotationInRadians;
				frame.rotation.RotateAboutUp(rotationInRadians);
			}
		}
		else if (mobileParty.CurrentSettlement == null)
		{
			frame.rotation.RotateAboutUp(GetVisualRotation());
		}
		if (!StrategicEntity.GetFrame().NearlyEquals(frame))
		{
			StrategicEntity.SetFrame(ref frame);
			if (ShipVisuals != null)
			{
				MatrixFrame frame3 = frame;
				frame3.rotation.ApplyScaleLocal(ShipVisuals.GetLocalScale());
				ShipVisuals.SetFrame(ref frame3);
			}
			if (HumanAgentVisuals != null)
			{
				MatrixFrame frame4 = frame;
				frame4.rotation.ApplyScaleLocal(HumanAgentVisuals.GetScale());
				HumanAgentVisuals.GetEntity().SetFrame(ref frame4);
			}
			if (MountAgentVisuals != null)
			{
				MatrixFrame frame5 = frame;
				frame5.rotation.ApplyScaleLocal(MountAgentVisuals.GetScale());
				MountAgentVisuals.GetEntity().SetFrame(ref frame5);
			}
			if (CaravanMountAgentVisuals != null)
			{
				MatrixFrame frame6 = frame.TransformToParent(CaravanMountAgentVisuals.GetFrame());
				frame6.rotation.ApplyScaleLocal(CaravanMountAgentVisuals.GetScale());
				CaravanMountAgentVisuals.GetEntity().SetFrame(ref frame6);
			}
		}
		ApplyWindEffect();
	}

	private void ApplyWindEffect()
	{
		if (HumanAgentVisuals != null && !HumanAgentVisuals.GetEquipment()[EquipmentIndex.ExtraWeaponSlot].IsEmpty)
		{
			HumanAgentVisuals.SetClothWindToWeaponAtIndex(-StrategicEntity.GetGlobalFrame().rotation.f, isLocal: false, EquipmentIndex.ExtraWeaponSlot);
		}
		if (_cachedBannerComponent.Item2 != null && _cachedBannerComponent.Item2 is ClothSimulatorComponent clothSimulatorComponent)
		{
			float num = (IsPartOfBesiegerCamp(MapEntity) ? 6f : 1f);
			clothSimulatorComponent.SetForcedWind(-StrategicEntity.GetGlobalFrame().rotation.f * num, isLocal: false);
		}
	}

	public void OnStartup()
	{
		if (MapEntity.IsMobile)
		{
			StrategicEntity = GameEntity.CreateEmpty(MapScene);
			if (!MapEntity.IsVisible)
			{
				StrategicEntity.EntityFlags |= EntityFlags.DoNotTick;
			}
		}
		CharacterObject visualPartyLeader = PartyBaseHelper.GetVisualPartyLeader(MapEntity);
		CircleLocalFrame = MatrixFrame.Identity;
		if ((visualPartyLeader != null && visualPartyLeader.HasMount()) || MapEntity.MobileParty.IsCaravan)
		{
			MatrixFrame circleLocalFrame = CircleLocalFrame;
			Mat3 rotation = circleLocalFrame.rotation;
			rotation.ApplyScaleLocal(0.4625f);
			circleLocalFrame.rotation = rotation;
			CircleLocalFrame = circleLocalFrame;
		}
		else
		{
			MatrixFrame circleLocalFrame2 = CircleLocalFrame;
			Mat3 rotation2 = circleLocalFrame2.rotation;
			rotation2.ApplyScaleLocal(0.3725f);
			circleLocalFrame2.rotation = rotation2;
			CircleLocalFrame = circleLocalFrame2;
		}
		_bearingRotation = MapEntity.MobileParty.Bearing.RotationInRadians;
		StrategicEntity.SetVisibilityExcludeParents(MapEntity.IsVisible);
		ShipVisuals?.SetVisibilityExcludeParents(MapEntity.IsVisible);
		HumanAgentVisuals?.GetEntity()?.SetVisibilityExcludeParents(MapEntity.IsVisible);
		MountAgentVisuals?.GetEntity()?.SetVisibilityExcludeParents(MapEntity.IsVisible);
		CaravanMountAgentVisuals?.GetEntity()?.SetVisibilityExcludeParents(MapEntity.IsVisible);
		StrategicEntity.SetReadyToRender(ready: true);
		StrategicEntity.SetEntityEnvMapVisibility(value: false);
		_entityAlpha = 0f;
		if (MapEntity.IsVisible)
		{
			if (MapEntity.MobileParty.IsTransitionInProgress)
			{
				TickFadingState(0.1f, 0.1f);
			}
			else
			{
				_entityAlpha = 1f;
			}
		}
		AddVisualToVisualsOfEntities();
	}

	public void TickFadingState(float realDt, float dt)
	{
		if ((!MapEntity.MobileParty.IsTransitionInProgress || !MapEntity.IsVisible) && (((double)_entityAlpha < 1.0 && MapEntity.IsVisible) || ((double)_entityAlpha > 0.0 && !MapEntity.IsVisible)))
		{
			if (MapEntity.IsVisible)
			{
				if ((double)_entityAlpha <= 0.0)
				{
					StrategicEntity.SetVisibilityExcludeParents(visible: true);
					ShipVisuals?.SetVisibilityExcludeParents(visible: true);
					HumanAgentVisuals?.GetEntity()?.SetVisibilityExcludeParents(visible: true);
					MountAgentVisuals?.GetEntity()?.SetVisibilityExcludeParents(visible: true);
					CaravanMountAgentVisuals?.GetEntity()?.SetVisibilityExcludeParents(visible: true);
				}
				_entityAlpha = MathF.Min(_entityAlpha + MathF.Max(realDt, 1E-05f), 1f);
				StrategicEntity.SetAlpha(_entityAlpha);
				ShipVisuals?.SetAlpha(_entityAlpha);
				HumanAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
				MountAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
				CaravanMountAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
				StrategicEntity.EntityFlags &= ~EntityFlags.DoNotTick;
			}
			else
			{
				_entityAlpha = MathF.Max(_entityAlpha - MathF.Max(realDt, 1E-05f), 0f);
				StrategicEntity.SetAlpha(_entityAlpha);
				ShipVisuals?.SetAlpha(_entityAlpha);
				HumanAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
				MountAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
				CaravanMountAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
				if (!((double)_entityAlpha > 0.0))
				{
					StrategicEntity.SetVisibilityExcludeParents(visible: false);
					ShipVisuals?.SetVisibilityExcludeParents(visible: false);
					HumanAgentVisuals?.GetEntity()?.SetVisibilityExcludeParents(visible: false);
					MountAgentVisuals?.GetEntity()?.SetVisibilityExcludeParents(visible: false);
					CaravanMountAgentVisuals?.GetEntity()?.SetVisibilityExcludeParents(visible: false);
					StrategicEntity.EntityFlags |= EntityFlags.DoNotTick;
				}
			}
		}
		else if (MapEntity.MobileParty.IsTransitionInProgress)
		{
			if ((MapEntity.MobileParty.Army == null || MapEntity.MobileParty.Army.LeaderParty == MapEntity.MobileParty || MapEntity.MobileParty.AttachedTo == null) && IsMobileEntity && !((double)GetTransitionProgress() >= 1.0))
			{
				TickTransitionFadeState(dt);
			}
		}
		else
		{
			SCMobilePartyVisualManager.Current.UnRegisterFadingVisual(this);
		}
	}

	private void UpdateBearingRotation(float realDt, float dt)
	{
		_bearingRotation += MBMath.WrapAngle(MapEntity.MobileParty.Bearing.RotationInRadians - _bearingRotation) * MathF.Min(((MapEntity.MapEvent != null) ? realDt : dt) * 30f, 1f);
		_bearingRotation = MBMath.WrapAngle(_bearingRotation);
	}

	private void TickTransitionFadeState(float dt)
	{
		float transitionProgress = GetTransitionProgress();
		if (MapEntity.MobileParty.IsCurrentlyAtSea)
		{
			_entityAlpha = transitionProgress;
			ShipVisuals?.SetAlpha(_entityAlpha);
			HumanAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
			MountAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
			CaravanMountAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
			if (HumanAgentVisuals != null)
			{
				MatrixFrame frame = HumanAgentVisuals.GetEntity().GetFrame();
				CampaignVec2 campaignVec = MapEntity.MobileParty.EndPositionForNavigationTransition + MapEntity.MobileParty.ArmyPositionAdder;
				float x = MathF.Lerp(frame.origin.X, campaignVec.X, dt);
				float y = MathF.Lerp(frame.origin.Y, campaignVec.Y, dt);
				float z = MathF.Lerp(frame.origin.z, campaignVec.AsVec3().Z, dt);
				frame.origin = new Vec3(x, y, z);
				ShipVisuals?.SetFrame(ref frame, isTeleportation: false);
				HumanAgentVisuals.GetEntity()?.SetFrame(ref frame, isTeleportation: false);
				MountAgentVisuals?.GetEntity()?.SetFrame(ref frame, isTeleportation: false);
				CaravanMountAgentVisuals?.GetEntity()?.SetFrame(ref frame, isTeleportation: false);
			}
		}
		else
		{
			_entityAlpha = 1f - transitionProgress;
			ShipVisuals?.SetAlpha(_entityAlpha);
			HumanAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
			MountAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
			CaravanMountAgentVisuals?.GetEntity()?.SetAlpha(_entityAlpha);
		}
	}

	public void ValidateIsDirty()
	{
		if (MapEntity.MemberRoster.TotalManCount != 0)
		{
			RefreshPartyIcon();
			if ((!((double)_entityAlpha >= 1.0) && MapEntity.IsVisible) || (!((double)_entityAlpha <= 0.0) && !MapEntity.IsVisible))
			{
				SCMobilePartyVisualManager.Current.RegisterFadingVisual(this);
			}
		}
		else
		{
			ResetPartyIcon();
		}
	}

	private void RefreshPartyIcon()
	{
		if (!MapEntity.IsVisualDirty)
		{
			return;
		}
		MapEntity.OnVisualsUpdated();
		bool clearBannerComponentCache = true;
		bool clearBannerEntityCache = true;
		ResetPartyIcon();
		MatrixFrame circleLocalFrame = CircleLocalFrame;
		circleLocalFrame.origin = Vec3.Zero;
		CircleLocalFrame = circleLocalFrame;
		if (MapEntity.MobileParty?.CurrentSettlement != null)
		{
			AddVisualToVisualsOfEntities();
			if (!MapEntity.MobileParty.MapFaction.IsAtWarWith(MapEntity.MobileParty.CurrentSettlement.MapFaction) && MapEntity.LeaderHero?.ClanBanner != null)
			{
				string bannerCode = MapEntity.LeaderHero.ClanBanner.BannerCode;
				if (!string.IsNullOrEmpty(bannerCode))
				{
					MatrixFrame identity = MatrixFrame.Identity;
					SCSettlementVisual sCSettlementVisual = (SCSettlementVisual)SettlementVisualManager.Current.GetSettlementVisual(MapEntity.MobileParty.CurrentSettlement);
					Vec3 origin = sCSettlementVisual.SCGetBannerPositionForParty(MapEntity.MobileParty);
					if (origin.IsValid)
					{
						identity.origin = origin;
						Vec3 origin2 = StrategicEntity.GetGlobalFrame().TransformToLocal(in identity.origin);
						identity.origin = origin2;
						float num = MBMath.Map((float)((double)MapEntity.NumberOfAllMembers / 400.0 * ((MapEntity.MobileParty.Army == null || MapEntity.MobileParty.Army.LeaderParty != MapEntity.MobileParty) ? 1.0 : 1.25)), 0f, 1f, 0.2f, 0.5f);
						identity = identity.Elevate(0f - num);
						identity.rotation.ApplyScaleLocal(num);
						Mat3 rotation = StrategicEntity.GetGlobalFrame().rotation.TransformToLocal(in identity.rotation);
						identity.rotation = rotation;
						StrategicEntity.AddSphereAsBody(identity.origin + Vec3.Up * 0.3f, 0.15f, BodyFlags.None);
						clearBannerComponentCache = false;
						string text = "campaign_flag";
						if (_cachedBannerComponent.Item1 == bannerCode + text)
						{
							_cachedBannerComponent.Item2.GetFirstMetaMesh().Frame = identity;
							StrategicEntity.AddComponent(_cachedBannerComponent.Item2);
						}
						else
						{
							MetaMesh bannerOfCharacter = GetBannerOfCharacter(new Banner(bannerCode), text);
							bannerOfCharacter.Frame = identity;
							int componentCount = StrategicEntity.GetComponentCount(GameEntity.ComponentType.ClothSimulator);
							StrategicEntity.AddMultiMesh(bannerOfCharacter);
							if (StrategicEntity.GetComponentCount(GameEntity.ComponentType.ClothSimulator) > componentCount)
							{
								_cachedBannerComponent.Item1 = bannerCode + text;
								_cachedBannerComponent.Item2 = StrategicEntity.GetComponentAtIndex(componentCount, GameEntity.ComponentType.ClothSimulator);
							}
						}
					}
				}
			}
			else
			{
				StrategicEntity.RemovePhysics();
			}
		}
		else if (MapEntity.MobileParty != null && (MapEntity.MobileParty.IsCurrentlyAtSea || MapEntity.MobileParty.IsTransitionInProgress))
		{
			RemoveVisualFromVisualsOfEntities();
			if (MapEntity.MobileParty.IsTransitionInProgress)
			{
				if (MapEntity.MobileParty.Army == null || MapEntity.MobileParty.Army.LeaderParty == MapEntity.MobileParty || MapEntity.MobileParty.AttachedTo == null)
				{
					AddMobileIconComponents(MapEntity, ref clearBannerComponentCache, ref clearBannerEntityCache);
				}
				if (!_isInTransitionProgressCached)
				{
					AddVisualToVisualsOfEntities();
					OnTransitionStarted();
				}
			}
			if (MapEntity.MobileParty.IsTransitionInProgress != _isInTransitionProgressCached)
			{
				if (_isInTransitionProgressCached)
				{
					OnTransitionEnded();
				}
				else
				{
					OnTransitionStarted();
				}
			}
		}
		else
		{
			AddVisualToVisualsOfEntities();
			InitializePartyCollider(MapEntity);
			AddMobileIconComponents(MapEntity, ref clearBannerComponentCache, ref clearBannerEntityCache);
		}
		if (clearBannerComponentCache)
		{
			_cachedBannerComponent = (null, null);
		}
		if (clearBannerEntityCache)
		{
			_cachedBannerEntity = (null, null);
		}
		StrategicEntity.CheckResources(addToQueue: true, checkFaceResources: false);
		if (IsMobileEntity)
		{
			_isInTransitionProgressCached = MapEntity.MobileParty.IsTransitionInProgress;
		}
	}

	private void AddMobileIconComponents(PartyBase party, ref bool clearBannerComponentCache, ref bool clearBannerEntityCache)
	{
		uint num = (FactionManager.IsAtWarAgainstFaction(party.MapFaction, Hero.MainHero.MapFaction) ? 4294905856u : 4278206719u);
		if (IsPartOfBesiegerCamp(party))
		{
			AddTentEntityForParty(StrategicEntity, party, ref clearBannerComponentCache);
		}
		else if (PartyBaseHelper.GetVisualPartyLeader(party) != null)
		{
			string text = null;
			if (party.LeaderHero?.ClanBanner != null)
			{
				text = party.LeaderHero.ClanBanner.BannerCode;
			}
			ActionIndexCache act_none = ActionIndexCache.act_none;
			ActionIndexCache act_none2 = ActionIndexCache.act_none;
			MapEvent mapEvent = ((party.MobileParty.Army == null || !party.MobileParty.Army.DoesLeaderPartyAndAttachedPartiesContain(party.MobileParty)) ? party.MapEvent : party.MobileParty.Army.LeaderParty.MapEvent);
			AddShipToPartyIcon(party);
			uint num2 = (uint)(((int?)party.MapFaction?.Color) ?? (-3357781));
			uint num3 = (uint)(((int?)party.MapFaction?.Color2) ?? (-3357781));
			_ = party.IsMobile;
		}
	}

	private void AddShipToPartyIcon(PartyBase party)
	{
		SpaceShip spaceShip = ((party.LeaderHero != null) ? AssignedSpaceShip.GetShip(party.LeaderHero.CharacterObject) : AssignedSpaceShip.GetShip(party));
		string metaMeshName = "v_wing";
		if (spaceShip != null)
		{
			metaMeshName = spaceShip.Mesh;
		}
		MetaMesh copy = MetaMesh.GetCopy(metaMeshName, showErrors: true, mayReturnNull: true);
		if (copy == null)
		{
			copy = MetaMesh.GetCopy("v_wing", showErrors: true, mayReturnNull: true);
			if (copy == null)
			{
				return;
			}
		}
		ShipVisuals = GameEntity.CreateEmptyDynamic(MapScene);
		ShipVisuals.AddMultiMesh(copy);
		MatrixFrame m = ShipVisuals.GetFrame();
		ref Mat3 rotation = ref m.rotation;
		Vec3 localScale = ShipVisuals.GetLocalScale();
		float num;
		if (spaceShip != null)
		{
			_ = spaceShip.ScaleMultiplier;
			num = spaceShip.ScaleMultiplier;
		}
		else
		{
			num = 0.25f;
		}
		rotation.ApplyScaleLocal(localScale * num);
		m = StrategicEntity.GetFrame().TransformToParent(in m);
		ShipVisuals.SetFrame(ref m);
	}

	private void AddMountToPartyIcon(Vec3 positionOffset, string mountItemId, string harnessItemId, uint contourColor, CharacterObject character)
	{
		ItemObject itemObject = Game.Current.ObjectManager.GetObject<ItemObject>(mountItemId);
		Monster monster = itemObject.HorseComponent.Monster;
		ItemObject item = null;
		if (!string.IsNullOrEmpty(harnessItemId))
		{
			item = Game.Current.ObjectManager.GetObject<ItemObject>(harnessItemId);
		}
		CaravanMountAgentVisuals = AgentVisuals.Create(new AgentVisualsData().Equipment(new Equipment
		{
			[EquipmentIndex.ArmorItemEndSlot] = new EquipmentElement(itemObject),
			[EquipmentIndex.HorseHarness] = new EquipmentElement(item)
		}).Scale(itemObject.ScaleFactor * 0.3f).Frame(new MatrixFrame(Mat3.Identity, in positionOffset))
			.ActionSet(MBGlobals.GetActionSet(monster.ActionSetCode + "_map"))
			.Scene(MapScene)
			.Monster(monster)
			.PrepareImmediately(prepareImmediately: false)
			.UseScaledWeapons(useScaledWeapons: true)
			.HasClippingPlane(hasClippingPlane: true)
			.MountCreationKey(MountCreationKey.GetRandomMountKeyString(itemObject, character.GetMountKeySeed())), "PartyIcon " + mountItemId, isRandomProgress: false, needBatchedVersionForWeaponMeshes: false, forceUseFaceCache: false);
		CaravanMountAgentVisuals.GetEntity().SetContourColor(contourColor, alwaysVisible: false);
		MatrixFrame m = CaravanMountAgentVisuals.GetFrame();
		m.rotation.ApplyScaleLocal(CaravanMountAgentVisuals.GetScale());
		m = StrategicEntity.GetFrame().TransformToParent(in m);
		CaravanMountAgentVisuals.GetEntity().SetFrame(ref m);
		float speed = MathF.Min((float)(0.32499998807907104 * (double)_speed / 0.30000001192092896), 20f);
		CaravanMountAgentVisuals.Tick(null, 0.0001f, IsEntityMovingVisually(), speed);
		CaravanMountAgentVisuals.GetEntity().Skeleton.ForceUpdateBoneFrames();
	}

	private void AddCharacterToPartyIcon(PartyBase party, CharacterObject characterObject, uint contourColor, string bannerKey, int wieldedItemIndex, uint teamColor1, uint teamColor2, in ActionIndexCache leaderAction, in ActionIndexCache mountAction, float animationStartDuration, ref bool clearBannerEntityCache)
	{
		Equipment equipment = characterObject.Equipment.Clone();
		bool flag = !string.IsNullOrEmpty(bannerKey) && (((characterObject.IsPlayerCharacter || characterObject.HeroObject.Clan == Clan.PlayerClan) && Clan.PlayerClan.Tier >= Campaign.Current.Models.ClanTierModel.BannerEligibleTier) || (!characterObject.IsPlayerCharacter && (!characterObject.IsHero || (characterObject.IsHero && characterObject.HeroObject.Clan != Clan.PlayerClan))));
		int leftWieldedItemIndex = 4;
		if (flag)
		{
			ItemObject item = Game.Current.ObjectManager.GetObject<ItemObject>("campaign_banner_small");
			equipment[EquipmentIndex.ExtraWeaponSlot] = new EquipmentElement(item);
		}
		Monster baseMonsterFromRace = TaleWorlds.Core.FaceGen.GetBaseMonsterFromRace(characterObject.Race);
		MBActionSet actionSetWithSuffix = MBGlobals.GetActionSetWithSuffix(baseMonsterFromRace, characterObject.IsFemale, flag ? "_map_with_banner" : "_map");
		AgentVisualsData agentVisualsData = new AgentVisualsData().UseMorphAnims(useMorphAnims: true).Equipment(equipment).BodyProperties(characterObject.GetBodyProperties(characterObject.Equipment))
			.SkeletonType(characterObject.IsFemale ? SkeletonType.Female : SkeletonType.Male)
			.Scale(0.3f)
			.Frame(StrategicEntity.GetFrame())
			.ActionSet(actionSetWithSuffix)
			.Scene(MapScene)
			.Monster(baseMonsterFromRace)
			.PrepareImmediately(prepareImmediately: false)
			.RightWieldedItemIndex(wieldedItemIndex)
			.HasClippingPlane(hasClippingPlane: true)
			.UseScaledWeapons(useScaledWeapons: true)
			.ClothColor1(teamColor1)
			.ClothColor2(teamColor2)
			.CharacterObjectStringId(characterObject.StringId)
			.AddColorRandomness(!characterObject.IsHero)
			.Race(characterObject.Race);
		if (flag)
		{
			Banner banner = new Banner(bannerKey);
			agentVisualsData.Banner(banner).LeftWieldedItemIndex(leftWieldedItemIndex);
			if (_cachedBannerEntity.Item1 == bannerKey + "campaign_banner_small")
			{
				agentVisualsData.CachedWeaponEntity(EquipmentIndex.ExtraWeaponSlot, _cachedBannerEntity.Item2);
			}
		}
		if (!party.MobileParty.IsCurrentlyAtSea || party.MobileParty.IsTransitionInProgress)
		{
			HumanAgentVisuals = AgentVisuals.Create(agentVisualsData, "PartyIcon " + characterObject.Name, isRandomProgress: false, needBatchedVersionForWeaponMeshes: false, forceUseFaceCache: false);
		}
		if (HumanAgentVisuals != null)
		{
			if (flag)
			{
				GameEntity entity = HumanAgentVisuals.GetEntity();
				GameEntity child = entity.GetChild(entity.ChildCount - 1);
				if (child.GetComponentCount(GameEntity.ComponentType.ClothSimulator) > 0)
				{
					clearBannerEntityCache = false;
					_cachedBannerEntity = (bannerKey + "campaign_banner_small", child);
				}
			}
			if (leaderAction != ActionIndexCache.act_none)
			{
				float actionAnimationDuration = MBActionSet.GetActionAnimationDuration(actionSetWithSuffix, in leaderAction);
				if ((double)actionAnimationDuration < 1.0)
				{
					HumanAgentVisuals.GetVisuals().GetSkeleton().SetAgentActionChannel(0, in leaderAction, animationStartDuration);
				}
				else
				{
					HumanAgentVisuals.GetVisuals().GetSkeleton().SetAgentActionChannel(0, in leaderAction, animationStartDuration / actionAnimationDuration);
				}
			}
		}
		if (characterObject.HasMount() && (!party.MobileParty.IsCurrentlyAtSea || party.MobileParty.IsTransitionInProgress))
		{
			Monster monster = characterObject.Equipment[EquipmentIndex.ArmorItemEndSlot].Item.HorseComponent.Monster;
			MBActionSet actionSet = MBGlobals.GetActionSet(monster.ActionSetCode + "_map");
			AgentVisualsData agentVisualsData2 = new AgentVisualsData().Equipment(characterObject.Equipment);
			double num = (double)characterObject.Equipment[EquipmentIndex.ArmorItemEndSlot].Item.ScaleFactor * 0.30000001192092896;
			AgentVisualsData agentVisualsData3 = agentVisualsData2.Scale((float)num).Frame(MatrixFrame.Identity).ActionSet(actionSet)
				.Scene(MapScene)
				.Monster(monster)
				.PrepareImmediately(prepareImmediately: false)
				.UseScaledWeapons(useScaledWeapons: true)
				.HasClippingPlane(hasClippingPlane: true);
			string randomMountKeyString = MountCreationKey.GetRandomMountKeyString(characterObject.Equipment[EquipmentIndex.ArmorItemEndSlot].Item, characterObject.GetMountKeySeed());
			AgentVisualsData agentVisualsData4 = agentVisualsData3.MountCreationKey(randomMountKeyString);
			MountAgentVisuals = AgentVisuals.Create(agentVisualsData4, "PartyIcon " + characterObject.Name?.ToString() + " mount", isRandomProgress: false, needBatchedVersionForWeaponMeshes: false, forceUseFaceCache: false);
			if (mountAction != ActionIndexCache.act_none)
			{
				float actionAnimationDuration2 = MBActionSet.GetActionAnimationDuration(actionSet, in mountAction);
				if ((double)actionAnimationDuration2 < 1.0)
				{
					MountAgentVisuals.GetEntity().Skeleton.SetAgentActionChannel(0, in mountAction, animationStartDuration);
				}
				else
				{
					MountAgentVisuals.GetEntity().Skeleton.SetAgentActionChannel(0, in mountAction, animationStartDuration / actionAnimationDuration2);
				}
			}
			MountAgentVisuals.GetEntity().SetContourColor(contourColor, alwaysVisible: false);
			MatrixFrame frame = StrategicEntity.GetFrame();
			frame.rotation.ApplyScaleLocal(agentVisualsData4.ScaleData);
			MountAgentVisuals.GetEntity().SetFrame(ref frame);
		}
		float speed = MathF.Min((float)(0.25 * ((MountAgentVisuals != null) ? 1.2999999523162842 : 1.0) * (double)_speed / 0.30000001192092896), 20f);
		if (MountAgentVisuals != null)
		{
			MountAgentVisuals.Tick(null, 0.0001f, IsEntityMovingVisually(), speed);
			MountAgentVisuals.GetEntity().Skeleton.ForceUpdateBoneFrames();
		}
		if (HumanAgentVisuals != null)
		{
			HumanAgentVisuals.GetEntity().SetContourColor(contourColor, alwaysVisible: false);
			MatrixFrame frame2 = StrategicEntity.GetFrame();
			frame2.rotation.ApplyScaleLocal(agentVisualsData.ScaleData);
			HumanAgentVisuals.GetEntity().SetFrame(ref frame2);
			HumanAgentVisuals.Tick(MountAgentVisuals, 0.0001f, IsEntityMovingVisually(), speed);
			HumanAgentVisuals.GetEntity().Skeleton.ForceUpdateBoneFrames();
		}
	}

	private bool IsEntityMovingVisually()
	{
		if (MapEntity.IsMobile && MapEntity.MapEvent != null)
		{
			_isEntityMovingCache = false;
		}
		else
		{
			if ((double)Campaign.Current.CampaignDt <= 0.0)
			{
				MobileParty mobileParty = MapEntity.MobileParty;
				if (mobileParty == null || !mobileParty.IsMainParty || !Campaign.Current.IsMainPartyWaiting)
				{
					goto IL_00b9;
				}
			}
			_isEntityMovingCache = false;
			MobileParty mobileParty2 = MapEntity.MobileParty;
			if (mobileParty2 != null && !mobileParty2.VisualPosition2DWithoutError.NearlyEquals(_lastFrameVisualPositionWithoutError))
			{
				_lastFrameVisualPositionWithoutError = MapEntity.MobileParty.VisualPosition2DWithoutError;
				_isEntityMovingCache = true;
			}
		}
		goto IL_00b9;
		IL_00b9:
		if (_isInTransitionProgressCached)
		{
			_isEntityMovingCache = true;
		}
		return _isEntityMovingCache;
	}

	public static MetaMesh GetBannerOfCharacter(Banner banner, string bannerMeshName)
	{
		MetaMesh copy = MetaMesh.GetCopy(bannerMeshName);
		for (int i = 0; i < copy.MeshCount; i++)
		{
			Mesh meshAtIndex = copy.GetMeshAtIndex(i);
			if (meshAtIndex.HasTag("dont_use_tableau"))
			{
				continue;
			}
			Material material = meshAtIndex.GetMaterial();
			Material tableauMaterial = null;
			Tuple<Material, Banner> key = new Tuple<Material, Banner>(material, banner);
			if (MapScreen.Instance.CharacterBannerMaterialCache.ContainsKey(key))
			{
				tableauMaterial = MapScreen.Instance.CharacterBannerMaterialCache[key];
			}
			else
			{
				tableauMaterial = material.CreateCopy();
				Action<Texture> setAction = (Texture tex) =>
				{
					tableauMaterial.SetTexture(Material.MBTextureType.DiffuseMap2, tex);
					uint num = (uint)tableauMaterial.GetShader().GetMaterialShaderFlagMask("use_tableau_blending");
					ulong shaderFlags = tableauMaterial.GetShaderFlags();
					tableauMaterial.SetShaderFlags(shaderFlags | num);
				};
				banner.GetTableauTextureLarge(BannerDebugInfo.CreateManual("MobilePartyVisual"), setAction);
				MapScreen.Instance.CharacterBannerMaterialCache[key] = tableauMaterial;
			}
			meshAtIndex.SetMaterial(tableauMaterial);
		}
		return copy;
	}

	public void AddTentEntityForParty(GameEntity strategicEntity, PartyBase party, ref bool clearBannerComponentCache)
	{
		GameEntity gameEntity = GameEntity.CreateEmpty(strategicEntity.Scene);
		gameEntity.AddMultiMesh(MetaMesh.GetCopy("map_icon_siege_camp_tent"));
		MatrixFrame frame = MatrixFrame.Identity;
		frame.rotation.ApplyScaleLocal(1.2f);
		gameEntity.SetFrame(ref frame);
		string text = null;
		if (party.LeaderHero?.ClanBanner != null)
		{
			text = party.LeaderHero.ClanBanner.BannerCode;
		}
		bool flag = party.MobileParty.Army != null && party.MobileParty.Army.LeaderParty == party.MobileParty;
		MatrixFrame identity = MatrixFrame.Identity;
		identity.origin.z += (flag ? 0.2f : 0.15f);
		identity.rotation.RotateAboutUp((float)Math.PI / 2f);
		float scaleAmount = MBMath.Map((float)((double)party.CalculateCurrentStrength() / 500.0 * (((party.MobileParty.Army != null) & flag) ? 1.0 : 0.800000011920929)), 0f, 1f, 0.15f, 0.5f);
		identity.rotation.ApplyScaleLocal(scaleAmount);
		if (!string.IsNullOrEmpty(text))
		{
			clearBannerComponentCache = false;
			string text2 = "campaign_flag";
			if (_cachedBannerComponent.Item1 == text + text2)
			{
				_cachedBannerComponent.Item2.GetFirstMetaMesh().Frame = identity;
				strategicEntity.AddComponent(_cachedBannerComponent.Item2);
			}
			else
			{
				MetaMesh bannerOfCharacter = GetBannerOfCharacter(new Banner(text), text2);
				bannerOfCharacter.Frame = identity;
				int componentCount = gameEntity.GetComponentCount(GameEntity.ComponentType.ClothSimulator);
				gameEntity.AddMultiMesh(bannerOfCharacter);
				if (gameEntity.GetComponentCount(GameEntity.ComponentType.ClothSimulator) > componentCount)
				{
					_cachedBannerComponent.Item1 = text + text2;
					_cachedBannerComponent.Item2 = gameEntity.GetComponentAtIndex(componentCount, GameEntity.ComponentType.ClothSimulator);
				}
			}
		}
		strategicEntity.AddChild(gameEntity);
		gameEntity.SetVisibilityExcludeParents(visible: true);
	}

	private void GetMeleeWeaponToWield(PartyBase party, out int wieldedItemIndex)
	{
		wieldedItemIndex = -1;
		CharacterObject visualPartyLeader = PartyBaseHelper.GetVisualPartyLeader(party);
		if (visualPartyLeader == null)
		{
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			if (visualPartyLeader.Equipment[i].Item != null && visualPartyLeader.Equipment[i].Item.PrimaryWeapon.IsMeleeWeapon)
			{
				wieldedItemIndex = i;
				break;
			}
		}
	}

	private static void GetPartyBattleAnimation(PartyBase party, int wieldedItemIndex, out ActionIndexCache leaderAction, out ActionIndexCache mountAction)
	{
		leaderAction = ActionIndexCache.act_none;
		mountAction = ActionIndexCache.act_none;
		if (party.MobileParty.Army == null || !party.MobileParty.Army.DoesLeaderPartyAndAttachedPartiesContain(party.MobileParty))
		{
			MapEvent mapEvent = party.MapEvent;
		}
		else
		{
			MapEvent mapEvent2 = party.MobileParty.Army.LeaderParty.MapEvent;
		}
		CharacterObject visualPartyLeader = PartyBaseHelper.GetVisualPartyLeader(party);
		if (party.MapEvent?.MapEventSettlement != null && visualPartyLeader != null && !visualPartyLeader.HasMount())
		{
			leaderAction = ActionIndexCache.act_map_raid;
			return;
		}
		if (wieldedItemIndex > -1)
		{
			ItemObject itemObject = visualPartyLeader?.Equipment[wieldedItemIndex].Item;
			if (itemObject != null)
			{
				WeaponComponent weaponComponent = visualPartyLeader.Equipment[wieldedItemIndex].Item.WeaponComponent;
				if (weaponComponent != null && weaponComponent.PrimaryWeapon.IsMeleeWeapon)
				{
					if (visualPartyLeader.HasMount())
					{
						if (visualPartyLeader.Equipment[10].Item.HorseComponent.Monster.MonsterUsage == "camel")
						{
							if (weaponComponent.GetItemType() == ItemObject.ItemTypeEnum.OneHandedWeapon || weaponComponent.GetItemType() == ItemObject.ItemTypeEnum.TwoHandedWeapon)
							{
								leaderAction = ActionIndexCache.act_map_rider_camel_attack_1h;
								mountAction = ActionIndexCache.act_map_mount_attack_1h;
							}
							else if (weaponComponent.GetItemType() == ItemObject.ItemTypeEnum.Polearm)
							{
								if (weaponComponent.PrimaryWeapon.SwingDamageType == DamageTypes.Invalid)
								{
									leaderAction = ActionIndexCache.act_map_rider_camel_attack_1h_spear;
									mountAction = ActionIndexCache.act_map_mount_attack_spear;
								}
								else if (weaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.TwoHandedPolearm)
								{
									leaderAction = ActionIndexCache.act_map_rider_camel_attack_1h_swing;
									mountAction = ActionIndexCache.act_map_mount_attack_swing;
								}
								else
								{
									leaderAction = ActionIndexCache.act_map_rider_camel_attack_2h_swing;
									mountAction = ActionIndexCache.act_map_mount_attack_swing;
								}
							}
						}
						else if (weaponComponent.GetItemType() == ItemObject.ItemTypeEnum.OneHandedWeapon || weaponComponent.GetItemType() == ItemObject.ItemTypeEnum.TwoHandedWeapon)
						{
							leaderAction = ActionIndexCache.act_map_rider_horse_attack_1h;
							mountAction = ActionIndexCache.act_map_mount_attack_1h;
						}
						else if (weaponComponent.GetItemType() == ItemObject.ItemTypeEnum.Polearm)
						{
							if (weaponComponent.PrimaryWeapon.SwingDamageType == DamageTypes.Invalid)
							{
								leaderAction = ActionIndexCache.act_map_rider_horse_attack_1h_spear;
								mountAction = ActionIndexCache.act_map_mount_attack_spear;
							}
							else if (weaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.TwoHandedPolearm)
							{
								leaderAction = ActionIndexCache.act_map_rider_horse_attack_1h_swing;
								mountAction = ActionIndexCache.act_map_mount_attack_swing;
							}
							else
							{
								leaderAction = ActionIndexCache.act_map_rider_horse_attack_2h_swing;
								mountAction = ActionIndexCache.act_map_mount_attack_swing;
							}
						}
					}
					else if (weaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.OneHandedAxe || weaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.Mace || weaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.OneHandedSword)
					{
						leaderAction = ActionIndexCache.act_map_attack_1h;
					}
					else if (weaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.TwoHandedAxe || weaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.TwoHandedMace || weaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.TwoHandedSword)
					{
						leaderAction = ActionIndexCache.act_map_attack_2h;
					}
					else if (weaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.OneHandedPolearm || weaponComponent.PrimaryWeapon.WeaponClass == WeaponClass.TwoHandedPolearm)
					{
						leaderAction = ActionIndexCache.act_map_attack_spear_1h_or_2h;
					}
				}
			}
		}
		if (leaderAction == ActionIndexCache.act_none)
		{
			if (visualPartyLeader.HasMount())
			{
				HorseComponent horseComponent = visualPartyLeader.Equipment[10].Item.HorseComponent;
				leaderAction = ((horseComponent.Monster.MonsterUsage == "camel") ? ActionIndexCache.act_map_rider_camel_attack_unarmed : ActionIndexCache.act_map_rider_horse_attack_unarmed);
				mountAction = ActionIndexCache.act_map_mount_attack_unarmed;
			}
			else
			{
				leaderAction = ActionIndexCache.act_map_attack_unarmed;
			}
		}
	}

	private void GetMountAndHarnessVisualIdsForPartyIcon(out string mountStringId, out string harnessStringId)
	{
		mountStringId = "";
		harnessStringId = "";
		if (MapEntity.IsMobile)
		{
			MapEntity.MobileParty.PartyComponent?.GetMountAndHarnessVisualIdsForPartyIcon(MapEntity, out mountStringId, out harnessStringId);
		}
	}

	private void InitializePartyCollider(PartyBase party)
	{
		if (StrategicEntity != null && party.IsMobile)
		{
			StrategicEntity.AddSphereAsBody(default, 0.5f, BodyFlags.Moveable | BodyFlags.OnlyCollideWithRaycast);
		}
	}

	private void ResetPartyIcon()
	{
		if (ShipVisuals != null)
		{
			ShipVisuals.Remove(0);
			ShipVisuals = null;
		}
		if (HumanAgentVisuals != null)
		{
			HumanAgentVisuals.Reset();
			HumanAgentVisuals = null;
		}
		if (MountAgentVisuals != null)
		{
			MountAgentVisuals.Reset();
			MountAgentVisuals = null;
		}
		if (CaravanMountAgentVisuals != null)
		{
			CaravanMountAgentVisuals.Reset();
			CaravanMountAgentVisuals = null;
		}
		if (StrategicEntity != null)
		{
			if ((StrategicEntity.EntityFlags & EntityFlags.Ignore) != 0)
			{
				StrategicEntity.RemoveFromPredisplayEntity();
			}
			StrategicEntity.ClearComponents();
		}
		_bearingRotation = MapEntity.MobileParty.Bearing.RotationInRadians;
		SCMobilePartyVisualManager.Current.UnRegisterFadingVisual(this);
	}

	private float GetTransitionProgress()
	{
		if (!IsMobileEntity || !MapEntity.MobileParty.IsTransitionInProgress || !(MapEntity.MobileParty.NavigationTransitionDuration != CampaignTime.Zero))
		{
			return 1f;
		}
		return MBMath.ClampFloat(MapEntity.MobileParty.NavigationTransitionStartTime.ElapsedHoursUntilNow / (float)MapEntity.MobileParty.NavigationTransitionDuration.ToHours, 0f, 1f);
	}

	private void OnTransitionStarted()
	{
		SCMobilePartyVisualManager.Current.RegisterFadingVisual(this);
		Vec2 vec = MapEntity.MobileParty.EndPositionForNavigationTransition.ToVec2();
		Vec2 vec2 = MapEntity.Position.ToVec2();
		_transitionStartRotation = (vec - vec2).RotationInRadians;
	}

	private void OnTransitionEnded()
	{
	}

	private float GetVisualRotation()
	{
		if (MapEntity.IsMobile && MapEntity.MapEvent != null && MapEntity.MapEvent.IsFieldBattle)
		{
			return GetMapEventVisualRotation();
		}
		if (!MapEntity.IsMobile || !MapEntity.MobileParty.IsTransitionInProgress)
		{
			return _bearingRotation;
		}
		return _transitionStartRotation;
	}

	private float GetMapEventVisualRotation()
	{
		if (MapEntity.MapEventSide.OtherSide.LeaderParty == null || !MapEntity.MapEventSide.OtherSide.LeaderParty.IsMobile || !MapEntity.MapEventSide.OtherSide.LeaderParty.IsMobile)
		{
			return _bearingRotation;
		}
		return (MapEntity.MapEventSide.OtherSide.LeaderParty.MobileParty.VisualPosition2DWithoutError - MapEntity.MobileParty.VisualPosition2DWithoutError).Normalized().RotationInRadians;
	}

	private void AddVisualToVisualsOfEntities()
	{
		if (!MapScreen.VisualsOfEntities.ContainsKey(StrategicEntity.Pointer))
		{
			MapScreen.VisualsOfEntities.Add(StrategicEntity.Pointer, this);
		}
	}

	private void RemoveVisualFromVisualsOfEntities()
	{
		MapScreen.VisualsOfEntities.Remove(StrategicEntity.Pointer);
		foreach (GameEntity child in StrategicEntity.GetChildren())
		{
			MapScreen.VisualsOfEntities.Remove(child.Pointer);
		}
	}

	private bool IsPartOfBesiegerCamp(PartyBase party)
	{
		if (party.MobileParty.BesiegedSettlement?.SiegeEvent != null)
		{
			return party.MobileParty.BesiegedSettlement.SiegeEvent.BesiegerCamp.HasInvolvedPartyForEventType(party);
		}
		return false;
	}
}
