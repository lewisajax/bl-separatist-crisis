using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SWScopedReticle;

public static class DonorAudio
{
	private static readonly Dictionary<string, string> families = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		{ "swsc_test_blaster", "dc15" },
		{ "swsc_ee_4_blaster_carbine", "ee3" },
		{ "swsc_slavemaster_stun_carbine", "e5" },
		{ "swsc_mk_ii_paladin_blaster_rifle", "dc15" },
		{ "swsc_il_25x_blaster", "dc15" },
		{ "swsc_dlt_19x_sniper_rifle", "dc15le" },
		{ "swsc_dh_447_sniper_rifle", "dc15le" },
		{ "swsc_shadow_repeater", "t21" },
		{ "swsc_ee_3_blaster_carbine", "ee3" },
		{ "swsc_sci_fi_blaster_rifle", "dc15" },
		{ "swsc_geonosian_sonic_blaster", "e5" },
		{ "swsc_lj_50_concussion_rifle", "t21" },
		{ "swsc_mon_calamari_spear_blaster", "dc15" },
		{ "swsc_quarren_spear_blaster", "dc15" },
		{ "swsc_relby_k23_blaster_pistol", "relby" },
		{ "swsc_dl_18_pistol", "bf2_dl44" },
		{ "swsc_worn_galactic_blaster", "bf2_dl44" },
		{ "swsc_q2_blaster_pistol", "dc17" },
		{ "swsc_barc_dl18_pistol", "bf2_dl44" }
	};

	private static readonly Dictionary<string, int> events = new Dictionary<string, int>(StringComparer.Ordinal);

	private static int messages;

	public static string Family(string id)
	{
		if (id == null || !families.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

    // Sound ownership comes from the compiled release clip, not the weapon ID.
    private static readonly HashSet<string> NativeFoot = new HashSet<string>(StringComparer.Ordinal)
    {
            "sc_mando_pistol_fitted_usage",
            "swsc_a280f_usage",
            "swsc_b2_wrist_usage",
            "swsc_barc_dl18_usage",
            "swsc_blaster_test_usage",
            "swsc_command_z6_usage",
            "swsc_dc15sf_usage",
            "swsc_dh447_usage",
            "swsc_g28_01_usage",
            "swsc_g28_02_usage",
            "swsc_g28_03_usage",
            "swsc_g28_04_usage",
            "swsc_g28_05_usage",
            "swsc_g28_06_usage",
            "swsc_g28_07_usage",
            "swsc_g28_08_usage",
            "swsc_g28_09_usage",
            "swsc_g28_10_usage",
            "swsc_gingy_launcher",
            "swsc_gingy_rifle",
            "swsc_gingy_rifle2",
            "swsc_hemp_original_launcher",
            "swsc_hemp_original_rifle",
            "swsc_hemp_original_rifle2",
            "swsc_il25x_usage",
            "swsc_paladin_usage",
            "swsc_shadow_usage",
            "swsc_shared_rifle_usage",
            "swsc_tripo_dl18_pistol_usage",
            "swsc_tripo_geonosian_sonic_usage",
            "swsc_tripo_lj50_concussion_rifle_usage",
            "swsc_tripo_quarren_spear_a_usage",
            "swsc_tripo_sci_fi_rifle_usage",
            "swsc_tripo_worn_galactic_pistol_usage"
    };
    private static readonly HashSet<string> NativeMounted = new HashSet<string>(StringComparer.Ordinal)
    {
            "sc_mando_pistol_fitted_usage",
            "swsc_tripo_worn_galactic_pistol_audio_usage",
            "swsc_barc_dl18_usage",
            "swsc_cdef_pilot_usage",
            "swsc_gingy_pistol",
            "swsc_hemp_original_pistol",
            "swsc_tripo_dl18_pistol_usage",
            "swsc_tripo_q2_pistol_usage",
            "swsc_tripo_relby_k23_pistol_usage",
            "swsc_tripo_worn_galactic_pistol_usage"
    };

    public static bool ShotPrefix(Agent __0, EquipmentIndex __1, Vec3 __2)
    {
        try
        {
            Mission mission = Mission.Current;
            if (mission == null || __0 == null || __1 < EquipmentIndex.WeaponItemBeginSlot ||
                __1 >= EquipmentIndex.NumAllWeaponSlots || GameNetwork.IsMultiplayer) return true;
            MissionWeapon w = __0.Equipment[__1];
            if (w.IsEmpty || w.Item == null || w.CurrentUsageItem == null) return true;
            string id = w.Item.StringId;
            string usage = w.CurrentUsageItem.ItemUsage;
            // Vehicle cannons, droideka and B2 have separate native audio owners.
            if (id == "dka_guns" || usage == "swsc_b2_wrist_usage" || usage == "sc_walker_cannon_usage")
                return false;
            if ((__0.MountAgent == null ? NativeFoot : NativeMounted).Contains(usage))
                return false;
            string family = Family(id);
            if (family == null) return true;
            bool local = __0 == mission.MainAgent;
            Vec3 pos = local ? __0.GetEyeGlobalPosition() : __2;
            // Native registered 3D event first; the previous UI 2D-first path could
            // acknowledge playback despite no audible battle shot.
            if (DirectAudio.Route(mission, family, pos, local)) return false;
            int eventId = SoundEvent.GetEventIdFromString("swsc/hemp/" + family);
            if (eventId >= 0)
            {
                mission.MakeSound(eventId, pos, false, true, -1, -1);
                return false;
            }
            return true;
        }
        catch (Exception ex)
        {
            if (messages++ < 20) Debug.Print("[SW donor audio] " + ex.Message);
            return true;
        }
    }

	static DonorAudio()
	{
		families.Add("swsc_gingy_plx_launcher", "dc15");
		families.Add("plx_launcher", "dc15");
		families.Add("swsc_gingy_z_6_cannon_sc_command", "t21");
		families.Add("swsc_gingy_bowcaster", "dc15le");
		families.Add("swsc_gingy_ee3_carbine", "ee3");
		families.Add("swsc_gingy_e_5_rifle", "e5");
		families.Add("swsc_gingy_dc_15a_rifle", "dc15");
		families.Add("swsc_gingy_acp_repeater_gun", "t21");
		families.Add("swsc_gingy_dc_17m_sniper", "dc15le");
		families.Add("a_280_rifle", "dc15");
		families.Add("swsc_gingy_e_5c_rifle_sc_v16_recruit", "e5");
		families.Add("swsc_gingy_z_6_cannon", "t21");
		families.Add("swsc_gingy_westar_34_pistol", "bf2_dl44");
		families.Add("ee_3_carbine_sc_v16_worn", "ee3");
		families.Add("swsc_gingy_mandalorian_pistol", "bf2_dl44");
		families.Add("swsc_gingy_mandalorian_heavy_pistol", "bf2_dl44");
		families.Add("swsc_gingy_model_73_pistol", "bf2_dl44");
		families.Add("swsc_gingy_westar_35_pistol", "bf2_dl44");
		families.Add("swsc_gingy_e_5c_rifle_sc_v16_worn", "e5");
		families.Add("swsc_gingy_dc_17_pistol", "dc17");
		families.Add("mandalorian_pistol", "bf2_dl44");
		families.Add("swsc_gingy_model_73_pistol_sc_v16_recruit", "bf2_dl44");
		families.Add("model_73_pistol", "bf2_dl44");
		families.Add("a_280_rifle_sc_v16_worn", "dc15");
		families.Add("mandalorian_heavy_pistol", "bf2_dl44");
		families.Add("ee_3_carbine", "ee3");
		families.Add("swsc_gingy_mandalorian_pistol_sc_v16_recruit", "bf2_dl44");
		families.Add("swsc_gingy_dc_15a_rifle_commando", "dc15");
		families.Add("swsc_gingy_dc_17_pistol_sc_v16_recruit", "dc17");
		families.Add("swsc_gingy_dc_15s_carbine_sc_v16_worn", "dc15");
		families.Add("swsc_gingy_dc_15s_carbine", "dc15");
		families.Add("swsc_gingy_e_5c_rifle", "e5");
		families.Add("swsc_relby_k23_blaster_pistol_sc_v16_refined", "relby");
		families.Add("swsc_gingy_a_180_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_gingy_dc_15s_carbine_sc_v16_refined", "dc15");
		families.Add("swsc_il_25x_blaster_sc_v16_worn", "dc15");
		families.Add("swsc_gingy_dp_23_shotgun_sc_v16_refined", "dc15");
		families.Add("swsc_gingy_dc_15x_sniper_sc_v16_refined", "dc15le");
		families.Add("sw_jawa_ionblaster", "bf2_dl44");
		families.Add("swsc_gingy_dc_15a_rifle_commando_sc_v16_refined", "dc15");
		families.Add("swsc_gingy_dc_15x_sniper_sc_v16_worn", "dc15le");
		families.Add("swsc_gingy_dp_23_shotgun_sc_v16_worn", "dc15");
		families.Add("swsc_q2_blaster_pistol_sc_v16_refined", "dc17");
		families.Add("swsc_gingy_acp_repeater_gun_sc_v16_worn", "t21");
		families.Add("swsc_mk_ii_paladin_blaster_rifle_sc_v16_refined", "dc15");
		families.Add("swsc_gingy_cdef_pistol", "bf2_dl44");
		families.Add("dc_17m_rifle", "dc15");
		families.Add("swsc_gingy_z_6_cannon_sc_v16_worn", "t21");
		families.Add("rg_4d_pistol", "bf2_dl44");
		families.Add("swsc_gingy_e_5c_rifle_sc_v16_refined", "e5");
		families.Add("swsc_worn_galactic_blaster_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_gingy_rg_4d_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_gingy_westar_35_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_il_25x_blaster_sc_v16_refined", "dc15");
		families.Add("swsc_gingy_dc_17m_sniper_sc_v16_refined", "dc15le");
		families.Add("swsc_gingy_dc_17m_rifle", "dc15");
		families.Add("swsc_gingy_dc_17m_rifle_sc_v16_refined", "dc15");
		families.Add("swsc_lj_50_concussion_rifle_sc_v16_worn", "t21");
		families.Add("swsc_gingy_mandalorian_heavy_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_q2_blaster_pistol_sc_v16_worn", "dc17");
		families.Add("swsc_gingy_rg_4d_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_gingy_de_10_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("dc_15a_rifle_commando", "dc15");
		families.Add("swsc_gingy_de_10_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("bowcaster", "dc15le");
		families.Add("swsc_worn_galactic_blaster_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_gingy_dc_17m_sniper_sc_v16_worn", "dc15le");
		families.Add("swsc_dlt_19x_sniper_rifle_sc_v16_worn", "dc15le");
		families.Add("dc_17m_sniper", "dc15le");
		families.Add("swsc_gingy_dg_29_pistol", "bf2_dl44");
		families.Add("acp_repeater_gun", "t21");
		families.Add("swsc_gingy_model_73_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_gingy_dc_15sa_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_gingy_dc_15sa_pistol", "bf2_dl44");
		families.Add("swsc_quarren_spear_blaster_sc_v16_refined", "dc15");
		families.Add("swsc_lj_50_concussion_rifle_sc_v16_refined", "t21");
		families.Add("sw_jawa_ionblaster_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_dlt_19x_sniper_rifle_sc_v16_refined", "dc15le");
		families.Add("swsc_gingy_z_6_cannon_sc_v16_refined", "t21");
		families.Add("swsc_shadow_repeater_sc_v16_worn", "t21");
		families.Add("swsc_gingy_acp_repeater_gun_sc_v16_refined", "t21");
		families.Add("swsc_gingy_dp_23_shotgun", "dc15");
		families.Add("dc_15a_rifle", "dc15");
		families.Add("swsc_quarren_spear_blaster_sc_v16_worn", "dc15");
		families.Add("swsc_gingy_cdef_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_gingy_a_280_rifle", "dc15");
		families.Add("a_280_rifle_sc_v16_refined", "dc15");
		families.Add("dc_15x_sniper", "dc15le");
		families.Add("swsc_shadow_repeater_sc_v16_refined", "t21");
		families.Add("swsc_dh_447_sniper_rifle_sc_v16_worn", "dc15le");
		families.Add("swsc_gingy_ca_87_blaster_sc_v16_worn", "dc15");
		families.Add("swsc_dl_18_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_gingy_dg_29_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_gingy_westar_34_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_dl_18_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_gingy_rg_4d_pistol", "bf2_dl44");
		families.Add("swsc_mk_ii_paladin_blaster_rifle_sc_v16_worn", "dc15");
		families.Add("swsc_gingy_dc_17_pistol_sc_v16_refined", "dc17");
		families.Add("ee_3_carbine_sc_v16_refined", "ee3");
		families.Add("swsc_gingy_dc_15sa_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_gingy_dc_17m_rifle_sc_v16_worn", "dc15");
		families.Add("swsc_gingy_mandalorian_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_gingy_cdef_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_gingy_ca_87_blaster", "dc15");
		families.Add("swsc_gingy_mandalorian_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_dh_447_sniper_rifle_sc_v16_refined", "dc15le");
		families.Add("swsc_gingy_a_180_pistol", "bf2_dl44");
		families.Add("swsc_gingy_a_180_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_gingy_dc_17_pistol_sc_v16_worn", "dc17");
		families.Add("swsc_gingy_mandalorian_heavy_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("e_5_rifle", "e5");
		families.Add("swsc_gingy_de_10_pistol", "bf2_dl44");
		families.Add("swsc_gingy_dg_29_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("dc_15s_carbine", "dc15");
		families.Add("swsc_relby_k23_blaster_pistol_sc_v16_worn", "relby");
		families.Add("swsc_gingy_ca_87_blaster_sc_v16_refined", "dc15");
		families.Add("sw_jawa_ionblaster_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_gingy_westar_35_pistol_sc_v16_worn", "bf2_dl44");
		families.Add("swsc_gingy_dc_15a_rifle_commando_sc_v16_worn", "dc15");
		families.Add("swsc_gingy_model_73_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_gingy_westar_34_pistol_sc_v16_refined", "bf2_dl44");
		families.Add("swsc_gingy_dc_15x_sniper", "dc15le");
	}
}
