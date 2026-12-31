using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.NotableNames
{
	public sealed class BoltVisibility : MissionLogic
	{
		private readonly HashSet<int> seen = new HashSet<int>();

		private float timer;

		private int reports;

		public override void OnMissionTick(float dt)
		{
			timer += dt;
			if (timer < 0.05f)
			{
				return;
			}
			timer = 0f;
			try
			{
				foreach (Mission.Missile missiles in Mission.MissilesList)
				{
					if (missiles == null || !seen.Add(missiles.Index))
					{
						continue;
					}
					ItemObject item = missiles.Weapon.Item;
					if (item == null || !item.StringId.StartsWith("blaster_bolt_", StringComparison.Ordinal))
					{
						continue;
					}
					GameEntity entity = missiles.Entity;
					if (!(entity == null))
					{
						entity.SetEnforcedMaximumLodLevel(0);
						entity.EntityFlags |= EntityFlags.NoOcclusionCulling;
						if (reports++ < 12)
						{
							Debug.Print("[SC BoltVisibility] LOD0 forced for " + item.StringId + " missile=" + missiles.Index);
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (reports++ < 12)
				{
					Debug.Print("[SC BoltVisibility] " + ex.Message);
				}
			}
		}

		public override void OnMissileRemoved(int missileIndex)
		{
			seen.Remove(missileIndex);
		}
	}
}
