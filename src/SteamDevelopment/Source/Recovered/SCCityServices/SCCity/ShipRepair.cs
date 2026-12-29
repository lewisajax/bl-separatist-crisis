using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SCCity;

public static class ShipRepair
{
	public static void Install()
	{
		Harmony harmony = new Harmony("sc.city.ships");
		Type type = AccessTools.TypeByName("SeparatistCrisis.Models.SCPartySpeedModel");
		harmony.Patch(AccessTools.Method(type, "CalculateFinalSpeed"), new HarmonyMethod(typeof(ShipRepair), "FinalSpeed"));
		harmony.Patch(AccessTools.Method(type, "CalculateBaseSpeed"), null, new HarmonyMethod(typeof(ShipRepair), "PartyDefaultSpeed"));
		Type type2 = AccessTools.TypeByName("SeparatistCrisis.Behaviors.SpaceShipCampaignBehavior");
		harmony.Patch(AccessTools.Method(type2, "WeeklyTickEvent"), null, new HarmonyMethod(typeof(ShipRepair), "Restock"));
		harmony.Patch(AccessTools.Method(type2, "OnSessionLaunched"), null, new HarmonyMethod(typeof(ShipRepair), "Restock"));
		Debug.Print("[SC Ships] Single speed bonus and weekly shipyard stock installed.");
	}

	public static bool FinalSpeed(object __instance, MobileParty mobileParty, ExplainedNumber finalSpeed, ref ExplainedNumber __result)
	{
		if (!(AccessTools.Field(__instance.GetType(), "_prevModel")?.GetValue(__instance) is PartySpeedModel partySpeedModel))
		{
			return true;
		}
		__result = partySpeedModel.CalculateFinalSpeed(mobileParty, finalSpeed);
		return false;
	}

	public static void PartyDefaultSpeed(MobileParty party, ref ExplainedNumber __result)
	{
		try
		{
			if (party != null && party.Party != null && (party.IsCaravan || party.IsVillager || party.IsPatrolParty) && (party.Owner == null || AssignedSpaceShip.GetShip(party.Owner.CharacterObject) == null))
			{
				SpaceShip ship = AssignedSpaceShip.GetShip(party.Party);
				if (ship != null)
				{
					__result.Add(ship.BaseSpeed, new TextObject("Ship speed"));
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static void Restock()
	{
		try
		{
			SCCampaignObjectManager sCCampaignObjectManager = SCCampaign.Current?.CampaignObjectManager;
			if (sCCampaignObjectManager == null)
			{
				return;
			}
			List<SpaceShip> list = SpaceShip.All.ToList();
			if (list.Count == 0)
			{
				return;
			}
			int num = 0;
			foreach (Settlement town in Settlement.All.Where((Settlement t) => t.IsTown))
			{
				if (!sCCampaignObjectManager.SettlementShips.TryGetValue(town, out MBList<SpaceShip> value))
				{
					value = new MBList<SpaceShip>();
					sCCampaignObjectManager.SettlementShips[town] = value;
				}
				if (value.Count < 3)
				{
					List<SpaceShip> list2 = list.Where((SpaceShip s) => s.Culture == null || s.Culture == town.Culture).ToList();
					if (list2.Count == 0)
					{
						list2 = list;
					}
					while (value.Count < 3)
					{
						SpaceShip spaceShip = list2[(value.Count + num) % list2.Count];
						SpaceShip spaceShip2 = SpaceShip.CopyFrom(spaceShip);
						spaceShip2.BasePrisonerEscapeChance = spaceShip.BasePrisonerEscapeChance;
						spaceShip2.Location = town;
						value.Add(spaceShip2);
						num++;
					}
				}
			}
			Debug.Print("[SC Ships] Restocked " + num + " ships to minimum 3 per town.");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Ships] Restock failed: " + ex.Message);
		}
	}
}
