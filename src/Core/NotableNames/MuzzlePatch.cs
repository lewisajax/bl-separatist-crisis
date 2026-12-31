using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.NotableNames
{
	public static class MuzzlePatch
	{
		private static readonly HashSet<string> Blasters = new HashSet<string>(new string[58]
		{
			"a_280_rifle", "acp_repeater_gun", "bowcaster", "dc_15a_rifle", "dc_15a_rifle_commando", "dc_15s_carbine", "dc_15x_sniper", "dc_17m_rifle", "dc_17m_sniper", "e_5_rifle",
			"ee_3_carbine", "mandalorian_heavy_pistol", "mandalorian_pistol", "model_73_pistol", "plx_launcher", "rg_4d_pistol", "swsc_dh_447_sniper_rifle", "swsc_dl_18_pistol", "swsc_dlt_19x_sniper_rifle", "swsc_geonosian_sonic_blaster",
			"swsc_gingy_a_180_pistol", "swsc_gingy_a_280_rifle", "swsc_gingy_acp_repeater_gun", "swsc_gingy_bowcaster", "swsc_gingy_ca_87_blaster", "swsc_gingy_cdef_pistol", "swsc_gingy_dc_15a_rifle", "swsc_gingy_dc_15a_rifle_commando", "swsc_gingy_dc_15s_carbine", "swsc_gingy_dc_15sa_pistol",
			"swsc_gingy_dc_15x_sniper", "swsc_gingy_dc_17_pistol", "swsc_gingy_dc_17m_rifle", "swsc_gingy_dc_17m_sniper", "swsc_gingy_de_10_pistol", "swsc_gingy_dg_29_pistol", "swsc_gingy_dp_23_shotgun", "swsc_gingy_e_5_rifle", "swsc_gingy_e_5c_rifle", "swsc_gingy_ee3_carbine",
			"swsc_gingy_mandalorian_heavy_pistol", "swsc_gingy_mandalorian_pistol", "swsc_gingy_model_73_pistol", "swsc_gingy_plx_launcher", "swsc_gingy_rg_4d_pistol", "swsc_gingy_westar_34_pistol", "swsc_gingy_westar_35_pistol", "swsc_gingy_z_6_cannon", "swsc_il_25x_blaster", "swsc_lj_50_concussion_rifle",
			"swsc_mk_ii_paladin_blaster_rifle", "swsc_q2_blaster_pistol", "swsc_quarren_spear_blaster", "swsc_relby_k23_blaster_pistol", "swsc_sci_fi_blaster_rifle", "swsc_shadow_repeater", "swsc_test_blaster", "swsc_worn_galactic_blaster"
		});

		private static readonly HashSet<string> _logged = new HashSet<string>();

		private static bool _error;

		public static void Install()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Expected Obj, but got Unknown
			MethodInfo method = typeof(Mission).GetMethod("OnAgentShootMissile", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[8]
			{
				typeof(Agent),
				typeof(EquipmentIndex),
				typeof(Vec3),
				typeof(Vec3),
				typeof(Mat3),
				typeof(bool),
				typeof(bool),
				typeof(int)
			}, null);
			if (method == null)
			{
				Debug.Print("[SC Muzzle] Native callback not found.");
				return;
			}
			new Harmony("sc.blaster.muzzle.native").Patch((MethodBase)method, new HarmonyMethod(typeof(MuzzlePatch), "BeforeShot", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			Debug.Print("[SC Muzzle] Native shot-origin correction installed; no ammo or reload changes.");
		}

		public static void BeforeShot(Agent shooterAgent, EquipmentIndex weaponIndex, ref Vec3 position, Vec3 velocity)
		{
			try
			{
				if (GameNetwork.IsMultiplayer || shooterAgent == null || !shooterAgent.IsHuman || weaponIndex == EquipmentIndex.None)
				{
					return;
				}
				MissionWeapon missionWeapon = shooterAgent.Equipment[weaponIndex];
				ItemObject item = missionWeapon.Item;
				WeaponComponentData currentUsageItem = missionWeapon.CurrentUsageItem;
				if (item == null || currentUsageItem == null || !Blasters.Contains(item.StringId) || currentUsageItem.WeaponClass != WeaponClass.Crossbow || shooterAgent.GetPrimaryWieldedItemIndex() != weaponIndex)
				{
					return;
				}
				MBAgentVisuals agentVisuals = shooterAgent.AgentVisuals;
				sbyte realBoneIndex = agentVisuals.GetRealBoneIndex(HumanBone.HandR);
				sbyte realBoneIndex2 = agentVisuals.GetRealBoneIndex(HumanBone.ItemR);
				if (realBoneIndex < 0 || realBoneIndex2 < 0)
				{
					return;
				}
				MatrixFrame globalFrame = agentVisuals.GetGlobalFrame();
				MatrixFrame boneEntitialFrame = agentVisuals.GetBoneEntitialFrame(realBoneIndex, useBoneMapping: false);
				MatrixFrame boneEntitialFrame2 = agentVisuals.GetBoneEntitialFrame(realBoneIndex2, useBoneMapping: false);
				Vec3 vec = globalFrame.TransformToParent(in boneEntitialFrame.origin);
				Vec3 vec2 = globalFrame.TransformToParent(in boneEntitialFrame2.origin);
				Vec3 vec3 = globalFrame.TransformToParent(boneEntitialFrame2.TransformToParent(currentUsageItem.AmmoOffset));
				Vec3 vec4 = velocity;
				if (vec4.Normalize() < 0.01f)
				{
					return;
				}
				float length = (position - vec).Length;
				if (float.IsNaN(length) || length > 2.5f || (vec - shooterAgent.Position).Length > 3.5f)
				{
					return;
				}
				Vec3 vec5 = vec3 - vec;
				float num = Vec3.DotProduct(vec5, vec4);
				float length2 = (vec5 - vec4 * num).Length;
				bool flag = (vec2 - vec).Length < 0.45f && num > 0.05f && num < 1.7f && length2 < 0.4f;
				float num2 = Math.Max(0.12f, Math.Min(0.45f, currentUsageItem.AmmoOffset.Length * 0.5f));
				Vec3 vec6 = (flag ? (vec3 - vec4 * 0.35f) : (vec + vec4 * num2));
				float length3 = (position - vec6).Length;
				if (!float.IsNaN(length3) && !float.IsInfinity(length3) && !(length3 > 3f))
				{
					if (shooterAgent.IsMainAgent && _logged.Add(item.StringId))
					{
						string[] array = new string[16]
						{
							"[SC Muzzle v2] ", item.StringId, " native=", null, null, null, null, null, null, null,
							null, null, null, null, null, null
						};
						Vec3 vec7 = position;
						array[3] = vec7.ToString();
						array[4] = " handR=";
						vec7 = vec;
						array[5] = vec7.ToString();
						array[6] = " itemR=";
						vec7 = vec2;
						array[7] = vec7.ToString();
						array[8] = " boneCandidate=";
						vec7 = vec3;
						array[9] = vec7.ToString();
						array[10] = " selected=";
						vec7 = vec6;
						array[11] = vec7.ToString();
						array[12] = " mode=";
						array[13] = (flag ? "item bone" : "hand+direction");
						array[14] = " delta=";
						array[15] = length3.ToString();
						Debug.Print(string.Concat(array));
					}
					position = vec6;
				}
			}
			catch (Exception ex)
			{
				if (!_error)
				{
					_error = true;
					Debug.Print("[SC Muzzle] " + ex.Message);
				}
			}
		}

		static MuzzlePatch()
		{
			Blasters.Add("swsc_relby_k23_blaster_pistol_sc_v16_refined");
			Blasters.Add("swsc_gingy_a_180_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_dc_15s_carbine_sc_v16_refined");
			Blasters.Add("swsc_il_25x_blaster_sc_v16_worn");
			Blasters.Add("swsc_gingy_dp_23_shotgun_sc_v16_refined");
			Blasters.Add("swsc_gingy_dc_15x_sniper_sc_v16_refined");
			Blasters.Add("swsc_gingy_dc_15a_rifle_commando_sc_v16_refined");
			Blasters.Add("swsc_gingy_dc_15x_sniper_sc_v16_worn");
			Blasters.Add("swsc_gingy_dp_23_shotgun_sc_v16_worn");
			Blasters.Add("swsc_q2_blaster_pistol_sc_v16_refined");
			Blasters.Add("swsc_gingy_acp_repeater_gun_sc_v16_worn");
			Blasters.Add("swsc_mk_ii_paladin_blaster_rifle_sc_v16_refined");
			Blasters.Add("swsc_gingy_z_6_cannon_sc_v16_worn");
			Blasters.Add("swsc_gingy_dc_15s_carbine_sc_v16_worn");
			Blasters.Add("swsc_gingy_e_5c_rifle_sc_v16_refined");
			Blasters.Add("swsc_worn_galactic_blaster_sc_v16_refined");
			Blasters.Add("swsc_gingy_rg_4d_pistol_sc_v16_refined");
			Blasters.Add("swsc_gingy_e_5c_rifle_sc_v16_worn");
			Blasters.Add("a_280_rifle_sc_v16_worn");
			Blasters.Add("swsc_gingy_westar_35_pistol_sc_v16_refined");
			Blasters.Add("swsc_il_25x_blaster_sc_v16_refined");
			Blasters.Add("swsc_gingy_dc_17m_sniper_sc_v16_refined");
			Blasters.Add("swsc_gingy_dc_17m_rifle_sc_v16_refined");
			Blasters.Add("swsc_lj_50_concussion_rifle_sc_v16_worn");
			Blasters.Add("swsc_gingy_mandalorian_heavy_pistol_sc_v16_refined");
			Blasters.Add("swsc_q2_blaster_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_rg_4d_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_de_10_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_de_10_pistol_sc_v16_refined");
			Blasters.Add("swsc_worn_galactic_blaster_sc_v16_worn");
			Blasters.Add("swsc_gingy_dc_17m_sniper_sc_v16_worn");
			Blasters.Add("swsc_dlt_19x_sniper_rifle_sc_v16_worn");
			Blasters.Add("swsc_gingy_model_73_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_dc_15sa_pistol_sc_v16_refined");
			Blasters.Add("swsc_gingy_e_5c_rifle_sc_v16_recruit");
			Blasters.Add("swsc_quarren_spear_blaster_sc_v16_refined");
			Blasters.Add("swsc_lj_50_concussion_rifle_sc_v16_refined");
			Blasters.Add("swsc_gingy_model_73_pistol_sc_v16_recruit");
			Blasters.Add("swsc_dlt_19x_sniper_rifle_sc_v16_refined");
			Blasters.Add("swsc_gingy_z_6_cannon_sc_v16_refined");
			Blasters.Add("swsc_shadow_repeater_sc_v16_worn");
			Blasters.Add("swsc_gingy_acp_repeater_gun_sc_v16_refined");
			Blasters.Add("swsc_quarren_spear_blaster_sc_v16_worn");
			Blasters.Add("swsc_gingy_cdef_pistol_sc_v16_refined");
			Blasters.Add("a_280_rifle_sc_v16_refined");
			Blasters.Add("swsc_shadow_repeater_sc_v16_refined");
			Blasters.Add("swsc_dh_447_sniper_rifle_sc_v16_worn");
			Blasters.Add("swsc_gingy_ca_87_blaster_sc_v16_worn");
			Blasters.Add("swsc_dl_18_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_dg_29_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_westar_34_pistol_sc_v16_worn");
			Blasters.Add("swsc_dl_18_pistol_sc_v16_refined");
			Blasters.Add("swsc_mk_ii_paladin_blaster_rifle_sc_v16_worn");
			Blasters.Add("swsc_gingy_dc_17_pistol_sc_v16_refined");
			Blasters.Add("ee_3_carbine_sc_v16_refined");
			Blasters.Add("swsc_gingy_dc_15sa_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_dc_17m_rifle_sc_v16_worn");
			Blasters.Add("swsc_gingy_mandalorian_pistol_sc_v16_refined");
			Blasters.Add("swsc_gingy_cdef_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_mandalorian_pistol_sc_v16_worn");
			Blasters.Add("swsc_dh_447_sniper_rifle_sc_v16_refined");
			Blasters.Add("swsc_gingy_dc_17_pistol_sc_v16_recruit");
			Blasters.Add("swsc_gingy_a_180_pistol_sc_v16_refined");
			Blasters.Add("ee_3_carbine_sc_v16_worn");
			Blasters.Add("swsc_gingy_mandalorian_pistol_sc_v16_recruit");
			Blasters.Add("swsc_gingy_dc_17_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_mandalorian_heavy_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_dg_29_pistol_sc_v16_refined");
			Blasters.Add("swsc_relby_k23_blaster_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_ca_87_blaster_sc_v16_refined");
			Blasters.Add("swsc_gingy_westar_35_pistol_sc_v16_worn");
			Blasters.Add("swsc_gingy_dc_15a_rifle_commando_sc_v16_worn");
			Blasters.Add("swsc_gingy_model_73_pistol_sc_v16_refined");
			Blasters.Add("swsc_gingy_westar_34_pistol_sc_v16_refined");
		}
	}
}
