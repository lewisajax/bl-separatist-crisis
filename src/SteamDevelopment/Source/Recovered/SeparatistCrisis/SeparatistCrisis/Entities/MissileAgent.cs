using SeparatistCrisis.ObjectTypes;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Entities;

public class MissileAgent
{
	private Blaster? _weaponOptions;

	private int _currFiringModeIndex;

	public float LastShot { get; set; }

	public bool CanFire { get; set; }

	public float ShootInterval { get; set; } = 1f;

	public FiringMode CurrentFiringMode { get; set; }

	public int CurrentFiringModeIndex
	{
		get
		{
			return _currFiringModeIndex;
		}
		set
		{
			_currFiringModeIndex = value;
			if (WeaponOptions != null)
			{
				ShootInterval = WeaponOptions.ShootIntervals[value];
				CurrentFiringMode = WeaponOptions.FiringModeFlags[value];
			}
		}
	}

	public Blaster? WeaponOptions
	{
		get
		{
			return _weaponOptions;
		}
		set
		{
			_weaponOptions = value;
			CurrentFiringModeIndex = 0;
			if (value != null)
			{
				CurrentFiringMode = value.FiringModeFlags[0];
			}
		}
	}

	public MissileAgent(Agent agent)
	{
		LastShot = Mission.Current.CurrentTime;
		CanFire = true;
		Blaster blaster = (WeaponOptions = Blaster.FindFirst((Blaster x) => x.WeaponId == agent?.WieldedWeapon.Item?.StringId));
		CurrentFiringModeIndex = 0;
		if (blaster == null)
		{
			CanFire = false;
		}
	}
}
