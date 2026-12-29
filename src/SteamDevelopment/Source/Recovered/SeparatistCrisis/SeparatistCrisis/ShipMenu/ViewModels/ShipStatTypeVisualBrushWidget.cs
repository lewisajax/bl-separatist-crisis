using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace SeparatistCrisis.ShipMenu.ViewModels;

public class ShipStatTypeVisualBrushWidget(UIContext context) : BrushWidget(context)
{
	private bool _determinedVisual;

	private int _type = -1;

	[Editor(false)]
	public int Type
	{
		get
		{
			return _type;
		}
		set
		{
			if (_type != value)
			{
				_type = value;
				OnPropertyChanged(value, "Type");
			}
		}
	}

	protected override void OnLateUpdate(float dt)
	{
		base.OnLateUpdate(dt);
		if (!_determinedVisual)
		{
			this.RegisterBrushStatesOfWidget();
			UpdateVisual(Type);
			_determinedVisual = true;
		}
	}

	private void UpdateVisual(int type)
	{
		switch (type)
		{
		case 0:
			SetState("None");
			break;
		case 1:
			SetState("Health");
			break;
		case 2:
			SetState("Troops");
			break;
		case 3:
			SetState("Prisoners");
			break;
		case 4:
			SetState("Escape");
			break;
		case 5:
			SetState("Speed");
			break;
		case 6:
			SetState("Cargo");
			break;
		case 7:
			SetState("Fee");
			break;
		}
	}
}
