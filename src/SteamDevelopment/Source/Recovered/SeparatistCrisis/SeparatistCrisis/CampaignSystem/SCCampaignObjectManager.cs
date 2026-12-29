using System;
using System.Collections.Generic;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using TaleWorlds.SaveSystem.Load;

namespace SeparatistCrisis.CampaignSystem;

public class SCCampaignObjectManager
{
	private ISCCampaignObjectType[] _objects;

	private Dictionary<Type, uint> _objectTypesAndNextIds;

	[SaveableField(200)]
	private MBList<SpaceShip> _spaceShips;

	public MBReadOnlyList<SpaceShip> SpaceShips => _spaceShips;

	[SaveableProperty(101)]
	public Dictionary<Settlement, MBList<SpaceShip>> SettlementShips { get; private set; }

	[SaveableProperty(102)]
	public Dictionary<Hero, MBList<SpaceShip>> HeroShips { get; private set; }

	public SCCampaignObjectManager()
	{
		_objects = new ISCCampaignObjectType[1];
		_spaceShips = new MBList<SpaceShip>();
		SettlementShips = new Dictionary<Settlement, MBList<SpaceShip>>();
		HeroShips = new Dictionary<Hero, MBList<SpaceShip>>();
	}

	private void InitializeManagerObjectLists()
	{
		_objects[0] = new SCCampaignObjectType<SpaceShip>(_spaceShips);
		_objectTypesAndNextIds = new Dictionary<Type, uint>();
		ISCCampaignObjectType[] objects = _objects;
		foreach (ISCCampaignObjectType iSCCampaignObjectType in objects)
		{
			uint maxObjectSubId = iSCCampaignObjectType.GetMaxObjectSubId();
			if (_objectTypesAndNextIds.TryGetValue(iSCCampaignObjectType.ObjectClass, out var value))
			{
				if (value <= maxObjectSubId)
				{
					_objectTypesAndNextIds[iSCCampaignObjectType.ObjectClass] = maxObjectSubId + 1;
				}
			}
			else
			{
				_objectTypesAndNextIds.Add(iSCCampaignObjectType.ObjectClass, maxObjectSubId + 1);
			}
		}
	}

	[LoadInitializationCallback]
	private void OnLoad(MetaData metaData, ObjectLoadData objectLoadData)
	{
		_objects = new ISCCampaignObjectType[1];
	}

	public void PreAfterLoad()
	{
		ISCCampaignObjectType[] objects = _objects;
		foreach (ISCCampaignObjectType iSCCampaignObjectType in objects)
		{
			iSCCampaignObjectType.PreAfterLoad();
		}
	}

	public void AfterLoad()
	{
		ISCCampaignObjectType[] objects = _objects;
		foreach (ISCCampaignObjectType iSCCampaignObjectType in objects)
		{
			iSCCampaignObjectType.AfterLoad();
		}
	}

	public void InitializeOnLoad()
	{
		InitializeManagerObjectLists();
	}

	public void InitializeOnNewGame()
	{
		MBReadOnlyList<SpaceShip> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<SpaceShip>();
		foreach (SpaceShip item in objectTypeList)
		{
			_spaceShips.Add(item);
		}
		InitializeManagerObjectLists();
		InitializeCachedData();
	}

	private void InitializeCachedData()
	{
	}

	public void AddSpaceShip(SpaceShip ship)
	{
		ship.Id = new MBGUID(102u, SCCampaign.Current.CampaignObjectManager.GetNextUniqueObjectIdOfType<SpaceShip>());
		_spaceShips.Add(ship);
		OnItemAdded(SCCampaignObjects.SpaceShips, ship);
	}

	public void RemoveSpaceShip(SpaceShip ship)
	{
		_spaceShips.Remove(ship);
		OnItemRemoved(SCCampaignObjects.SpaceShips, ship);
	}

	private void OnItemAdded<T>(SCCampaignObjects targetList, T obj) where T : MBObjectBase
	{
		((SCCampaignObjectType<T>)_objects[(int)targetList])?.OnItemAdded(obj);
	}

	private void OnItemRemoved<T>(SCCampaignObjects targetList, T obj) where T : MBObjectBase
	{
		((SCCampaignObjectType<T>)_objects[(int)targetList])?.UnregisterItem(obj);
	}

	public T FindFirst<T>(Predicate<T> predicate) where T : MBObjectBase
	{
		ISCCampaignObjectType[] objects = _objects;
		foreach (ISCCampaignObjectType iSCCampaignObjectType in objects)
		{
			if (typeof(T) == iSCCampaignObjectType.ObjectClass)
			{
				T val = ((SCCampaignObjectType<T>)iSCCampaignObjectType).FindFirst(predicate);
				if (val != null)
				{
					return val;
				}
			}
		}
		return null;
	}

	public MBReadOnlyList<T> FindAll<T>(Predicate<T> predicate) where T : MBObjectBase
	{
		MBList<T> mBList = new MBList<T>();
		ISCCampaignObjectType[] objects = _objects;
		foreach (ISCCampaignObjectType iSCCampaignObjectType in objects)
		{
			if (typeof(T) == iSCCampaignObjectType.ObjectClass)
			{
				MBReadOnlyList<T> mBReadOnlyList = ((SCCampaignObjectType<T>)iSCCampaignObjectType).FindAll(predicate);
				if (mBReadOnlyList != null)
				{
					mBList.AddRange(mBReadOnlyList);
				}
			}
		}
		return mBList;
	}

	private uint GetNextUniqueObjectIdOfType<T>() where T : MBObjectBase
	{
		if (_objectTypesAndNextIds.TryGetValue(typeof(T), out var value))
		{
			_objectTypesAndNextIds[typeof(T)] = value + 1;
		}
		return value;
	}

	public T Find<T>(string id) where T : MBObjectBase
	{
		ISCCampaignObjectType[] objects = _objects;
		foreach (ISCCampaignObjectType iSCCampaignObjectType in objects)
		{
			if (iSCCampaignObjectType != null && typeof(T) == iSCCampaignObjectType.ObjectClass)
			{
				T val = ((SCCampaignObjectType<T>)iSCCampaignObjectType).Find(id);
				if (val != null)
				{
					return val;
				}
			}
		}
		return null;
	}

	public string FindNextUniqueStringId<T>(string id) where T : MBObjectBase
	{
		List<SCCampaignObjectType<T>> list = new List<SCCampaignObjectType<T>>();
		ISCCampaignObjectType[] objects = _objects;
		foreach (ISCCampaignObjectType iSCCampaignObjectType in objects)
		{
			if (iSCCampaignObjectType != null && typeof(T) == iSCCampaignObjectType.ObjectClass)
			{
				list.Add(iSCCampaignObjectType as SCCampaignObjectType<T>);
			}
		}
		return SCCampaignObjectType<T>.FindNextUniqueStringId(list, id);
	}

	public bool Contains<T>(string id) where T : MBObjectBase
	{
		ISCCampaignObjectType[] objects = _objects;
		foreach (ISCCampaignObjectType iSCCampaignObjectType in objects)
		{
			if (iSCCampaignObjectType != null && typeof(T) == iSCCampaignObjectType.ObjectClass)
			{
				T val = ((SCCampaignObjectType<T>)iSCCampaignObjectType).Find(id);
				if (val != null)
				{
					return true;
				}
			}
		}
		return false;
	}
}
