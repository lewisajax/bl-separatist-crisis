using System;
using System.Numerics;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.Widgets;

public class SCNameplateWidget : Widget, IComparable<SCNameplateWidget>
{
	public enum TutorialAnimState
	{
		Idle,
		Start,
		FirstFrame,
		Playing
	}

	private float _positionTimer;

	private SCNameplateItemWidget _currentNameplate;

	private bool _updatePositionNextFrame;

	private TutorialAnimState _tutorialAnimState;

	private float _lerpThreshold = 5E-05f;

	private float _lerpModifier = 10f;

	private Vector2 _cachedItemSize;

	private bool _lateUpdateActionAdded;

	private Vec2 _position;

	private bool _isVisibleOnMap;

	private bool _isTracked;

	private bool _isInsideWindow;

	private bool _isTargetedByTutorial;

	private int _nameplateType = -1;

	private int _relationType = -1;

	private int _wSign;

	private float _wPos;

	private float _distanceToCamera;

	private bool _isInRange;

	private bool _canParley;

	private bool _hasPort;

	private SCNameplateItemWidget _smallNameplateWidget;

	private SCNameplateItemWidget _normalNameplateWidget;

	private SCNameplateItemWidget _bigNameplateWidget;

	private ListPanel _notificationListPanel;

	private ListPanel _eventsListPanel;

	private float _screenEdgeAlphaTarget => 1f;

	private float _normalNeutralAlphaTarget => 0.35f;

	private float _normalAllyAlphaTarget => 0.5f;

	private float _normalEnemyAlphaTarget => 0.35f;

	private float _trackedAlphaTarget => 0.8f;

	private float _trackedColorFactorTarget => 1.3f;

	private float _normalColorFactorTarget => 1f;

	public Vec2 Position
	{
		get
		{
			return _position;
		}
		set
		{
			if (_position != value)
			{
				_position = value;
				OnPropertyChanged(value, "Position");
			}
		}
	}

	public bool IsVisibleOnMap
	{
		get
		{
			return _isVisibleOnMap;
		}
		set
		{
			if (_isVisibleOnMap != value)
			{
				if (_isVisibleOnMap && !value)
				{
					_positionTimer = 0f;
				}
				_isVisibleOnMap = value;
				OnPropertyChanged(value, "IsVisibleOnMap");
			}
		}
	}

	public bool IsTracked
	{
		get
		{
			return _isTracked;
		}
		set
		{
			if (_isTracked != value)
			{
				_isTracked = value;
				OnPropertyChanged(value, "IsTracked");
			}
		}
	}

	public bool IsTargetedByTutorial
	{
		get
		{
			return _isTargetedByTutorial;
		}
		set
		{
			if (_isTargetedByTutorial != value)
			{
				_isTargetedByTutorial = value;
				OnPropertyChanged(value, "IsTargetedByTutorial");
				if (value)
				{
					_tutorialAnimState = TutorialAnimState.Start;
				}
			}
		}
	}

	public bool IsInsideWindow
	{
		get
		{
			return _isInsideWindow;
		}
		set
		{
			if (_isInsideWindow != value)
			{
				_isInsideWindow = value;
				OnPropertyChanged(value, "IsInsideWindow");
			}
		}
	}

	public bool IsInRange
	{
		get
		{
			return _isInRange;
		}
		set
		{
			if (_isInRange != value)
			{
				_isInRange = value;
			}
		}
	}

	public bool CanParley
	{
		get
		{
			return _canParley;
		}
		set
		{
			if (_canParley != value)
			{
				_canParley = value;
				OnPropertyChanged(value, "CanParley");
			}
		}
	}

	public bool HasPort
	{
		get
		{
			return _hasPort;
		}
		set
		{
			if (value != _hasPort)
			{
				_hasPort = value;
				OnPropertyChanged(value, "HasPort");
			}
		}
	}

	public int NameplateType
	{
		get
		{
			return _nameplateType;
		}
		set
		{
			if (_nameplateType != value)
			{
				_nameplateType = value;
				OnPropertyChanged(value, "NameplateType");
				SetNameplateTypeVisual(value);
			}
		}
	}

	public int RelationType
	{
		get
		{
			return _relationType;
		}
		set
		{
			if (_relationType != value)
			{
				_relationType = value;
				OnPropertyChanged(value, "RelationType");
				SetNameplateRelationType(value);
			}
		}
	}

	public int WSign
	{
		get
		{
			return _wSign;
		}
		set
		{
			if (_wSign != value)
			{
				_wSign = value;
				OnPropertyChanged(value, "WSign");
			}
		}
	}

	public float WPos
	{
		get
		{
			return _wPos;
		}
		set
		{
			if ((double)_wPos != (double)value)
			{
				_wPos = value;
				OnPropertyChanged(value, "WPos");
			}
		}
	}

	public float DistanceToCamera
	{
		get
		{
			return _distanceToCamera;
		}
		set
		{
			if ((double)_distanceToCamera != (double)value)
			{
				_distanceToCamera = value;
				OnPropertyChanged(value, "DistanceToCamera");
			}
		}
	}

	public ListPanel NotificationListPanel
	{
		get
		{
			return _notificationListPanel;
		}
		set
		{
			if (_notificationListPanel != value)
			{
				_notificationListPanel = value;
				OnPropertyChanged(value, "NotificationListPanel");
				_notificationListPanel.ItemAddEventHandlers.Add(OnNotificationListUpdated);
				_notificationListPanel.ItemAfterRemoveEventHandlers.Add(OnNotificationListUpdated);
			}
		}
	}

	public ListPanel EventsListPanel
	{
		get
		{
			return _eventsListPanel;
		}
		set
		{
			if (value != _eventsListPanel)
			{
				_eventsListPanel = value;
				OnPropertyChanged(value, "EventsListPanel");
			}
		}
	}

	public SCNameplateItemWidget SmallNameplateWidget
	{
		get
		{
			return _smallNameplateWidget;
		}
		set
		{
			if (_smallNameplateWidget != value)
			{
				_smallNameplateWidget = value;
				OnPropertyChanged(value, "SmallNameplateWidget");
			}
		}
	}

	public SCNameplateItemWidget NormalNameplateWidget
	{
		get
		{
			return _normalNameplateWidget;
		}
		set
		{
			if (_normalNameplateWidget != value)
			{
				_normalNameplateWidget = value;
				OnPropertyChanged(value, "NormalNameplateWidget");
			}
		}
	}

	public SCNameplateItemWidget BigNameplateWidget
	{
		get
		{
			return _bigNameplateWidget;
		}
		set
		{
			if (_bigNameplateWidget != value)
			{
				_bigNameplateWidget = value;
				OnPropertyChanged(value, "BigNameplateWidget");
			}
		}
	}

	public SCNameplateWidget(UIContext context)
		: base(context)
	{
	}

	protected override void OnParallelUpdate(float dt)
	{
		base.OnParallelUpdate(dt);
		SCNameplateItemWidget currentNameplate = _currentNameplate;
		currentNameplate?.ParallelUpdate(dt);
		if (currentNameplate != null && _cachedItemSize != currentNameplate.Size)
		{
			_cachedItemSize = currentNameplate.Size;
			ListPanel eventsListPanel = _eventsListPanel;
			ListPanel notificationListPanel = _notificationListPanel;
			if (eventsListPanel != null)
			{
				eventsListPanel.ScaledPositionXOffset = _cachedItemSize.X;
			}
			if (notificationListPanel != null)
			{
				notificationListPanel.ScaledPositionYOffset = 0f - _cachedItemSize.Y;
			}
			SuggestedWidth = _cachedItemSize.X * _inverseScaleToUse;
			SuggestedHeight = _cachedItemSize.Y * _inverseScaleToUse;
			ScaledSuggestedWidth = _cachedItemSize.X;
			ScaledSuggestedHeight = _cachedItemSize.Y;
		}
		IsEnabled = IsVisibleOnMap;
		UpdateNameplateTransparencyAndBrightness(dt);
		UpdatePosition(dt);
		UpdateTutorialState();
	}

	private void UpdatePosition(float dt)
	{
		SCNameplateItemWidget currentNameplate = _currentNameplate;
		MapEventVisualBrushWidget mapEventVisualBrushWidget = currentNameplate?.MapEventVisualWidget;
		if (currentNameplate == null || mapEventVisualBrushWidget == null)
		{
			Debug.FailedAssert("Related widget null on UpdatePosition!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Nameplate\\SCNameplateWidget.cs", "UpdatePosition", 105);
			return;
		}
		bool flag = false;
		_positionTimer += dt;
		if (IsVisibleOnMap || (double)_positionTimer < 2.0)
		{
			float num = Position.X - Size.X / 2f - ScaledMarginLeft;
			float num2 = Position.X + Size.X / 2f + ScaledMarginRight;
			float num3 = Position.Y - Size.Y - ScaledMarginTop;
			float num4 = Position.Y + ScaledMarginBottom;
			bool flag2 = WSign > 0 && (double)num > 0.0 && (double)num2 < (double)Context.EventManager.PageSize.X && (double)num3 > 0.0 && (double)num4 < (double)Context.EventManager.PageSize.Y;
			if (IsTracked && !flag2)
			{
				Vec2 vec = new Vec2(num, num3);
				Vector2 vector = Context.EventManager.PageSize - Size;
				vector.X -= ScaledMarginLeft + ScaledMarginRight;
				vector.Y -= ScaledMarginTop + ScaledMarginBottom;
				Vec2 vec2 = vector / 2f;
				Vec2 vec3 = vec - vec2;
				if (WSign < 0)
				{
					vec3 *= -1f;
				}
				double num5 = (double)Mathf.Atan2(vec3.y, vec3.x) - 1.5707963705062866;
				float num6 = Mathf.Cos((float)num5);
				float num7 = Mathf.Sin((float)num5);
				float num8 = num6 / num7;
				Vec2 vec4 = vec2 * 1f;
				Vec2 vec5 = (((double)num6 > 0.0) ? new Vec2((0f - vec4.y) / num8, vec2.y) : new Vec2(vec4.y / num8, 0f - vec2.y));
				if ((double)vec5.x > (double)vec4.x)
				{
					vec5 = new Vec2(vec4.x, (0f - vec4.x) * num8);
				}
				else if ((double)vec5.x < 0.0 - (double)vec4.x)
				{
					vec5 = new Vec2(0f - vec4.x, vec4.x * num8);
				}
				vec5 += vec2;
				ScaledPositionXOffset = Mathf.Clamp(vec5.x, 0f, vector.X);
				ScaledPositionYOffset = Mathf.Clamp(vec5.y, 0f, vector.Y);
			}
			else
			{
				ScaledPositionXOffset = num;
				ScaledPositionYOffset = num3;
			}
			flag = (double)ScaledPositionYOffset - (double)mapEventVisualBrushWidget.Size.Y < 0.0;
		}
		if (flag)
		{
			mapEventVisualBrushWidget.VerticalAlignment = VerticalAlignment.Bottom;
			mapEventVisualBrushWidget.ScaledPositionYOffset = mapEventVisualBrushWidget.Size.Y;
		}
		else
		{
			mapEventVisualBrushWidget.VerticalAlignment = VerticalAlignment.Top;
			mapEventVisualBrushWidget.ScaledPositionYOffset = 0f - mapEventVisualBrushWidget.Size.Y;
		}
	}

	private void OnNotificationListUpdated(Widget widget)
	{
		_updatePositionNextFrame = true;
		AddLateUpdateAction();
	}

	private void OnNotificationListUpdated(Widget parentWidget, Widget addedWidget)
	{
		_updatePositionNextFrame = true;
		AddLateUpdateAction();
	}

	private void AddLateUpdateAction()
	{
		if (!_lateUpdateActionAdded)
		{
			EventManager.AddLateUpdateAction(this, CustomLateUpdate, 1);
			_lateUpdateActionAdded = true;
		}
	}

	private void CustomLateUpdate(float dt)
	{
		if (_updatePositionNextFrame)
		{
			UpdatePosition(dt);
			_updatePositionNextFrame = false;
		}
		_lateUpdateActionAdded = false;
	}

	private void UpdateTutorialState()
	{
		if (_tutorialAnimState == TutorialAnimState.Start)
		{
			_tutorialAnimState = TutorialAnimState.FirstFrame;
		}
		else
		{
			int tutorialAnimState = (int)_tutorialAnimState;
		}
		if (IsTargetedByTutorial)
		{
			SetState("Default");
		}
		else
		{
			SetState("Disabled");
		}
	}

	private void SetNameplateTypeVisual(int type)
	{
		if (_currentNameplate == null)
		{
			SmallNameplateWidget.IsVisible = false;
			NormalNameplateWidget.IsVisible = false;
			BigNameplateWidget.IsVisible = false;
			switch (type)
			{
			case 0:
				_currentNameplate = SmallNameplateWidget;
				SmallNameplateWidget.IsVisible = true;
				break;
			case 1:
				_currentNameplate = NormalNameplateWidget;
				NormalNameplateWidget.IsVisible = true;
				break;
			case 2:
				_currentNameplate = BigNameplateWidget;
				BigNameplateWidget.IsVisible = true;
				break;
			case 3:
				_currentNameplate = SmallNameplateWidget;
				SmallNameplateWidget.IsVisible = true;
				break;
			}
		}
	}

	private void SetNameplateRelationType(int type)
	{
		if (_currentNameplate != null)
		{
			switch (type)
			{
			case 0:
				_currentNameplate.Color = Color.Black;
				break;
			case 1:
				_currentNameplate.Color = Color.ConvertStringToColor("#245E05FF");
				break;
			case 2:
				_currentNameplate.Color = Color.ConvertStringToColor("#870707FF");
				break;
			}
		}
	}

	private void UpdateNameplateTransparencyAndBrightness(float dt)
	{
		SCNameplateItemWidget currentNameplate = _currentNameplate;
		TextWidget textWidget = currentNameplate?.SettlementNameTextWidget;
		MaskedTextureWidget maskedTextureWidget = currentNameplate?.SettlementBannerWidget;
		GridWidget gridWidget = currentNameplate?.SettlementPartiesGridWidget;
		Widget widget = currentNameplate?.InspectedIconWidget;
		Widget widget2 = currentNameplate?.PortIconWidget;
		Widget widget3 = currentNameplate?.ParleyIconWidget;
		ListPanel eventsListPanel = _eventsListPanel;
		if (currentNameplate == null || textWidget == null || maskedTextureWidget == null || gridWidget == null || widget == null || widget2 == null || widget3 == null || eventsListPanel == null)
		{
			Debug.FailedAssert("Related widget null on UpdateNameplateTransparencyAndBrightness!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Nameplate\\SCNameplateWidget.cs", "UpdateNameplateTransparencyAndBrightness", 337);
			return;
		}
		widget2.IsVisible = HasPort;
		float amount = dt * _lerpModifier;
		if (IsVisibleOnMap)
		{
			IsVisible = true;
			float valueTo = DetermineTargetAlphaValue();
			float valueTo2 = DetermineTargetColorFactor();
			float alphaFactor = MathF.Lerp(currentNameplate.AlphaFactor, valueTo, amount);
			float colorFactor = MathF.Lerp(currentNameplate.ColorFactor, valueTo2, amount);
			float num = MathF.Lerp(textWidget.ReadOnlyBrush.GlobalAlphaFactor, 1f, amount);
			currentNameplate.AlphaFactor = alphaFactor;
			currentNameplate.ColorFactor = colorFactor;
			textWidget.Brush.GlobalAlphaFactor = num;
			maskedTextureWidget.Brush.GlobalAlphaFactor = num;
			gridWidget.SetGlobalAlphaRecursively(num);
			widget3.AlphaFactor = MathF.Lerp(widget3.AlphaFactor, CanParley ? 1f : 0f, amount);
			eventsListPanel.SetGlobalAlphaRecursively(num);
		}
		else if ((double)currentNameplate.AlphaFactor > (double)_lerpThreshold)
		{
			float num2 = (currentNameplate.AlphaFactor = MathF.Lerp(currentNameplate.AlphaFactor, 0f, amount));
			textWidget.Brush.GlobalAlphaFactor = num2;
			maskedTextureWidget.Brush.GlobalAlphaFactor = num2;
			gridWidget.SetGlobalAlphaRecursively(num2);
			widget3.AlphaFactor = num2;
			eventsListPanel.SetGlobalAlphaRecursively(num2);
		}
		else
		{
			IsVisible = false;
		}
		if (IsInRange && IsVisibleOnMap)
		{
			if (!((double)Math.Abs(widget.AlphaFactor - 1f) <= (double)_lerpThreshold))
			{
				widget.AlphaFactor = MathF.Lerp(widget.AlphaFactor, 1f, amount);
			}
		}
		else if (!((double)currentNameplate.AlphaFactor - 0.0 <= (double)_lerpThreshold))
		{
			widget.AlphaFactor = MathF.Lerp(widget.AlphaFactor, 0f, amount);
		}
	}

	private float DetermineTargetAlphaValue()
	{
		if (IsInsideWindow)
		{
			if (IsTracked)
			{
				return _trackedAlphaTarget;
			}
			if (RelationType == 0)
			{
				return _normalNeutralAlphaTarget;
			}
			if (RelationType != 1)
			{
				return _normalEnemyAlphaTarget;
			}
			return _normalAllyAlphaTarget;
		}
		if (!IsTracked)
		{
			return 0f;
		}
		return _screenEdgeAlphaTarget;
	}

	private float DetermineTargetColorFactor()
	{
		if (!IsTracked)
		{
			return _normalColorFactorTarget;
		}
		return _trackedColorFactorTarget;
	}

	public int CompareTo(SCNameplateWidget other)
	{
		return other.DistanceToCamera.CompareTo(DistanceToCamera);
	}
}
