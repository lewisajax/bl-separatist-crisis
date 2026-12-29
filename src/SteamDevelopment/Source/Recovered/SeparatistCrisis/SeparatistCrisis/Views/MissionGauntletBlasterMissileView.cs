using SeparatistCrisis.ViewModels;
using SeparatistCrisis.Views.Placeholders;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace SeparatistCrisis.Views;

[OverrideView(typeof(MissionBlasterMissileView))]
public class MissionGauntletBlasterMissileView : MissionView
{
	private BlasterMissileVM? _dataSource;

	private GauntletLayer? _gauntletLayer;

	public override void OnMissionScreenInitialize()
	{
		base.OnMissionScreenInitialize();
		_gauntletLayer?.Input.RegisterHotKeyCategory(HotKeyManager.GetCategory("SCGameKeyContext"));
	}

	public override void OnMissionScreenFinalize()
	{
		if (_gauntletLayer != null)
		{
			MissionScreen.RemoveLayer(_gauntletLayer);
			_gauntletLayer = null;
		}
		if (_dataSource != null)
		{
			_dataSource.OnFinalize();
			_dataSource = null;
		}
		base.OnMissionScreenFinalize();
	}

	public override void OnMissionTick(float dt)
	{
		base.OnMissionTick(dt);
	}
}
