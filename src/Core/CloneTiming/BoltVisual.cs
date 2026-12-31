using System;
using System.IO;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.CloneTiming
{
	public sealed class BoltVisual : MissionLogic
	{
		private int reports;

		private void Log(string s)
		{
			if (reports++ < 32)
			{
				try
				{
					File.AppendAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "SW_Pose6.log"), string.Concat(DateTime.UtcNow, " ", s, Environment.NewLine));
				}
				catch
				{
				}
			}
		}

		private static Vec3 Map(MatrixFrame f, Vec3 p)
		{
			return f.origin + f.rotation.s * p.x + f.rotation.f * p.y + f.rotation.u * p.z;
		}

		public override void OnAgentShootMissile(Agent a, EquipmentIndex slot, Vec3 pos, Vec3 vel, Mat3 orient, bool rigid, int index)
		{
			try
			{
				if (a == null)
				{
					return;
				}
				EquipmentIndex primaryWieldedItemIndex = a.GetPrimaryWieldedItemIndex();
				if (primaryWieldedItemIndex >= EquipmentIndex.WeaponItemBeginSlot)
				{
					slot = primaryWieldedItemIndex;
				}
				if (slot < EquipmentIndex.WeaponItemBeginSlot)
				{
					return;
				}
				ItemObject item = a.Equipment[slot].Item;
				if (item == null || !(item.StringId == "swsc_quarren_spear_blaster"))
				{
					return;
				}
				int eventIdFromString = SoundEvent.GetEventIdFromString("swsc/blaster_test/fire");
				if (eventIdFromString >= 0)
				{
					SoundEvent soundEvent = SoundEvent.CreateEvent(eventIdFromString, Mission.Scene);
					if (soundEvent != null && soundEvent.IsValid)
					{
						Log("Quarren sound played=" + soundEvent.PlayInPosition(pos));
					}
				}
			}
			catch (Exception ex)
			{
				Log(ex.ToString());
			}
		}
	}
}
