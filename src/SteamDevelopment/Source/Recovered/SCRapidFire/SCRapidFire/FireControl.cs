using System;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCRapidFire;

public static class FireControl
{
	internal sealed class Cadence
	{
		private ItemObject item;

		private int kind;

		private float heldSince = -1f;

		private float lastRelease = -1f;

		private float releaseAt = -1f;

		private bool issued;

		private bool readyPreviously;

		public void Reset()
		{
			item = null;
			kind = 0;
			Stop();
		}

		public void Stop()
		{
			heldSince = -1f;
			lastRelease = -1f;
			releaseAt = -1f;
			issued = false;
			readyPreviously = false;
		}

		public bool Release(Agent a, float now, bool holding, bool canRelease = true)
		{
			MissionWeapon wieldedWeapon = a.WieldedWeapon;
			if (wieldedWeapon.IsEmpty || wieldedWeapon.Item == null)
			{
				Reset();
				return false;
			}
			if (item != wieldedWeapon.Item)
			{
				Reset();
				item = wieldedWeapon.Item;
				kind = WeaponKind(item, wieldedWeapon.CurrentUsageItem);
			}
			if (!holding || kind == 0)
			{
				Stop();
				return false;
			}
			if (heldSince < 0f)
			{
				heldSince = now;
			}
			if (a.GetCurrentActionType(1) != Agent.ActionCodeType.ReadyRanged || a.GetCurrentActionStage(1) != Agent.ActionStage.AttackReady)
			{
				issued = false;
				readyPreviously = false;
				return false;
			}
			if (!readyPreviously)
			{
				readyPreviously = true;
				if (kind == 2)
				{
					float num = Math.Max(0f, Math.Min(1f, (now - heldSince) / 2.5f));
					releaseAt = now + 1.625f * (1f - num);
				}
				else
				{
					releaseAt = ((lastRelease < 0f) ? now : (lastRelease + Math.Max(0.15f, now - lastRelease) / 0.7f));
				}
			}
			if (issued)
			{
				return canRelease;
			}
			if (!canRelease || now < releaseAt)
			{
				return false;
			}
			issued = true;
			lastRelease = now;
			return true;
		}
	}

	private static Mission current;

	private static bool enabled;

	private static bool failed;

	private static bool vWasDown;

	private static float lastToggleTime = -10f;

	internal static readonly Agent.MovementControlFlag Attack = Agent.MovementControlFlag.AttackMask;

	private static readonly Cadence player = new Cadence();

	private static readonly string[] blocked = new string[11]
	{
		"pistol", "sniper", "launcher", "rocket", "missile", "bowcaster", "droideka", "dka_", "laat", "worn_galactic_blaster",
		"sidearm"
	};

	public static void Reset(Mission mission)
	{
		current = mission;
		enabled = false;
		failed = false;
		vWasDown = false;
		lastToggleTime = -10f;
		player.Reset();
	}

	public static bool IsActiveForAgent(Agent a)
	{
		if (!enabled || a == null || !a.IsActive())
		{
			return false;
		}
		return Kind(a) > 0;
	}

	internal static int WeaponKind(ItemObject item, WeaponComponentData usage)
	{
		if (item == null || usage == null || usage.WeaponClass != WeaponClass.Crossbow || usage.AmmoClass != WeaponClass.Bolt)
		{
			return 0;
		}
		string text = item.StringId.ToLowerInvariant();
		string text2 = (usage.ItemUsage ?? "").ToLowerInvariant();
		if (!text2.StartsWith("swsc_") && !text.StartsWith("swsc_"))
		{
			return 0;
		}
		string text3 = text + " " + item.Name.ToString().ToLowerInvariant() + " " + text2;
		for (int i = 0; i < blocked.Length; i++)
		{
			if (text3.Contains(blocked[i]))
			{
				return 0;
			}
		}
		if (text3.Contains("z_6") || text3.Contains("z6") || text3.Contains("gatling") || text3.Contains("gattling") || text3.Contains("rotary"))
		{
			return 2;
		}
		if (!text3.Contains("blaster") && !text3.Contains("rifle") && !text3.Contains("carbine") && !text3.Contains("repeater") && !text3.Contains("shotgun") && !text3.Contains("dc_15") && !text3.Contains("dc-15") && !text3.Contains("e_5") && !text3.Contains("e-5"))
		{
			return 0;
		}
		return 1;
	}

	internal static int Kind(Agent a)
	{
		if (a == null)
		{
			return 0;
		}
		MissionWeapon wieldedWeapon = a.WieldedWeapon;
		if (!wieldedWeapon.IsEmpty)
		{
			return WeaponKind(wieldedWeapon.Item, wieldedWeapon.CurrentUsageItem);
		}
		return 0;
	}

	public static void AfterControlTick()
	{
		if (failed)
		{
			return;
		}
		try
		{
			Mission mission = Mission.Current;
			if (mission == null || GameNetwork.IsMultiplayer)
			{
				return;
			}
			if (mission != current)
			{
				Reset(mission);
			}
			Agent mainAgent = mission.MainAgent;
			if (mainAgent == null || !mainAgent.IsActive() || mainAgent.IsAIControlled || !mainAgent.CombatActionsEnabled || mission.IsOrderMenuOpen)
			{
				vWasDown = Input.IsKeyDown(InputKey.V);
				player.Reset();
				return;
			}
			float currentTime = mission.CurrentTime;
			bool flag = Input.IsKeyDown(InputKey.V) || (mission.InputManager != null && mission.InputManager.IsKeyDown(InputKey.V));
			bool num = (flag && !vWasDown) || Input.IsKeyPressed(InputKey.V) || (mission.InputManager != null && mission.InputManager.IsKeyPressed(InputKey.V));
			vWasDown = flag;
			if (num && currentTime - lastToggleTime > 0.15f)
			{
				lastToggleTime = currentTime;
				if (Kind(mainAgent) == 0)
				{
					InformationManager.DisplayMessage(new InformationMessage("Rapid fire is available on eligible blasters."));
					return;
				}
				enabled = !enabled;
				player.Reset();
				InformationManager.DisplayMessage(new InformationMessage(enabled ? "Rapid fire: ON" : "Rapid fire: OFF"));
			}
			bool flag2 = (mainAgent.MovementFlags & Attack) != 0;
			bool flag3 = flag2 || Input.IsKeyDown(InputKey.LeftMouseButton) || (mission.InputManager != null && mission.InputManager.IsGameKeyDown(9));
			if (!enabled || !flag3)
			{
				player.Stop();
			}
			else if (player.Release(mainAgent, currentTime, holding: true, flag2))
			{
				mainAgent.MovementFlags &= ~Attack;
			}
		}
		catch (Exception ex)
		{
			enabled = false;
			failed = true;
			Debug.Print("[SC Rapid Fire] disabled for mission: " + ex.Message);
		}
	}
}
