using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.NotableNames
{
	public sealed class ShotTrace : MissionLogic
	{
		private readonly HashSet<string> seen = new HashSet<string>();

		public override void OnAgentShootMissile(Agent shooter, EquipmentIndex index, Vec3 position, Vec3 velocity, Mat3 orientation, bool rigid, int missileIndex)
		{
			try
			{
				if (shooter == null || !shooter.IsMainAgent || index == EquipmentIndex.None || seen.Count >= 30)
				{
					return;
				}
				MissionWeapon missionWeapon = shooter.Equipment[index];
				ItemObject item = missionWeapon.Item;
				WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
				if (item != null && currentUsageItem != null && currentUsageItem.IsRangedWeapon && seen.Add(item.StringId))
				{
					WeakGameEntity weaponEntityFromEquipmentSlot = shooter.GetWeaponEntityFromEquipmentSlot(index);
					Vec3 vec;
					if (!weaponEntityFromEquipmentSlot.IsValid)
					{
						string stringId = item.StringId;
						vec = position;
						Debug.Print("[SC ShotTrace] " + stringId + " weapon entity missing; shot=" + vec.ToString());
						return;
					}
					MatrixFrame globalFrame = weaponEntityFromEquipmentSlot.GetGlobalFrame();
					Vec3 v = currentUsageItem.AmmoOffset;
					Vec3 vec2 = globalFrame.TransformToParent(in v);
					string[] array = new string[14]
					{
						"[SC ShotTrace] ", item.StringId, " callback=", null, null, null, null, null, null, null,
						null, null, null, null
					};
					vec = position;
					array[3] = vec.ToString();
					array[4] = " weapon=";
					vec = globalFrame.origin;
					array[5] = vec.ToString();
					array[6] = " localAmmo=";
					vec = v;
					array[7] = vec.ToString();
					array[8] = " legacyEntityCandidate=";
					vec = vec2;
					array[9] = vec.ToString();
					array[10] = " delta=";
					array[11] = (position - vec2).Length.ToString();
					array[12] = " velocity=";
					vec = velocity;
					array[13] = vec.ToString();
					Debug.Print(string.Concat(array));
				}
			}
			catch (Exception ex)
			{
				Debug.Print("[SC ShotTrace] " + ex.Message);
			}
		}
	}
}
