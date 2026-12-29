using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SandBox.Tournaments.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.ForceTroops;

internal sealed class ForceAI : MissionLogic
{
	internal static MethodInfo Cast;

	private readonly Dictionary<Agent, float> ready = new Dictionary<Agent, float>();

	private float nextScan;

	public static void Attach(Mission mission, ref IEnumerable<MissionBehavior> __2, string missionName)
	{
		if ((missionName == null || !missionName.StartsWith("Tournament")) && !TournamentForceDisabled(mission) && !GameNetwork.IsMultiplayer && mission != null && __2 != null)
		{
			List<MissionBehavior> list = __2.ToList();
			if (mission.GetMissionBehavior<ForceAI>() == null && !list.Any((MissionBehavior b) => b is ForceAI))
			{
				list.Add(new ForceAI());
			}
			__2 = list;
		}
	}

	private bool Live(Agent a)
	{
		if (a != null && a.IsHuman && a.IsActive() && a.Health >= 1f)
		{
			return !a.IsFadingOut();
		}
		return false;
	}

	public override void OnMissionTick(float dt)
	{
		if (TournamentForceDisabled(Mission) || Mission == null || Mission.MissionEnded || Mission.IsMissionEnding || Mission.MissionIsEnding || Mission.Mode != MissionMode.Battle || Mission.CurrentTime < nextScan)
		{
			return;
		}
		nextScan = Mission.CurrentTime + 0.5f;
		Agent[] array = ready.Keys.Where((Agent a2) => !Live(a2)).ToArray();
		foreach (Agent key in array)
		{
			ready.Remove(key);
		}
		array = Mission.Agents.ToArray();
		foreach (Agent a in array)
		{
			CharacterObject characterObject = a.Character as CharacterObject;
			if (!a.IsAIControlled || !Live(a) || a.Team == null || !Recruitment.Force(characterObject))
			{
				continue;
			}
			if (!ready.TryGetValue(a, out var value))
			{
				ready[a] = Mission.CurrentTime + 2f + MBRandom.RandomFloat * 5f;
			}
			else
			{
				if (value > Mission.CurrentTime)
				{
					continue;
				}
				int num2 = ((characterObject.StringId.StartsWith("sc_sith_") && characterObject.Tier >= 3) ? ((!characterObject.StringId.Contains("consular") && !characterObject.StringId.Contains("master")) ? 1 : 2) : 0);
				float radius = ((num2 == 0) ? 15f : 8f);
				if (Mission.GetNearbyAgents(a.Position.AsVec2, radius, new MBList<Agent>()).FirstOrDefault((Agent e) => Live(e) && e.Team != null && a.IsEnemyOf(e) && Vec3.DotProduct(a.LookDirection, (e.Position - a.Position).NormalizedCopy()) > 0.86f) == null)
				{
					ready[a] = Mission.CurrentTime + 1f;
					continue;
				}
				try
				{
					int num3 = (int)Cast.Invoke(null, new object[4]
					{
						Mission,
						a,
						num2,
						(characterObject.Tier < 3) ? 0.35f : (0.65f + 0.08f * (float)characterObject.Tier)
					});
					ready[a] = Mission.CurrentTime + ((num3 > 0) ? (Math.Max(10f, 28f - (float)characterObject.Tier * 2f) + MBRandom.RandomFloat * 3f) : 1f);
				}
				catch (Exception ex)
				{
					ready[a] = float.MaxValue;
					Debug.Print("[SC Force Troops] AI power error: " + ex, 0, Debug.DebugColor.Red);
				}
			}
		}
	}

	protected override void OnEndMission()
	{
		ready.Clear();
		base.OnEndMission();
	}

	private static bool TournamentForceDisabled(Mission mission)
	{
		if (mission == null)
		{
			return false;
		}
		return mission.GetMissionBehavior<TournamentBehavior>() != null;
	}
}
