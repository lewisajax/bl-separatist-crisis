using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCRapidFire;

public sealed class CloseRangeRapidAI : MissionLogic
{
	public override void OnAgentBuild(Agent a, Banner b)
	{
		base.OnAgentBuild(a, b);
		if (GameNetwork.IsMultiplayer || a == null || !a.IsHuman || !a.IsAIControlled || MBRandom.RandomFloat >= 0.25f)
		{
			return;
		}
		try
		{
			bool flag = false;
			for (int i = 0; i < 4; i++)
			{
				MissionWeapon missionWeapon = a.Equipment[(EquipmentIndex)i];
				if (!missionWeapon.IsEmpty && FireControl.WeaponKind(missionWeapon.Item, missionWeapon.CurrentUsageItem) > 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				a.AddComponent(new RapidAIComponent(a));
				a.SetHasOnAiInputSetCallback(value: true);
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Rapid AI] attachment skipped: " + ex.Message);
		}
	}
}
