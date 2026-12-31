using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.CityServices
{
	public sealed class AchievementMission : MissionBehavior
	{
		private readonly HashSet<Agent> counted = new HashSet<Agent>();

		private readonly HashSet<Agent> funnyCounted = new HashSet<Agent>();

		private readonly Dictionary<Agent, int> sithKnightKills = new Dictionary<Agent, int>();

		public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

		private static bool IsDroid(Agent agent)
		{
			string text = (agent.Character?.StringId ?? "").ToLowerInvariant();
			string text2 = (agent.Monster?.StringId ?? "").ToLowerInvariant();
			if (!text.Contains("droid") && !text.Contains("droideka") && !text.Contains("_b1_") && !text.Contains("_b2_") && !text.Contains("_bx_") && !text2.Contains("droid"))
			{
				return text2.Contains("droideka");
			}
			return true;
		}

		private void FunnyKills(GalacticAchievements a, Agent victim, Agent killer, AgentState state)
		{
			if (a == null || MobileParty.MainParty?.MapEvent == null || victim == null || killer == null || !victim.IsHuman || !killer.IsHuman || !killer.IsEnemyOf(victim) || state != AgentState.Killed || (killer != Agent.Main && killer.Origin?.BattleCombatant != MobileParty.MainParty.Party) || !funnyCounted.Add(victim))
			{
				return;
			}
			string obj = killer.Character?.StringId ?? "";
			string text = victim.Character?.StringId ?? "";
			if (IsDroid(killer) && text == "sc_jedi_knight")
			{
				a.Add("droid_jedi_knight");
			}
			if (IsDroid(killer) && text == "sc_sith_knight")
			{
				a.Add("droid_sith_knight");
			}
			if (obj == "sc_sith_knight" && text == "sc_jedi_padawan")
			{
				sithKnightKills.TryGetValue(killer, out var value);
				value = (sithKnightKills[killer] = value + 1);
				if (value == 3)
				{
					a.Add("sith_three_padawans");
				}
			}
			if (obj == "sc_jedi_padawan" && text == "sc_sith_master")
			{
				a.Add("padawan_sith_master");
			}
		}

		public override void OnAgentRemoved(Agent victim, Agent killer, AgentState state, KillingBlow blow)
		{
			try
			{
				GalacticAchievements current = GalacticAchievements.Current;
				FunnyKills(current, victim, killer, state);
				if (current == null || MobileParty.MainParty?.MapEvent == null || victim == null || killer == null || killer != Agent.Main || !victim.IsHuman || !killer.IsEnemyOf(victim) || (state != AgentState.Killed && state != AgentState.Unconscious) || !counted.Add(victim))
				{
					return;
				}
				current.Add("kills");
				string text = (victim.Character?.StringId ?? "").ToLowerInvariant();
				string text2 = (victim.Monster?.StringId ?? "").ToLowerInvariant();
				if (text.Contains("droid") || text.Contains("droideka") || text.Contains("_b1_") || text.Contains("_b2_") || text.Contains("_bx_") || text2.Contains("droid") || text2.Contains("droideka"))
				{
					current.Add("droids");
				}
				if (killer.MountAgent != null)
				{
					current.Add("mounted");
					switch (killer.MountAgent.Monster?.StringId ?? "")
					{
					case "sw_atst":
					case "swsc_barc_speeder_monster":
					case "swsc_laat_monster":
						current.Add("vehiclekills");
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.Print("[SC Achievements] Mission: " + ex.Message);
			}
		}
	}
}
