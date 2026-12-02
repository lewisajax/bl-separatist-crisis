using Helpers;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.PartyVisuals;
using SeparatistCrisis.ShipMenu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using static Helpers.InventoryScreenHelper;

namespace SeparatistCrisis.Behaviors
{
    public class SpaceShipCampaignBehavior : CampaignBehaviorBase
    {
        SCCampaignObjectManager _objectManager;

        public SpaceShipCampaignBehavior() 
        {
            this._objectManager = SCCampaign.Current.CampaignObjectManager;
            DefaultShipAssignments assignments = new DefaultShipAssignments();
            assignments.ObjectManager = this._objectManager;
            DefaultShipAssignments.Instance = assignments;
        }

        public override void RegisterEvents()
        {
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
            CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
            CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, HourlyTickEvent);
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, DailyTickEvent);
            CampaignEvents.WeeklyTickEvent.AddNonSerializedListener(this, WeeklyTickEvent);
        }

        public override void SyncData(IDataStore dataStore)
        {
        }

        private void OnSessionLaunched(CampaignGameStarter starter)
        {
            this.AddSettlementMenus(starter);
        }

        private void AddSettlementMenus(CampaignGameStarter starter)
        {
            starter.AddGameMenuOption("town", "mno_ship_exchange", "Shipyard",
                (MenuCallbackArgs args) =>
                {
                    bool shouldBeDisabled;
                    TextObject disabledText;
                    bool canPlayerDo = Campaign.Current.Models.SettlementAccessModel.CanMainHeroDoSettlementAction(
                        Settlement.CurrentSettlement, SettlementAccessModel.SettlementAction.Trade, out shouldBeDisabled, out disabledText);

                    args.optionLeaveType = GameMenuOption.LeaveType.Trade;
                    return MenuHelper.SetOptionProperties(args, canPlayerDo, shouldBeDisabled, disabledText);
                },
                (MenuCallbackArgs args) =>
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
            // Need to refresh ships for sale in each town

        }

        public void BuyShipFromSettlement(Settlement town, Hero hero, SpaceShip ship)
        {
            Dictionary<Settlement, MBList<SpaceShip>> setts = SCCampaign.Current.CampaignObjectManager.SettlementShips;
            Dictionary<Hero, MBList<SpaceShip>> heroes = SCCampaign.Current.CampaignObjectManager.HeroShips;

            int buyCost = this.CalcShipBuyCost(ship, hero, town);
            if (hero.Gold < buyCost)
                return;

            if (!heroes.ContainsKey(hero))
                heroes.Add(hero, new MBList<SpaceShip>());

            if (heroes[hero].Contains(ship))
                return;

            if (!SCCampaign.Current.CampaignObjectManager.Contains<SpaceShip>(ship.StringId))
                SCCampaign.Current.CampaignObjectManager.AddSpaceShip(ship);

            if (setts.TryGetValue(town, out MBList<SpaceShip> settShips))
                settShips.Remove(ship);

            ship.IsDocked = true;
            heroes[hero].Add(ship);

            hero.ChangeHeroGold(-buyCost);
            town?.Town.ChangeGold(buyCost);
        }

        public void SellShipToSettlement(Hero hero, Settlement town, SpaceShip ship)
        {
            Dictionary<Settlement, MBList<SpaceShip>> setts = SCCampaign.Current.CampaignObjectManager.SettlementShips;
            Dictionary<Hero, MBList<SpaceShip>> heroes = SCCampaign.Current.CampaignObjectManager.HeroShips;

            if (SCCampaign.Current.CampaignObjectManager.Contains<SpaceShip>(ship.StringId))
                SCCampaign.Current.CampaignObjectManager.RemoveSpaceShip(ship);

            if (heroes.TryGetValue(hero, out MBList<SpaceShip> heroShips))
                heroShips.Remove(ship);

            // This shouldn't ever fire since we add all towns at the start of the game
            // Maybe we do something funky later on and need this then
            if (!setts.ContainsKey(town))
                setts.Add(town, new MBList<SpaceShip>());

            ship.Location = town;
            ship.IsActive = false; // Should be false anyways
            ship.IsDocked = false; 
            setts[town].Add(ship);

            if (town != null && hero != null)
            {
                int sellCost = this.CalcShipSellCost(ship, hero, town);
                hero.ChangeHeroGold(town.Town.Gold - sellCost < 0 ? town.Town.Gold : sellCost);
                town.Town.ChangeGold(-sellCost); // Checks for 0
            }
        }

        // Where we add on any modifiers
        public int CalcShipBuyCost(SpaceShip ship, Hero hero, Settlement? town)
        {
            if (ship == null) return 0;

            int baseCost = ship.BaseCost;
            return baseCost;
        }

        public int CalcShipSellCost(SpaceShip ship, Hero hero, Settlement? town)
        {
            if (ship == null) return 0;

            int baseCost = ship.BaseCost;
            return baseCost;
        }

        // When we want to set another ship that's owned by the hero as it's main ship.
        // The previous active ship will then be docked/moored at that planet
        public void MakeActiveShip(Hero hero, SpaceShip ship, Settlement town)
        {
            Dictionary<Hero, MBList<SpaceShip>> heroes = SCCampaign.Current.CampaignObjectManager.HeroShips;

            if (!heroes.ContainsKey(hero))
            {
                Debug.FailedAssert("Could not find the hero when trying to set an active ship!");
                return;
            }

            if (ship == null)
            {
                Debug.FailedAssert("The new active ship is null!");
                return;
            }

            MBList<SpaceShip> heroShips = heroes[hero];
            if (heroShips != null && heroShips.Contains(ship))
            {
                SpaceShip? prevActiveShip = heroShips.Find((e) => e.IsActive);
                if (prevActiveShip != null)
                {
                    if (prevActiveShip == ship)
                        return; // Shouldn't hit this but just in case the ui buttons bug out and allow it

                    prevActiveShip.IsActive = false;
                    prevActiveShip.IsDocked = true;
                    prevActiveShip.Location = town; // We store the previous active ship at the visited 
                }

                ship.IsActive = true;
                ship.IsDocked = false;
                ship.Location = null;
            } 
            else
            {
                Debug.FailedAssert("Could not assign an active ship!");
                return;
            }
        }

        private void GenerateSettlementShips()
        {
            // Now we do the ships that are for sale in towns
            List<SpaceShip> globalShips = new List<SpaceShip>();
            List<SpaceShip> cultureShips = new List<SpaceShip>();
            foreach (SpaceShip ship in SpaceShip.All)
            {
                if (ship.Culture != null)
                {
                    cultureShips.Add(ship);
                }
                else
                {
                    globalShips.Add(ship);
                }
            }

            MBFastRandom rand = new MBFastRandom();
            foreach (Settlement sett in Settlement.All)
            {
                // Go through each town and generate ships for sale.
                // First start with any ships with the towns culture
                // Then if there's still slots left, try to fill with global ships.
                if (sett.IsTown)
                {
                    MBList<SpaceShip> settShips = new MBList<SpaceShip>();

                    int numSlots = rand.Next(1, 5);
                    for (int i = 0; i < cultureShips.Count; i++)
                    {
                        if (numSlots <= 0) break;

                        if (cultureShips[i].Culture == sett.Culture)
                        {
                            if (rand.NextFloatRanged(0f, 1f) > .6f)
                            {
                                SpaceShip ship = SpaceShip.CopyFrom(cultureShips[i]);
                                ship.Location = sett;
                                settShips.Add(ship);
                                numSlots--;
                            }
                        }
                    }

                    for (int i = 0; i < globalShips.Count; i++)
                    {
                        if (numSlots <= 0) break;

                        if (rand.NextFloatRanged(0f, 1f) > .8f)
                        {
                            SpaceShip ship = SpaceShip.CopyFrom(globalShips[i]);
                            ship.Location = sett;
                            settShips.Add(ship);
                            numSlots--;
                        }
                    }

                    SCCampaign.Current.CampaignObjectManager.SettlementShips.Add(sett, settShips);
                }
            }
        }

        private void UpdateActiveShips()
        {
            // Get all the old assigned hero space ships and add them to our new system
            // We'll need to get rid of the AssignedSpaceShip stuff at some point
            // The player's ship will most likely have to be swapped out once they've chosen a culture
            MBReadOnlyList<AssignedSpaceShip> assignedHeroShips = MBObjectManager.Instance.GetObjectTypeList<AssignedSpaceShip>();
            foreach (AssignedSpaceShip assignedShip in assignedHeroShips)
            {
                Hero hero = assignedShip.Character.HeroObject;
                SpaceShip shipTemplate = assignedShip.Ship;
                SpaceShip newShip = SpaceShip.CopyFrom(shipTemplate);

                Dictionary<Hero, MBList<SpaceShip>> heroShips = this._objectManager.HeroShips;
                if (heroShips.TryGetValue(hero, out MBList<SpaceShip> ships))
                {
                    if (ships.Find(e => e.IsActive == true) == null)
                    {
                        newShip.IsActive = true;
                        this._objectManager.AddSpaceShip(newShip);
                        ships.Add(newShip);
                    }
                }
                else
                {
                    heroShips.Add(hero, new MBList<SpaceShip>());
                    newShip.IsActive = true;
                    this._objectManager.AddSpaceShip(newShip);
                    heroShips[hero].Add(newShip);
                }
            }
        }



        private void OnNewGameCreated(CampaignGameStarter starter)
        {
            this.UpdateActiveShips();
            this.GenerateSettlementShips();
        }
    }
}
