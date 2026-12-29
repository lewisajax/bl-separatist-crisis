using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWScopedReticle;

public sealed class Reticle : MissionLogic
{
	private static readonly HashSet<string> reticleIds;

	private static bool installed;

	private static MethodInfo arrows;

	public override void AfterStart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected Obj, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected Obj, but got Unknown
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Expected Obj, but got Unknown
		if (installed)
		{
			return;
		}
		try
		{
			Harmony val = new Harmony("swsc.scoped.quarren.reticle");
			Type type = AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Mission.MissionGauntletCrosshair");
			MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "GetShouldCrosshairBeVisible", (Type[])null, (Type[])null));
			arrows = ((type == null) ? null : AccessTools.Method(type, "GetShouldArrowsBeVisible", (Type[])null, (Type[])null));
			if (methodInfo == null || arrows == null || methodInfo.ReturnType != typeof(bool) || arrows.ReturnType != typeof(bool) || methodInfo.GetParameters().Length != 0 || arrows.GetParameters().Length != 0)
			{
				Debug.Print("[SWScopedReticle] crosshair API missing");
				return;
			}
			val.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(Reticle).GetMethod("Postfix")), (HarmonyMethod)null, (HarmonyMethod)null);
			Type type2 = AccessTools.TypeByName("SeparatistCrisis.BlasterTest.BlasterSoundLogic");
			MethodInfo methodInfo2 = ((type2 == null) ? null : AccessTools.Method(type2, "IsBlaster", new Type[1] { typeof(string) }, (Type[])null));
			if (methodInfo2 != null && methodInfo2.IsStatic && methodInfo2.ReturnType == typeof(bool))
			{
				val.Patch((MethodBase)methodInfo2, (HarmonyMethod)null, new HarmonyMethod(typeof(Blasters).GetMethod("AddNewWeapons")), (HarmonyMethod)null, (HarmonyMethod)null);
				MethodInfo methodInfo3 = AccessTools.Method(type2, "OnAgentShootMissile", new Type[7]
				{
					typeof(Agent),
					typeof(EquipmentIndex),
					typeof(Vec3),
					typeof(Vec3),
					typeof(Mat3),
					typeof(bool),
					typeof(int)
				}, (Type[])null);
				if (methodInfo3 != null)
				{
					val.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(DonorAudio).GetMethod("ShotPrefix")), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				Debug.Print("[SWScopedReticle] original sound handler expanded to all registered test blasters");
			}
			else
			{
				Debug.Print("[SWScopedReticle] blaster sound handler missing");
			}
			Type type3 = AccessTools.TypeByName("SWDroideka.DroidekaBehavior");
			MethodInfo methodInfo4 = ((type3 == null) ? null : AccessTools.Method(type3, "Sound", new Type[2]
			{
				typeof(int),
				typeof(Vec3)
			}, (Type[])null));
			if (methodInfo4 != null)
			{
				val.Patch((MethodBase)methodInfo4, new HarmonyMethod(typeof(DirectAudio).GetMethod("DroidekaPrefix")), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			installed = true;
		}
		catch (Exception ex)
		{
			Debug.Print("[SWScopedReticle] " + ex.Message);
		}
	}

	public static void Postfix(object __instance, ref bool __result)
	{
		try
		{
			Agent agent = Mission.Current?.MainAgent;
			if (agent == null || !agent.IsActive())
			{
				return;
			}
			MissionWeapon wieldedWeapon = agent.WieldedWeapon;
			if (agent.Controller == AgentControllerType.Player && agent.MountAgent?.Monster?.StringId == "sw_atrt_light" && (wieldedWeapon.IsEmpty || wieldedWeapon.Item?.StringId == "sw_atrt_gun_control"))
			{
				__result = BannerlordConfig.DisplayTargetingReticule && agent.CombatActionsEnabled && !Mission.Current.IsOrderMenuOpen;
			}
			else if (!wieldedWeapon.IsEmpty && wieldedWeapon.Item != null && (wieldedWeapon.Item.StringId == "dka_guns" || (agent.Controller == AgentControllerType.Player && (reticleIds.Contains(wieldedWeapon.Item.StringId) || Blasters.Contains(wieldedWeapon.Item.StringId)))) && wieldedWeapon.CurrentUsageItem != null && wieldedWeapon.CurrentUsageItem.WeaponClass == WeaponClass.Crossbow)
			{
				if (!BannerlordConfig.DisplayTargetingReticule)
				{
					__result = false;
				}
				else
				{
					__result = true;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	static Reticle()
	{
		reticleIds = new HashSet<string>(StringComparer.Ordinal)
		{
			"a_280_rifle", "acp_repeater_gun", "bowcaster", "dc_15a_rifle", "dc_15a_rifle_commando", "dc_15s_carbine", "dc_15x_sniper", "dc_17m_rifle", "dc_17m_sniper", "e_5_rifle",
			"ee_3_carbine", "mandalorian_heavy_pistol", "mandalorian_pistol", "model_73_pistol", "plx_launcher", "rg_4d_pistol", "swsc_dh_447_sniper_rifle", "swsc_dl_18_pistol", "swsc_dlt_19x_sniper_rifle", "swsc_geonosian_sonic_blaster",
			"swsc_gingy_a_180_pistol", "swsc_gingy_a_280_rifle", "swsc_gingy_acp_repeater_gun", "swsc_gingy_bowcaster", "swsc_gingy_ca_87_blaster", "swsc_gingy_cdef_pistol", "swsc_gingy_dc_15a_rifle", "swsc_gingy_dc_15a_rifle_commando", "swsc_gingy_dc_15s_carbine", "swsc_gingy_dc_15sa_pistol",
			"swsc_gingy_dc_15x_sniper", "swsc_gingy_dc_17_pistol", "swsc_gingy_dc_17m_rifle", "swsc_gingy_dc_17m_sniper", "swsc_gingy_de_10_pistol", "swsc_gingy_dg_29_pistol", "swsc_gingy_dp_23_shotgun", "swsc_gingy_e_5_rifle", "swsc_gingy_e_5c_rifle", "swsc_gingy_ee3_carbine",
			"swsc_gingy_mandalorian_heavy_pistol", "swsc_gingy_mandalorian_pistol", "swsc_gingy_model_73_pistol", "swsc_gingy_plx_launcher", "swsc_gingy_rg_4d_pistol", "swsc_gingy_westar_34_pistol", "swsc_gingy_westar_35_pistol", "swsc_gingy_z_6_cannon", "swsc_il_25x_blaster", "swsc_lj_50_concussion_rifle",
			"swsc_mk_ii_paladin_blaster_rifle", "swsc_q2_blaster_pistol", "swsc_quarren_spear_blaster", "swsc_relby_k23_blaster_pistol", "swsc_sci_fi_blaster_rifle", "swsc_shadow_repeater", "swsc_test_blaster", "swsc_worn_galactic_blaster"
		};
		reticleIds.Add("swsc_relby_k23_blaster_pistol_sc_v16_refined");
		reticleIds.Add("swsc_gingy_a_180_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_dc_15s_carbine_sc_v16_refined");
		reticleIds.Add("swsc_il_25x_blaster_sc_v16_worn");
		reticleIds.Add("swsc_gingy_dp_23_shotgun_sc_v16_refined");
		reticleIds.Add("swsc_gingy_dc_15x_sniper_sc_v16_refined");
		reticleIds.Add("swsc_gingy_dc_15a_rifle_commando_sc_v16_refined");
		reticleIds.Add("swsc_gingy_dc_15x_sniper_sc_v16_worn");
		reticleIds.Add("swsc_gingy_dp_23_shotgun_sc_v16_worn");
		reticleIds.Add("swsc_q2_blaster_pistol_sc_v16_refined");
		reticleIds.Add("swsc_gingy_acp_repeater_gun_sc_v16_worn");
		reticleIds.Add("swsc_mk_ii_paladin_blaster_rifle_sc_v16_refined");
		reticleIds.Add("swsc_gingy_z_6_cannon_sc_v16_worn");
		reticleIds.Add("swsc_gingy_dc_15s_carbine_sc_v16_worn");
		reticleIds.Add("swsc_gingy_e_5c_rifle_sc_v16_refined");
		reticleIds.Add("swsc_worn_galactic_blaster_sc_v16_refined");
		reticleIds.Add("swsc_gingy_rg_4d_pistol_sc_v16_refined");
		reticleIds.Add("swsc_gingy_e_5c_rifle_sc_v16_worn");
		reticleIds.Add("a_280_rifle_sc_v16_worn");
		reticleIds.Add("swsc_gingy_westar_35_pistol_sc_v16_refined");
		reticleIds.Add("swsc_il_25x_blaster_sc_v16_refined");
		reticleIds.Add("swsc_gingy_dc_17m_sniper_sc_v16_refined");
		reticleIds.Add("swsc_gingy_dc_17m_rifle_sc_v16_refined");
		reticleIds.Add("swsc_lj_50_concussion_rifle_sc_v16_worn");
		reticleIds.Add("swsc_gingy_mandalorian_heavy_pistol_sc_v16_refined");
		reticleIds.Add("swsc_q2_blaster_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_rg_4d_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_de_10_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_de_10_pistol_sc_v16_refined");
		reticleIds.Add("swsc_worn_galactic_blaster_sc_v16_worn");
		reticleIds.Add("swsc_gingy_dc_17m_sniper_sc_v16_worn");
		reticleIds.Add("swsc_dlt_19x_sniper_rifle_sc_v16_worn");
		reticleIds.Add("swsc_gingy_model_73_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_dc_15sa_pistol_sc_v16_refined");
		reticleIds.Add("swsc_gingy_e_5c_rifle_sc_v16_recruit");
		reticleIds.Add("swsc_quarren_spear_blaster_sc_v16_refined");
		reticleIds.Add("swsc_lj_50_concussion_rifle_sc_v16_refined");
		reticleIds.Add("swsc_gingy_model_73_pistol_sc_v16_recruit");
		reticleIds.Add("sw_jawa_ionblaster_sc_v16_worn");
		reticleIds.Add("swsc_dlt_19x_sniper_rifle_sc_v16_refined");
		reticleIds.Add("swsc_gingy_z_6_cannon_sc_v16_refined");
		reticleIds.Add("swsc_shadow_repeater_sc_v16_worn");
		reticleIds.Add("swsc_gingy_acp_repeater_gun_sc_v16_refined");
		reticleIds.Add("swsc_quarren_spear_blaster_sc_v16_worn");
		reticleIds.Add("swsc_gingy_cdef_pistol_sc_v16_refined");
		reticleIds.Add("a_280_rifle_sc_v16_refined");
		reticleIds.Add("swsc_shadow_repeater_sc_v16_refined");
		reticleIds.Add("swsc_dh_447_sniper_rifle_sc_v16_worn");
		reticleIds.Add("swsc_gingy_ca_87_blaster_sc_v16_worn");
		reticleIds.Add("swsc_dl_18_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_dg_29_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_westar_34_pistol_sc_v16_worn");
		reticleIds.Add("swsc_dl_18_pistol_sc_v16_refined");
		reticleIds.Add("swsc_mk_ii_paladin_blaster_rifle_sc_v16_worn");
		reticleIds.Add("swsc_gingy_dc_17_pistol_sc_v16_refined");
		reticleIds.Add("ee_3_carbine_sc_v16_refined");
		reticleIds.Add("swsc_gingy_dc_15sa_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_dc_17m_rifle_sc_v16_worn");
		reticleIds.Add("swsc_gingy_mandalorian_pistol_sc_v16_refined");
		reticleIds.Add("swsc_gingy_cdef_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_mandalorian_pistol_sc_v16_worn");
		reticleIds.Add("swsc_dh_447_sniper_rifle_sc_v16_refined");
		reticleIds.Add("swsc_gingy_dc_17_pistol_sc_v16_recruit");
		reticleIds.Add("swsc_gingy_a_180_pistol_sc_v16_refined");
		reticleIds.Add("ee_3_carbine_sc_v16_worn");
		reticleIds.Add("swsc_gingy_mandalorian_pistol_sc_v16_recruit");
		reticleIds.Add("swsc_gingy_dc_17_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_mandalorian_heavy_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_dg_29_pistol_sc_v16_refined");
		reticleIds.Add("swsc_relby_k23_blaster_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_ca_87_blaster_sc_v16_refined");
		reticleIds.Add("sw_jawa_ionblaster_sc_v16_refined");
		reticleIds.Add("swsc_gingy_westar_35_pistol_sc_v16_worn");
		reticleIds.Add("swsc_gingy_dc_15a_rifle_commando_sc_v16_worn");
		reticleIds.Add("swsc_gingy_model_73_pistol_sc_v16_refined");
		reticleIds.Add("swsc_gingy_westar_34_pistol_sc_v16_refined");
	}
}
