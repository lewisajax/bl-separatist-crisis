using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using Helpers;
using SandBox;
using SandBox.View.Map;
using SandBox.View.Map.Visuals;
using SandBox.ViewModelCollection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Map;

public class SCSettlementVisual : SettlementVisual
{
	protected static MethodInfo FrameAndVisualOfEnginesGetter = AccessTools.PropertyGetter(typeof(MapScreen), "FrameAndVisualOfEngines");

	private GameEntity[] _attackerRangedEngineSpawnEntities;

	private GameEntity[] _attackerBatteringRamSpawnEntities;

	private GameEntity[] _defenderBreachableWallEntitiesCacheForCurrentLevel;

	private GameEntity[] _attackerSiegeTowerSpawnEntities;

	private GameEntity[] _defenderRangedEngineSpawnEntitiesForAllLevels;

	private GameEntity[] _defenderRangedEngineSpawnEntitiesCacheForCurrentLevel;

	private GameEntity[] _defenderBreachableWallEntitiesForAllLevels;

	private readonly List<(GameEntity, BattleSideEnum, int, MatrixFrame, GameEntity)> _siegeRangedMachineEntities;

	private readonly List<(GameEntity, BattleSideEnum, int, MatrixFrame, GameEntity)> _siegeMeleeMachineEntities;

	private readonly List<(GameEntity, BattleSideEnum, int)> _siegeMissileEntities;

	private Dictionary<int, List<GameEntity>> _gateBannerEntitiesWithLevels;

	private uint _currentLevelMask;

	private MatrixFrame _hoveredSiegeEntityFrame = MatrixFrame.Identity;

	private GameEntity.UpgradeLevelMask _currentSettlementUpgradeLevelMask;

	private Scene _mapScene;

	protected GameEntity[] AttackerRangedEngineSpawnEntities => _attackerRangedEngineSpawnEntities;

	protected GameEntity[] AttackerBatteringRamSpawnEntities => _attackerBatteringRamSpawnEntities;

	protected GameEntity[] DefenderBreachableWallEntitiesCacheForCurrentLevel => _defenderBreachableWallEntitiesCacheForCurrentLevel;

	protected GameEntity[] AttackerSiegeTowerSpawnEntities => _attackerSiegeTowerSpawnEntities;

	protected GameEntity[] DefenderRangedEngineSpawnEntitiesForAllLevels => _defenderRangedEngineSpawnEntitiesForAllLevels;

	protected GameEntity[] DefenderRangedEngineSpawnEntitiesCacheForCurrentLevel => _defenderRangedEngineSpawnEntitiesCacheForCurrentLevel;

	protected GameEntity[] DefenderBreachableWallEntitiesForAllLevels => _defenderBreachableWallEntitiesForAllLevels;

	public List<(GameEntity, BattleSideEnum, int, MatrixFrame, GameEntity)> SiegeRangedMachineEntities => _siegeRangedMachineEntities;

	public List<(GameEntity, BattleSideEnum, int, MatrixFrame, GameEntity)> SiegeMeleeMachineEntities => _siegeMeleeMachineEntities;

	public List<(GameEntity, BattleSideEnum, int)> SiegeMissileMachineEntities => _siegeMissileEntities;

	public Dictionary<int, List<GameEntity>> GateBannerEntitiesWithLevels => _gateBannerEntitiesWithLevels;

	public uint CurrentLevelMask
	{
		get
		{
			return _currentLevelMask;
		}
		protected set
		{
			_currentLevelMask = value;
		}
	}

	public GameEntity.UpgradeLevelMask CurrentSettlementUpgradeLevelMask
	{
		get
		{
			return _currentSettlementUpgradeLevelMask;
		}
		protected set
		{
			_currentSettlementUpgradeLevelMask = value;
		}
	}

	protected List<GameEntity> TownPhysicalEntities { get; set; }

	protected Scene MapScene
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

	public GameEntity SCStrategicEntity { get; protected set; }

	public SCSettlementVisual(PartyBase entity)
		: base(entity)
	{
		_siegeRangedMachineEntities = new List<(GameEntity, BattleSideEnum, int, MatrixFrame, GameEntity)>();
		_siegeMeleeMachineEntities = new List<(GameEntity, BattleSideEnum, int, MatrixFrame, GameEntity)>();
		_siegeMissileEntities = new List<(GameEntity, BattleSideEnum, int)>();
	}

	public override void ReleaseResources()
	{
		RemoveSiege();
		ResetPartyIcon();
	}

	public virtual void Tick(float dt, ref int dirtyPartiesCount, ref SCSettlementVisual[] dirtyPartiesList)
	{
		if (SCStrategicEntity == null)
		{
			return;
		}
		if (MapEntity.IsVisualDirty)
		{
			int num = Interlocked.Increment(ref dirtyPartiesCount);
			dirtyPartiesList[num] = this;
		}
		else
		{
			double toHours = CampaignTime.Now.ToHours;
			foreach (var siegeMissileEntity in _siegeMissileEntities)
			{
				GameEntity item = siegeMissileEntity.Item1;
				ISiegeEventSide siegeEventSide = MapEntity.Settlement.SiegeEvent.GetSiegeEventSide(siegeMissileEntity.Item2);
				int item2 = siegeMissileEntity.Item3;
				bool flag = false;
				if (siegeEventSide.SiegeEngineMissiles.Count > item2)
				{
					SiegeEvent.SiegeEngineMissile siegeEngineMissile = siegeEventSide.SiegeEngineMissiles[item2];
					if (siegeEngineMissile.TargetType == SiegeBombardTargets.Wall && _defenderBreachableWallEntitiesCacheForCurrentLevel.Length == 0)
					{
						item.SetVisibilityExcludeParents(flag);
						continue;
					}
					double toHours2 = siegeEngineMissile.CollisionTime.ToHours;
					CalculateDataAndDurationsForSiegeMachine(siegeEngineMissile.ShooterSlotIndex, siegeEngineMissile.ShooterSiegeEngineType, siegeEventSide.BattleSide, siegeEngineMissile.TargetType, siegeEngineMissile.TargetSlotIndex, out var bombardmentData);
					float num2 = bombardmentData.MissileSpeed * MathF.Cos(bombardmentData.LaunchAngle);
					if (toHours > toHours2 - (double)bombardmentData.TotalDuration)
					{
						bool flag2 = toHours - (double)dt > toHours2 - (double)bombardmentData.FlightDuration && toHours - (double)dt < toHours2;
						bool flag3 = toHours > toHours2 - (double)bombardmentData.FlightDuration && toHours < toHours2;
						if (flag3)
						{
							flag = true;
							float num3 = (float)(toHours - (toHours2 - (double)bombardmentData.FlightDuration));
							float num4 = bombardmentData.MissileSpeed * MathF.Sin(bombardmentData.LaunchAngle);
							Vec2 vec = new Vec2(num2 * num3, num4 * num3 - bombardmentData.Gravity * 0.5f * num3 * num3);
							Vec3 o = bombardmentData.LaunchGlobalPosition + bombardmentData.TargetAlignedShooterGlobalFrame.rotation.f.NormalizedCopy() * vec.x + bombardmentData.TargetAlignedShooterGlobalFrame.rotation.u.NormalizedCopy() * vec.y;
							float num5 = num3 + 0.1f;
							Vec2 vec2 = new Vec2(num2 * num5, num4 * num5 - bombardmentData.Gravity * 0.5f * num5 * num5);
							Vec3 vec3 = bombardmentData.LaunchGlobalPosition + bombardmentData.TargetAlignedShooterGlobalFrame.rotation.f.NormalizedCopy() * vec2.x + bombardmentData.TargetAlignedShooterGlobalFrame.rotation.u.NormalizedCopy() * vec2.y;
							Mat3 rot = item.GetGlobalFrame().rotation;
							rot.f = vec3 - o;
							rot.Orthonormalize();
							rot.ApplyScaleLocal(MapScreen.PrefabEntityCache.GetScaleForSiegeEngine(siegeEngineMissile.ShooterSiegeEngineType, siegeEventSide.BattleSide));
							item.SetGlobalFrame(new MatrixFrame(in rot, in o));
						}
						item.WeakEntity.GetChild(0).SetVisibilityExcludeParents(flag3);
						int soundCodeId = -1;
						if (!flag2 & flag3)
						{
							if (siegeEngineMissile.ShooterSiegeEngineType != DefaultSiegeEngineTypes.Ballista && siegeEngineMissile.ShooterSiegeEngineType != DefaultSiegeEngineTypes.FireBallista)
							{
								soundCodeId = ((siegeEngineMissile.ShooterSiegeEngineType != DefaultSiegeEngineTypes.Catapult && siegeEngineMissile.ShooterSiegeEngineType != DefaultSiegeEngineTypes.FireCatapult && siegeEngineMissile.ShooterSiegeEngineType != DefaultSiegeEngineTypes.Onager && siegeEngineMissile.ShooterSiegeEngineType != DefaultSiegeEngineTypes.FireOnager) ? MiscSoundContainer.SoundCodeAmbientNodeSiegeTrebuchetFire : MiscSoundContainer.SoundCodeAmbientNodeSiegeMangonelFire);
							}
							else
							{
								soundCodeId = MiscSoundContainer.SoundCodeAmbientNodeSiegeBallistaFire;
							}
						}
						else if (flag2 && !flag3)
						{
							SCStrategicEntity.Scene.CreateBurstParticle(ParticleSystemManager.GetRuntimeIdByName((siegeEngineMissile.TargetType == SiegeBombardTargets.RangedEngines) ? "psys_game_ballista_destruction" : "psys_campaign_boulder_stone_coll"), item.GetGlobalFrame());
							soundCodeId = ((siegeEngineMissile.ShooterSiegeEngineType == DefaultSiegeEngineTypes.Ballista || siegeEngineMissile.ShooterSiegeEngineType == DefaultSiegeEngineTypes.FireBallista) ? MiscSoundContainer.SoundCodeAmbientNodeSiegeBallistaHit : MiscSoundContainer.SoundCodeAmbientNodeSiegeBoulderHit);
						}
						MBSoundEvent.PlaySound(soundCodeId, item.GlobalPosition);
						if (toHours >= toHours2 - (double)(bombardmentData.TotalDuration - bombardmentData.RotationDuration - bombardmentData.ReloadDuration))
						{
							if (toHours < toHours2 - (double)(bombardmentData.TotalDuration - bombardmentData.RotationDuration - bombardmentData.ReloadDuration - bombardmentData.AimingDuration))
							{
								if (siegeEventSide.SiegeEngines.DeployedRangedSiegeEngines[siegeEngineMissile.ShooterSlotIndex] != null && siegeEventSide.SiegeEngines.DeployedRangedSiegeEngines[siegeEngineMissile.ShooterSlotIndex].SiegeEngine == siegeEngineMissile.ShooterSiegeEngineType)
								{
									foreach (var siegeRangedMachineEntity in _siegeRangedMachineEntities)
									{
										if (!flag && siegeRangedMachineEntity.Item2 == siegeEventSide.BattleSide && siegeRangedMachineEntity.Item3 == siegeEngineMissile.ShooterSlotIndex)
										{
											GameEntity item3 = siegeRangedMachineEntity.Item5;
											if (item3 != null)
											{
												flag = true;
												GameEntity gameEntity = item;
												gameEntity.SetGlobalFrame(item3.GetGlobalFrame().TransformToParent(MBSkeletonExtensions.GetBoneEntitialFrame(item3.Skeleton, Campaign.Current.Models.SiegeEventModel.GetSiegeEngineMapProjectileBoneIndex(siegeEngineMissile.ShooterSiegeEngineType, siegeEventSide.BattleSide))));
											}
										}
									}
								}
							}
							else if (toHours < toHours2 - (double)(bombardmentData.TotalDuration - bombardmentData.RotationDuration - bombardmentData.ReloadDuration - bombardmentData.AimingDuration - bombardmentData.FireDuration) && !flag3 && siegeEventSide.SiegeEngines.DeployedRangedSiegeEngines[siegeEngineMissile.ShooterSlotIndex] != null && siegeEventSide.SiegeEngines.DeployedRangedSiegeEngines[siegeEngineMissile.ShooterSlotIndex].SiegeEngine == siegeEngineMissile.ShooterSiegeEngineType)
							{
								foreach (var siegeRangedMachineEntity2 in _siegeRangedMachineEntities)
								{
									if (!flag && siegeRangedMachineEntity2.Item2 == siegeEventSide.BattleSide && siegeRangedMachineEntity2.Item3 == siegeEngineMissile.ShooterSlotIndex)
									{
										GameEntity item4 = siegeRangedMachineEntity2.Item5;
										if (item4 != null)
										{
											flag = true;
											GameEntity gameEntity2 = item;
											gameEntity2.SetGlobalFrame(item4.GetGlobalFrame().TransformToParent(MBSkeletonExtensions.GetBoneEntitialFrame(item4.Skeleton, Campaign.Current.Models.SiegeEventModel.GetSiegeEngineMapProjectileBoneIndex(siegeEngineMissile.ShooterSiegeEngineType, siegeEventSide.BattleSide))));
										}
									}
								}
							}
						}
					}
				}
				item.SetVisibilityExcludeParents(flag);
			}
			foreach (var siegeRangedMachineEntity3 in _siegeRangedMachineEntities)
			{
				GameEntity item5 = siegeRangedMachineEntity3.Item1;
				BattleSideEnum item6 = siegeRangedMachineEntity3.Item2;
				int item7 = siegeRangedMachineEntity3.Item3;
				GameEntity item8 = siegeRangedMachineEntity3.Item5;
				SiegeEngineType siegeEngine = MapEntity.Settlement.SiegeEvent.GetSiegeEventSide(item6).SiegeEngines.DeployedRangedSiegeEngines[item7].SiegeEngine;
				if (!(item8 != null))
				{
					continue;
				}
				Skeleton skeleton = item8.Skeleton;
				string siegeEngineMapFireAnimationName = Campaign.Current.Models.SiegeEventModel.GetSiegeEngineMapFireAnimationName(siegeEngine, item6);
				string siegeEngineMapReloadAnimationName = Campaign.Current.Models.SiegeEventModel.GetSiegeEngineMapReloadAnimationName(siegeEngine, item6);
				SiegeEvent.RangedSiegeEngine rangedSiegeEngine = MapEntity.Settlement.SiegeEvent.GetSiegeEventSide(item6).SiegeEngines.DeployedRangedSiegeEngines[item7].RangedSiegeEngine;
				if (rangedSiegeEngine.CurrentTargetType == SiegeBombardTargets.Wall && _defenderBreachableWallEntitiesCacheForCurrentLevel.Length == 0)
				{
					continue;
				}
				CalculateDataAndDurationsForSiegeMachine(item7, siegeEngine, item6, rangedSiegeEngine.CurrentTargetType, rangedSiegeEngine.CurrentTargetIndex, out var bombardmentData2);
				MatrixFrame frame = bombardmentData2.ShooterGlobalFrame;
				if (rangedSiegeEngine.PreviousTargetIndex >= 0)
				{
					Vec3 vec4;
					if (rangedSiegeEngine.PreviousDamagedTargetType == SiegeBombardTargets.Wall)
					{
						if (_defenderBreachableWallEntitiesCacheForCurrentLevel.Length == 0)
						{
							continue;
						}
						vec4 = _defenderBreachableWallEntitiesCacheForCurrentLevel[rangedSiegeEngine.PreviousTargetIndex].GlobalPosition;
					}
					else
					{
						vec4 = ((item6 == BattleSideEnum.Attacker) ? _defenderRangedEngineSpawnEntitiesCacheForCurrentLevel[rangedSiegeEngine.PreviousTargetIndex].GetGlobalFrame().origin : _attackerRangedEngineSpawnEntities[rangedSiegeEngine.PreviousTargetIndex].GetGlobalFrame().origin);
					}
					Vec3 vec5 = vec4 - frame.origin;
					frame.rotation.f.AsVec2 = vec5.AsVec2;
					frame.rotation.f.NormalizeWithoutChangingZ();
					frame.rotation.Orthonormalize();
				}
				skeleton.TickAnimations(dt, MatrixFrame.Identity, tickAnimsForChildren: false);
				double toHours3 = rangedSiegeEngine.NextProjectileCollisionTime.ToHours;
				if (!(toHours > toHours3 - (double)bombardmentData2.TotalDuration))
				{
					continue;
				}
				if (toHours < toHours3 - (double)(bombardmentData2.TotalDuration - bombardmentData2.RotationDuration))
				{
					float rotationInRadians = (bombardmentData2.TargetPosition - frame.origin).AsVec2.RotationInRadians;
					float rotationInRadians2 = frame.rotation.f.AsVec2.RotationInRadians;
					float f = rotationInRadians - rotationInRadians2;
					float num6 = MathF.Abs(f);
					float num7 = (float)(toHours3 - (double)(bombardmentData2.TotalDuration - bombardmentData2.RotationDuration) - toHours);
					if (num6 > num7 * 2f)
					{
						frame.rotation.f.AsVec2 = Vec2.FromRotation(rotationInRadians2 + (float)MathF.Sign(f) * (num6 - num7 * 2f));
						frame.rotation.f.NormalizeWithoutChangingZ();
						frame.rotation.Orthonormalize();
						item5.SetGlobalFrame(in frame);
					}
				}
				else if (toHours < toHours3 - (double)(bombardmentData2.TotalDuration - bombardmentData2.RotationDuration - bombardmentData2.ReloadDuration))
				{
					item5.SetGlobalFrame(in bombardmentData2.TargetAlignedShooterGlobalFrame);
					skeleton.SetAnimationAtChannel(siegeEngineMapReloadAnimationName, 0, 1f, 0f, (float)((toHours - (toHours3 - (double)(bombardmentData2.TotalDuration - bombardmentData2.RotationDuration))) / (double)bombardmentData2.ReloadDuration));
				}
				else if (toHours < toHours3 - (double)(bombardmentData2.TotalDuration - bombardmentData2.RotationDuration - bombardmentData2.ReloadDuration - bombardmentData2.AimingDuration))
				{
					item5.SetGlobalFrame(in bombardmentData2.TargetAlignedShooterGlobalFrame);
					skeleton.SetAnimationAtChannel(siegeEngineMapReloadAnimationName, 0, 1f, 0f, 1f);
				}
				else if (toHours < toHours3 - (double)(bombardmentData2.TotalDuration - bombardmentData2.RotationDuration - bombardmentData2.ReloadDuration - bombardmentData2.AimingDuration - bombardmentData2.FireDuration))
				{
					item5.SetGlobalFrame(in bombardmentData2.TargetAlignedShooterGlobalFrame);
					skeleton.SetAnimationAtChannel(siegeEngineMapFireAnimationName, 0, 1f, 0f, (float)((toHours - (toHours3 - (double)(bombardmentData2.TotalDuration - bombardmentData2.RotationDuration - bombardmentData2.ReloadDuration - bombardmentData2.AimingDuration))) / (double)bombardmentData2.FireDuration));
				}
				else
				{
					item5.SetGlobalFrame(in bombardmentData2.TargetAlignedShooterGlobalFrame);
					skeleton.SetAnimationAtChannel(siegeEngineMapFireAnimationName, 0, 1f, 0f, 1f);
				}
			}
		}
		if (MapEntity.LevelMaskIsDirty)
		{
			RefreshLevelMask();
		}
	}

	public virtual void OnStartup()
	{
		bool flag = false;
		GameEntity campaignEntityWithName = MapScene.GetCampaignEntityWithName(MapEntity.Id);
		SCStrategicEntity = campaignEntityWithName;
		if (SCStrategicEntity == null)
		{
			IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
			string stringId = MapEntity.Settlement.StringId;
			mapSceneWrapper.AddNewEntityToMapScene(stringId, MapEntity.Settlement.Position);
			GameEntity campaignEntityWithName2 = MapScene.GetCampaignEntityWithName(MapEntity.Id);
			SCStrategicEntity = campaignEntityWithName2;
		}
		bool flag2 = false;
		if (MapEntity.Settlement.IsFortification)
		{
			List<GameEntity> children = new List<GameEntity>();
			SCStrategicEntity.GetChildrenRecursive(ref children);
			PopulateSiegeEngineFrameListsFromChildren(children);
			UpdateDefenderSiegeEntitiesCache();
			TownPhysicalEntities = children.FindAll((GameEntity x) => x.HasTag("bo_town"));
			List<GameEntity> list = new List<GameEntity>();
			Dictionary<int, List<GameEntity>> dictionary = new Dictionary<int, List<GameEntity>>
			{
				{
					1,
					new List<GameEntity>()
				},
				{
					2,
					new List<GameEntity>()
				},
				{
					3,
					new List<GameEntity>()
				}
			};
			foreach (GameEntity item in children)
			{
				if (item.HasTag("main_map_city_gate"))
				{
					NavigationHelper.IsPositionValidForNavigationType(new CampaignVec2(item.GetGlobalFrame().origin.AsVec2, isOnLand: true), MobileParty.NavigationType.Default);
					flag2 = true;
					list.Add(item);
				}
				if (item.HasTag("map_settlement_circle"))
				{
					CircleLocalFrame = item.GetGlobalFrame();
					flag = true;
					item.SetVisibilityExcludeParents(visible: false);
					list.Add(item);
				}
				if (item.HasTag("map_banner_placeholder"))
				{
					int upgradeLevelOfEntity = item.Parent.GetUpgradeLevelOfEntity();
					if (upgradeLevelOfEntity == 0)
					{
						dictionary[1].Add(item);
						dictionary[2].Add(item);
						dictionary[3].Add(item);
					}
					else
					{
						dictionary[upgradeLevelOfEntity].Add(item);
					}
					list.Add(item);
				}
			}
			_gateBannerEntitiesWithLevels = dictionary;
			if (MapEntity.Settlement.IsFortification)
			{
				Campaign.Current.MapSceneWrapper.GetSiegeCampFrames(MapEntity.Settlement, out var siegeCamp1GlobalFrames, out var siegeCamp2GlobalFrames);
				MapEntity.Settlement.Town.BesiegerCampPositions1 = siegeCamp1GlobalFrames.ToArray();
				MapEntity.Settlement.Town.BesiegerCampPositions2 = siegeCamp2GlobalFrames.ToArray();
			}
			foreach (GameEntity item2 in list)
			{
				item2.Remove(112);
			}
			if (!flag2 && !MapEntity.Settlement.IsTown)
			{
				bool isCastle = MapEntity.Settlement.IsCastle;
			}
			bool flag3 = false;
			if (MapEntity.IsSettlement)
			{
				foreach (GameEntity child in SCStrategicEntity.GetChildren())
				{
					if (child.HasTag("main_map_city_port"))
					{
						NavigationHelper.IsPositionValidForNavigationType(new CampaignVec2(child.GetGlobalFrame().origin.AsVec2, isOnLand: false), MobileParty.NavigationType.Naval);
						flag3 = true;
					}
				}
				if ((flag3 || !MapEntity.Settlement.HasPort) & flag3)
				{
					bool hasPort = MapEntity.Settlement.HasPort;
				}
			}
		}
		if (!flag)
		{
			CircleLocalFrame = MatrixFrame.Identity;
			MatrixFrame circleLocalFrame = CircleLocalFrame;
			Mat3 rotation = circleLocalFrame.rotation;
			if (MapEntity.Settlement.IsVillage)
			{
				rotation.ApplyScaleLocal(1.925f);
			}
			else if (MapEntity.Settlement.IsTown)
			{
				rotation.ApplyScaleLocal(5.75f);
			}
			else if (MapEntity.Settlement.IsCastle)
			{
				rotation.ApplyScaleLocal(2.75f);
			}
			else
			{
				rotation.ApplyScaleLocal(1.75f);
			}
			circleLocalFrame.rotation = rotation;
			CircleLocalFrame = circleLocalFrame;
		}
		SCStrategicEntity.SetVisibilityExcludeParents(MapEntity.IsVisible);
		SCStrategicEntity.SetReadyToRender(ready: true);
		SCStrategicEntity.SetEntityEnvMapVisibility(value: false);
		List<GameEntity> children2 = new List<GameEntity>();
		SCStrategicEntity.GetChildrenRecursive(ref children2);
		Dictionary<UIntPtr, MapEntityVisual> visualsOfEntities = MapScreen.VisualsOfEntities;
		Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>> dictionary2 = (Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>>)FrameAndVisualOfEnginesGetter.Invoke(this, new object[0]);
		if (!visualsOfEntities.ContainsKey(SCStrategicEntity.Pointer))
		{
			visualsOfEntities.Add(SCStrategicEntity.Pointer, this);
		}
		foreach (GameEntity item3 in children2)
		{
			if (!visualsOfEntities.ContainsKey(item3.Pointer) && !dictionary2.ContainsKey(item3.Pointer))
			{
				visualsOfEntities.Add(item3.Pointer, this);
			}
		}
		SCStrategicEntity.SetAsPredisplayEntity();
	}

	protected void OnPartyRemoved()
	{
		if (!(SCStrategicEntity != null))
		{
			return;
		}
		MapScreen.VisualsOfEntities.Remove(SCStrategicEntity.Pointer);
		foreach (GameEntity child in SCStrategicEntity.GetChildren())
		{
			MapScreen.VisualsOfEntities.Remove(child.Pointer);
		}
		ReleaseResources();
		SCStrategicEntity.Remove(111);
	}

	protected void ResetPartyIcon()
	{
		if (SCStrategicEntity != null)
		{
			_ = SCStrategicEntity.EntityFlags;
			SCStrategicEntity.RemoveFromPredisplayEntity();
			SCStrategicEntity.ClearComponents();
		}
	}

	public void ValidateIsDirty()
	{
		RefreshPartyIcon();
		if (MapEntity.IsVisible)
		{
			SCStrategicEntity.SetVisibilityExcludeParents(visible: true);
			SCStrategicEntity.SetAlpha(1f);
			SCStrategicEntity.EntityFlags &= ~EntityFlags.DoNotTick;
		}
		else
		{
			SCStrategicEntity.SetAlpha(0f);
			SCStrategicEntity.SetVisibilityExcludeParents(visible: false);
			SCStrategicEntity.EntityFlags |= EntityFlags.DoNotTick;
		}
	}

	public Dictionary<int, List<GameEntity>> GetGateBannerEntitiesWithLevels()
	{
		return _gateBannerEntitiesWithLevels;
	}

	public Vec3 SCGetBannerPositionForParty(MobileParty mobileParty)
	{
		if (mobileParty.CurrentSettlement == MapEntity.Settlement && MapEntity.Settlement.IsFortification && _gateBannerEntitiesWithLevels != null && !_gateBannerEntitiesWithLevels.IsEmpty())
		{
			int wallLevel = MapEntity.Settlement.Town.GetWallLevel();
			int count = _gateBannerEntitiesWithLevels[wallLevel].Count;
			if (_gateBannerEntitiesWithLevels[wallLevel].Count > 0)
			{
				int num = 0;
				foreach (MobileParty party in MapEntity.Settlement.Parties)
				{
					if (party == mobileParty)
					{
						break;
					}
					if (party.LeaderHero?.ClanBanner != null)
					{
						num++;
					}
				}
				GameEntity gameEntity = _gateBannerEntitiesWithLevels[wallLevel][num % count];
				GameEntity child = gameEntity.GetChild(0);
				MatrixFrame matrixFrame = ((child != null) ? child.GetGlobalFrame() : gameEntity.GetGlobalFrame());
				num /= count;
				int num2 = Enumerable.Count(MapEntity.Settlement.Parties, (MobileParty p) => p.LeaderHero?.ClanBanner != null);
				float num3 = 0.75f / (float)MathF.Max(1, num2 / (count * 2));
				int num4 = ((num % 2 != 0) ? 1 : (-1));
				Vec3 vec = matrixFrame.rotation.f / 2f * num4;
				if (vec.Length < matrixFrame.rotation.s.Length)
				{
					vec = matrixFrame.rotation.s / 2f * num4;
				}
				return matrixFrame.origin + vec * ((num + 1) / 2) * (num % 2 * 2 - 1) * num3 * num4;
			}
			Debug.FailedAssert($"{MapEntity.Settlement.Name} - has no Banner Entities at level {wallLevel}.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.View\\Map\\Visuals\\SettlementVisual.cs", "GetBannerPositionForParty", 306);
		}
		return Vec3.Invalid;
	}

	public void OnMapHoverSiegeEngineEnd()
	{
		_hoveredSiegeEntityFrame = MatrixFrame.Identity;
		MBInformationManager.HideInformations();
	}

	public void OnMapHoverSiegeEngine(MatrixFrame engineFrame)
	{
		if (PlayerSiege.PlayerSiegeEvent == null)
		{
			return;
		}
		for (int i = 0; i < _attackerRangedEngineSpawnEntities.Length; i++)
		{
			MatrixFrame m = _attackerRangedEngineSpawnEntities[i].GetGlobalFrame();
			if (m.NearlyEquals(engineFrame))
			{
				if (_hoveredSiegeEntityFrame != m)
				{
					SiegeEvent.SiegeEngineConstructionProgress engineInProgress = PlayerSiege.PlayerSiegeEvent.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedRangedSiegeEngines[i];
					InformationManager.ShowTooltip(typeof(List<TooltipProperty>), SandBoxUIHelper.GetSiegeEngineInProgressTooltip(engineInProgress));
				}
				return;
			}
		}
		for (int j = 0; j < _defenderRangedEngineSpawnEntitiesCacheForCurrentLevel.Length; j++)
		{
			MatrixFrame m2 = _defenderRangedEngineSpawnEntitiesCacheForCurrentLevel[j].GetGlobalFrame();
			if (m2.NearlyEquals(engineFrame))
			{
				if (_hoveredSiegeEntityFrame != m2)
				{
					SiegeEvent.SiegeEngineConstructionProgress engineInProgress2 = PlayerSiege.PlayerSiegeEvent.GetSiegeEventSide(BattleSideEnum.Defender).SiegeEngines.DeployedRangedSiegeEngines[j];
					InformationManager.ShowTooltip(typeof(List<TooltipProperty>), SandBoxUIHelper.GetSiegeEngineInProgressTooltip(engineInProgress2));
				}
				return;
			}
		}
		for (int k = 0; k < _defenderBreachableWallEntitiesCacheForCurrentLevel.Length; k++)
		{
			MatrixFrame m3 = _defenderBreachableWallEntitiesCacheForCurrentLevel[k].GetGlobalFrame();
			if (m3.NearlyEquals(engineFrame))
			{
				if (_hoveredSiegeEntityFrame != m3 && MapEntity.IsSettlement)
				{
					InformationManager.ShowTooltip(typeof(List<TooltipProperty>), SandBoxUIHelper.GetWallSectionTooltip(MapEntity.Settlement, k));
				}
				return;
			}
		}
		_hoveredSiegeEntityFrame = MatrixFrame.Identity;
	}

	protected void RefreshPartyIcon()
	{
		if (!MapEntity.IsVisualDirty)
		{
			return;
		}
		MapEntity.OnVisualsUpdated();
		RemoveSiege();
		SCStrategicEntity.RemoveAllParticleSystems();
		SCStrategicEntity.EntityFlags |= EntityFlags.DoNotTick;
		if (MapEntity.Settlement.IsFortification)
		{
			UpdateDefenderSiegeEntitiesCache();
		}
		AddSiegeIconComponents(MapEntity);
		SetSettlementLevelVisibility();
		RefreshWallState();
		RefreshTownPhysicalEntitiesState(MapEntity);
		RefreshSiegePreparations(MapEntity);
		bool flag = false;
		if (MapEntity.Settlement.IsVillage)
		{
			MapEvent mapEvent = MapEntity.MapEvent;
			if (mapEvent != null && mapEvent.IsRaid)
			{
				SCStrategicEntity.EntityFlags &= ~EntityFlags.DoNotTick;
				SCStrategicEntity.AddParticleSystemComponent("psys_fire_smoke_env_point");
				if ((SCStrategicEntity.EntityFlags & EntityFlags.Ignore) != 0)
				{
					SCStrategicEntity.RemoveFromPredisplayEntity();
				}
				flag = true;
			}
			else if (MapEntity.Settlement.IsRaided)
			{
				SCStrategicEntity.EntityFlags &= ~EntityFlags.DoNotTick;
				SCStrategicEntity.AddParticleSystemComponent("map_icon_village_plunder_fx");
				if ((SCStrategicEntity.EntityFlags & EntityFlags.Ignore) != 0)
				{
					SCStrategicEntity.RemoveFromPredisplayEntity();
				}
				flag = true;
			}
		}
		if (!flag && (SCStrategicEntity.EntityFlags & EntityFlags.Ignore) == 0)
		{
			SCStrategicEntity.SetAsPredisplayEntity();
		}
		SCStrategicEntity.CheckResources(addToQueue: true, checkFaceResources: false);
	}

	protected void RemoveSiege()
	{
		foreach (var siegeRangedMachineEntity in _siegeRangedMachineEntities)
		{
			SCStrategicEntity.RemoveChild(siegeRangedMachineEntity.Item1, keepPhysics: false, keepScenePointer: false, callScriptCallbacks: true, 36);
		}
		foreach (var siegeMissileEntity in _siegeMissileEntities)
		{
			SCStrategicEntity.RemoveChild(siegeMissileEntity.Item1, keepPhysics: false, keepScenePointer: false, callScriptCallbacks: true, 37);
		}
		foreach (var siegeMeleeMachineEntity in _siegeMeleeMachineEntities)
		{
			SCStrategicEntity.RemoveChild(siegeMeleeMachineEntity.Item1, keepPhysics: false, keepScenePointer: false, callScriptCallbacks: true, 38);
		}
		_siegeRangedMachineEntities.Clear();
		_siegeMeleeMachineEntities.Clear();
		_siegeMissileEntities.Clear();
	}

	private void AddSiegeIconComponents(PartyBase party)
	{
		if (!party.Settlement.IsUnderSiege)
		{
			return;
		}
		int wallLevel = -1;
		if (party.Settlement.SiegeEvent.BesiegedSettlement.IsTown || party.Settlement.SiegeEvent.BesiegedSettlement.IsCastle)
		{
			wallLevel = party.Settlement.SiegeEvent.BesiegedSettlement.Town.GetWallLevel();
		}
		SiegeEvent.SiegeEngineConstructionProgress[] deployedRangedSiegeEngines = party.Settlement.SiegeEvent.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedRangedSiegeEngines;
		for (int i = 0; i < deployedRangedSiegeEngines.Length; i++)
		{
			SiegeEvent.SiegeEngineConstructionProgress siegeEngineConstructionProgress = deployedRangedSiegeEngines[i];
			if (siegeEngineConstructionProgress != null && siegeEngineConstructionProgress.IsActive && i < _attackerRangedEngineSpawnEntities.Length)
			{
				MatrixFrame globalFrame = _attackerRangedEngineSpawnEntities[i].GetGlobalFrame();
				globalFrame.rotation.MakeUnit();
				AddSiegeMachine(deployedRangedSiegeEngines[i].SiegeEngine, globalFrame, BattleSideEnum.Attacker, wallLevel, i);
			}
		}
		SiegeEvent.SiegeEngineConstructionProgress[] deployedMeleeSiegeEngines = party.Settlement.SiegeEvent.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedMeleeSiegeEngines;
		for (int j = 0; j < deployedMeleeSiegeEngines.Length; j++)
		{
			SiegeEvent.SiegeEngineConstructionProgress siegeEngineConstructionProgress2 = deployedMeleeSiegeEngines[j];
			if (siegeEngineConstructionProgress2 == null || !siegeEngineConstructionProgress2.IsActive)
			{
				continue;
			}
			if (deployedMeleeSiegeEngines[j].SiegeEngine == DefaultSiegeEngineTypes.SiegeTower)
			{
				int num = j - _attackerBatteringRamSpawnEntities.Length;
				if (num >= 0)
				{
					MatrixFrame globalFrame2 = _attackerSiegeTowerSpawnEntities[num].GetGlobalFrame();
					globalFrame2.rotation.MakeUnit();
					AddSiegeMachine(deployedMeleeSiegeEngines[j].SiegeEngine, globalFrame2, BattleSideEnum.Attacker, wallLevel, j);
				}
			}
			else if (deployedMeleeSiegeEngines[j].SiegeEngine == DefaultSiegeEngineTypes.Ram || deployedMeleeSiegeEngines[j].SiegeEngine == DefaultSiegeEngineTypes.ImprovedRam)
			{
				int num2 = j;
				if (num2 >= 0)
				{
					MatrixFrame globalFrame3 = _attackerBatteringRamSpawnEntities[num2].GetGlobalFrame();
					globalFrame3.rotation.MakeUnit();
					AddSiegeMachine(deployedMeleeSiegeEngines[j].SiegeEngine, globalFrame3, BattleSideEnum.Attacker, wallLevel, j);
				}
			}
		}
		SiegeEvent.SiegeEngineConstructionProgress[] deployedRangedSiegeEngines2 = party.Settlement.SiegeEvent.GetSiegeEventSide(BattleSideEnum.Defender).SiegeEngines.DeployedRangedSiegeEngines;
		for (int k = 0; k < deployedRangedSiegeEngines2.Length; k++)
		{
			SiegeEvent.SiegeEngineConstructionProgress siegeEngineConstructionProgress3 = deployedRangedSiegeEngines2[k];
			if (siegeEngineConstructionProgress3 != null && siegeEngineConstructionProgress3.IsActive)
			{
				MatrixFrame globalFrame4 = _defenderRangedEngineSpawnEntitiesCacheForCurrentLevel[k].GetGlobalFrame();
				globalFrame4.rotation.MakeUnit();
				AddSiegeMachine(deployedRangedSiegeEngines2[k].SiegeEngine, globalFrame4, BattleSideEnum.Defender, wallLevel, k);
			}
		}
		for (int l = 0; l < 2; l++)
		{
			BattleSideEnum side = ((l == 0) ? BattleSideEnum.Attacker : BattleSideEnum.Defender);
			MBReadOnlyList<SiegeEvent.SiegeEngineMissile> siegeEngineMissiles = party.Settlement.SiegeEvent.GetSiegeEventSide(side).SiegeEngineMissiles;
			for (int m = 0; m < siegeEngineMissiles.Count; m++)
			{
				AddSiegeMissile(siegeEngineMissiles[m].ShooterSiegeEngineType, SCStrategicEntity.GetGlobalFrame(), side, m);
			}
		}
	}

	protected void AddSiegeMachine(SiegeEngineType type, MatrixFrame globalFrame, BattleSideEnum side, int wallLevel, int slotIndex)
	{
		string siegeEngineMapPrefabName = Campaign.Current.Models.SiegeEventModel.GetSiegeEngineMapPrefabName(type, wallLevel, side);
		GameEntity gameEntity = GameEntity.Instantiate(MapScene, siegeEngineMapPrefabName, callScriptCallbacks: true);
		if (!(gameEntity != null))
		{
			return;
		}
		SCStrategicEntity.AddChild(gameEntity);
		gameEntity.GetLocalFrame(out var frame);
		GameEntity gameEntity2 = gameEntity;
		gameEntity2.SetGlobalFrame(globalFrame.TransformToParent(in frame));
		List<WeakGameEntity> children = new List<WeakGameEntity>();
		gameEntity.WeakEntity.GetChildrenRecursive(ref children);
		GameEntity gameEntity3 = null;
		if (children.Any((WeakGameEntity entity) => entity.HasTag("siege_machine_mapicon_skeleton")))
		{
			WeakGameEntity weakEntity = children.Find((WeakGameEntity entity) => entity.HasTag("siege_machine_mapicon_skeleton"));
			if (weakEntity.Skeleton != null)
			{
				gameEntity3 = GameEntity.CreateFromWeakEntity(weakEntity);
				string siegeEngineMapFireAnimationName = Campaign.Current.Models.SiegeEventModel.GetSiegeEngineMapFireAnimationName(type, side);
				gameEntity3.Skeleton.SetAnimationAtChannel(siegeEngineMapFireAnimationName, 0, 1f, 0f, 1f);
			}
		}
		if (type != null && type.IsRanged)
		{
			if (side == BattleSideEnum.Defender)
			{
				gameEntity3?.SetMaterialForAllMeshes(Material.GetFromResource("editor_gizmo").CreateCopy());
			}
			if (side == BattleSideEnum.Attacker)
			{
				gameEntity3?.SetMaterialForAllMeshes(Material.GetFromResource("editor_gizmo").CreateCopy());
				string meshName = "egnine";
				Mesh mesh = Mesh.GetFromResource(meshName).CreateCopy();
				MatrixFrame localFrame = mesh.GetLocalFrame();
				localFrame.rotation.ApplyScaleLocal(mesh.GetLocalFrame().GetScale() * 0.05f);
				localFrame.rotation.RotateAboutUp(-45f);
				mesh.SetLocalFrame(localFrame);
				GameEntity gameEntity4 = GameEntity.CreateEmpty(MapScene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
				gameEntity4.AddMesh(mesh);
				gameEntity.AddChild(gameEntity4);
			}
			_siegeRangedMachineEntities.Add(ValueTuple.Create(gameEntity, side, slotIndex, globalFrame, gameEntity3));
		}
		else
		{
			gameEntity.SetMaterialForAllMeshes(Material.GetFromResource("editor_gizmo").CreateCopy());
			gameEntity.GetChild(0).GetChild(0)?.SetMaterialForAllMeshes(Material.GetFromResource("editor_gizmo").CreateCopy());
			_siegeMeleeMachineEntities.Add(ValueTuple.Create(gameEntity, side, slotIndex, globalFrame, gameEntity3));
		}
	}

	protected void AddSiegeMissile(SiegeEngineType type, MatrixFrame globalFrame, BattleSideEnum side, int missileIndex)
	{
		string siegeEngineMapProjectilePrefabName = Campaign.Current.Models.SiegeEventModel.GetSiegeEngineMapProjectilePrefabName(type);
		GameEntity gameEntity = GameEntity.Instantiate(MapScene, siegeEngineMapProjectilePrefabName, callScriptCallbacks: true);
		if (gameEntity != null)
		{
			_siegeMissileEntities.Add(ValueTuple.Create(gameEntity, side, missileIndex));
			SCStrategicEntity.AddChild(gameEntity);
			SCStrategicEntity.EntityFlags &= ~EntityFlags.DoNotTick;
			gameEntity.GetLocalFrame(out var frame);
			GameEntity gameEntity2 = gameEntity;
			gameEntity2.SetGlobalFrame(globalFrame.TransformToParent(in frame));
			gameEntity.SetVisibilityExcludeParents(visible: false);
		}
	}

	protected void SetLevelMask(uint newMask)
	{
		_currentLevelMask = newMask;
		MapEntity.SetVisualAsDirty();
	}

	protected void RefreshLevelMask()
	{
		uint num = 0u;
		if (MapEntity.Settlement.IsVillage)
		{
			num = ((MapEntity.Settlement.Village.VillageState != Village.VillageStates.Looted) ? (num | Campaign.Current.MapSceneWrapper.GetSceneLevel("civilian")) : (num | Campaign.Current.MapSceneWrapper.GetSceneLevel("looted")));
			num |= GetLevelOfProduction(MapEntity.Settlement);
		}
		else if (MapEntity.Settlement.IsTown || MapEntity.Settlement.IsCastle)
		{
			if (MapEntity.Settlement.Town.GetWallLevel() == 1)
			{
				num |= Campaign.Current.MapSceneWrapper.GetSceneLevel("level_1");
			}
			else if (MapEntity.Settlement.Town.GetWallLevel() == 2)
			{
				num |= Campaign.Current.MapSceneWrapper.GetSceneLevel("level_2");
			}
			else if (MapEntity.Settlement.Town.GetWallLevel() == 3)
			{
				num |= Campaign.Current.MapSceneWrapper.GetSceneLevel("level_3");
			}
			num = ((MapEntity.Settlement.SiegeEvent == null) ? (num | Campaign.Current.MapSceneWrapper.GetSceneLevel("civilian")) : (num | Campaign.Current.MapSceneWrapper.GetSceneLevel("siege")));
		}
		else if (MapEntity.Settlement.IsHideout)
		{
			num |= Campaign.Current.MapSceneWrapper.GetSceneLevel("level_1");
		}
		if (_currentLevelMask != num)
		{
			SetLevelMask(num);
		}
		MapEntity.OnLevelMaskUpdated();
	}

	public static uint GetLevelOfProduction(Settlement settlement)
	{
		uint num = 0u;
		if (settlement.Village.Hearth < 200f)
		{
			return num | Campaign.Current.MapSceneWrapper.GetSceneLevel("level_1");
		}
		if (settlement.Village.Hearth < 600f)
		{
			return num | Campaign.Current.MapSceneWrapper.GetSceneLevel("level_2");
		}
		return num | Campaign.Current.MapSceneWrapper.GetSceneLevel("level_3");
	}

	protected void SetSettlementLevelVisibility()
	{
		List<WeakGameEntity> children = new List<WeakGameEntity>();
		SCStrategicEntity.WeakEntity.GetChildrenRecursive(ref children);
		foreach (WeakGameEntity item in children)
		{
			GameEntity.UpgradeLevelMask currentLevelMask = (GameEntity.UpgradeLevelMask)_currentLevelMask;
			if ((item.GetUpgradeLevelMask() & currentLevelMask) == currentLevelMask)
			{
				item.SetVisibilityExcludeParents(visible: true);
				item.SetPhysicsState(isEnabled: true, setChildren: true);
			}
			else
			{
				item.SetVisibilityExcludeParents(visible: false);
				item.SetPhysicsState(isEnabled: false, setChildren: true);
			}
		}
	}

	protected void PopulateSiegeEngineFrameListsFromChildren(List<GameEntity> children)
	{
		_attackerRangedEngineSpawnEntities = (from e in children.FindAll((GameEntity x) => x.Tags.Any((string t) => t.Contains("map_siege_engine")))
			orderby e.Tags.First((string s) => s.Contains("map_siege_engine"))
			select e).ToArray();
		Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>> dictionary = (Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>>)FrameAndVisualOfEnginesGetter.Invoke(this, new object[0]);
		GameEntity[] attackerRangedEngineSpawnEntities = _attackerRangedEngineSpawnEntities;
		foreach (GameEntity gameEntity in attackerRangedEngineSpawnEntities)
		{
			if (gameEntity.ChildCount > 0 && !dictionary.ContainsKey(gameEntity.GetChild(0).Pointer))
			{
				dictionary.Add(gameEntity.GetChild(0).Pointer, new Tuple<MatrixFrame, SettlementVisual>(gameEntity.GetGlobalFrame(), this));
			}
		}
		_defenderRangedEngineSpawnEntitiesForAllLevels = (from e in children.FindAll((GameEntity x) => x.Tags.Any((string t) => t.Contains("map_defensive_engine")))
			orderby e.Tags.First((string s) => s.Contains("map_defensive_engine"))
			select e).ToArray();
		GameEntity[] defenderRangedEngineSpawnEntitiesForAllLevels = _defenderRangedEngineSpawnEntitiesForAllLevels;
		foreach (GameEntity gameEntity2 in defenderRangedEngineSpawnEntitiesForAllLevels)
		{
			if (gameEntity2.ChildCount > 0 && !dictionary.ContainsKey(gameEntity2.GetChild(0).Pointer))
			{
				dictionary.Add(gameEntity2.GetChild(0).Pointer, new Tuple<MatrixFrame, SettlementVisual>(gameEntity2.GetGlobalFrame(), this));
			}
		}
		_attackerBatteringRamSpawnEntities = children.FindAll((GameEntity x) => x.HasTag("map_siege_ram")).ToArray();
		GameEntity[] attackerBatteringRamSpawnEntities = _attackerBatteringRamSpawnEntities;
		foreach (GameEntity gameEntity3 in attackerBatteringRamSpawnEntities)
		{
			if (gameEntity3.ChildCount > 0 && !dictionary.ContainsKey(gameEntity3.GetChild(0).Pointer))
			{
				dictionary.Add(gameEntity3.GetChild(0).Pointer, new Tuple<MatrixFrame, SettlementVisual>(gameEntity3.GetGlobalFrame(), this));
			}
		}
		_attackerSiegeTowerSpawnEntities = children.FindAll((GameEntity x) => x.HasTag("map_siege_tower")).ToArray();
		GameEntity[] attackerSiegeTowerSpawnEntities = _attackerSiegeTowerSpawnEntities;
		foreach (GameEntity gameEntity4 in attackerSiegeTowerSpawnEntities)
		{
			if (gameEntity4.ChildCount > 0 && !dictionary.ContainsKey(gameEntity4.GetChild(0).Pointer))
			{
				dictionary.Add(gameEntity4.GetChild(0).Pointer, new Tuple<MatrixFrame, SettlementVisual>(gameEntity4.GetGlobalFrame(), this));
			}
		}
		_defenderBreachableWallEntitiesForAllLevels = children.FindAll((GameEntity x) => x.HasTag("map_breachable_wall")).ToArray();
		GameEntity[] defenderBreachableWallEntitiesForAllLevels = _defenderBreachableWallEntitiesForAllLevels;
		foreach (GameEntity gameEntity5 in defenderBreachableWallEntitiesForAllLevels)
		{
			if (gameEntity5.ChildCount > 0 && !dictionary.ContainsKey(gameEntity5.GetChild(0).Pointer))
			{
				dictionary.Add(gameEntity5.GetChild(0).Pointer, new Tuple<MatrixFrame, SettlementVisual>(gameEntity5.GetGlobalFrame(), this));
			}
		}
	}

	protected void UpdateDefenderSiegeEntitiesCache()
	{
		GameEntity.UpgradeLevelMask currentSettlementUpgradeLevelMask = GameEntity.UpgradeLevelMask.None;
		if (MapEntity.IsSettlement && MapEntity.Settlement.IsFortification)
		{
			if (MapEntity.Settlement.Town.GetWallLevel() == 1)
			{
				currentSettlementUpgradeLevelMask = GameEntity.UpgradeLevelMask.Level1;
			}
			else if (MapEntity.Settlement.Town.GetWallLevel() == 2)
			{
				currentSettlementUpgradeLevelMask = GameEntity.UpgradeLevelMask.Level2;
			}
			else if (MapEntity.Settlement.Town.GetWallLevel() == 3)
			{
				currentSettlementUpgradeLevelMask = GameEntity.UpgradeLevelMask.Level3;
			}
		}
		_currentSettlementUpgradeLevelMask = currentSettlementUpgradeLevelMask;
		_defenderRangedEngineSpawnEntitiesCacheForCurrentLevel = _defenderRangedEngineSpawnEntitiesForAllLevels.Where((GameEntity e) => (e.GetUpgradeLevelMask() & _currentSettlementUpgradeLevelMask) == _currentSettlementUpgradeLevelMask).ToArray();
		_defenderBreachableWallEntitiesCacheForCurrentLevel = _defenderBreachableWallEntitiesForAllLevels.Where((GameEntity e) => (e.GetUpgradeLevelMask() & _currentSettlementUpgradeLevelMask) == _currentSettlementUpgradeLevelMask).ToArray();
	}

	protected void RefreshWallState()
	{
		if (_defenderBreachableWallEntitiesForAllLevels == null)
		{
			return;
		}
		MBReadOnlyList<float> mBReadOnlyList = ((MapEntity?.Settlement != null && (MapEntity.Settlement == null || MapEntity.Settlement.IsFortification)) ? MapEntity.Settlement.SettlementWallSectionHitPointsRatioList : null);
		if (mBReadOnlyList == null)
		{
			return;
		}
		if (mBReadOnlyList.Count == 0)
		{
			Debug.FailedAssert("Town (" + MapEntity.Settlement.Name.ToString() + ") doesn't have wall entities defined for it's current level(" + MapEntity.Settlement.Town.GetWallLevel() + ")", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox.View\\Map\\Visuals\\SettlementVisual.cs", "RefreshWallState", 1303);
			return;
		}
		for (int i = 0; i < _defenderBreachableWallEntitiesForAllLevels.Length; i++)
		{
			bool flag = mBReadOnlyList[i % mBReadOnlyList.Count] <= 0f;
			foreach (WeakGameEntity child in _defenderBreachableWallEntitiesForAllLevels[i].WeakEntity.GetChildren())
			{
				if (child.HasTag("map_solid_wall"))
				{
					child.SetVisibilityExcludeParents(!flag);
				}
				else if (child.HasTag("map_broken_wall"))
				{
					child.SetVisibilityExcludeParents(flag);
				}
			}
		}
	}

	protected void RefreshTownPhysicalEntitiesState(PartyBase party)
	{
		if (party?.Settlement == null || !party.Settlement.IsFortification || TownPhysicalEntities == null)
		{
			return;
		}
		if (PlayerSiege.PlayerSiegeEvent != null && PlayerSiege.PlayerSiegeEvent.BesiegedSettlement == party.Settlement)
		{
			TownPhysicalEntities.ForEach((GameEntity p) =>
			{
				p.AddBodyFlags(BodyFlags.Disabled);
			});
		}
		else
		{
			TownPhysicalEntities.ForEach((GameEntity p) =>
			{
				p.RemoveBodyFlags(BodyFlags.Disabled);
			});
		}
	}

	protected void RefreshSiegePreparations(PartyBase party)
	{
		List<WeakGameEntity> children = new List<WeakGameEntity>();
		SCStrategicEntity.WeakEntity.GetChildrenRecursive(ref children);
		List<WeakGameEntity> list = children.FindAll((WeakGameEntity x) => x.HasTag("siege_preparation"));
		bool flag = false;
		if (party.Settlement != null && party.Settlement.IsUnderSiege)
		{
			SiegeEvent.SiegeEngineConstructionProgress siegePreparations = party.Settlement.SiegeEvent.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.SiegePreparations;
			if (siegePreparations != null && siegePreparations.Progress >= 1f)
			{
				flag = true;
				foreach (WeakGameEntity item in list)
				{
					item.SetVisibilityExcludeParents(visible: true);
				}
			}
		}
		if (flag)
		{
			return;
		}
		foreach (WeakGameEntity item2 in list)
		{
			item2.SetVisibilityExcludeParents(visible: false);
		}
	}

	public MatrixFrame[] SCGetAttackerTowerSiegeEngineFrames()
	{
		MatrixFrame[] array = new MatrixFrame[_attackerSiegeTowerSpawnEntities.Length];
		for (int i = 0; i < _attackerSiegeTowerSpawnEntities.Length; i++)
		{
			array[i] = _attackerSiegeTowerSpawnEntities[i].GetGlobalFrame();
		}
		return array;
	}

	public MatrixFrame[] SCGetAttackerBatteringRamSiegeEngineFrames()
	{
		MatrixFrame[] array = new MatrixFrame[_attackerBatteringRamSpawnEntities.Length];
		for (int i = 0; i < _attackerBatteringRamSpawnEntities.Length; i++)
		{
			array[i] = _attackerBatteringRamSpawnEntities[i].GetGlobalFrame();
		}
		return array;
	}

	public MatrixFrame[] SCGetAttackerRangedSiegeEngineFrames()
	{
		MatrixFrame[] array = new MatrixFrame[_attackerRangedEngineSpawnEntities.Length];
		for (int i = 0; i < _attackerRangedEngineSpawnEntities.Length; i++)
		{
			array[i] = _attackerRangedEngineSpawnEntities[i].GetGlobalFrame();
		}
		return array;
	}

	public MatrixFrame[] SCGetDefenderRangedSiegeEngineFrames()
	{
		MatrixFrame[] array = new MatrixFrame[_defenderRangedEngineSpawnEntitiesCacheForCurrentLevel.Length];
		for (int i = 0; i < _defenderRangedEngineSpawnEntitiesCacheForCurrentLevel.Length; i++)
		{
			array[i] = _defenderRangedEngineSpawnEntitiesCacheForCurrentLevel[i].GetGlobalFrame();
		}
		return array;
	}

	public MatrixFrame[] SCGetBreachableWallFrames()
	{
		MatrixFrame[] array = new MatrixFrame[_defenderBreachableWallEntitiesCacheForCurrentLevel.Length];
		for (int i = 0; i < _defenderBreachableWallEntitiesCacheForCurrentLevel.Length; i++)
		{
			array[i] = _defenderBreachableWallEntitiesCacheForCurrentLevel[i].GetGlobalFrame();
		}
		return array;
	}

	protected void CalculateDataAndDurationsForSiegeMachine(int machineSlotIndex, SiegeEngineType machineType, BattleSideEnum side, SiegeBombardTargets targetType, int targetSlotIndex, out SCSiegeBombardmentData bombardmentData)
	{
		bombardmentData = default;
		MatrixFrame shooterGlobalFrame = ((side == BattleSideEnum.Defender) ? _defenderRangedEngineSpawnEntitiesCacheForCurrentLevel[machineSlotIndex].GetGlobalFrame() : _attackerRangedEngineSpawnEntities[machineSlotIndex].GetGlobalFrame());
		shooterGlobalFrame.rotation.MakeUnit();
		bombardmentData.ShooterGlobalFrame = shooterGlobalFrame;
		string siegeEngineMapFireAnimationName = Campaign.Current.Models.SiegeEventModel.GetSiegeEngineMapFireAnimationName(machineType, side);
		string siegeEngineMapReloadAnimationName = Campaign.Current.Models.SiegeEventModel.GetSiegeEngineMapReloadAnimationName(machineType, side);
		bombardmentData.ReloadDuration = MBAnimation.GetAnimationDuration(siegeEngineMapReloadAnimationName) * 0.25f;
		bombardmentData.AimingDuration = 0.25f;
		bombardmentData.RotationDuration = 0.4f;
		bombardmentData.FireDuration = MBAnimation.GetAnimationDuration(siegeEngineMapFireAnimationName) * 0.25f;
		float animationParameter = MBAnimation.GetAnimationParameter1(siegeEngineMapFireAnimationName);
		bombardmentData.MissileLaunchDuration = bombardmentData.FireDuration * animationParameter;
		bombardmentData.MissileSpeed = 14f;
		bombardmentData.Gravity = ((machineType == DefaultSiegeEngineTypes.Ballista || machineType == DefaultSiegeEngineTypes.FireBallista) ? 10f : 40f);
		switch (targetType)
		{
		case SiegeBombardTargets.RangedEngines:
			bombardmentData.TargetPosition = ((side == BattleSideEnum.Attacker) ? _defenderRangedEngineSpawnEntitiesCacheForCurrentLevel[targetSlotIndex].GetGlobalFrame().origin : _attackerRangedEngineSpawnEntities[targetSlotIndex].GetGlobalFrame().origin);
			break;
		case SiegeBombardTargets.Wall:
			bombardmentData.TargetPosition = _defenderBreachableWallEntitiesCacheForCurrentLevel[targetSlotIndex].GlobalPosition;
			break;
		default:
		{
			if (targetSlotIndex == -1)
			{
				bombardmentData.TargetPosition = Vec3.Zero;
				break;
			}
			bombardmentData.TargetPosition = ((side == BattleSideEnum.Attacker) ? _defenderRangedEngineSpawnEntitiesCacheForCurrentLevel[targetSlotIndex].GetGlobalFrame().origin : _attackerRangedEngineSpawnEntities[targetSlotIndex].GetGlobalFrame().origin);
			bombardmentData.TargetPosition += (bombardmentData.TargetPosition - bombardmentData.ShooterGlobalFrame.origin).NormalizedCopy() * 2f;
			IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
			mapSceneWrapper.GetHeightAtPoint(new CampaignVec2(bombardmentData.TargetPosition.AsVec2, isOnLand: true), ref bombardmentData.TargetPosition.z);
			break;
		}
		}
		bombardmentData.TargetAlignedShooterGlobalFrame = bombardmentData.ShooterGlobalFrame;
		bombardmentData.TargetAlignedShooterGlobalFrame.rotation.f.AsVec2 = (bombardmentData.TargetPosition - bombardmentData.ShooterGlobalFrame.origin).AsVec2;
		bombardmentData.TargetAlignedShooterGlobalFrame.rotation.f.NormalizeWithoutChangingZ();
		bombardmentData.TargetAlignedShooterGlobalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
		MatrixFrame launchEntitialFrameForSiegeEngine = MapScreen.PrefabEntityCache.GetLaunchEntitialFrameForSiegeEngine(machineType, side);
		bombardmentData.LaunchGlobalPosition = bombardmentData.TargetAlignedShooterGlobalFrame.TransformToParent(in launchEntitialFrameForSiegeEngine.origin);
		float lengthSquared = (bombardmentData.LaunchGlobalPosition.AsVec2 - bombardmentData.TargetPosition.AsVec2).LengthSquared;
		float num = MathF.Sqrt(lengthSquared);
		float num2 = bombardmentData.LaunchGlobalPosition.z - bombardmentData.TargetPosition.z;
		float num3 = bombardmentData.MissileSpeed * bombardmentData.MissileSpeed;
		float num4 = num3 * num3;
		float num5 = num4 - bombardmentData.Gravity * (bombardmentData.Gravity * lengthSquared - 2f * num2 * num3);
		if (num5 >= 0f)
		{
			bombardmentData.LaunchAngle = MathF.Atan((num3 - MathF.Sqrt(num5)) / (bombardmentData.Gravity * num));
		}
		else
		{
			bombardmentData.Gravity = 1f;
			num5 = num4 - bombardmentData.Gravity * (bombardmentData.Gravity * lengthSquared - 2f * num2 * num3);
			bombardmentData.LaunchAngle = MathF.Atan((num3 - MathF.Sqrt(num5)) / (bombardmentData.Gravity * num));
		}
		float num6 = bombardmentData.MissileSpeed * MathF.Cos(bombardmentData.LaunchAngle);
		bombardmentData.FlightDuration = num / num6;
		bombardmentData.TotalDuration = bombardmentData.RotationDuration + bombardmentData.ReloadDuration + bombardmentData.AimingDuration + bombardmentData.MissileLaunchDuration + bombardmentData.FlightDuration;
	}
}
