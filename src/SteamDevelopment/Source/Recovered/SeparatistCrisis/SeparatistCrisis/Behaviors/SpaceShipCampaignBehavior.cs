using System.Collections.Generic;
using Helpers;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.PartyVisuals;
using SeparatistCrisis.ShipMenu;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.Behaviors;

public class SpaceShipCampaignBehavior : CampaignBehaviorBase
{
	private SCCampaignObjectManager _objectManager;

	public SpaceShipCampaignBehavior()
	{
		_objectManager = SCCampaign.Current.CampaignObjectManager;
		DefaultShipAssignments.Instance = new DefaultShipAssignments
		{
			ObjectManager = _objectManager
		};
	}

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
		CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, OnNewGameCreated);
		CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, HourlyTickEvent);
		CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, DailyTickEvent);
		CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, WeeklyTickEvent);
	}

	public override void SyncData(IDataStore dataStore)
	{
	}

	private void OnSessionLaunched(CampaignGameStarter starter)
	{
		AddSettlementMenus(starter);
	}

	private void AddSettlementMenus(CampaignGameStarter starter)
	{
		starter.AddGameMenuOption("town", "mno_ship_exchange", "Shipyard", (MenuCallbackArgs args) =>
		{
			bool canPlayerDo = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(Settlement.CurrentSettlement, SettlementAccessModel.SettlementAction.Trade, out var disableOption, out var disabledText);
			args.optionLeaveType = GameMenuOption.LeaveType.Trade;
			return MenuHelper.SetOptionProperties(args, canPlayerDo, disableOption, disabledText);
		}, (MenuCallbackArgs args) =>
		{
			LocationEncounter locationEncounter = PlayerEncounter.LocationEncounter;
			ShipMenuHelper.OpenScreenAsShipMenuOfSettlement(MobileParty.MainParty, locationEncounter.Settlement);
		});
	}

	private void HourlyTickEvent()
	{
	}

	private void DailyTickEvent()
	{
	}

	private void WeeklyTickEvent()
	{
	}

	public void BuyShipFromSettlement(Settlement town, Hero hero, SpaceShip ship)
	{
		Dictionary<Settlement, MBList<SpaceShip>> settlementShips = SCCampaign.Current.CampaignObjectManager.SettlementShips;
		Dictionary<Hero, MBList<SpaceShip>> heroShips = SCCampaign.Current.CampaignObjectManager.HeroShips;
		int num = CalcShipBuyCost(ship, hero, town);
		if (hero.Gold < num)
		{
			return;
		}
		if (!heroShips.ContainsKey(hero))
		{
			heroShips.Add(hero, new MBList<SpaceShip>());
		}
		if (!heroShips[hero].Contains(ship))
		{
			if (!SCCampaign.Current.CampaignObjectManager.Contains<SpaceShip>(ship.StringId))
			{
				SCCampaign.Current.CampaignObjectManager.AddSpaceShip(ship);
			}
			if (settlementShips.TryGetValue(town, out var value))
			{
				value.Remove(ship);
			}
			ship.IsDocked = true;
			heroShips[hero].Add(ship);
			hero.ChangeHeroGold(-num);
			town?.Town.ChangeGold(num);
		}
	}

	public void SellShipToSettlement(Hero hero, Settlement town, SpaceShip ship)
	{
		Dictionary<Settlement, MBList<SpaceShip>> settlementShips = SCCampaign.Current.CampaignObjectManager.SettlementShips;
		Dictionary<Hero, MBList<SpaceShip>> heroShips = SCCampaign.Current.CampaignObjectManager.HeroShips;
		if (SCCampaign.Current.CampaignObjectManager.Contains<SpaceShip>(ship.StringId))
		{
			SCCampaign.Current.CampaignObjectManager.RemoveSpaceShip(ship);
		}
		if (heroShips.TryGetValue(hero, out var value))
		{
			value.Remove(ship);
		}
		if (!settlementShips.ContainsKey(town))
		{
			settlementShips.Add(town, new MBList<SpaceShip>());
		}
		ship.Location = town;
		ship.IsActive = false;
		ship.IsDocked = false;
		settlementShips[town].Add(ship);
		if (town != null && hero != null)
		{
			int num = CalcShipSellCost(ship, hero, town);
			hero.ChangeHeroGold((town.Town.Gold - num < 0) ? town.Town.Gold : num);
			town.Town.ChangeGold(-num);
		}
	}

	public int CalcShipBuyCost(SpaceShip ship, Hero hero, Settlement? town)
	{
		return ship?.BaseCost ?? 0;
	}

	public int CalcShipSellCost(SpaceShip ship, Hero hero, Settlement? town)
	{
		return ship?.BaseCost ?? 0;
	}

	public void MakeActiveShip(Hero hero, SpaceShip ship, Settlement town)
	{
		Dictionary<Hero, MBList<SpaceShip>> heroShips = SCCampaign.Current.CampaignObjectManager.HeroShips;
		if (!heroShips.ContainsKey(hero))
		{
			Debug.FailedAssert("Could not find the hero when trying to set an active ship!", "X:\\StarWarsOldnNew\\RC_Test\\SeparatistCrisis.Core\\SourceRecovery\\ConversionSource\\src\\Core\\Behaviors\\SpaceShipCampaignBehavior.cs", "MakeActiveShip", 176);
			return;
		}
		if (ship == null)
		{
			Debug.FailedAssert("The new active ship is null!", "X:\\StarWarsOldnNew\\RC_Test\\SeparatistCrisis.Core\\SourceRecovery\\ConversionSource\\src\\Core\\Behaviors\\SpaceShipCampaignBehavior.cs", "MakeActiveShip", 182);
			return;
		}
		MBList<SpaceShip> mBList = heroShips[hero];
		if (mBList != null && mBList.Contains(ship))
		{
			SpaceShip spaceShip = mBList.Find((SpaceShip e) => e.IsActive);
			if (spaceShip != null)
			{
				if (spaceShip == ship)
				{
					return;
				}
				spaceShip.IsActive = false;
				spaceShip.IsDocked = true;
				spaceShip.Location = town;
			}
			ship.IsActive = true;
			ship.IsDocked = false;
			ship.Location = null;
		}
		else
		{
			Debug.FailedAssert("Could not assign an active ship!", "X:\\StarWarsOldnNew\\RC_Test\\SeparatistCrisis.Core\\SourceRecovery\\ConversionSource\\src\\Core\\Behaviors\\SpaceShipCampaignBehavior.cs", "MakeActiveShip", 206);
		}
	}

	private void GenerateSettlementShips()
	{
		List<SpaceShip> list = new List<SpaceShip>();
		List<SpaceShip> list2 = new List<SpaceShip>();
		foreach (SpaceShip item in SpaceShip.All)
		{
			if (item.Culture != null)
			{
				list2.Add(item);
			}
			else
			{
				list.Add(item);
			}
		}
		MBFastRandom mBFastRandom = new MBFastRandom();
		foreach (Settlement item2 in Settlement.All)
		{
			if (!item2.IsTown)
			{
				continue;
			}
			MBList<SpaceShip> mBList = new MBList<SpaceShip>();
			int num = mBFastRandom.Next(1, 5);
			for (int i = 0; i < list2.Count; i++)
			{
				if (num <= 0)
				{
					break;
				}
				if (list2[i].Culture == item2.Culture && mBFastRandom.NextFloatRanged(0f, 1f) > 0.6f)
				{
					SpaceShip spaceShip = SpaceShip.CopyFrom(list2[i]);
					spaceShip.Location = item2;
					mBList.Add(spaceShip);
					num--;
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (num <= 0)
				{
					break;
				}
				if (mBFastRandom.NextFloatRanged(0f, 1f) > 0.8f)
				{
					SpaceShip spaceShip2 = SpaceShip.CopyFrom(list[j]);
					spaceShip2.Location = item2;
					mBList.Add(spaceShip2);
					num--;
				}
			}
			SCCampaign.Current.CampaignObjectManager.SettlementShips.Add(item2, mBList);
		}
	}

	private void UpdateActiveShips()
	{
		MBReadOnlyList<AssignedSpaceShip> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<AssignedSpaceShip>();
		foreach (AssignedSpaceShip item in objectTypeList)
		{
			Hero heroObject = item.Character.HeroObject;
			SpaceShip ship = item.Ship;
			SpaceShip spaceShip = SpaceShip.CopyFrom(ship);
			Dictionary<Hero, MBList<SpaceShip>> heroShips = _objectManager.HeroShips;
			if (heroShips.TryGetValue(heroObject, out var value))
			{
				if (value.Find((SpaceShip e) => e.IsActive) == null)
				{
					spaceShip.IsActive = true;
					_objectManager.AddSpaceShip(spaceShip);
					value.Add(spaceShip);
				}
			}
			else
			{
				heroShips.Add(heroObject, new MBList<SpaceShip>());
				spaceShip.IsActive = true;
				_objectManager.AddSpaceShip(spaceShip);
				heroShips[heroObject].Add(spaceShip);
			}
		}
	}

	private void OnNewGameCreated(CampaignGameStarter starter)
	{
		UpdateActiveShips();
		GenerateSettlementShips();
	}
}
