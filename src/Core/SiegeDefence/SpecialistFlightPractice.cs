using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.SiegeDefence
{
	internal sealed class SpecialistFlightPractice : MissionLogic
	{
		private float elapsed;

		public override void OnMissionTick(float dt)
		{
			if (Campaign.Current == null || SpecialistSkills.Aviation == null || Mission.Mode != MissionMode.Battle)
			{
				return;
			}
			elapsed += dt;
			if (elapsed < 15f)
			{
				return;
			}
			elapsed = 0f;
			try
			{
				HashSet<Hero> hashSet = new HashSet<Hero>();
				foreach (Agent agent in Mission.Agents)
				{
					if (agent.IsActive() && agent.IsHuman && SpecialistSkills.Flying(agent) && agent.Character is CharacterObject { HeroObject: not null } characterObject && !(agent.MountAgent.Velocity.LengthSquared < 4f) && hashSet.Add(characterObject.HeroObject))
					{
						characterObject.HeroObject.AddSkillXp(SpecialistSkills.Aviation, SpecialistSkills.FlightXp(characterObject.HeroObject, 8f));
					}
				}
			}
			catch (Exception ex)
			{
				Hooks.Log("Specialist flight practice: " + ex.Message);
			}
		}
	}
}
