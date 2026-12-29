using System;
using System.Collections.Generic;
using Helpers;
using SandBox.ViewModelCollection.Nameplate;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.ViewModels;

public class SCNameplateVM : SettlementNameplateVM
{
	private Camera _mapCamera;

	protected readonly Action<CampaignVec2> _fastMoveCameraToPosition;

	private object _lockObject = new object();

	protected Vec3 _worldPos;

	protected Vec3 _worldPosWithHeight;

	protected float _heightOffset;

	protected float _latestX;

	protected float _latestY;

	protected float _latestW;

	protected float _wPosAfterPositionCalculation;

	protected bool _latestIsInsideWindow;

	protected bool _isVillage;

	protected bool _isCastle;

	protected bool _isTown;

	protected IFaction _currentFaction;

	protected Banner _latestBanner;

	protected int _latestBannerVersionNo;

	protected float _bindDistanceToCamera;

	protected bool _bindIsVisibleOnMap;

	protected string _bindFactionColor;

	protected bool _bindIsTracked;

	protected BannerImageIdentifierVM _bindBanner;

	protected int _bindRelation;

	protected float _bindWPos;

	protected int _bindWSign;

	protected bool _bindIsInside;

	protected Vec2 _bindPosition;

	protected bool _bindIsInRange;

	protected bool _isGroup;

	private static HashSet<Settlement> _visiblePlanetPrimaries;

	private bool _mapMarkerSpecialTroops;

	private bool _bindSpecialTroops;

	public bool IsGroup
	{
		get
		{
			return _isGroup;
		}
		protected set
		{
			_isGroup = value;
		}
	}

	public Camera MapCamera
	{
		get
		{
			return _mapCamera;
		}
		protected set
		{
			if (_mapCamera != value)
			{
				_mapCamera = value;
			}
		}
	}

	public SettlementGroup? SettlementGroup { get; set; }

	public GameEntity? Entity { get; set; }

	[DataSourceProperty]
	public bool MapMarkerTown
	{
		get
		{
			if (IsGroup)
			{
				return GetPlanetGroupMarkerType() == 2;
			}
			return SettlementType == 2;
		}
	}

	[DataSourceProperty]
	public bool MapMarkerCastle
	{
		get
		{
			if (IsGroup)
			{
				return GetPlanetGroupMarkerType() == 1;
			}
			return SettlementType == 1;
		}
	}

	[DataSourceProperty]
	public bool MapMarkerVillage
	{
		get
		{
			if (IsGroup)
			{
				return GetPlanetGroupMarkerType() == 3;
			}
			return SettlementType == 0;
		}
	}

	[DataSourceProperty]
	public bool MapMarkerSpecialTroops => _mapMarkerSpecialTroops;

	public SCNameplateVM(Settlement settlement, GameEntity? entity, Camera mapCamera, Action<CampaignVec2> fastMoveCameraToPosition, bool isGroup = false)
		: base(settlement, entity, mapCamera, fastMoveCameraToPosition)
	{
		_mapCamera = mapCamera;
		_fastMoveCameraToPosition = fastMoveCameraToPosition;
		if (entity != null)
		{
			_worldPos = entity.GlobalPosition;
		}
		else
		{
			_worldPos = Settlement.GetPositionAsVec3();
		}
		_isGroup = isGroup;
		AssignSettlementGroup();
		Entity = entity;
		DetermineSettlementType(settlement);
	}

	public void AssignSettlementGroup()
	{
		if (IsGroup)
		{
			SettlementGroup = SeparatistCrisis.ObjectTypes.SettlementGroup.FindFirst((SettlementGroup x) => x.StringId == Settlement.StringId);
			if (SettlementGroup != null)
			{
				SettlementGroup.Nameplate = this;
				SettlementGroup.MapEntity = Settlement;
			}
		}
		else
		{
			SettlementGroup = SeparatistCrisis.ObjectTypes.SettlementGroup.FindFirst((SettlementGroup x) => x.BoundSettlements.Contains(Settlement));
		}
	}

	public void DetermineSettlementType(Settlement settlement)
	{
		if (settlement.IsCastle)
		{
			SettlementType = 1;
			_isCastle = true;
		}
		else if (settlement.IsVillage)
		{
			SettlementType = 0;
			_isVillage = true;
		}
		else if (settlement.IsTown)
		{
			SettlementType = 2;
			_isTown = true;
		}
		else if (IsGroup)
		{
			SettlementType = 3;
		}
		else
		{
			SettlementType = 0;
			_isTown = true;
		}
	}

	public new void UpdateNameplateMT(Vec3 cameraPosition)
	{
		object lockObject = _lockObject;
		lock (lockObject)
		{
			CalculatePosition(in cameraPosition);
			DetermineIsInsideWindow();
			DetermineIsVisibleOnMap(in cameraPosition);
			SetEntityVisibility(in cameraPosition);
			RefreshPosition();
			RefreshDynamicProperties(forceUpdate: false);
		}
		base.UpdateNameplateMT(cameraPosition);
	}

	protected void CalculatePosition(in Vec3 cameraPosition)
	{
		_worldPosWithHeight = _worldPos;
		if (_isVillage)
		{
			_heightOffset = 0.5f + MathF.Clamp(cameraPosition.z / 30f, 0f, 1f) * 2.5f;
		}
		else if (_isCastle)
		{
			_heightOffset = 0.5f + MathF.Clamp(cameraPosition.z / 30f, 0f, 1f) * 3f;
		}
		else if (_isTown)
		{
			_heightOffset = 0.5f + MathF.Clamp(cameraPosition.z / 30f, 0f, 1f) * 6f;
		}
		else
		{
			_heightOffset = 1f;
		}
		_worldPosWithHeight += new Vec3(0f, 0f, _heightOffset);
		if (_worldPosWithHeight.IsValidXYZW && _mapCamera.Position.IsValidXYZW)
		{
			_latestX = 0f;
			_latestY = 0f;
			_latestW = 0f;
			MBWindowManager.WorldToScreenInsideUsableArea(_mapCamera, _worldPosWithHeight, ref _latestX, ref _latestY, ref _latestW);
		}
		_wPosAfterPositionCalculation = ((_latestW < 0f) ? (-1f) : 1.1f);
	}

	protected void DetermineIsVisibleOnMap(in Vec3 cameraPosition)
	{
		_bindIsVisibleOnMap = IsVisible(in cameraPosition);
	}

	protected void DetermineIsInsideWindow()
	{
		_latestIsInsideWindow = IsInsideWindow();
	}

	public void SetEntityVisibility(in Vec3 cameraPosition)
	{
		if (!(Entity != null) || SettlementGroup == null)
		{
			return;
		}
		SCNameplateVM? nameplate = SettlementGroup.Nameplate;
		bool flag = ((nameplate != null) ? new float?(nameplate.DistanceToCamera - 60f) : ((float?)null)) <= SettlementGroup.Radius;
		bool flag2 = Campaign.Current.MainParty.Position.ToVec2().Distance(SettlementGroup.Position2D) <= SettlementGroup.Radius;
		if (cameraPosition.z > 600f)
		{
			if (SettlementGroup != null && !IsGroup)
			{
				Entity.SetVisibilityExcludeParents(visible: false);
			}
		}
		else if (!flag && !flag2)
		{
			if (!IsGroup)
			{
				Entity.SetVisibilityExcludeParents(visible: false);
			}
		}
		else if (flag | flag2)
		{
			Entity.SetVisibilityExcludeParents(visible: true);
		}
	}

	protected bool IsVisible(in Vec3 cameraPosition)
	{
		_bindDistanceToCamera = _worldPos.Distance(cameraPosition);
		bool flag = true;
		bool flag2 = false;
		if (SettlementGroup != null)
		{
			SCNameplateVM? nameplate = SettlementGroup.Nameplate;
			flag = ((nameplate != null) ? new float?(nameplate.DistanceToCamera - 60f) : ((float?)null)) <= SettlementGroup.Radius;
			flag2 = Campaign.Current.MainParty.Position.ToVec2().Distance(SettlementGroup.Position2D) <= SettlementGroup.Radius;
		}
		if (IsTracked)
		{
			return true;
		}
		if (WPos < 0f || !_latestIsInsideWindow)
		{
			return false;
		}
		if (cameraPosition.z > 600f)
		{
			return IsGroup;
		}
		if (!flag && !flag2)
		{
			return IsGroup;
		}
		if (cameraPosition.z > 400f)
		{
			return Settlement.IsTown;
		}
		if (cameraPosition.z > 200f)
		{
			return Settlement.IsFortification;
		}
		if (IsGroup)
		{
			return false;
		}
		return _bindDistanceToCamera < cameraPosition.z + 60f;
	}

	public new void ExecuteSetCameraPosition()
	{
		_fastMoveCameraToPosition(Settlement.Position);
	}

	public new void RefreshBindValues()
	{
		UpdateSpecialTroopMarker();
		object lockObject = _lockObject;
		lock (lockObject)
		{
			FactionColor = _bindFactionColor;
			Banner = _bindBanner;
			Relation = _bindRelation;
			WPos = _bindWPos;
			WSign = _bindWSign;
			IsInside = _bindIsInside;
			Position = _bindPosition;
			IsVisibleOnMap = _bindIsVisibleOnMap;
			IsInRange = _bindIsInRange;
			IsTargetedByTutorial = _bindIsTargetedByTutorial;
			IsTracked = _bindIsTracked;
			DistanceToCamera = _bindDistanceToCamera;
		}
		if (SettlementNotifications.IsEventsRegistered)
		{
			SettlementNotifications.Tick();
		}
		if (SettlementEvents.IsEventsRegistered)
		{
			SettlementEvents.Tick();
		}
	}

	public override void RefreshDynamicProperties(bool forceUpdate)
	{
		_bindSpecialTroops = CalculateSpecialTroopMarker();
		if (Settlement == null)
		{
			return;
		}
		base.RefreshDynamicProperties(forceUpdate);
		Settlement settlement = ((IsGroup && SettlementGroup != null) ? SettlementGroup.PrimarySettlement : Settlement);
		if (settlement == null)
		{
			settlement = Settlement;
			if (settlement == null)
			{
				return;
			}
		}
		Clan ownerClan = settlement.OwnerClan;
		IFaction mapFaction = settlement.MapFaction;
		if ((_bindIsVisibleOnMap && _currentFaction != mapFaction) | forceUpdate)
		{
			string text = "#";
			_bindFactionColor = text + Color.UIntToColorString((uint)(((int?)mapFaction?.Color) ?? (-1)));
			if (mapFaction != null)
			{
				Banner banner = null;
				if (ownerClan != null)
				{
					banner = ownerClan.Banner;
					if (mapFaction.IsKingdomFaction && ((Kingdom)mapFaction).RulingClan == ownerClan)
					{
						banner = ownerClan.Kingdom.Banner;
					}
				}
				int num = banner?.GetVersionNo() ?? 0;
				if ((_latestBanner != banner && (_latestBanner == null || !_latestBanner.IsContentsSameWith(banner))) || _latestBannerVersionNo != num)
				{
					_bindBanner = ((banner != null) ? new BannerImageIdentifierVM(banner, nineGrid: true) : new BannerImageIdentifierVM(null));
					_latestBannerVersionNo = num;
					_latestBanner = banner;
				}
				_currentFaction = mapFaction;
			}
		}
		_bindIsTracked = Campaign.Current.VisualTrackerManager.CheckTracked(Settlement);
		if (Settlement.IsHideout)
		{
			_bindIsInRange = Settlement.IsVisible;
		}
		else
		{
			_bindIsInRange = Settlement.IsInspected;
		}
	}

	public override void RefreshRelationStatus()
	{
		_bindRelation = 0;
		if (Settlement.OwnerClan != null)
		{
			if (FactionManager.IsAtWarAgainstFaction(Settlement.MapFaction, Hero.MainHero.MapFaction))
			{
				_bindRelation = 2;
			}
			else if (DiplomacyHelper.IsSameFactionAndNotEliminated(Settlement.MapFaction, Hero.MainHero.MapFaction))
			{
				_bindRelation = 1;
			}
		}
	}

	public override void RefreshPosition()
	{
		base.RefreshPosition();
		_bindWPos = _wPosAfterPositionCalculation;
		_bindWSign = (int)_bindWPos;
		_bindIsInside = _latestIsInsideWindow;
		if (_bindIsVisibleOnMap)
		{
			_bindPosition = new Vec2(_latestX, _latestY);
		}
		else
		{
			_bindPosition = new Vec2(-1000f, -1000f);
		}
	}

	protected bool IsInsideWindow()
	{
		if (_latestX <= Screen.RealScreenResolutionWidth && _latestY <= Screen.RealScreenResolutionHeight && _latestX + 200f >= 0f)
		{
			return _latestY + 100f >= 0f;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override void OnFinalize()
	{
		base.OnFinalize();
	}

	public override void RefreshTutorialStatus(string newTutorialHighlightElementID)
	{
		base.RefreshTutorialStatus(newTutorialHighlightElementID);
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
	}

	public override string ToString()
	{
		return base.ToString();
	}

	private int GetPlanetGroupMarkerType()
	{
		if (SettlementGroup != null)
		{
			Settlement primarySettlement = SettlementGroup.PrimarySettlement;
			if (primarySettlement != null)
			{
				if (primarySettlement.IsTown)
				{
					return 2;
				}
				if (primarySettlement.IsCastle)
				{
					return 1;
				}
			}
		}
		return 3;
	}

	internal static void ResolvePlanetMarkerVisibility(MBBindingList<SCNameplateVM> nameplates)
	{
		if (_visiblePlanetPrimaries == null)
		{
			_visiblePlanetPrimaries = new HashSet<Settlement>();
		}
		_visiblePlanetPrimaries.Clear();
		for (int i = 0; i < nameplates.Count; i++)
		{
			SCNameplateVM sCNameplateVM = nameplates[i];
			if (sCNameplateVM != null && !sCNameplateVM.IsGroup && sCNameplateVM._bindIsVisibleOnMap)
			{
				Settlement settlement = sCNameplateVM.Settlement;
				if (settlement != null)
				{
					_visiblePlanetPrimaries.Add(settlement);
				}
			}
		}
		for (int i = 0; i < nameplates.Count; i++)
		{
			SCNameplateVM sCNameplateVM = nameplates[i];
			if (sCNameplateVM == null || !sCNameplateVM.IsGroup || !sCNameplateVM._bindIsVisibleOnMap)
			{
				continue;
			}
			SettlementGroup settlementGroup = sCNameplateVM.SettlementGroup;
			if (settlementGroup != null)
			{
				Settlement settlement = settlementGroup.PrimarySettlement;
				if (settlement != null && _visiblePlanetPrimaries.Contains(settlement))
				{
					sCNameplateVM._bindIsVisibleOnMap = false;
				}
			}
		}
		_visiblePlanetPrimaries.Clear();
	}

	private bool CalculateSpecialTroopMarker()
	{
		if (!HasHardcodedSpecialTroops(Settlement))
		{
			if (IsGroup && SettlementGroup != null)
			{
				if (HasHardcodedSpecialTroops(SettlementGroup.PrimarySettlement))
				{
					goto IL_0077;
				}
				MBReadOnlyList<Settlement> boundSettlements = SettlementGroup.BoundSettlements;
				if (boundSettlements != null)
				{
					int num = 0;
					while (num < boundSettlements.Count)
					{
						if (!HasHardcodedSpecialTroops(boundSettlements[num]))
						{
							num++;
							continue;
						}
						goto IL_0077;
					}
				}
			}
			return false;
		}
		goto IL_0077;
		IL_0077:
		return true;
	}

	private void UpdateSpecialTroopMarker()
	{
		if (_mapMarkerSpecialTroops != _bindSpecialTroops)
		{
			_mapMarkerSpecialTroops = _bindSpecialTroops;
			OnPropertyChanged("MapMarkerSpecialTroops");
		}
	}

	private static bool HasHardcodedSpecialTroops(Settlement settlement)
	{
		if (settlement != null)
		{
			switch (settlement.StringId)
			{
			case "town_GR1":
			case "castle_GR3":
			case "town_GR4":
			case "castle_GR_AX1":
			case "castle_GR_KY1":
			case "town_GR_DO1":
			case "castle_GR_CA1":
			case "castle_GR_CO1":
			case "castle_GR_UM1":
			case "castle_GR_RN1":
			case "town_NS1":
			case "town_SA1":
			case "castle_SA2":
			case "castle_SA3":
			case "castle_SA4":
			case "castle_SA5":
			case "town_SA_TF1":
			case "castle_SA_TF2":
			case "castle_SA_TF3":
			case "castle_SA_TF4":
			case "town_SA_GN1":
			case "castle_SA_SM1":
			case "castle_SA_SM2":
			case "castle_SA_AG1":
			case "castle_SA_AG2":
			case "town_SA_CG1":
			case "town_SA_CG2":
			case "town_SA_CG3":
			case "castle_SA_CG4":
			case "castle_SA_CG5":
			case "castle_SA_CG6":
			case "castle_SA_CG7":
			case "castle_SA_CG8":
			case "castle_SA_TU1":
			case "town_SA_TU2":
			case "town_SA_TU3":
			case "castle_SA_TU4":
			case "castle_SA_TU5":
			case "town_SA_CU1":
			case "castle_SA_CU2":
			case "town_SA_RC1":
			case "town_SA_KF1":
			case "castle_SA_KF2":
			case "town_SA_BC1":
			case "castle_SA_BC2":
			case "town_SA_BC3":
			case "castle_SA_BC4":
			case "castle_SA_BC5":
			case "town_SA_SV1":
			case "town_SA_ZY1":
			case "castle_SA_ZY2":
			case "town_SA_BJ1":
			case "town_SA_CT1":
			case "town_SA_NT1":
			case "castle_SA_NT2":
			case "town_SA_RK1":
			case "town_SA_YD1":
			case "castle_SA_YD2":
			case "town_SA_VN1":
			case "castle_SA_GT1":
			case "castle_SA_GT2":
			case "castle_SA_CA1":
			case "castle_SA_CA2":
			case "castle_SA_CA3":
			case "castle_SA_CH1":
			case "castle_SA_CH2":
			case "castle_SA_CH3":
			case "castle_SA_CR1":
			case "castle_SA_DT1":
			case "castle_SA_VT1":
			case "castle_SA_TY1":
			case "castle_SA_TO1":
			case "castle_SA_SU1":
			case "castle_SA_SC1":
			case "castle_SA_RY1":
			case "castle_SA_QU1":
			case "castle_SA_KB1":
			case "castle_SA_LO1":
			case "castle_SA_GY1":
			case "castle_SA_GI1":
			case "castle_SA_MI1":
			case "castle_SA_KA1":
			case "castle_SA_RI1":
			case "castle_SA_MO1":
			case "castle_SA_ON1":
			case "castle_SA_NK1":
			case "castle_SA_SL1":
			case "castle_DW1":
				return true;
			}
		}
		return false;
	}
}
