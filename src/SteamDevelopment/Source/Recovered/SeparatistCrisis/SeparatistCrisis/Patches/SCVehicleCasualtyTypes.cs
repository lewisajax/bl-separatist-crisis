using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace SeparatistCrisis.Patches;

public static class SCVehicleCasualtyTypes
{
	public static bool IsVehicleMountId(string id)
	{
		switch (id)
		{
		default:
			return id == "sw_atst";
		case "swsc_barc_speeder_mount":
		case "swsc_barc_speeder_mount_red":
		case "swsc_laat_gunship_mount":
		case "sw_atrt_light":
			return true;
		}
	}

	public static bool IsVehicleEquipment(Equipment equipment)
	{
		if (equipment == null)
		{
			return false;
		}
		ItemObject item = equipment[EquipmentIndex.ArmorItemEndSlot].Item;
		if (item != null)
		{
			return IsVehicleMountId(item.StringId);
		}
		return false;
	}

	public static bool IsVehicleUnit(CharacterObject character)
	{
		if (character == null || character.IsHero || character.Occupation != Occupation.Soldier)
		{
			return false;
		}
		IEnumerable<Equipment> battleEquipments = character.BattleEquipments;
		if (battleEquipments != null && battleEquipments.Any())
		{
			return battleEquipments.All(IsVehicleEquipment);
		}
		return false;
	}
}
