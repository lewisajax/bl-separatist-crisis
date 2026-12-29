using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Behaviors;

public static class SCFactionShipRefresh
{
	public static void Refresh()
	{
		SCCampaignObjectManager campaignObjectManager = SCCampaign.Current.CampaignObjectManager;
		foreach (AssignedSpaceShip objectType in MBObjectManager.Instance.GetObjectTypeList<AssignedSpaceShip>())
		{
			Hero hero = objectType.Character?.HeroObject;
			SpaceShip ship = objectType.Ship;
			if (hero == null || hero == Hero.MainHero || hero.Clan == null || ship == null || !ship.StringId.StartsWith("sc_fleet_"))
			{
				continue;
			}
			Kingdom kingdom = hero.Clan.Kingdom;
			string text = kingdom?.StringId;
			string text2 = hero.Clan.Culture?.StringId;
			int num;
			switch (text)
			{
			default:
				num = ((kingdom == null && text2 == "republic") ? 1 : 0);
				break;
			case "galactic_republic":
			case "corellia":
			case "mon_cala":
				num = 1;
				break;
			}
			bool flag = (byte)num != 0;
			int num2;
			switch (text)
			{
			default:
				num2 = ((kingdom == null && text2 == "separatist") ? 1 : 0);
				break;
			case "separatist":
			case "techno_union":
			case "trade_federation":
			case "jabiim":
				num2 = 1;
				break;
			}
			bool flag2 = (byte)num2 != 0;
			if ((!flag && !flag2) || ship.Culture?.StringId != (flag ? "republic" : "separatist") || !campaignObjectManager.HeroShips.TryGetValue(hero, out MBList<SpaceShip> value))
			{
				continue;
			}
			SpaceShip spaceShip = null;
			foreach (SpaceShip item in value)
			{
				if (item != null && item.IsActive)
				{
					if (item.Mesh == "v_wing" || item.Mesh == "x_wing" || item.Mesh == "z_wing" || (item.Culture != null && item.Culture.StringId != (flag ? "republic" : "separatist") && item.Mesh.StartsWith("sc_map_fleet_")))
					{
						spaceShip = item;
					}
					break;
				}
			}
			if (spaceShip != null)
			{
				SpaceShip spaceShip2 = SpaceShip.CopyFrom(ship);
				campaignObjectManager.AddSpaceShip(spaceShip2);
				value.Add(spaceShip2);
				spaceShip.IsActive = false;
				spaceShip2.IsActive = true;
			}
		}
	}
}
