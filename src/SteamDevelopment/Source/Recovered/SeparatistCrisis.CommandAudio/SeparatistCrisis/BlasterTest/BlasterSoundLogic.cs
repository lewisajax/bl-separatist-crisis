using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BlasterTest;

public sealed class BlasterSoundLogic : MissionLogic
{
	public static bool IsBlaster(string id)
	{
		return id == "swsc_worn_galactic_blaster";
	}

	public override void OnAgentShootMissile(Agent shooterAgent, EquipmentIndex weaponIndex, Vec3 position, Vec3 velocity, Mat3 orientation, bool hasRigidBody, int forcedMissileIndex)
	{
		try
		{
			if (shooterAgent == null || weaponIndex < EquipmentIndex.WeaponItemBeginSlot)
			{
				return;
			}
			ItemObject item = shooterAgent.Equipment[weaponIndex].Item;
			if (item != null && !(item.StringId != "swsc_worn_galactic_blaster"))
			{
				int eventIdFromString = SoundEvent.GetEventIdFromString("swsc/hemp/bf2_dl44");
				if (eventIdFromString >= 0)
				{
					Mission.MakeSound(eventIdFromString, position, soundCanBePredicted: false, isReliable: true, -1, -1);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Audio] " + ex.Message);
		}
	}
}
