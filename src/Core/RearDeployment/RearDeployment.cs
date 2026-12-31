using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.Order;

namespace SeparatistCrisis.RearDeployment
{
	public class RearDeployment : MBSubModuleBase
	{
		private static void Log(string s)
		{
			Debug.Print("[SC Rear] " + s);
		}

		protected override void OnSubModuleLoad()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected Obj, but got Unknown
			base.OnSubModuleLoad();
			try
			{
				Harmony val = new Harmony("sc.trial.desert.rear");
				string[] array = new string[2] { "DeployFormationsOfPlayer", "ExecuteAutoDeploy" };
				foreach (string text in array)
				{
					MethodInfo methodInfo = AccessTools.Method(typeof(MissionOrderDeploymentControllerVM), text, (Type[])null, (Type[])null);
					val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(RearDeployment), "Arrange", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				}
				Log("installed");
			}
			catch (Exception ex)
			{
				Log(ex.ToString());
			}
		}

		private static void Arrange()
		{
			Mission current = Mission.Current;
			if (current == null || current.SceneName != "sc_battle_desert_stronghold_01" || current.Mode != MissionMode.Deployment || current.PlayerTeam == null || current.PlayerTeam.Side != BattleSideEnum.Attacker)
			{
				return;
			}
			bool isTeleportingAgents = current.IsTeleportingAgents;
			try
			{
				Formation[] array = current.PlayerTeam.FormationsIncludingEmpty.Where((Formation f) => f.CountOfUnits > 0 && f.FormationIndex < FormationClass.NumberOfRegularFormations).ToArray();
				Agent player = current.MainAgent;
				float num = 696.7f;
				float num2 = 320f;
				if (player != null)
				{
					Vec3 position = player.Position;
					Log(string.Concat("player ", position, " formations ", array.Length));
					if (position.x > 670f && position.x < 729f && position.y > 285f && position.y < 350f)
					{
						num = Math.Max(692f, Math.Min(704f, position.x));
						num2 = Math.Max(312f, Math.Min(329f, position.y));
					}
				}
				Vec2 vec = new Vec2(-0.2474f, 0.9689f);
				current.IsTeleportingAgents = true;
				for (int num3 = 0; num3 < array.Length; num3++)
				{
					Formation formation = array[num3];
					int num4 = num3 / 3;
					float num5 = ((float)(num3 % 3) - (float)(Math.Min(3, array.Length - num4 * 3) - 1) * 0.5f) * 18f;
					float num6 = 10 - num4 * 15;
					Vec3 vec2 = new Vec3(num + num5 * vec.y + num6 * vec.x, num2 - num5 * vec.x + num6 * vec.y, 32f);
					WorldPosition worldPosition = new WorldPosition(current.Scene, UIntPtr.Zero, vec2, hasValidZ: false);
					if (!worldPosition.IsValid || worldPosition.GetNavMesh() == UIntPtr.Zero || !current.IsPositionInsideBoundaries(worldPosition.AsVec2))
					{
						Log("skip " + vec2);
						continue;
					}
					Log(string.Concat(formation.FormationIndex, " from ", formation.CurrentPosition, " to ", worldPosition.AsVec2));
					formation.SetFormOrder(FormOrder.FormOrderCustom(15f));
					formation.SetFacingOrder(FacingOrder.FacingOrderLookAtDirection(vec));
					formation.SetMovementOrder(MovementOrder.MovementOrderMove(worldPosition));
					formation.SetPositioning(worldPosition, vec);
					formation.ApplyActionOnEachUnit((Agent agent) =>
					{
						if (agent != player && agent.Detachment == null)
						{
							agent.ForceUpdateCachedAndFormationValues(updateOnlyMovement: false, arrangementChangeAllowed: false);
						}
					});
					formation.SetHasPendingUnitPositions(hasPendingUnitPositions: false);
				}
			}
			catch (Exception ex)
			{
				Log(ex.ToString());
			}
			finally
			{
				current.IsTeleportingAgents = isTeleportingAgents;
			}
		}
	}
}
