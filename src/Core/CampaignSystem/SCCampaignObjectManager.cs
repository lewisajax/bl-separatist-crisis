using SeparatistCrisis.ObjectTypes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using TaleWorlds.SaveSystem.Load;

namespace SeparatistCrisis.CampaignSystem
{
    public class SCCampaignObjectManager
    {
        private ISCCampaignObjectType[] _objects;
        private Dictionary<Type, uint> _objectTypesAndNextIds;

        [SaveableField(200)]
        private MBList<SpaceShip> _spaceShips;

        public MBReadOnlyList<SpaceShip> SpaceShips
        {
            get => (MBReadOnlyList<SpaceShip>)this._spaceShips;
        }

        [SaveableProperty(101)]
        public Dictionary<Settlement, MBList<SpaceShip>> SettlementShips { get; private set; }

        [SaveableProperty(102)]
        public Dictionary<Hero, MBList<SpaceShip>> HeroShips { get; private set; }

        public SCCampaignObjectManager()
        {
            this._objects = new ISCCampaignObjectType[1];
            this._spaceShips = new MBList<SpaceShip>();
            this.SettlementShips = new Dictionary<Settlement, MBList<SpaceShip>>();
            this.HeroShips = new Dictionary<Hero, MBList<SpaceShip>>();
        }

        private void InitializeManagerObjectLists()
        {
            this._objects[0] = (ISCCampaignObjectType)new SCCampaignObjectType<SpaceShip>((IEnumerable<SpaceShip>)this._spaceShips);
            this._objectTypesAndNextIds = new Dictionary<Type, uint>();
            foreach (ISCCampaignObjectType campaignObjectType in this._objects)
            {
                uint maxObjectSubId = campaignObjectType.GetMaxObjectSubId();
                uint num;
                if (this._objectTypesAndNextIds.TryGetValue(campaignObjectType.ObjectClass, out num))
                {
                    if (num <= maxObjectSubId)
                        this._objectTypesAndNextIds[campaignObjectType.ObjectClass] = maxObjectSubId + 1U;
                }
                else
                    this._objectTypesAndNextIds.Add(campaignObjectType.ObjectClass, maxObjectSubId + 1U);
            }
        }

        [LoadInitializationCallback]
        private void OnLoad(MetaData metaData, ObjectLoadData objectLoadData)
        {
            this._objects = new ISCCampaignObjectType[1];
        }

        public void PreAfterLoad()
        {
            foreach (ISCCampaignObjectType campaignObjectType in this._objects)
                campaignObjectType.PreAfterLoad();
        }

        public void AfterLoad()
        {
            foreach (ISCCampaignObjectType campaignObjectType in this._objects)
                campaignObjectType.AfterLoad();
        }

        public void InitializeOnLoad()
        {
            //foreach (SpaceShip ship in (List<SpaceShip>)this._spaceShips)
            //{
            //    ship.UpdateStuff(); // Most of the ship values are static atm but we have the option here to update anything on loading a saved game
            //}
            this.InitializeManagerObjectLists();
        }

        public void InitializeOnNewGame()
        {
            MBReadOnlyList<SpaceShip> spaceShipList = MBObjectManager.Instance.GetObjectTypeList<SpaceShip>();
            foreach (SpaceShip ship in spaceShipList)
            {
                this._spaceShips.Add(ship);
            }

            this.InitializeManagerObjectLists();
            this.InitializeCachedData();
        }

        private void InitializeCachedData()
        {
            //foreach (Settlement settlement in (List<Settlement>)Settlement.All)
            //{
            //    if (settlement.IsVillage)
            //        settlement.OwnerClan.OnBoundVillageAdded(settlement.Village);
            //}
        }

        // For when we add in new ships during the campaign
        public void AddSpaceShip(SpaceShip ship)
        {
            ship.Id = new MBGUID(SpaceShip.TYPE_ID, SCCampaign.Current.CampaignObjectManager.GetNextUniqueObjectIdOfType<SpaceShip>());
            this._spaceShips.Add(ship);
            this.OnItemAdded<SpaceShip>(SCCampaignObjects.SpaceShips, ship);
        }

        // We're not going to remove default ships as they are essentially templates for any unique ship
        public void RemoveSpaceShip(SpaceShip ship)
        {
            this._spaceShips.Remove(ship);
            this.OnItemRemoved<SpaceShip>(SCCampaignObjects.SpaceShips, ship);
        }

        private void OnItemAdded<T>(SCCampaignObjects targetList, T obj) where T : MBObjectBase
        {
            ((SCCampaignObjectType<T>)this._objects[(int)targetList])?.OnItemAdded(obj);
        }

        private void OnItemRemoved<T>(SCCampaignObjects targetList, T obj) where T : MBObjectBase
        {
            ((SCCampaignObjectType<T>)this._objects[(int)targetList])?.UnregisterItem(obj);
        }

        public T FindFirst<T>(Predicate<T> predicate) where T : MBObjectBase
        {
            foreach (ISCCampaignObjectType campaignObjectType in this._objects)
            {
                if (typeof(T) == campaignObjectType.ObjectClass)
                {
                    T first = ((SCCampaignObjectType<T>)campaignObjectType).FindFirst(predicate);
                    if ((object)first != null)
                        return first;
                }
            }
            return default(T);
        }

        public MBReadOnlyList<T> FindAll<T>(Predicate<T> predicate) where T : MBObjectBase
        {
            MBList<T> all1 = new MBList<T>();
            foreach (ISCCampaignObjectType campaignObjectType in this._objects)
            {
                if (typeof(T) == campaignObjectType.ObjectClass)
                {
                    MBReadOnlyList<T> all2 = ((SCCampaignObjectType<T>)campaignObjectType).FindAll(predicate);
                    if (all2 != null)
                        all1.AddRange((IEnumerable<T>)all2);
                }
            }
            return (MBReadOnlyList<T>)all1;
        }

        private uint GetNextUniqueObjectIdOfType<T>() where T : MBObjectBase
        {
            uint uniqueObjectIdOfType;
            if (this._objectTypesAndNextIds.TryGetValue(typeof(T), out uniqueObjectIdOfType))
                this._objectTypesAndNextIds[typeof(T)] = uniqueObjectIdOfType + 1U;
            return uniqueObjectIdOfType;
        }

        public T Find<T>(string id) where T : MBObjectBase
        {
            foreach (ISCCampaignObjectType campaignObjectType in this._objects)
            {
                if (campaignObjectType != null && typeof(T) == campaignObjectType.ObjectClass)
                {
                    T obj = ((SCCampaignObjectType<T>)campaignObjectType).Find(id);
                    if ((object)obj != null)
                        return obj;
                }
            }
            return default(T);
        }

        public string FindNextUniqueStringId<T>(string id) where T : MBObjectBase
        {
            List<SCCampaignObjectType<T>> lists = new List<SCCampaignObjectType<T>>();
            foreach (ISCCampaignObjectType campaignObjectType in this._objects)
            {
                if (campaignObjectType != null && typeof(T) == campaignObjectType.ObjectClass)
                    lists.Add(campaignObjectType as SCCampaignObjectType<T>);
            }
            return SCCampaignObjectType<T>.FindNextUniqueStringId(lists, id);
        }

        public bool Contains<T>(string id) where T : MBObjectBase
        {
            foreach (ISCCampaignObjectType campaignObjectType in this._objects)
            {
                if (campaignObjectType != null && typeof(T) == campaignObjectType.ObjectClass)
                {
                    T obj = ((SCCampaignObjectType<T>)campaignObjectType).Find(id);
                    if ((object)obj != null)
                        return true;
                }
            }
            return false;
        }

    }
}
