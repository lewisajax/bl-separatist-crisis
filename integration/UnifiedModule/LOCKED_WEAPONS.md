# Locked weapons - mandatory project rule

LOCKED means excluded from ALL bulk edits; no edits to equipped transforms, meshes, animation/action/usage dependencies, firing settings, sounds, muzzle offsets, or holsters unless user explicitly authorizes changes to locked weapons. Shared dependencies must be isolated before editing unlocked weapons. Never auto-lock an untested candidate.

## Locked IDs
- swsc_dh_447_sniper_rifle - DH-447 Sniper Rifle
- swsc_dl_18_pistol - DL-18 Blaster Pistol
- swsc_dlt_19x_sniper_rifle - DLT-19X Sniper Rifle
- swsc_gingy_a_180_pistol - A 180 Blaster Pistol
- swsc_gingy_acp_repeater_gun - ACP Repeater Gun
- swsc_gingy_cdef_pistol - CDEF Blaster Pistol
- swsc_gingy_dc_15a_rifle_commando - DC-15A Commando Blaster Rifle
- swsc_gingy_dc_15s_carbine - DC-15S Blaster Carbine
- swsc_gingy_dc_15sa_pistol - DC 15SA Blaster Pistol
- swsc_gingy_dc_15x_sniper - DC-15X Sniper Rifle
- swsc_gingy_dc_17_pistol - DC-17 Hand Blaster
- swsc_gingy_dc_17m_rifle - DC-17M ICWS Rifle Config
- swsc_gingy_de_10_pistol - DE 10 Blaster Pistol
- swsc_gingy_dg_29_pistol - DG 29 Blaster Pistol
- swsc_gingy_dp_23_shotgun - DP 23 SHOTGUN
- swsc_gingy_mandalorian_heavy_pistol - Mandalorian Heavy Blaster Pistol
- swsc_gingy_mandalorian_pistol - Mandalorian Blaster Pistol
- swsc_gingy_model_73_pistol - Model 73 Blaster Pistol
- swsc_gingy_rg_4d_pistol - RG-4D Blaster Pistol
- swsc_gingy_westar_34_pistol - WESTAR 34 Blaster Pistol
- swsc_gingy_westar_35_pistol - WESTAR 35 Blaster Pistol
- swsc_gingy_z_6_cannon - Z 6 CANNON
- swsc_il_25x_blaster - IL-25X Blaster
- swsc_lj_50_concussion_rifle - LJ-50 Concussion Rifle
- swsc_mk_ii_paladin_blaster_rifle - Mk II Paladin Blaster Rifle
- swsc_q2_blaster_pistol - Q2 Blaster Pistol
- swsc_relby_k23_blaster_pistol - Relby K-23 Blaster Pistol
- swsc_sci_fi_blaster_rifle - E-10 Blaster
- swsc_shadow_repeater - Shadow Repeater
- swsc_test_blaster - Star Wars Test Blaster
- swsc_worn_galactic_blaster - Worn Galactic Blaster
- swsc_barc_dl18_pistol - mounted pistol variant

## Explicit exceptions
- swsc_gingy_a_280_rifle
- swsc_quarren_spear_blaster

## Retired - excluded from active item list
- swsc_gingy_dc_15a_rifle - retired Hemp weapon; non-Hemp save compatibility record only
- swsc_gingy_e_5_rifle - retired Hemp weapon; non-Hemp save compatibility record only
- swsc_gingy_ee3_carbine - retired Hemp weapon; non-Hemp save compatibility record only
- swsc_gingy_bowcaster - retired Hemp weapon; non-Hemp save compatibility record only
- swsc_geonosian_sonic_blaster
- swsc_mon_calamari_spear_blaster
- swsc_slavemaster_stun_carbine

Only explicitly authorized revisions are allowed on locked weapons, including holsters. Newly installed holster/firing corrections require in-game visual testing. Before any bulk change, read LOCKED_WEAPONS.json and verify locked item records and shared assets before and after. Never modify Blender viewport rotation, zoom, pan, perspective, bone shape or overlays. Keep armatures In Front; never switch to Stick or disable In Front.

Hemp original game-ready assets and configurations are protected: never alter his meshes, textures, animations, grips, attachment transforms, audio, muzzle offsets or holsters without explicit authorization. Preserve the existing donor files; do not include them in bulk modifications.
