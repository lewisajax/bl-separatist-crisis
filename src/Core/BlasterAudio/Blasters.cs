using System;
using System.Collections.Generic;

namespace SeparatistCrisis.BlasterAudio
{
	public static class Blasters
	{
		private static readonly HashSet<string> ids;

		public static bool Contains(string id)
		{
			if (id != null)
			{
				return ids.Contains(id);
			}
			return false;
		}

		public static void AddNewWeapons(string id, ref bool __result)
		{
			if (Contains(id))
			{
				__result = true;
			}
		}

		static Blasters()
		{
			ids = new HashSet<string>(StringComparer.Ordinal)
			{
				"swsc_barc_dl18_pistol", "swsc_dh_447_sniper_rifle", "swsc_dl_18_pistol", "swsc_dlt_19x_sniper_rifle", "swsc_ee_3_blaster_carbine", "swsc_ee_4_blaster_carbine", "swsc_geonosian_sonic_blaster", "swsc_il_25x_blaster", "swsc_lj_50_concussion_rifle", "swsc_mk_ii_paladin_blaster_rifle",
				"swsc_mon_calamari_spear_blaster", "swsc_q2_blaster_pistol", "swsc_quarren_spear_blaster", "swsc_relby_k23_blaster_pistol", "swsc_sci_fi_blaster_rifle", "swsc_shadow_repeater", "swsc_slavemaster_stun_carbine", "swsc_test_blaster", "swsc_worn_galactic_blaster"
			};
			ids.Add("swsc_relby_k23_blaster_pistol_sc_v16_refined");
			ids.Add("swsc_gingy_a_180_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_dc_15s_carbine_sc_v16_refined");
			ids.Add("swsc_il_25x_blaster_sc_v16_worn");
			ids.Add("swsc_gingy_dp_23_shotgun_sc_v16_refined");
			ids.Add("swsc_gingy_dc_15x_sniper_sc_v16_refined");
			ids.Add("swsc_gingy_dc_15a_rifle_commando_sc_v16_refined");
			ids.Add("swsc_gingy_dc_15x_sniper_sc_v16_worn");
			ids.Add("swsc_gingy_dp_23_shotgun_sc_v16_worn");
			ids.Add("swsc_q2_blaster_pistol_sc_v16_refined");
			ids.Add("swsc_gingy_acp_repeater_gun_sc_v16_worn");
			ids.Add("swsc_mk_ii_paladin_blaster_rifle_sc_v16_refined");
			ids.Add("swsc_gingy_z_6_cannon_sc_v16_worn");
			ids.Add("swsc_gingy_dc_15s_carbine_sc_v16_worn");
			ids.Add("swsc_gingy_e_5c_rifle_sc_v16_refined");
			ids.Add("swsc_worn_galactic_blaster_sc_v16_refined");
			ids.Add("swsc_gingy_rg_4d_pistol_sc_v16_refined");
			ids.Add("swsc_gingy_e_5c_rifle_sc_v16_worn");
			ids.Add("a_280_rifle_sc_v16_worn");
			ids.Add("swsc_gingy_westar_35_pistol_sc_v16_refined");
			ids.Add("swsc_il_25x_blaster_sc_v16_refined");
			ids.Add("swsc_gingy_dc_17m_sniper_sc_v16_refined");
			ids.Add("swsc_gingy_dc_17m_rifle_sc_v16_refined");
			ids.Add("swsc_lj_50_concussion_rifle_sc_v16_worn");
			ids.Add("swsc_gingy_mandalorian_heavy_pistol_sc_v16_refined");
			ids.Add("swsc_q2_blaster_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_rg_4d_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_de_10_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_de_10_pistol_sc_v16_refined");
			ids.Add("swsc_worn_galactic_blaster_sc_v16_worn");
			ids.Add("swsc_gingy_dc_17m_sniper_sc_v16_worn");
			ids.Add("swsc_dlt_19x_sniper_rifle_sc_v16_worn");
			ids.Add("swsc_gingy_model_73_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_dc_15sa_pistol_sc_v16_refined");
			ids.Add("swsc_gingy_e_5c_rifle_sc_v16_recruit");
			ids.Add("swsc_quarren_spear_blaster_sc_v16_refined");
			ids.Add("swsc_lj_50_concussion_rifle_sc_v16_refined");
			ids.Add("swsc_gingy_model_73_pistol_sc_v16_recruit");
			ids.Add("sw_jawa_ionblaster_sc_v16_worn");
			ids.Add("swsc_dlt_19x_sniper_rifle_sc_v16_refined");
			ids.Add("swsc_gingy_z_6_cannon_sc_v16_refined");
			ids.Add("swsc_shadow_repeater_sc_v16_worn");
			ids.Add("swsc_gingy_acp_repeater_gun_sc_v16_refined");
			ids.Add("swsc_quarren_spear_blaster_sc_v16_worn");
			ids.Add("swsc_gingy_cdef_pistol_sc_v16_refined");
			ids.Add("a_280_rifle_sc_v16_refined");
			ids.Add("swsc_shadow_repeater_sc_v16_refined");
			ids.Add("swsc_dh_447_sniper_rifle_sc_v16_worn");
			ids.Add("swsc_gingy_ca_87_blaster_sc_v16_worn");
			ids.Add("swsc_dl_18_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_dg_29_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_westar_34_pistol_sc_v16_worn");
			ids.Add("swsc_dl_18_pistol_sc_v16_refined");
			ids.Add("swsc_mk_ii_paladin_blaster_rifle_sc_v16_worn");
			ids.Add("swsc_gingy_dc_17_pistol_sc_v16_refined");
			ids.Add("ee_3_carbine_sc_v16_refined");
			ids.Add("swsc_gingy_dc_15sa_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_dc_17m_rifle_sc_v16_worn");
			ids.Add("swsc_gingy_mandalorian_pistol_sc_v16_refined");
			ids.Add("swsc_gingy_cdef_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_mandalorian_pistol_sc_v16_worn");
			ids.Add("swsc_dh_447_sniper_rifle_sc_v16_refined");
			ids.Add("swsc_gingy_dc_17_pistol_sc_v16_recruit");
			ids.Add("swsc_gingy_a_180_pistol_sc_v16_refined");
			ids.Add("ee_3_carbine_sc_v16_worn");
			ids.Add("swsc_gingy_mandalorian_pistol_sc_v16_recruit");
			ids.Add("swsc_gingy_dc_17_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_mandalorian_heavy_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_dg_29_pistol_sc_v16_refined");
			ids.Add("swsc_relby_k23_blaster_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_ca_87_blaster_sc_v16_refined");
			ids.Add("sw_jawa_ionblaster_sc_v16_refined");
			ids.Add("swsc_gingy_westar_35_pistol_sc_v16_worn");
			ids.Add("swsc_gingy_dc_15a_rifle_commando_sc_v16_worn");
			ids.Add("swsc_gingy_model_73_pistol_sc_v16_refined");
			ids.Add("swsc_gingy_westar_34_pistol_sc_v16_refined");
		}
	}
}
