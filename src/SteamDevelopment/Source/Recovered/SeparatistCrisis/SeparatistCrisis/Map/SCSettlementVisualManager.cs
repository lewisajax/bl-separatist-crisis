using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SandBox;
using SandBox.View.Map;
using SandBox.View.Map.Managers;
using SandBox.View.Map.Visuals;
using SeparatistCrisis.Map.Views;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.Map;

public class SCSettlementVisualManager : SettlementVisualManager
{
	protected static FieldInfo SettlementVisualsField = AccessTools.Field(typeof(SettlementVisualManager), "_settlementVisuals");

	protected static MethodInfo FrameAndVisualOfEnginesGetter = AccessTools.PropertyGetter(typeof(MapScreen), "FrameAndVisualOfEngines");

	private bool _isNewDecalScaleImplementationEnabled;

	private bool _playerSiegeMachineSlotMeshesAdded;

	private MapView _mapSiegeOverlayView;

	private GameEntity[] _defenderMachinesCircleEntities;

	private GameEntity[] _attackerRamMachinesCircleEntities;

	private GameEntity[] _attackerTowerMachinesCircleEntities;

	private GameEntity[] _attackerRangedMachinesCircleEntities;

	private float _timeSinceCreation;

	private UIntPtr _hoveredSiegeEntityID;

	private readonly List<SCSettlementVisual> _visualsFlattened = new List<SCSettlementVisual>();

	private int _dirtyPartyVisualCount;

	private SCSettlementVisual[] _dirtyPartiesList = new SCSettlementVisual[2500];

	protected List<SCSettlementVisual> VisualsFlattened => _visualsFlattened;

	protected int DirtyPartyVisualCount => _dirtyPartyVisualCount;

	protected SCSettlementVisual[] DirtyPartiesList => _dirtyPartiesList;

	public GameEntity[] DefenderMachinesCircleEntities => _defenderMachinesCircleEntities;

	public GameEntity[] AttackerRamMachinesCircleEntities => _attackerRamMachinesCircleEntities;

	public GameEntity[] AttackerTowerMachinesCircleEntities => _attackerTowerMachinesCircleEntities;

	public GameEntity[] AttackerRangedMachinesCircleEntities => _attackerRangedMachinesCircleEntities;

	public float TimeSinceCreation
	{
		get
		{
			return _timeSinceCreation;
		}
		protected set
		{
			_timeSinceCreation = value;
		}
	}

	public bool PlayerSiegeMachineSlotMeshesAdded => _playerSiegeMachineSlotMeshesAdded;

	protected MapView MapSiegeOverlayView => _mapSiegeOverlayView;

	public override void OnTick(float realDt, float dt)
	{
		_dirtyPartyVisualCount = -1;
		TWParallel.For(0, _visualsFlattened.Count, (int startInclusive, int endExclusive) =>
		{
			for (int i = startInclusive; i < endExclusive; i++)
			{
				_visualsFlattened[i].Tick(dt, ref _dirtyPartyVisualCount, ref _dirtyPartiesList);
			}
		});
		for (int num = 0; num < _dirtyPartyVisualCount + 1; num++)
		{
			_dirtyPartiesList[num].ValidateIsDirty();
		}
	}

	protected override void OnInitialize()
	{
		Dictionary<PartyBase, SettlementVisual> dictionary = (Dictionary<PartyBase, SettlementVisual>)SettlementVisualsField.GetValue(this);
		List<SCSettlementVisual> visualsFlattened = _visualsFlattened;
		foreach (Settlement item in Settlement.All)
		{
			SCSettlementVisual sCSettlementVisual = new SCSettlementVisual(item.Party);
			sCSettlementVisual.OnStartup();
			dictionary.Add(item.Party, sCSettlementVisual);
			visualsFlattened.Add(sCSettlementVisual);
		}
	}

	public override void OnFrameTick(float dt)
	{
		RefreshMapSiegeOverlayRequired();
		if (PlayerSiege.PlayerSiegeEvent != null && _playerSiegeMachineSlotMeshesAdded)
		{
			TickSiegeMachineCircles();
		}
		if (GameStateManager.Current.ActiveStateDisabledByUser)
		{
			HandleSiegeEngineHoverEnd();
		}
		_timeSinceCreation += dt;
	}

	public override bool OnVisualIntersected(Ray mouseRay, UIntPtr[] intersectedEntityIDs, Intersection[] intersectionInfos, int entityCount, Vec3 worldMouseNear, Vec3 worldMouseFar, Vec3 terrainIntersectionPoint, ref MapEntityVisual hoveredVisual, ref MapEntityVisual selectedVisual)
	{
		bool flag = false;
		for (int num = entityCount - 1; num >= 0; num--)
		{
			UIntPtr uIntPtr = intersectedEntityIDs[num];
			if (uIntPtr != UIntPtr.Zero)
			{
				if (MapScreen.VisualsOfEntities.TryGetValue(uIntPtr, out var value) && value is SettlementVisual && value.IsVisibleOrFadingOut())
				{
					if (hoveredVisual == null)
					{
						hoveredVisual = value;
					}
					selectedVisual = value;
				}
				if (PlayerSiege.PlayerSiegeEvent != null && ScreenManager.FirstHitLayer == MapScreen.Instance.SceneLayer)
				{
					Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>> dictionary = (Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>>)FrameAndVisualOfEnginesGetter.Invoke(this, new object[0]);
					if (dictionary.ContainsKey(uIntPtr))
					{
						flag = true;
						HandleSiegeEngineHover(uIntPtr);
					}
				}
			}
		}
		if (!flag)
		{
			HandleSiegeEngineHoverEnd();
		}
		return selectedVisual != null;
	}

	public override bool OnMouseClick(MapEntityVisual visualOfSelectedEntity, Vec3 intersectionPoint, PathFaceRecord mouseOverFaceIndex, bool isDoubleClick)
	{
		bool result = false;
		if (MapScreen.Instance.MapState.AtMenu && _hoveredSiegeEntityID != UIntPtr.Zero)
		{
			Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>> dictionary = (Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>>)FrameAndVisualOfEnginesGetter.Invoke(this, new object[0]);
			Tuple<MatrixFrame, SettlementVisual> tuple = dictionary[_hoveredSiegeEntityID];
			MapScreen.Instance.OnSiegeEngineFrameClick(tuple.Item1);
			result = true;
		}
		return result;
	}

	protected override void OnFinalize()
	{
		base.OnFinalize();
	}

	protected void TickSiegeMachineCircles()
	{
		SiegeEvent playerSiegeEvent = PlayerSiege.PlayerSiegeEvent;
		bool isPlayerLeader = playerSiegeEvent != null && playerSiegeEvent.IsPlayerSiegeEvent && Campaign.Current.Models.EncounterModel.GetLeaderOfSiegeEvent(playerSiegeEvent, PlayerSiege.PlayerSide) == Hero.MainHero;
		Settlement besiegedSettlement = playerSiegeEvent.BesiegedSettlement;
		SCSettlementVisual sCSettlementVisual = (SCSettlementVisual)GetSettlementVisual(besiegedSettlement);
		Tuple<MatrixFrame, SettlementVisual> tuple = null;
		if (_hoveredSiegeEntityID != UIntPtr.Zero)
		{
			Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>> dictionary = (Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>>)FrameAndVisualOfEnginesGetter.Invoke(this, new object[0]);
			tuple = dictionary[_hoveredSiegeEntityID];
		}
		for (int i = 0; i < sCSettlementVisual.SCGetDefenderRangedSiegeEngineFrames().Length; i++)
		{
			bool isEmpty = playerSiegeEvent.GetSiegeEventSide(BattleSideEnum.Defender).SiegeEngines.DeployedRangedSiegeEngines[i] == null;
			bool isEnemy = PlayerSiege.PlayerSide > BattleSideEnum.Defender;
			string desiredMaterialName = GetDesiredMaterialName(isRanged: true, isAttacker: false, isTower: false);
			Decal decal = _defenderMachinesCircleEntities[i].GetComponentAtIndex(0, GameEntity.ComponentType.Decal) as Decal;
			Material material = decal.GetMaterial();
			if (((material != null) ? material.Name : null) != desiredMaterialName)
			{
				decal.SetMaterial(Material.GetFromResource(desiredMaterialName));
			}
			bool isHovered = tuple != null && _defenderMachinesCircleEntities[i].GetGlobalFrame().NearlyEquals(tuple.Item1);
			uint desiredDecalColor = GetDesiredDecalColor(isHovered, isEnemy, isEmpty, isPlayerLeader);
			if (desiredDecalColor != decal.GetFactor1())
			{
				decal.SetFactor1(desiredDecalColor);
			}
		}
		for (int j = 0; j < sCSettlementVisual.SCGetAttackerRangedSiegeEngineFrames().Length; j++)
		{
			bool isEmpty2 = playerSiegeEvent.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedRangedSiegeEngines[j] == null;
			bool isEnemy2 = PlayerSiege.PlayerSide != BattleSideEnum.Attacker;
			string desiredMaterialName2 = GetDesiredMaterialName(isRanged: true, isAttacker: true, isTower: false);
			Decal decal2 = _attackerRangedMachinesCircleEntities[j].GetComponentAtIndex(0, GameEntity.ComponentType.Decal) as Decal;
			Material material2 = decal2.GetMaterial();
			if (((material2 != null) ? material2.Name : null) != desiredMaterialName2)
			{
				decal2.SetMaterial(Material.GetFromResource(desiredMaterialName2));
			}
			bool isHovered2 = tuple != null && _attackerRangedMachinesCircleEntities[j].GetGlobalFrame().NearlyEquals(tuple.Item1);
			uint desiredDecalColor2 = GetDesiredDecalColor(isHovered2, isEnemy2, isEmpty2, isPlayerLeader);
			if (desiredDecalColor2 != decal2.GetFactor1())
			{
				decal2.SetFactor1(desiredDecalColor2);
			}
		}
		for (int k = 0; k < sCSettlementVisual.SCGetAttackerBatteringRamSiegeEngineFrames().Length; k++)
		{
			bool isEmpty3 = playerSiegeEvent.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedMeleeSiegeEngines[k] == null;
			bool isEnemy3 = PlayerSiege.PlayerSide != BattleSideEnum.Attacker;
			string desiredMaterialName3 = GetDesiredMaterialName(isRanged: false, isAttacker: true, isTower: false);
			Decal decal3 = _attackerRamMachinesCircleEntities[k].GetComponentAtIndex(0, GameEntity.ComponentType.Decal) as Decal;
			Material material3 = decal3.GetMaterial();
			if (((material3 != null) ? material3.Name : null) != desiredMaterialName3)
			{
				decal3.SetMaterial(Material.GetFromResource(desiredMaterialName3));
			}
			bool isHovered3 = tuple != null && _attackerRamMachinesCircleEntities[k].GetGlobalFrame().NearlyEquals(tuple.Item1);
			uint desiredDecalColor3 = GetDesiredDecalColor(isHovered3, isEnemy3, isEmpty3, isPlayerLeader);
			if (desiredDecalColor3 != decal3.GetFactor1())
			{
				decal3.SetFactor1(desiredDecalColor3);
			}
		}
		for (int l = 0; l < sCSettlementVisual.SCGetAttackerTowerSiegeEngineFrames().Length; l++)
		{
			bool isEmpty4 = playerSiegeEvent.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedMeleeSiegeEngines[sCSettlementVisual.SCGetAttackerBatteringRamSiegeEngineFrames().Length + l] == null;
			bool isEnemy4 = PlayerSiege.PlayerSide != BattleSideEnum.Attacker;
			string desiredMaterialName4 = GetDesiredMaterialName(isRanged: false, isAttacker: true, isTower: true);
			Decal decal4 = _attackerTowerMachinesCircleEntities[l].GetComponentAtIndex(0, GameEntity.ComponentType.Decal) as Decal;
			Material material4 = decal4.GetMaterial();
			if (((material4 != null) ? material4.Name : null) != desiredMaterialName4)
			{
				decal4.SetMaterial(Material.GetFromResource(desiredMaterialName4));
			}
			bool isHovered4 = tuple != null && _attackerTowerMachinesCircleEntities[l].GetGlobalFrame().NearlyEquals(tuple.Item1);
			uint desiredDecalColor4 = GetDesiredDecalColor(isHovered4, isEnemy4, isEmpty4, isPlayerLeader);
			if (desiredDecalColor4 != decal4.GetFactor1())
			{
				decal4.SetFactor1(desiredDecalColor4);
			}
		}
	}

	protected uint GetDesiredDecalColor(bool isHovered, bool isEnemy, bool isEmpty, bool isPlayerLeader)
	{
		if (isEnemy)
		{
			return 4287064638u;
		}
		if (isHovered & isPlayerLeader)
		{
			return 4293956364u;
		}
		if (!isEmpty)
		{
			return 4283683126u;
		}
		if (isPlayerLeader)
		{
			float ratio = MathF.PingPong(0f, 0.5f, _timeSinceCreation) / 0.5f;
			Color start = Color.FromUint(4278394186u);
			Color end = Color.FromUint(4284320212u);
			return Color.Lerp(start, end, ratio).ToUnsignedInteger();
		}
		return 4278394186u;
	}

	protected string GetDesiredMaterialName(bool isRanged, bool isAttacker, bool isTower)
	{
		if (isRanged)
		{
			if (!isAttacker)
			{
				return "decal_defender_ranged_siege";
			}
			return "decal_siege_ranged";
		}
		if (!isTower)
		{
			return "decal_siege_ram";
		}
		return "decal_siege_tower";
	}

	protected void RemoveSiegeCircleVisuals()
	{
		if (_playerSiegeMachineSlotMeshesAdded)
		{
			MapScene mapScene = Campaign.Current.MapSceneWrapper as MapScene;
			for (int i = 0; i < _defenderMachinesCircleEntities.Length; i++)
			{
				_defenderMachinesCircleEntities[i].SetVisibilityExcludeParents(visible: false);
				mapScene.Scene.RemoveEntity(_defenderMachinesCircleEntities[i], 107);
				_defenderMachinesCircleEntities[i] = null;
			}
			for (int j = 0; j < _attackerRamMachinesCircleEntities.Length; j++)
			{
				_attackerRamMachinesCircleEntities[j].SetVisibilityExcludeParents(visible: false);
				mapScene.Scene.RemoveEntity(_attackerRamMachinesCircleEntities[j], 108);
				_attackerRamMachinesCircleEntities[j] = null;
			}
			for (int k = 0; k < _attackerTowerMachinesCircleEntities.Length; k++)
			{
				_attackerTowerMachinesCircleEntities[k].SetVisibilityExcludeParents(visible: false);
				mapScene.Scene.RemoveEntity(_attackerTowerMachinesCircleEntities[k], 109);
				_attackerTowerMachinesCircleEntities[k] = null;
			}
			for (int l = 0; l < _attackerRangedMachinesCircleEntities.Length; l++)
			{
				_attackerRangedMachinesCircleEntities[l].SetVisibilityExcludeParents(visible: false);
				mapScene.Scene.RemoveEntity(_attackerRangedMachinesCircleEntities[l], 110);
				_attackerRangedMachinesCircleEntities[l] = null;
			}
			_playerSiegeMachineSlotMeshesAdded = false;
		}
	}

	protected void RefreshMapSiegeOverlayRequired()
	{
		MapScreen.Instance.MapCameraView.OnRefreshMapSiegeOverlayRequired(_mapSiegeOverlayView == null);
		if (_playerSiegeMachineSlotMeshesAdded && PlayerSiege.PlayerSiegeEvent != null)
		{
			Settlement besiegedSettlement = PlayerSiege.PlayerSiegeEvent.BesiegedSettlement;
			if (besiegedSettlement != null && besiegedSettlement.CurrentSiegeState == Settlement.SiegeState.InTheLordsHall)
			{
				RemoveSiegeCircleVisuals();
				_playerSiegeMachineSlotMeshesAdded = false;
				return;
			}
		}
		if (PlayerSiege.PlayerSiegeEvent == null && _mapSiegeOverlayView != null)
		{
			MapScreen.Instance.RemoveMapView(_mapSiegeOverlayView);
			_mapSiegeOverlayView = null;
			if (_playerSiegeMachineSlotMeshesAdded)
			{
				RemoveSiegeCircleVisuals();
				_playerSiegeMachineSlotMeshesAdded = false;
			}
		}
		else if (PlayerSiege.PlayerSiegeEvent != null && _mapSiegeOverlayView == null)
		{
			_mapSiegeOverlayView = MapScreen.Instance.AddMapView<SCMapSiegeOverlayView>(Array.Empty<object>());
			if (!_playerSiegeMachineSlotMeshesAdded)
			{
				InitializeSiegeCircleVisuals();
				_playerSiegeMachineSlotMeshesAdded = true;
			}
		}
	}

	protected void InitializeSiegeCircleVisuals()
	{
		Settlement besiegedSettlement = PlayerSiege.PlayerSiegeEvent.BesiegedSettlement;
		SCSettlementVisual sCSettlementVisual = (SCSettlementVisual)GetSettlementVisual(besiegedSettlement);
		MapScene mapScene = Campaign.Current.MapSceneWrapper as MapScene;
		MatrixFrame[] array = sCSettlementVisual.SCGetDefenderRangedSiegeEngineFrames();
		_defenderMachinesCircleEntities = new GameEntity[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			MatrixFrame matrixFrame = array[i];
			_defenderMachinesCircleEntities[i] = GameEntity.CreateEmpty(mapScene.Scene);
			_defenderMachinesCircleEntities[i].Name = "dRangedMachineCircle_" + i;
			Decal decal = Decal.CreateDecal();
			decal.SetMaterial(Material.GetFromResource("decal_defender_ranged_siege"));
			decal.SetFactor1Linear(4287064638u);
			_defenderMachinesCircleEntities[i].AddComponent(decal);
			MatrixFrame frame = matrixFrame;
			if (_isNewDecalScaleImplementationEnabled)
			{
				frame.Scale(new Vec3(0.25f, 0.25f, 0.25f));
			}
			_defenderMachinesCircleEntities[i].SetGlobalFrame(in frame);
			_defenderMachinesCircleEntities[i].SetVisibilityExcludeParents(visible: true);
		}
		array = sCSettlementVisual.SCGetAttackerBatteringRamSiegeEngineFrames();
		_attackerRamMachinesCircleEntities = new GameEntity[array.Length];
		for (int j = 0; j < array.Length; j++)
		{
			MatrixFrame matrixFrame2 = array[j];
			_attackerRamMachinesCircleEntities[j] = GameEntity.CreateEmpty(mapScene.Scene);
			_attackerRamMachinesCircleEntities[j].Name = "InitializeSiegeCircleVisuals";
			_attackerRamMachinesCircleEntities[j].Name = "aRamMachineCircle_" + j;
			Decal decal2 = Decal.CreateDecal();
			decal2.SetMaterial(Material.GetFromResource("decal_siege_ram"));
			decal2.SetFactor1Linear(4287064638u);
			_attackerRamMachinesCircleEntities[j].AddComponent(decal2);
			MatrixFrame frame2 = matrixFrame2;
			if (_isNewDecalScaleImplementationEnabled)
			{
				frame2.Scale(new Vec3(0.38f, 0.38f, 0.38f));
			}
			_attackerRamMachinesCircleEntities[j].SetGlobalFrame(in frame2);
			_attackerRamMachinesCircleEntities[j].SetVisibilityExcludeParents(visible: true);
		}
		array = sCSettlementVisual.SCGetAttackerTowerSiegeEngineFrames();
		_attackerTowerMachinesCircleEntities = new GameEntity[array.Length];
		for (int k = 0; k < array.Length; k++)
		{
			MatrixFrame matrixFrame3 = array[k];
			_attackerTowerMachinesCircleEntities[k] = GameEntity.CreateEmpty(mapScene.Scene);
			_attackerTowerMachinesCircleEntities[k].Name = "aTowerMachineCircle_" + k;
			Decal decal3 = Decal.CreateDecal();
			decal3.SetMaterial(Material.GetFromResource("decal_siege_tower"));
			decal3.SetFactor1Linear(4287064638u);
			_attackerTowerMachinesCircleEntities[k].AddComponent(decal3);
			MatrixFrame frame3 = matrixFrame3;
			if (_isNewDecalScaleImplementationEnabled)
			{
				frame3.Scale(new Vec3(0.38f, 0.38f, 0.38f));
			}
			_attackerTowerMachinesCircleEntities[k].SetGlobalFrame(in frame3);
			_attackerTowerMachinesCircleEntities[k].SetVisibilityExcludeParents(visible: true);
		}
		array = sCSettlementVisual.SCGetAttackerRangedSiegeEngineFrames();
		_attackerRangedMachinesCircleEntities = new GameEntity[array.Length];
		for (int l = 0; l < array.Length; l++)
		{
			MatrixFrame matrixFrame4 = array[l];
			GameEntity gameEntity = GameEntity.CreateEmpty(mapScene.Scene);
			Mesh mesh = MeshBuilder.CreateUnitMesh();
			Material material = Material.GetFromResource("sc_mat_siege_ranged").CreateCopy();
			mesh.SetMaterial(material);
			gameEntity.AddMesh(mesh);
			_attackerRangedMachinesCircleEntities[l] = gameEntity;
			_attackerRangedMachinesCircleEntities[l].Name = "aRangedMachineCircle_" + l;
			Decal decal4 = Decal.CreateDecal();
			decal4.SetMaterial(Material.GetFromResource("decal_siege_ranged"));
			decal4.SetFactor1Linear(4287064638u);
			_attackerRangedMachinesCircleEntities[l].AddComponent(decal4);
			MatrixFrame frame4 = matrixFrame4;
			if (_isNewDecalScaleImplementationEnabled)
			{
				frame4.Scale(new Vec3(0.38f, 0.38f, 0.38f));
			}
			_attackerRangedMachinesCircleEntities[l].SetGlobalFrame(in frame4);
			_attackerRangedMachinesCircleEntities[l].SetVisibilityExcludeParents(visible: true);
		}
		InitMeleeSiegeEngines();
	}

	protected void InitMeleeSiegeEngines()
	{
		Settlement besiegedSettlement = PlayerSiege.PlayerSiegeEvent.BesiegedSettlement;
		SCSettlementVisual sCSettlementVisual = (SCSettlementVisual)GetSettlementVisual(besiegedSettlement);
		SiegeEvent siegeEvent = sCSettlementVisual.MapEntity.Settlement.SiegeEvent;
		float siegeEngineHitPoints = Campaign.Current.Models.SiegeEventModel.GetSiegeEngineHitPoints(siegeEvent, DefaultSiegeEngineTypes.Ram, siegeEvent.BesiegerCamp.BattleSide);
		SiegeEvent.SiegeEngineConstructionProgress siegeEngine = new SiegeEvent.SiegeEngineConstructionProgress(DefaultSiegeEngineTypes.Ram, 1f, siegeEngineHitPoints);
		siegeEvent.BesiegerCamp.SiegeEngines.DeploySiegeEngineAtIndex(siegeEngine, 0);
		float siegeEngineHitPoints2 = Campaign.Current.Models.SiegeEventModel.GetSiegeEngineHitPoints(siegeEvent, DefaultSiegeEngineTypes.SiegeTower, siegeEvent.BesiegerCamp.BattleSide);
		SiegeEvent.SiegeEngineConstructionProgress siegeEngine2 = new SiegeEvent.SiegeEngineConstructionProgress(DefaultSiegeEngineTypes.SiegeTower, 1f, siegeEngineHitPoints2);
		SiegeEvent.SiegeEngineConstructionProgress siegeEngine3 = new SiegeEvent.SiegeEngineConstructionProgress(DefaultSiegeEngineTypes.SiegeTower, 1f, siegeEngineHitPoints2);
		siegeEvent.BesiegerCamp.SiegeEngines.DeploySiegeEngineAtIndex(siegeEngine2, 1);
		siegeEvent.BesiegerCamp.SiegeEngines.DeploySiegeEngineAtIndex(siegeEngine3, 2);
		siegeEvent.BesiegedSettlement.Party.SetVisualAsDirty();
	}

	protected void HandleSiegeEngineHover(UIntPtr newID)
	{
		if (_hoveredSiegeEntityID != newID)
		{
			Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>> dictionary = (Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>>)FrameAndVisualOfEnginesGetter.Invoke(this, new object[0]);
			_hoveredSiegeEntityID = newID;
			Tuple<MatrixFrame, SettlementVisual> tuple = dictionary[_hoveredSiegeEntityID];
			SCSettlementVisual sCSettlementVisual = (SCSettlementVisual)tuple.Item2;
			sCSettlementVisual.OnMapHoverSiegeEngine(tuple.Item1);
		}
	}

	protected void HandleSiegeEngineHoverEnd()
	{
		if (_hoveredSiegeEntityID != UIntPtr.Zero)
		{
			Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>> dictionary = (Dictionary<UIntPtr, Tuple<MatrixFrame, SettlementVisual>>)FrameAndVisualOfEnginesGetter.Invoke(this, new object[0]);
			SCSettlementVisual sCSettlementVisual = (SCSettlementVisual)dictionary[_hoveredSiegeEntityID].Item2;
			sCSettlementVisual.OnMapHoverSiegeEngineEnd();
			_hoveredSiegeEntityID = UIntPtr.Zero;
		}
	}
}
