using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SeparatistCrisis.RegionalClones
{
	internal static class DecimatorRender
	{
		private const string Name = "sc_map_decimator";

		private const string Reference = "swsc_laat_v3_airframe";

		[ThreadStatic]
		private static int mode;

		private static bool mapLogged;

		private static bool previewLogged;

		private static void Log(string message)
		{
			try
			{
				File.AppendAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "SC_DecimatorRender.log"), DateTime.Now.ToString("s") + " " + message + Environment.NewLine);
			}
			catch
			{
			}
		}

		internal static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Expected Obj, but got Unknown
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Expected Obj, but got Unknown
			//IL_00f9: Expected Obj, but got Unknown
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Expected Obj, but got Unknown
			//IL_012d: Expected Obj, but got Unknown
			try
			{
				Harmony val = new Harmony("sc.regionalclones.decimator");
				MethodInfo methodInfo = AccessTools.Method(typeof(MetaMesh), "GetCopy", new Type[3]
				{
					typeof(string),
					typeof(bool),
					typeof(bool)
				}, (Type[])null);
				MethodInfo methodInfo2 = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.PartyVisuals.SCMobilePartyVisual"), "AddShipToPartyIcon", (Type[])null, (Type[])null);
				MethodInfo methodInfo3 = AccessTools.Method(AccessTools.TypeByName("SeparatistCrisis.ShipMenu.ShipThumbnailCache"), "CreateShipBaseEntity", (Type[])null, (Type[])null);
				if (methodInfo == null || methodInfo2 == null || methodInfo3 == null)
				{
					Log("Required render methods unavailable; original renderer retained.");
					return;
				}
				val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(DecimatorRender), "FixCopy", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(DecimatorRender), "MapEnter", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(DecimatorRender), "Leave", (Type[])null));
				val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(DecimatorRender), "PreviewEnter", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, new HarmonyMethod(typeof(DecimatorRender), "Leave", (Type[])null));
				Log("Installed both renderer hooks.");
			}
			catch (Exception ex)
			{
				Log("Install: " + ex);
			}
		}

		public static void MapEnter(out int __state)
		{
			__state = mode;
			mode = 1;
		}

		public static void PreviewEnter(out int __state)
		{
			__state = mode;
			mode = 2;
		}

		public static Exception Leave(int __state, Exception __exception)
		{
			mode = __state;
			return __exception;
		}

		private static bool Finite(float f)
		{
			if (!float.IsNaN(f))
			{
				return !float.IsInfinity(f);
			}
			return false;
		}

		private static bool Valid(Vec3 lo, Vec3 hi)
		{
			if (Finite(lo.x) && Finite(lo.y) && Finite(lo.z) && Finite(hi.x) && Finite(hi.y) && Finite(hi.z) && hi.x >= lo.x && hi.y >= lo.y && hi.z >= lo.z)
			{
				return Span(lo, hi) > 1E-05f;
			}
			return false;
		}

		private static float Span(Vec3 lo, Vec3 hi)
		{
			return Math.Max(hi.x - lo.x, Math.Max(hi.y - lo.y, hi.z - lo.z));
		}

		private static bool Bounds(MetaMesh m, out Vec3 lo, out Vec3 hi)
		{
			BoundingBox boundingBox = m.GetBoundingBox();
			lo = boundingBox.min;
			hi = boundingBox.max;
			if (Valid(lo, hi))
			{
				return true;
			}
			bool flag = false;
			for (int i = 0; i < m.MeshCount; i++)
			{
				Mesh meshAtIndex = m.GetMeshAtIndex(i);
				if (meshAtIndex == null || !meshAtIndex.IsValid)
				{
					continue;
				}
				Vec3 boundingBoxMin = meshAtIndex.GetBoundingBoxMin();
				Vec3 boundingBoxMax = meshAtIndex.GetBoundingBoxMax();
				if (Valid(boundingBoxMin, boundingBoxMax))
				{
					if (!flag)
					{
						lo = boundingBoxMin;
						hi = boundingBoxMax;
						flag = true;
					}
					else
					{
						lo = Vec3.Vec3Min(lo, boundingBoxMin);
						hi = Vec3.Vec3Max(hi, boundingBoxMax);
					}
				}
			}
			return flag;
		}

		public static void FixCopy(string __0, ref MetaMesh __result)
		{
			if (mode == 0)
			{
				return;
			}
			if (CampaignPresentation.IsLaat(__0))
			{
				if (!string.Equals(__0, "swsc_laat_vehicle_visual", StringComparison.OrdinalIgnoreCase))
				{
					int num = mode;
					try
					{
						mode = 0;
						MetaMesh copy = MetaMesh.GetCopy("swsc_laat_vehicle_visual", showErrors: true, mayReturnNull: true);
						if (copy != null)
						{
							__result = copy;
						}
					}
					finally
					{
						mode = num;
					}
				}
				if (__result != null)
				{
					CampaignPresentation.AdjustLaat(__result, mode);
				}
			}
			else
			{
				if (!string.Equals(__0, "sc_map_decimator", StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
				bool flag = ((mode == 1) ? (!mapLogged) : (!previewLogged));
				if (mode == 1)
				{
					mapLogged = true;
				}
				else
				{
					previewLogged = true;
				}
				try
				{
					MetaMesh metaMesh = __result;
					if (metaMesh == null)
					{
						if (flag)
						{
							Log("Decimator copy is null; no replacement performed.");
						}
						return;
					}
					if (metaMesh.MeshCount <= 0)
					{
						if (flag)
						{
							Log("Decimator has no native submeshes; asset repair required.");
						}
						return;
					}
					VisibilityMaskFlags visibilityMask = metaMesh.GetVisibilityMask();
					metaMesh.SetVisibilityMask(visibilityMask | VisibilityMaskFlags.Final);
					for (int i = 0; i < metaMesh.MeshCount; i++)
					{
						Mesh meshAtIndex = metaMesh.GetMeshAtIndex(i);
						if (!(meshAtIndex == null) && meshAtIndex.IsValid)
						{
							meshAtIndex.VisibilityMask |= VisibilityMaskFlags.Final;
							meshAtIndex.CullingMode = MBMeshCullingMode.None;
						}
					}
					MetaMesh multiMesh = MetaMesh.GetMultiMesh("swsc_laat_v3_airframe");
					if (!Bounds(metaMesh, out var lo, out var hi) || multiMesh == null || !Bounds(multiMesh, out var lo2, out var hi2))
					{
						if (flag)
						{
							Log("mode=" + mode + " mesh count=" + metaMesh.MeshCount + " mask=" + visibilityMask.ToString() + "; invalid bounds, visibility correction only.");
						}
						return;
					}
					float num2 = Span(lo, hi);
					float num3 = Span(lo2, hi2);
					float num4 = num3 * ((mode == 1) ? (21f / 68f) : 1f) / num2;
					if (!Finite(num4) || num4 < 1E-05f || num4 > 100000f)
					{
						if (flag)
						{
							Log("Implausible correction " + num4 + "; visibility correction only.");
						}
						return;
					}
					Vec3 vec = (lo + hi) * 0.5f;
					MatrixFrame identity = MatrixFrame.Identity;
					identity.rotation.ApplyScaleLocal(num4);
					identity.origin = vec * (0f - num4);
					metaMesh.Frame = identity.TransformToParent(metaMesh.Frame);
					metaMesh.RecomputeBoundingBox(recomputeMeshes: false);
					if (flag)
					{
						string[] array = new string[20]
						{
							"mode=",
							mode.ToString(),
							" submeshes=",
							metaMesh.MeshCount.ToString(),
							" mask=",
							visibilityMask.ToString(),
							" bounds=",
							null,
							null,
							null,
							null,
							null,
							null,
							null,
							null,
							null,
							null,
							null,
							null,
							null
						};
						Vec3 vec2 = lo;
						array[7] = vec2.ToString();
						array[8] = " / ";
						vec2 = hi;
						array[9] = vec2.ToString();
						array[10] = " referenceSpan=";
						array[11] = num3.ToString();
						array[12] = " scale=";
						array[13] = num4.ToString();
						array[14] = " center=";
						vec2 = vec;
						array[15] = vec2.ToString();
						array[16] = " result=";
						array[17] = metaMesh.GetBoundingBox().min.ToString();
						array[18] = " / ";
						array[19] = metaMesh.GetBoundingBox().max.ToString();
						Log(string.Concat(array));
					}
				}
				catch (Exception ex)
				{
					if (flag)
					{
						Log("mode=" + mode + " correction failed: " + ex);
					}
				}
			}
		}
	}
}
