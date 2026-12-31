using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;

namespace SeparatistCrisis.Flight
{
	internal static class GauntletThumbnail
	{
		internal static void Init()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected Obj, but got Unknown
			try
			{
				MethodInfo methodInfo = AccessTools.Method(typeof(ItemThumbnailCache), "CreateItemBaseEntity", new Type[3]
				{
					typeof(ItemObject),
					typeof(Scene),
					typeof(Camera).MakeByRefType()
				}, (Type[])null);
				if (methodInfo == null)
				{
					throw new MissingMethodException("ItemThumbnailCache.CreateItemBaseEntity");
				}
				new Harmony("SeparatistCrisis.V15.GauntletThumbnail").Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(GauntletThumbnail), "Frame", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch (Exception e)
			{
				Packs.Error(e);
			}
		}

		private static void Frame(ItemObject __0, ref Camera __2, GameEntity __result)
		{
			try
			{
				if (__0 == null || __0.ItemType != ItemObject.ItemTypeEnum.HandArmor || __result == null || __2 == null)
				{
					return;
				}
				string multiMeshName = __0.MultiMeshName;
				if (string.IsNullOrEmpty(multiMeshName) || multiMeshName.IndexOf("gauntlet", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return;
				}
				__result.RecomputeBoundingBox();
				BoundingBox globalBoundingBox = __result.GetGlobalBoundingBox();
				Vec3 vec = globalBoundingBox.max - globalBoundingBox.min;
				Vec3 vec2 = (globalBoundingBox.max + globalBoundingBox.min) * 0.5f;
				if (vec2.IsValid && vec.IsValid && !(vec.Length < 0.03f) && !(vec.Length > 4f))
				{
					Vec3 vec3 = __2.Direction.NormalizedCopy();
					if (vec3.IsValid && !(vec3.LengthSquared < 0.1f))
					{
						float num = Math.Max(0.16f, vec.Length * 0.5f) / (float)Math.Sin(0.30000001192092896) * 1.12f;
						__2.Position = vec2 - vec3 * num;
						__2.SetFovVertical(0.6f, 2.1333334f, 0.01f, 100f);
					}
				}
			}
			catch (Exception e)
			{
				Packs.Error(e);
			}
		}
	}
}
