using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SeparatistCrisis.BlasterPreview;

public static class PreviewPatch
{
	private static readonly HashSet<string> Ids = new HashSet<string> { "swsc_test_blaster", "swsc_ee_4_blaster_carbine", "swsc_slavemaster_stun_carbine", "swsc_mk_ii_paladin_blaster_rifle", "swsc_il_25x_blaster", "swsc_dlt_19x_sniper_rifle", "swsc_dh_447_sniper_rifle", "swsc_shadow_repeater", "swsc_ee_3_blaster_carbine" };

	private static bool IsBlaster(ItemObject i)
	{
		if (i != null)
		{
			return Ids.Contains(i.StringId);
		}
		return false;
	}

	public static void Install()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		Harmony val = new Harmony("SeparatistCrisis.BlasterPreview");
		Type type = AccessTools.TypeByName("TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails.ItemThumbnailCache");
		if (type == null)
		{
			throw new InvalidOperationException("Thumbnail type unavailable");
		}
		val.Patch((MethodBase)AccessTools.Method(type, "GetItemPoseAndCamera", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(PreviewPatch).GetMethod("FitThumbnail")), (HarmonyMethod)null, (HarmonyMethod)null);
		Debug.Print("[Blaster preview] thumbnail framing installed");
	}

	public static void FitThumbnail(ItemObject item, ref Camera camera, ref MatrixFrame itemFrame, ref MatrixFrame itemFrame1, ref MatrixFrame itemFrame2)
	{
		if (!IsBlaster(item) || camera == null)
		{
			return;
		}
		try
		{
			MetaMesh copy = MetaMesh.GetCopy(item.MultiMeshName, showErrors: true, mayReturnNull: true);
			if (copy == null || copy.MeshCount == 0)
			{
				return;
			}
			Vec3 vec = new Vec3(float.MaxValue, float.MaxValue, float.MaxValue);
			Vec3 vec2 = new Vec3(float.MinValue, float.MinValue, float.MinValue);
			for (int i = 0; i < copy.MeshCount; i++)
			{
				Mesh meshAtIndex = copy.GetMeshAtIndex(i);
				vec = Vec3.Vec3Min(vec, meshAtIndex.GetBoundingBoxMin());
				vec2 = Vec3.Vec3Max(vec2, meshAtIndex.GetBoundingBoxMax());
			}
			Vec3 vec3 = vec2 - vec;
			if (!(vec3.Length < 0.001f) && !(vec3.Length > 20f))
			{
				int[] array = PreviewFit.Axes(vec3.x, vec3.y, vec3.z);
				Vec3 origin = itemFrame.origin;
				MatrixFrame identity = MatrixFrame.Identity;
				identity.origin = origin;
				Vec3 vec4 = origin + (vec + vec2) * 0.5f;
				Vec3 upVector = Axis(array[1]);
				Vec3 vec5 = Axis(array[2]);
				float num = PreviewFit.Half(vec3.x, vec3.y, vec3.z);
				if (Calibrated(item.StringId, out var up, out var outward, out var half))
				{
					upVector = up;
					vec5 = outward;
					num = half;
				}
				camera.LookAt(vec4 + vec5 * (num * 4f + 1f), vec4, upVector);
				camera.SetViewVolume(perspective: false, 0f - num, num, 0f - num, num, 0.01f, num * 10f + 10f);
				itemFrame = identity;
				itemFrame1 = identity;
				itemFrame2 = identity;
				Debug.Print("[Blaster preview] fitted " + item.StringId + " bounds=" + vec3);
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[Blaster preview] native fallback " + item.StringId + ": " + ex.Message);
		}
	}

	private static bool Calibrated(string id, out Vec3 up, out Vec3 outward, out float half)
	{
		switch (id)
		{
		case "swsc_test_blaster":
			up = new Vec3(0.99988025f, -0.00618732f, -0.01418611f);
			outward = new Vec3(0.00614463f, 0.99997646f, -0.00305106f);
			half = 0.3728122f;
			return true;
		case "swsc_ee_4_blaster_carbine":
			up = new Vec3(0.86977106f, 0.07053951f, -0.48838764f);
			outward = new Vec3(-0.05907785f, 0.9974967f, 0.03885995f);
			half = 0.32000294f;
			return true;
		case "swsc_slavemaster_stun_carbine":
			up = new Vec3(0.98358935f, 0.14448589f, -0.10805459f);
			outward = new Vec3(-0.15769055f, 0.9794516f, -0.12573107f);
			half = 0.34650823f;
			return true;
		case "swsc_mk_ii_paladin_blaster_rifle":
			up = new Vec3(0.94129694f, 0.3245138f, 0.09301027f);
			outward = new Vec3(-0.3217282f, 0.9458118f, -0.04394349f);
			half = 0.5839136f;
			return true;
		case "swsc_il_25x_blaster":
			up = new Vec3(0.8350432f, -0.48243946f, -0.2644902f);
			outward = new Vec3(0.01332854f, 0.4983275f, -0.86688644f);
			half = 0.6424518f;
			return true;
		case "swsc_dlt_19x_sniper_rifle":
			up = new Vec3(0.8773295f, -0.45945033f, 0.13855779f);
			outward = new Vec3(0.41728014f, 0.5877848f, -0.693099f);
			half = 0.82628655f;
			return true;
		case "swsc_dh_447_sniper_rifle":
			up = new Vec3(0.91181064f, -0.3981829f, 0.10025818f);
			outward = new Vec3(0.3532045f, 0.63607496f, -0.68604314f);
			half = 0.73171353f;
			return true;
		case "swsc_shadow_repeater":
			up = new Vec3(0.8834737f, -0.45102236f, -0.12670071f);
			outward = new Vec3(0.25381166f, 0.6881272f, -0.6797504f);
			half = 0.69194806f;
			return true;
		case "swsc_ee_3_blaster_carbine":
			up = new Vec3(0.8903764f, -0.3136643f, -0.329916f);
			outward = new Vec3(0.12859473f, 0.8685187f, -0.4786843f);
			half = 0.6391837f;
			return true;
		default:
			up = Vec3.Zero;
			outward = Vec3.Zero;
			half = 0f;
			return false;
		}
	}

	private static Vec3 Axis(int i)
	{
		return i switch
		{
			1 => new Vec3(0f, 1f), 
			0 => new Vec3(1f), 
			_ => new Vec3(0f, 0f, 1f), 
		};
	}
}
