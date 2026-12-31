using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.SiegeDefence
{
	internal static class SiegeWallSelection
	{
		internal const string PatchId = "separatistcrisis.siege.wallselection";

		internal static void Install()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Expected Obj, but got Unknown
			try
			{
				MethodInfo methodInfo = AccessTools.DeclaredMethod(typeof(SiegeMissionPreparationHandler), "FindRightMostWall", new Type[1] { typeof(List<WallSegment>) }, (Type[])null);
				if (methodInfo == null || methodInfo.ReturnType != typeof(WallSegment))
				{
					throw new MissingMethodException("SiegeMissionPreparationHandler.FindRightMostWall");
				}
				new Harmony("separatistcrisis.siege.wallselection").Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(SiegeWallSelection), "BeforeFindRightMostWall", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch (Exception ex)
			{
				Hooks.Log("Siege wall selection patch unavailable: " + ex);
			}
		}

		public static bool BeforeFindRightMostWall(List<WallSegment> wallList, ref WallSegment __result)
		{
			if (wallList == null || wallList.Count != 2)
			{
				return true;
			}
			Mission current = Mission.Current;
			if (current == null || current.ActiveMissionObjects.FindAllWithType<BatteringRam>().Any())
			{
				return true;
			}
			Scene scene = current.Scene;
			if (scene != null)
			{
				string[] array = new string[2] { "scaffold_part_ram", "middle_attacker_origin" };
				foreach (string tag in array)
				{
					using IEnumerator<WeakGameEntity> enumerator = scene.FindWeakEntitiesWithTag(tag).GetEnumerator();
					if (enumerator.MoveNext())
					{
						WeakGameEntity current2 = enumerator.Current;
						int index = RightmostIndex(wallList[0].GameEntity.GlobalPosition, wallList[1].GameEntity.GlobalPosition, current2.GlobalPosition);
						__result = wallList[index];
						return false;
					}
				}
			}
			__result = wallList[RightmostSideIndex(wallList[0].DefenseSide, wallList[1].DefenseSide)];
			return false;
		}

		internal static int RightmostIndex(Vec3 first, Vec3 second, Vec3 anchor)
		{
			return (Vec3.CrossProduct(first - anchor, second - anchor).z < 0f) ? 1 : 0;
		}

		internal static int RightmostSideIndex(FormationAI.BehaviorSide first, FormationAI.BehaviorSide second)
		{
			if (first == FormationAI.BehaviorSide.Right || second != FormationAI.BehaviorSide.Right)
			{
				return 0;
			}
			return 1;
		}
	}
}
