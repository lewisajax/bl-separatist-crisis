using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.CampaignSystem
{
    public class SCCampaignObjectType<T> :
      ISCCampaignObjectType,
      IEnumerable,
      IEnumerable<T>
      where T : MBObjectBase
    {
        private readonly IEnumerable<T> _registeredObjects;

        public uint MaxCreatedPostfixIndex { get; private set; }

        public SCCampaignObjectType(IEnumerable<T> registeredObjects)
        {
            this._registeredObjects = registeredObjects;
            foreach (T registeredObject in this._registeredObjects)
            {
                (string str, uint number) idParts = SCCampaignObjectType<T>.GetIdParts(registeredObject.StringId);
                if (idParts.number > this.MaxCreatedPostfixIndex)
                    this.MaxCreatedPostfixIndex = idParts.number;
            }
        }

        Type ISCCampaignObjectType.ObjectClass => typeof(T);

        public void PreAfterLoad()
        {
            foreach (T obj in this._registeredObjects.ToList<T>())
                obj.PreAfterLoadInternal();
        }

        public void AfterLoad()
        {
            foreach (T obj in this._registeredObjects.ToList<T>())
            {
                obj.IsReady = true;
                obj.AfterLoadInternal();
            }
        }

        IEnumerator<T> IEnumerable<T>.GetEnumerator() => this._registeredObjects.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator()
        {
            return (IEnumerator)this._registeredObjects.GetEnumerator();
        }

        public uint GetMaxObjectSubId()
        {
            uint maxObjectSubId = 0;
            foreach (T registeredObject in this._registeredObjects)
            {
                if (registeredObject.Id.SubId > maxObjectSubId)
                    maxObjectSubId = registeredObject.Id.SubId;
            }
            return maxObjectSubId;
        }

        public void OnItemAdded(T item)
        {
            (string str, uint number) idParts = SCCampaignObjectType<T>.GetIdParts(item.StringId);
            if (idParts.number > this.MaxCreatedPostfixIndex)
                this.MaxCreatedPostfixIndex = idParts.number;
            this.RegisterItem(item);
        }

        private void RegisterItem(T item) => item.IsReady = true;

        public void UnregisterItem(T item) => item.IsReady = false;

        public T Find(string id)
        {
            foreach (T registeredObject in this._registeredObjects)
            {
                if (registeredObject.StringId == id)
                    return registeredObject;
            }
            return default(T);
        }

        public T FindFirst(Predicate<T> predicate)
        {
            foreach (T registeredObject in this._registeredObjects)
            {
                if (predicate(registeredObject))
                    return registeredObject;
            }
            return default(T);
        }

        public MBReadOnlyList<T> FindAll(Predicate<T> predicate)
        {
            MBList<T> all = new MBList<T>();
            foreach (T registeredObject in this._registeredObjects)
            {
                if (predicate == null || predicate(registeredObject))
                    all.Add(registeredObject);
            }
            return (MBReadOnlyList<T>)all;
        }

        public static string FindNextUniqueStringId(
          List<SCCampaignObjectType<T>> lists,
          string id)
        {
            if (!SCCampaignObjectType<T>.Exist(lists, id))
                return id;
            (string str, uint number) idParts = SCCampaignObjectType<T>.GetIdParts(id);
            return idParts.str + (object)(TaleWorlds.Library.MathF.Max(idParts.number, lists.Max<SCCampaignObjectType<T>, uint>((Func<SCCampaignObjectType<T>, uint>)(x => x.MaxCreatedPostfixIndex))) + 1U);
        }

        private static (string str, uint number) GetIdParts(string stringId)
        {
            int index = stringId.Length - 1;
            while (index > 0 && char.IsDigit(stringId[index]))
                --index;
            string str = stringId.Substring(0, index + 1);
            uint result = 0;
            if (index < stringId.Length - 1)
                uint.TryParse(stringId.Substring(index + 1, stringId.Length - index - 1), out result);
            int num = (int)result;
            return (str, (uint)num);
        }

        private static bool Exist(
          List<SCCampaignObjectType<T>> lists,
          string id)
        {
            foreach (SCCampaignObjectType<T> list in lists)
            {
                if ((object)list.Find(id) != null)
                    return true;
            }
            return false;
        }
    }
}
