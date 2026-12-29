using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCNativeGuard;

public static class VehicleDeploymentSlots
{
	private sealed class Slot
	{
		public Agent Agent;

		public Formation Formation;

		public WorldPosition Position;

		public float Radius;
	}

	private sealed class Snapshot
	{
		public Mission Mission;

		public Dictionary<Agent, Slot> Slots = new Dictionary<Agent, Slot>();
	}

	private static readonly Harmony Patch = new Harmony("sc.vehicle.deployment.slots");

	private static Snapshot published;

	private static Mission lastMission;

	private static long nextCheck;

	private static int previousSignature;

	private static bool installed;

	public static void Install()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		if (!installed)
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(Mission), "OnPreTick", new Type[1] { typeof(float) }, (Type[])null);
			MethodInfo methodInfo2 = AccessTools.Method(typeof(Formation), "GetOrderPositionOfUnit", new Type[1] { typeof(Agent) }, (Type[])null);
			if (methodInfo == null || methodInfo2 == null)
			{
				throw new MissingMethodException("Native deployment frame APIs");
			}
			Patch.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(VehicleDeploymentSlots), "Refresh", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			Patch.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(VehicleDeploymentSlots), "Apply", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			installed = true;
		}
	}

	private static int VehicleKind(Agent a)
	{
		string text = a?.MountAgent?.Monster?.StringId ?? "";
		if (text.IndexOf("laat", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("gunship", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return 3;
		}
		if (text.IndexOf("atst", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("atrt", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return 2;
		}
		if (text.IndexOf("barc", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return 1;
		}
		return 0;
	}

	public static void Refresh(Mission __instance)
	{
		if (__instance.Mode != MissionMode.Deployment || !__instance.IsFieldBattle)
		{
			Volatile.Write(ref published, null);
			lastMission = null;
			return;
		}
		long timestamp = Stopwatch.GetTimestamp();
		if (lastMission == __instance && timestamp < nextCheck)
		{
			return;
		}
		nextCheck = timestamp + Stopwatch.Frequency / 4;
		bool flag = lastMission != __instance;
		lastMission = __instance;
		Agent[] array = __instance.Agents.Where((Agent a) => a != null && a.IsHuman && a.IsActive() && a.Formation != null && a.Formation.Team != null && a.Formation.HasBeenPositioned && a.Formation.OrderPositionIsValid && !a.IsDetachedFromFormation && VehicleKind(a) != 0).OrderByDescending(VehicleKind).ThenBy((Agent a) => a.Index)
			.ToArray();
		int num = 17;
		Agent[] array2 = array;
		foreach (Agent agent in array2)
		{
			Formation formation = agent.Formation;
			num = num * 31 + agent.Index;
			num = num * 31 + formation.GetHashCode();
			num = num * 31 + (int)(formation.OrderPosition.x * 2f);
			num = num * 31 + (int)(formation.OrderPosition.y * 2f);
			num = num * 31 + (int)(formation.Direction.x * 20f);
			num = num * 31 + (int)(formation.Direction.y * 20f);
		}
		if (!flag && num == previousSignature)
		{
			return;
		}
		previousSignature = num;
		Snapshot snapshot = new Snapshot
		{
			Mission = __instance
		};
		foreach (IGrouping<BattleSideEnum, Agent> item in from a in array
			group a by a.Formation.Team.Side)
		{
			List<Slot> list = new List<Slot>();
			foreach (Agent item2 in item)
			{
				Formation formation2 = item2.Formation;
				int num3 = VehicleKind(item2);
				float num4 = num3 switch
				{
					2 => 6.5f, 
					3 => 12.5f, 
					_ => 4.5f, 
				};
				float num5 = num4 * 2f;
				float num6 = num3 switch
				{
					2 => 24f, 
					3 => 40f, 
					_ => 14f, 
				};
				Vec2 direction = formation2.Direction;
				if (direction.LengthSquared < 0.001f)
				{
					continue;
				}
				direction.Normalize();
				Vec2 vec = new Vec2(direction.y, 0f - direction.x);
				Vec2 orderPosition = formation2.OrderPosition;
				Slot slot = null;
				for (int num7 = 0; num7 < 3; num7++)
				{
					if (slot != null)
					{
						break;
					}
					float num8 = num7 switch
					{
						1 => num6 * 0.55f, 
						0 => num6, 
						_ => 0f, 
					};
					int num9 = ((num7 == 0) ? 4 : 8);
					for (int num10 = 0; num10 < 5; num10++)
					{
						if (slot != null)
						{
							break;
						}
						for (int num11 = 0; num11 < num9; num11++)
						{
							if (slot != null)
							{
								break;
							}
							float num12 = ((float)(num11 / 2) + 0.5f) * num5 * ((num11 % 2 == 0) ? 1f : (-1f));
							Vec2 vec2 = orderPosition - direction * (num8 + (float)num10 * num5) + vec * num12;
							if (!__instance.IsPositionInsideBoundaries(vec2))
							{
								continue;
							}
							bool flag2 = false;
							foreach (Slot item3 in list)
							{
								float num13 = num4 + item3.Radius;
								if ((vec2 - item3.Position.AsVec2).LengthSquared < num13 * num13 - 0.01f)
								{
									flag2 = true;
									break;
								}
							}
							if (!flag2)
							{
								WorldPosition unitPosition = new WorldPosition(__instance.Scene, UIntPtr.Zero, new Vec3(vec2.x, vec2.y, __instance.Scene.GetTerrainHeight(vec2)), hasValidZ: false);
								if (unitPosition.IsValid && !(unitPosition.GetNavMesh() == UIntPtr.Zero) && __instance.IsFormationUnitPositionAvailable(ref unitPosition, formation2.Team))
								{
									slot = new Slot
									{
										Agent = item2,
										Formation = formation2,
										Position = unitPosition,
										Radius = num4
									};
								}
							}
						}
					}
				}
				if (slot != null)
				{
					list.Add(slot);
					snapshot.Slots.Add(item2, slot);
				}
			}
		}
		Volatile.Write(ref published, snapshot);
	}

	public static void Apply(Formation __instance, Agent unit, ref WorldPosition __result)
	{
		Snapshot snapshot = Volatile.Read(ref published);
		if (unit != null && snapshot != null && unit.Mission == snapshot.Mission && snapshot.Mission.Mode == MissionMode.Deployment && !unit.IsDetachedFromFormation && snapshot.Slots.TryGetValue(unit, out var value) && value.Formation == __instance)
		{
			__result = value.Position;
		}
	}

	static VehicleDeploymentSlots()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
	}
}
