using System;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using SandBox.ViewModelCollection.MapSiege;
using SeparatistCrisis.Map.ViewModels;
using SeparatistCrisis.PartyVisuals;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.RegionalClones
{
	internal static class SiegeRepair
	{
		private static bool uiPatched;

		private static bool layoutPatched;

		private static int ticks;

		private static Harmony owner;

		private static Mission auditedMission;

		private static void Log(string message)
		{
			try
			{
				string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SeparatistCrisis");
				Directory.CreateDirectory(text);
				File.AppendAllText(System.IO.Path.Combine(text, "siege-repair.log"), DateTime.UtcNow.ToString("O") + " " + message + Environment.NewLine);
			}
			catch
			{
			}
		}

		private static void Patch(Harmony h, MethodBase m, string name, bool prefix = false)
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected Obj, but got Unknown
			if (m == null)
			{
				Log("Missing hook " + name);
				return;
			}
			try
			{
				HarmonyMethod val = new HarmonyMethod(typeof(SiegeRepair), name, (Type[])null);
				if (prefix)
				{
					h.Patch(m, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					h.Patch(m, (HarmonyMethod)null, val, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				Log("Installed " + name);
			}
			catch (Exception ex)
			{
				Log(name + ": " + ex);
			}
		}

		internal static void EnsureUIHooks()
		{
			if (owner == null || (uiPatched && layoutPatched) || ++ticks % 90 != 1)
			{
				return;
			}
			if (!uiPatched)
			{
				Type type = AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.Siege.MapSiegePOIBrushWidget");
				if (type != null)
				{
					Patch(owner, AccessTools.Method(type, "OnUpdate", (Type[])null, (Type[])null), "EnableSlot");
					uiPatched = true;
				}
			}
			if (!layoutPatched)
			{
				Type type2 = AccessTools.TypeByName("SCSiegeDefence.OrbitMarkers");
				if (type2 != null)
				{
					Patch(owner, AccessTools.Method(type2, "Layout", (Type[])null, (Type[])null), "OutsidePlanet");
					layoutPatched = true;
				}
			}
		}

		internal static void Install(Harmony h)
		{
			owner = h;
			Patch(h, AccessTools.Method(typeof(BattleObserverMissionLogic), "OnAgentRemoved", (Type[])null, (Type[])null), "ObserveRemoval", prefix: true);
			Patch(h, AccessTools.Constructor(typeof(SCMapSiegeVM), new Type[6]
			{
				typeof(Camera),
				typeof(MatrixFrame[]),
				typeof(MatrixFrame[]),
				typeof(MatrixFrame[]),
				typeof(MatrixFrame[]),
				typeof(MatrixFrame[])
			}, false), "AddMeleeSlots");
			EnsureUIHooks();
			Patch(h, AccessTools.Method(typeof(DefaultTeamDeploymentPlan), "MakeDeploymentPlan", (Type[])null, (Type[])null), "InspectDeployment", prefix: true);
			Patch(h, AccessTools.Method(typeof(SCMobilePartyVisual), "AddTentEntityForParty", (Type[])null, (Type[])null), "MoveTent");
		}

		public static void InspectDeployment()
		{
			try
			{
				Mission current = Mission.Current;
				if (current == null || !current.IsSiegeBattle || auditedMission == current)
				{
					return;
				}
				auditedMission = current;
				Scene scene = current.Scene;
				Log("Deployment audit: navmesh faces=" + scene.GetNavMeshFaceCount());
				string[] array = new string[2] { "attacker", "defender" };
				foreach (string text in array)
				{
					string[] array2 = new string[4] { "infantry", "archer", "cavalry", "horsearcher" };
					foreach (string text2 in array2)
					{
						string text3 = text + "_" + text2;
						GameEntity gameEntity = scene.FindEntityWithTag(text3);
						if (gameEntity == null)
						{
							Log("Missing spawn tag " + text3);
							continue;
						}
						Vec3 globalPosition = gameEntity.GlobalPosition;
						WorldPosition worldPosition = new WorldPosition(scene, globalPosition);
						string[] array3 = new string[8] { "Spawn ", text3, " position=", null, null, null, null, null };
						Vec3 vec = globalPosition;
						array3[3] = vec.ToString();
						array3[4] = " nav=";
						array3[5] = worldPosition.GetNavMesh().ToString();
						array3[6] = " nearest=";
						array3[7] = worldPosition.GetNearestNavMesh().ToString();
						Log(string.Concat(array3));
					}
				}
				BattleSideEnum[] array4 = new BattleSideEnum[2]
				{
					BattleSideEnum.Attacker,
					BattleSideEnum.Defender
				};
				for (int i = 0; i < array4.Length; i++)
				{
					BattleSideEnum battleSide = array4[i];
					MBList<(string, MBList<Vec2>, bool)> deploymentBoundaries = MBSceneUtilities.GetDeploymentBoundaries(battleSide);
					Log("Deployment " + battleSide.ToString() + " boundary count=" + deploymentBoundaries.Count + " vertices=" + string.Join(",", deploymentBoundaries.Select(((string tag, MBList<Vec2> boundaryPoints, bool insideAllowance) b) => b.boundaryPoints.Count)));
				}
			}
			catch (Exception ex)
			{
				Log("Deployment audit error " + ex);
			}
		}

		private static bool Valid(Agent a)
		{
			if (a != null && a.Team != null && a.Team != Team.Invalid && (a.Team.Side == BattleSideEnum.Attacker || a.Team.Side == BattleSideEnum.Defender) && a.Origin != null && a.Origin.BattleCombatant != null)
			{
				return a.Character != null;
			}
			return false;
		}

		public static bool ObserveRemoval(BattleObserverMissionLogic __instance, Agent affectedAgent, ref Agent affectorAgent, AgentState agentState)
		{
			if (affectedAgent == null)
			{
				Log("Skipped null victim callback");
				return false;
			}
			if (!affectedAgent.IsHuman || affectedAgent.Team == Team.Invalid)
			{
				return true;
			}
			if (__instance.BattleObserver == null || !Valid(affectedAgent))
			{
				Log("Battle unrecordable casualty: observer=" + (__instance.BattleObserver != null) + " team=" + (affectedAgent.Team != null) + " origin=" + (affectedAgent.Origin != null));
				return false;
			}
			if (affectorAgent != null && affectorAgent.IsHuman && !Valid(affectorAgent))
			{
				Log("Battle casualty: invalid killer cleared, victim retained");
				affectorAgent = null;
			}
			return true;
		}

		public static void AddMeleeSlots(SCMapSiegeVM __instance, Camera mapCamera, MatrixFrame[] batteringRamFrames, MatrixFrame[] towerSiegeEngineFrames)
		{
			try
			{
				SiegeEvent playerSiegeEvent = PlayerSiege.PlayerSiegeEvent;
				if (playerSiegeEvent == null)
				{
					return;
				}
				SiegeEvent.SiegeEngineConstructionProgress[] deployedMeleeSiegeEngines = playerSiegeEvent.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedMeleeSiegeEngines;
				Action<MapSiegePOIVM> onSelection = (Action<MapSiegePOIVM>)Delegate.CreateDelegate(typeof(Action<MapSiegePOIVM>), __instance, AccessTools.Method(typeof(SCMapSiegeVM), "OnPOISelection", (Type[])null, (Type[])null));
				int ramCount = batteringRamFrames?.Length ?? 0;
				int num = towerSiegeEngineFrames?.Length ?? 0;
				int i;
				for (i = 0; i < ramCount && i < deployedMeleeSiegeEngines.Length; i++)
				{
					if (!__instance.PointsOfInterest.Any((MapSiegePOIVM x) => x.Type == MapSiegePOIVM.POIType.AttackerRamSiegeMachine && x.MachineIndex == i))
					{
						__instance.PointsOfInterest.Add(new MapSiegePOIVM(MapSiegePOIVM.POIType.AttackerRamSiegeMachine, batteringRamFrames[i], mapCamera, i, onSelection));
					}
				}
				int i2;
				for (i2 = 0; i2 < num && ramCount + i2 < deployedMeleeSiegeEngines.Length; i2++)
				{
					if (!__instance.PointsOfInterest.Any((MapSiegePOIVM x) => x.Type == MapSiegePOIVM.POIType.AttackerTowerSiegeMachine && x.MachineIndex == ramCount + i2))
					{
						__instance.PointsOfInterest.Add(new MapSiegePOIVM(MapSiegePOIVM.POIType.AttackerTowerSiegeMachine, towerSiegeEngineFrames[i2], mapCamera, ramCount + i2, onSelection));
					}
				}
				__instance.RefreshValues();
				Log("Melee slots restored: ramFrames=" + ramCount + " towerFrames=" + num + " capacity=" + deployedMeleeSiegeEngines.Length);
			}
			catch (Exception ex)
			{
				Log("Melee slots: " + ex);
			}
		}

		public static void EnableSlot(Widget __instance)
		{
			Type type = __instance.GetType();
			PropertyInfo propertyInfo = AccessTools.Property(type, "IsPlayerSidePOI");
			PropertyInfo propertyInfo2 = AccessTools.Property(type, "IsInVisibleRange");
			SiegeEvent playerSiegeEvent = PlayerSiege.PlayerSiegeEvent;
			if (playerSiegeEvent != null && propertyInfo != null && propertyInfo2 != null && (bool)propertyInfo.GetValue(__instance) && (bool)propertyInfo2.GetValue(__instance) && (PlayerSiege.PlayerSide == BattleSideEnum.Defender || playerSiegeEvent.BesiegerCamp.IsPreparationComplete))
			{
				__instance.IsEnabled = true;
			}
		}

		public static void OutsidePlanet(Vec2 center, float rx, float ry, Vec2 fleet, float width, float height, int walls, int defenders, int attackers, ref Vec2[] __result)
		{
			if (__result == null || attackers <= 0 || rx <= 0f || ry <= 0f)
			{
				return;
			}
			float num = Math.Max(0.5f, Math.Min(width / 1920f, height / 1080f));
			Vec2 vec = fleet - center;
			if (vec.LengthSquared < 16f)
			{
				vec = new Vec2(0f, 1f);
			}
			vec.Normalize();
			bool flag = Math.Abs(vec.x) >= Math.Abs(vec.y);
			float num2 = 65f * num;
			int num3 = Math.Max(0, Math.Min(attackers, PlayerSiege.PlayerSiegeEvent?.GetSiegeEventSide(BattleSideEnum.Attacker).SiegeEngines.DeployedMeleeSiegeEngines.Length ?? 0));
			if (attackers <= 4)
			{
				num3 = 0;
			}
			int num4 = attackers - num3;
			for (int i = 0; i < attackers; i++)
			{
				bool flag2 = i < num3;
				int num5 = (flag2 ? i : (i - num3));
				int num6 = (flag2 ? num3 : num4);
				int num7 = ((!flag2 && num3 != 0) ? 1 : 0);
				if (flag)
				{
					float num8 = ((vec.x >= 0f) ? 1 : (-1));
					float num9 = center.x + num8 * (rx + num2 + (float)num7 * 150f * num);
					if (num8 < 0f)
					{
						num9 -= 80f * num;
					}
					float num10 = 76f * num;
					float b = Math.Max(60f * num, Math.Min(height - 100f * num - (float)(num6 - 1) * num10, center.y - (float)(num6 - 1) * num10 * 0.5f)) + (float)num5 * num10;
					__result[walls + defenders + i] = new Vec2(num9, b);
				}
				else
				{
					float num11 = ((vec.y >= 0f) ? 1 : (-1));
					float num12 = center.y + num11 * (ry + num2 + (float)num7 * 85f * num);
					if (num11 < 0f)
					{
						num12 -= 35f * num;
					}
					float num13 = 140f * num;
					float a = Math.Max(55f * num, Math.Min(width - 130f * num - (float)(num6 - 1) * num13, center.x - (float)(num6 - 1) * num13 * 0.5f)) + (float)num5 * num13;
					__result[walls + defenders + i] = new Vec2(a, num12);
				}
			}
		}

		public static void MoveTent(GameEntity strategicEntity, PartyBase party)
		{
			try
			{
				SiegeEvent playerSiegeEvent = PlayerSiege.PlayerSiegeEvent;
				if (playerSiegeEvent == null || party == null || party.MobileParty != MobileParty.MainParty || PlayerSiege.PlayerSide != BattleSideEnum.Attacker)
				{
					return;
				}
				GameEntity gameEntity = strategicEntity.GetChildren().LastOrDefault();
				if (!(gameEntity == null))
				{
					Vec2 vec = party.MobileParty.Position.ToVec2();
					Vec2 vec2 = playerSiegeEvent.BesiegedSettlement.Position.ToVec2();
					Vec2 vec3 = vec - vec2;
					if (!(vec3.LengthSquared < 0.001f))
					{
						vec3.Normalize();
						MatrixFrame frame = gameEntity.GetGlobalFrame();
						frame.origin += new Vec3(vec3.x, vec3.y) * 1.8f;
						gameEntity.SetGlobalFrame(in frame, isTeleportation: false);
					}
				}
			}
			catch (Exception ex)
			{
				Log("Tent offset: " + ex);
			}
		}
	}
}
