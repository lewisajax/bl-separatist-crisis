using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.BlasterCooldownFx;

public sealed class BlasterCooldownSoundOnly : MissionBehavior
{
	private sealed class ReloadState
	{
		public string ItemId = "";

		public bool WasReloading;
	}

	private const string Hiss = "swsc/blaster/cooldown";

	private static readonly HashSet<string> SupportedWeapons = new HashSet<string>(StringComparer.Ordinal)
	{
		"swsc_test_blaster", "swsc_ee_4_blaster_carbine", "swsc_slavemaster_stun_carbine", "swsc_mk_ii_paladin_blaster_rifle", "swsc_il_25x_blaster", "swsc_dlt_19x_sniper_rifle", "swsc_dh_447_sniper_rifle", "swsc_shadow_repeater", "swsc_ee_3_blaster_carbine", "swsc_dl_18_pistol",
		"swsc_geonosian_sonic_blaster", "swsc_lj_50_concussion_rifle", "swsc_mon_calamari_spear_blaster", "swsc_q2_blaster_pistol", "swsc_quarren_spear_blaster", "swsc_relby_k23_blaster_pistol", "swsc_sci_fi_blaster_rifle", "swsc_worn_galactic_blaster"
	};

	private readonly Dictionary<Agent, ReloadState> _states = new Dictionary<Agent, ReloadState>();

	private readonly List<Agent> _obsoleteAgents = new List<Agent>();

	private int _soundId = -2;

	private float _cleanupTimer;

	public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

	private static bool IsReload(Agent agent, int channel)
	{
		try
		{
			ActionIndexCache currentAction = agent.GetCurrentAction(channel);
			string text = ((currentAction.Index >= 0) ? (currentAction.GetName() ?? "") : "");
			return text.IndexOf("_reload", StringComparison.OrdinalIgnoreCase) >= 0 && text.IndexOf("reload_continue", StringComparison.OrdinalIgnoreCase) < 0;
		}
		catch
		{
			return false;
		}
	}

	public override void OnMissionTick(float deltaTime)
	{
		Mission mission = Mission;
		if (mission == null || mission.Scene == null || mission.MissionEnded || mission != Mission.Current || mission.IsMissionEnding || mission.MissionIsEnding || deltaTime <= 0f)
		{
			return;
		}
		foreach (Agent agent in mission.Agents)
		{
			if (agent == null || !agent.IsActive() || agent.Equipment == null || agent.Mission != mission || !agent.IsHuman || agent.IsFadingOut())
			{
				continue;
			}
			ItemObject item;
			try
			{
				item = agent.WieldedWeapon.Item;
			}
			catch
			{
				continue;
			}
			if (item == null || !SupportedWeapons.Contains(item.StringId))
			{
				continue;
			}
			if (!_states.TryGetValue(agent, out var value))
			{
				value = new ReloadState();
				_states[agent] = value;
			}
			if (value.ItemId != item.StringId)
			{
				value.ItemId = item.StringId;
				value.WasReloading = false;
			}
			bool flag = IsReload(agent, 0) || IsReload(agent, 1);
			bool num = flag && !value.WasReloading;
			value.WasReloading = flag;
			if (!num)
			{
				continue;
			}
			try
			{
				if (_soundId == -2)
				{
					_soundId = SoundEvent.GetEventIdFromString("swsc/blaster/cooldown");
				}
				if (_soundId >= 0)
				{
					Vec3 chestGlobalPosition = agent.GetChestGlobalPosition();
					mission.MakeSound(_soundId, chestGlobalPosition, soundCanBePredicted: false, isReliable: false, -1, -1);
				}
			}
			catch
			{
			}
		}
		_cleanupTimer += deltaTime;
		if (!(_cleanupTimer >= 5f))
		{
			return;
		}
		_cleanupTimer = 0f;
		_obsoleteAgents.Clear();
		foreach (KeyValuePair<Agent, ReloadState> state in _states)
		{
			if (state.Key == null || !state.Key.IsActive())
			{
				_obsoleteAgents.Add(state.Key);
			}
		}
		foreach (Agent obsoleteAgent in _obsoleteAgents)
		{
			_states.Remove(obsoleteAgent);
		}
	}

	protected override void OnEndMission()
	{
		BlasterScorch.Detach(Mission);
		base.OnEndMission();
	}

	public override void OnMissionStateDeactivated()
	{
		_states.Clear();
		base.OnMissionStateDeactivated();
	}
}
