using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest;

internal sealed class FirstBattleGuide : MissionLogic
{
	private static bool acknowledged;

	private static readonly string Marker = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SeparatistCrisis", "battle-guide-v1.acknowledged");

	private float readyTime;

	private bool offered;

	private bool excluded;

	private static bool HasAcknowledged()
	{
		if (acknowledged)
		{
			return true;
		}
		try
		{
			acknowledged = File.Exists(Marker);
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Battle Guide] Read acknowledgement: " + ex.Message);
		}
		return acknowledged;
	}

	private static bool IsShaderWarmup()
	{
		Type type = AccessTools.TypeByName("SeparatistCrisis.ShaderSync.CrisisWarmupManager");
		FieldInfo fieldInfo = ((type == null) ? null : AccessTools.Field(type, "Active"));
		bool flag = default;
		int num;
		if (fieldInfo != null)
		{
			object value = fieldInfo.GetValue(null);
			if (value is bool)
			{
				flag = (bool)value;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		return (byte)((uint)num & (flag ? 1u : 0u)) != 0;
	}

	private static string ForceWheelKey()
	{
		try
		{
			GameKey gameKey = HotKeyManager.GetCategory("SCCombatHotKeyCategory")?.GetGameKey(37);
			if (gameKey != null)
			{
				return gameKey.KeyboardKey.InputKey.ToString();
			}
		}
		catch
		{
		}
		return "C";
	}

	private static void Acknowledge()
	{
		acknowledged = true;
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(Marker));
			File.WriteAllText(Marker, "Acknowledged");
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Battle Guide] Save acknowledgement: " + ex.Message);
		}
	}

	internal static void Attach(Mission mission)
	{
		if (mission != null && !GameNetwork.IsMultiplayer && !HasAcknowledged() && mission.GetMissionBehavior<FirstBattleGuide>() == null)
		{
			mission.AddMissionBehavior(new FirstBattleGuide());
		}
	}

	public override void OnMissionTick(float dt)
	{
		if (offered || excluded || HasAcknowledged())
		{
			return;
		}
		try
		{
			if (IsShaderWarmup())
			{
				excluded = true;
				return;
			}
			if (Mission.CurrentState != Mission.State.Continuing || Mission.Mode != MissionMode.Battle || Mission.MainAgent == null || !Mission.MainAgent.IsActive() || !Mission.MainAgent.IsPlayerControlled || Mission.PlayerTeam == null || Mission.PlayerEnemyTeam == null || Mission.IsOrderMenuOpen || Mission.GetMissionBehavior<MissionCombatantsLogic>() == null || InformationManager.IsAnyInquiryActive())
			{
				readyTime = 0f;
				return;
			}
			readyTime += dt;
			if (!(readyTime < 0.75f))
			{
				string text = "FORCE POWERS\nHold " + ForceWheelKey() + " to open the ability wheel, aim at a power and release to select. Press B to cast. Learn powers from a Force trainer.\n\nAUTOMATIC FIRE\nPress V to switch eligible blasters between semi-auto and full-auto. Hold attack to fire continuously.\n\nDROIDEKA\nWhile controlling a Droideka, press J to fold into rolling mode. Press J again to unfold and fight.\n\nJETPACK\nEquip a jetpack. Hold R to ascend, release to hover, press R again to descend. Steer with W/A/S/D. Land to recharge.";
				offered = true;
				InformationManager.ShowInquiry(new InquiryData("Separatist Crisis | Battle Controls", text, isAffirmativeOptionShown: true, isNegativeOptionShown: false, "Understood", "", Acknowledge, null), pauseGameActiveState: true);
				Debug.Print("[SC Battle Guide] Shown in first real battle.");
			}
		}
		catch (Exception ex)
		{
			excluded = true;
			Debug.Print("[SC Battle Guide] " + ex);
		}
	}
}
