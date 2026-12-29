using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.CampaignSystem;

public class SCCampaignObjectType<T> : ISCCampaignObjectType, IEnumerable, IEnumerable<T> where T : MBObjectBase
{
	private readonly IEnumerable<T> _registeredObjects;

	public uint MaxCreatedPostfixIndex { get; private set; }

	Type ISCCampaignObjectType.ObjectClass => typeof(T);

	public SCCampaignObjectType(IEnumerable<T> registeredObjects)
	{
		_registeredObjects = registeredObjects;
		foreach (T registeredObject in _registeredObjects)
		{
			(string, uint) idParts = GetIdParts(registeredObject.StringId);
			if (idParts.Item2 > MaxCreatedPostfixIndex)
			{
				MaxCreatedPostfixIndex = idParts.Item2;
			}
		}
	}

	public void PreAfterLoad()
	{
		foreach (T item in _registeredObjects.ToList())
		{
			item.PreAfterLoadInternal();
		}
	}

	public void AfterLoad()
	{
		foreach (T item in _registeredObjects.ToList())
		{
			item.IsReady = true;
			item.AfterLoadInternal();
		}
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return _registeredObjects.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _registeredObjects.GetEnumerator();
	}

	public uint GetMaxObjectSubId()
	{
		uint num = 0u;
		foreach (T registeredObject in _registeredObjects)
		{
			if (registeredObject.Id.SubId > num)
			{
				num = registeredObject.Id.SubId;
			}
		}
		return num;
	}

	public void OnItemAdded(T item)
	{
		(string, uint) idParts = GetIdParts(item.StringId);
		if (idParts.Item2 > MaxCreatedPostfixIndex)
		{
			MaxCreatedPostfixIndex = idParts.Item2;
		}
		RegisterItem(item);
	}

	private void RegisterItem(T item)
	{
		item.IsReady = true;
	}

	public void UnregisterItem(T item)
	{
		item.IsReady = false;
	}

	public T Find(string id)
	{
		foreach (T registeredObject in _registeredObjects)
		{
			if (registeredObject.StringId == id)
			{
				return registeredObject;
			}
		}
		return null;
	}

	public T FindFirst(Predicate<T> predicate)
	{
		foreach (T registeredObject in _registeredObjects)
		{
			if (predicate(registeredObject))
			{
				return registeredObject;
			}
		}
		return null;
	}

	public MBReadOnlyList<T> FindAll(Predicate<T> predicate)
	{
		MBList<T> mBList = new MBList<T>();
		foreach (T registeredObject in _registeredObjects)
		{
			if (predicate == null || predicate(registeredObject))
			{
				mBList.Add(registeredObject);
			}
		}
		return mBList;
	}

	public static string FindNextUniqueStringId(List<SCCampaignObjectType<T>> lists, string id)
	{
		if (!Exist(lists, id))
		{
			return id;
		}
		(string, uint) idParts = GetIdParts(id);
		return idParts.Item1 + (MathF.Max(idParts.Item2, lists.Max((SCCampaignObjectType<T> x) => x.MaxCreatedPostfixIndex)) + 1);
	}

	private static (string str, uint number) GetIdParts(string stringId)
	{
		int num = stringId.Length - 1;
		while (num > 0 && char.IsDigit(stringId[num]))
		{
			num--;
		}
		string item = stringId.Substring(0, num + 1);
		uint result = 0u;
		if (num < stringId.Length - 1)
		{
			uint.TryParse(stringId.Substring(num + 1, stringId.Length - num - 1), out result);
		}
		int item2 = (int)result;
		return (str: item, number: (uint)item2);
	}

	private static bool Exist(List<SCCampaignObjectType<T>> lists, string id)
	{
		foreach (SCCampaignObjectType<T> list in lists)
		{
			if (list.Find(id) != null)
			{
				return true;
			}
		}
		return false;
	}
}
