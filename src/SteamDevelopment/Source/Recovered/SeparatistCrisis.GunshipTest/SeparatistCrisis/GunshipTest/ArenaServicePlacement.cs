using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest;

public sealed class ArenaServicePlacement : MissionLogic
{
	private bool placed;

	private bool ending;

	private float elapsed;

	public override void OnMissionTick(float dt)
	{
		if (!ArenaAndMercenaries.ShouldPlaceTrainer || (elapsed += dt) < 0.5f)
		{
			return;
		}
		elapsed = 0f;
		Campaign current = Campaign.Current;
		if (current != null && current.ConversationManager.IsConversationInProgress)
		{
			return;
		}
		Agent agent = Mission.Agents.FirstOrDefault((Agent a) => a.Character is CharacterObject characterObject && characterObject.Occupation == Occupation.ArenaMaster);
		if (agent == null)
		{
			return;
		}
		if (ArenaAndMercenaries.TrainingQueued && !ending)
		{
			ending = true;
			Mission.EndMission();
		}
		else
		{
			if (placed)
			{
				return;
			}
			Agent agent2 = Mission.Agents.FirstOrDefault((Agent a) => a.Character?.StringId == "sc_wandering_force_adept");
			Vec2 vec = agent.GetMovementDirection();
			if (vec.LengthSquared < 0.01f)
			{
				vec = new Vec2(0f, 1f);
			}
			vec.Normalize();
			Vec2 vec2 = new Vec2(vec.y, 0f - vec.x);
			float[] array = new float[4] { 2.2f, -2.2f, 3.3f, -3.3f };
			foreach (float num2 in array)
			{
				Vec2 position = agent.Position.AsVec2 + vec2 * num2;
				Vec3 position2 = new Vec3(position.x, position.y, Mission.Scene.GetTerrainHeight(position) + 0.12f);
				if (Math.Abs(position2.z - agent.Position.z) > 1f || Mission.Scene.GetNavigationMeshForPosition(in position2) == UIntPtr.Zero)
				{
					continue;
				}
				try
				{
					if (agent2 == null)
					{
						LocationCharacter locationCharacter = ArenaAndMercenaries.PutNpc(Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("arena"), "sc_wandering_force_adept", "spawnpoint_tournamentmaster");
						if (locationCharacter == null)
						{
							break;
						}
						MissionBehavior missionBehavior = Mission.MissionBehaviors.FirstOrDefault((MissionBehavior b) => b.GetType().FullName == "SandBox.Missions.MissionLogics.MissionAgentHandler");
						if (missionBehavior == null)
						{
							break;
						}
						MethodInfo methodInfo = missionBehavior.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault((MethodInfo m) => m.Name == "SpawnWanderingAgentWithInitialFrame" && m.GetParameters().Length == 5);
						if (methodInfo != null)
						{
							MatrixFrame identity = MatrixFrame.Identity;
							identity.origin = position2;
							Type parameterType = methodInfo.GetParameters()[2].ParameterType;
							object obj = (parameterType.IsValueType ? Activator.CreateInstance(parameterType) : null);
							agent2 = methodInfo.Invoke(missionBehavior, new object[5] { locationCharacter, identity, obj, true, false }) as Agent;
						}
						else
						{
							agent2 = AccessTools.Method(missionBehavior.GetType(), "SpawnDefaultLocationCharacter")?.Invoke(missionBehavior, new object[2] { locationCharacter, false }) as Agent;
						}
					}
					if (agent2 != null)
					{
						agent2.TeleportToPosition(position2);
						placed = true;
					}
					break;
				}
				catch (Exception ex)
				{
					Debug.Print("[SC Force Trainer] live arena spawn: " + ex.Message);
					break;
				}
			}
		}
	}
}
