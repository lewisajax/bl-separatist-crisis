<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Item[@id='push_fork' or @id='mp_vlandian_polearm' or @id='mp_empire_menavlion' or @id='mp_empire_cavalry_menavlion' or @id='mp_empire_long_menavlion' or @id='mp_empire_heavy_menavlion' or @id='mp_empire_polearm' or @id='mp_khuzait_glaive' or @id='mp_khuzait_heavy_glaive' or @id='mp_western_long_spear' or @id='mp_western_cavalry_spear' or @id='mp_western_short_spear' or @id='mp_western_spear' or @id='mp_western_pitchfork_metal' or @id='mp_western_pitchfork_wood' or @id='mp_western_scythe' or @id='mp_western_2h_sickle' or @id='mp_western_2h_shovel' or @id='mp_khuzait_spear' or @id='mp_khuzait_short_spear' or @id='mp_khuzait_long_spear' or @id='mp_khuzait_long_infantry_spear' or @id='mp_khuzait_cavalry_spear' or @id='mp_aserai_spear']|CraftedItem[@id='push_fork' or @id='mp_vlandian_polearm' or @id='mp_empire_menavlion' or @id='mp_empire_cavalry_menavlion' or @id='mp_empire_long_menavlion' or @id='mp_empire_heavy_menavlion' or @id='mp_empire_polearm' or @id='mp_khuzait_glaive' or @id='mp_khuzait_heavy_glaive' or @id='mp_western_long_spear' or @id='mp_western_cavalry_spear' or @id='mp_western_short_spear' or @id='mp_western_spear' or @id='mp_western_pitchfork_metal' or @id='mp_western_pitchfork_wood' or @id='mp_western_scythe' or @id='mp_western_2h_sickle' or @id='mp_western_2h_shovel' or @id='mp_khuzait_spear' or @id='mp_khuzait_short_spear' or @id='mp_khuzait_long_spear' or @id='mp_khuzait_long_infantry_spear' or @id='mp_khuzait_cavalry_spear' or @id='mp_aserai_spear']">
    <CraftedItem name="Rally Master Lance" crafting_template="SWSCTwoHandedPolearm" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="polearm_rally_master_lance_head" Type="Blade" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_shaft" Type="Handle" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='mp_aserai_bamboo_spear' or @id='mp_aserai_long_spear' or @id='mp_sturgia_short_spear' or @id='mp_sturgia_spear' or @id='mp_sturgia_long_spear' or @id='mp_sturgia_long_infantry_spear' or @id='mp_western_lance' or @id='mp_western_long_lance' or @id='mp_vlandian_heavy_lance' or @id='mp_empire_lance' or @id='mp_empire_heavy_lance' or @id='mp_khuzait_lance' or @id='mp_khuzait_lance_heavy' or @id='mp_khuzait_lance_long' or @id='mp_aserai_long_lance' or @id='mp_aserai_heavy_lance' or @id='mp_sturgia_lance' or @id='mp_sturgia_long_lance' or @id='mp_sturgia_heavy_lance' or @id='mp_battania_spear' or @id='mp_battania_long_spear' or @id='mp_battania_long_infantry_spear' or @id='mp_battania_cavalry_spear' or @id='mp_battania_lance']|CraftedItem[@id='mp_aserai_bamboo_spear' or @id='mp_aserai_long_spear' or @id='mp_sturgia_short_spear' or @id='mp_sturgia_spear' or @id='mp_sturgia_long_spear' or @id='mp_sturgia_long_infantry_spear' or @id='mp_western_lance' or @id='mp_western_long_lance' or @id='mp_vlandian_heavy_lance' or @id='mp_empire_lance' or @id='mp_empire_heavy_lance' or @id='mp_khuzait_lance' or @id='mp_khuzait_lance_heavy' or @id='mp_khuzait_lance_long' or @id='mp_aserai_long_lance' or @id='mp_aserai_heavy_lance' or @id='mp_sturgia_lance' or @id='mp_sturgia_long_lance' or @id='mp_sturgia_heavy_lance' or @id='mp_battania_spear' or @id='mp_battania_long_spear' or @id='mp_battania_long_infantry_spear' or @id='mp_battania_cavalry_spear' or @id='mp_battania_lance']">
    <CraftedItem name="Rally Master Lance" crafting_template="SWSCTwoHandedPolearm" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="polearm_rally_master_lance_head" Type="Blade" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_shaft" Type="Handle" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='mp_sturgia_great_spear' or @id='mp_test_polearm' or @id='mp_test_spear' or @id='mp_test_lance' or @id='mp_khuzait_throwing_spear' or @id='mp_khuzait_extra_throwing_spear' or @id='mp_ash_throwing_spear' or @id='mp_ash_throwing_spear_extra' or @id='mp_pilum' or @id='mp_pilum_extraammo' or @id='bo_staff' or @id='eastern_spear_1_t2_blunt' or @id='khuzait_polearm_1_t4_blunt' or @id='empire_lance_1_t3_blunt' or @id='empire_menavlion_1_t3_blunt' or @id='billhook_polearm_t2_blunt' or @id='vlandia_lance_1_t3_blunt' or @id='northern_spear_1_t2_blunt' or @id='peasant_pitchfork_1_t1' or @id='peasant_pitchfork_2_t1' or @id='peasant_polearm_1_t1' or @id='practice_spear_t1' or @id='western_spear_1_t2' or @id='western_spear_2_t2']|CraftedItem[@id='mp_sturgia_great_spear' or @id='mp_test_polearm' or @id='mp_test_spear' or @id='mp_test_lance' or @id='mp_khuzait_throwing_spear' or @id='mp_khuzait_extra_throwing_spear' or @id='mp_ash_throwing_spear' or @id='mp_ash_throwing_spear_extra' or @id='mp_pilum' or @id='mp_pilum_extraammo' or @id='bo_staff' or @id='eastern_spear_1_t2_blunt' or @id='khuzait_polearm_1_t4_blunt' or @id='empire_lance_1_t3_blunt' or @id='empire_menavlion_1_t3_blunt' or @id='billhook_polearm_t2_blunt' or @id='vlandia_lance_1_t3_blunt' or @id='northern_spear_1_t2_blunt' or @id='peasant_pitchfork_1_t1' or @id='peasant_pitchfork_2_t1' or @id='peasant_polearm_1_t1' or @id='practice_spear_t1' or @id='western_spear_1_t2' or @id='western_spear_2_t2']">
    <CraftedItem name="Rally Master Lance" crafting_template="SWSCTwoHandedPolearm" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="polearm_rally_master_lance_head" Type="Blade" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_shaft" Type="Handle" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='eastern_spear_1_t2' or @id='northern_spear_1_t2' or @id='imperial_spear_t2' or @id='highland_spear_t2' or @id='military_fork_t2' or @id='western_spear_3_t3' or @id='western_spear_4_t3' or @id='eastern_spear_2_t3' or @id='eastern_spear_3_t3' or @id='highland_spear_3_t3' or @id='southern_spear_3_t3' or @id='southern_spear_4_t3' or @id='northern_spear_2_t3' or @id='northern_spear_4_t4' or @id='eastern_throwing_spear_1_t3' or @id='triangluar_spear_t3' or @id='western_spear_4_t4' or @id='western_spear_5_t4' or @id='eastern_spear_4_t4' or @id='highland_spear_4_t4' or @id='northern_spear_3_t4' or @id='southern_spear_3_t4' or @id='eastern_throwing_spear_2_t4' or @id='imperial_throwing_spear_1_t4']|CraftedItem[@id='eastern_spear_1_t2' or @id='northern_spear_1_t2' or @id='imperial_spear_t2' or @id='highland_spear_t2' or @id='military_fork_t2' or @id='western_spear_3_t3' or @id='western_spear_4_t3' or @id='eastern_spear_2_t3' or @id='eastern_spear_3_t3' or @id='highland_spear_3_t3' or @id='southern_spear_3_t3' or @id='southern_spear_4_t3' or @id='northern_spear_2_t3' or @id='northern_spear_4_t4' or @id='eastern_throwing_spear_1_t3' or @id='triangluar_spear_t3' or @id='western_spear_4_t4' or @id='western_spear_5_t4' or @id='eastern_spear_4_t4' or @id='highland_spear_4_t4' or @id='northern_spear_3_t4' or @id='southern_spear_3_t4' or @id='eastern_throwing_spear_2_t4' or @id='imperial_throwing_spear_1_t4']">
    <CraftedItem name="Rally Master Lance" crafting_template="SWSCTwoHandedPolearm" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="polearm_rally_master_lance_head" Type="Blade" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_shaft" Type="Handle" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='imperial_throwing_spear_1_t4_2' or @id='wide_leaf_spear_t4' or @id='eastern_spear_5_t5' or @id='northern_spear_4_t5' or @id='billhook_polearm_t2' or @id='sturgia_polearm_1_t5' or @id='empire_polearm_1_t4' or @id='khuzait_polearm_1_t4' or @id='easter_polesword_t4' or @id='battania_polearm_1_t5' or @id='vlandia_polearm_1_t5' or @id='empire_polearm_2_t5' or @id='khuzait_polearm_2_t5' or @id='vlandia_lance_1_t3' or @id='empire_lance_1_t3' or @id='khuzait_lance_1_t3' or @id='aserai_lance_1_t5' or @id='vlandia_lance_2_t4' or @id='empire_lance_2_t4' or @id='sturgia_lance_1_t4' or @id='khuzait_lance_2_t4' or @id='vlandia_lance_3_t5' or @id='sturgia_lance_2_t5' or @id='empire_lance_3_t5']|CraftedItem[@id='imperial_throwing_spear_1_t4_2' or @id='wide_leaf_spear_t4' or @id='eastern_spear_5_t5' or @id='northern_spear_4_t5' or @id='billhook_polearm_t2' or @id='sturgia_polearm_1_t5' or @id='empire_polearm_1_t4' or @id='khuzait_polearm_1_t4' or @id='easter_polesword_t4' or @id='battania_polearm_1_t5' or @id='vlandia_polearm_1_t5' or @id='empire_polearm_2_t5' or @id='khuzait_polearm_2_t5' or @id='vlandia_lance_1_t3' or @id='empire_lance_1_t3' or @id='khuzait_lance_1_t3' or @id='aserai_lance_1_t5' or @id='vlandia_lance_2_t4' or @id='empire_lance_2_t4' or @id='sturgia_lance_1_t4' or @id='khuzait_lance_2_t4' or @id='vlandia_lance_3_t5' or @id='sturgia_lance_2_t5' or @id='empire_lance_3_t5']">
    <CraftedItem name="Rally Master Lance" crafting_template="SWSCTwoHandedPolearm" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="polearm_rally_master_lance_head" Type="Blade" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_shaft" Type="Handle" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='khuzait_lance_3_t5']|CraftedItem[@id='khuzait_lance_3_t5']">
    <CraftedItem name="Rally Master Lance" crafting_template="SWSCTwoHandedPolearm" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="polearm_rally_master_lance_head" Type="Blade" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_shaft" Type="Handle" scale_factor="100" />
        <Piece id="polearm_rally_master_lance_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='mp_default_dagger' or @id='seax_blunt' or @id='seax' or @id='celtic_dagger' or @id='Broad_Skaen' or @id='pugio' or @id='hooked_cleaver' or @id='gladius_b']|CraftedItem[@id='mp_default_dagger' or @id='seax_blunt' or @id='seax' or @id='celtic_dagger' or @id='Broad_Skaen' or @id='pugio' or @id='hooked_cleaver' or @id='gladius_b']">
    <CraftedItem name="Swept Vibrodagger" crafting_template="Vibrodagger" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibrodagger_swept_blade" Type="Blade" scale_factor="100" />
        <Piece id="vibrodagger_swept_guard" Type="Guard" scale_factor="100" />
        <Piece id="vibrodagger_lobed_handle" Type="Handle" scale_factor="100" />
        <Piece id="vibrodagger_horn_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='mp_vlandian_mace' or @id='mp_vlandian_cavalry_mace' or @id='mp_aserai_cavalry_mace' or @id='mp_vlandian_military_pick' or @id='mp_sturgia_mace' or @id='mp_empire_mace' or @id='mp_empire_cavalry_mace' or @id='mp_empire_heavy_mace' or @id='mp_battnia_heavy_mace' or @id='mp_khuzait_mace' or @id='mp_khuzait_heavy_mace' or @id='mp_khuzait_cavalry_mace' or @id='mp_aserai_mace' or @id='mp_aserai_heavy_mace' or @id='mp_vlandian_hammer' or @id='mp_sturgia_twohanded_hammer' or @id='mp_aserai_twohanded_mace' or @id='mp_battania_twohanded_hammer' or @id='mp_battania_mace' or @id='mp_test_mace' or @id='mp_test_twohandedmace' or @id='torch' or @id='peasant_maul_t1' or @id='peasant_maul_t1_2']|CraftedItem[@id='mp_vlandian_mace' or @id='mp_vlandian_cavalry_mace' or @id='mp_aserai_cavalry_mace' or @id='mp_vlandian_military_pick' or @id='mp_sturgia_mace' or @id='mp_empire_mace' or @id='mp_empire_cavalry_mace' or @id='mp_empire_heavy_mace' or @id='mp_battnia_heavy_mace' or @id='mp_khuzait_mace' or @id='mp_khuzait_heavy_mace' or @id='mp_khuzait_cavalry_mace' or @id='mp_aserai_mace' or @id='mp_aserai_heavy_mace' or @id='mp_vlandian_hammer' or @id='mp_sturgia_twohanded_hammer' or @id='mp_aserai_twohanded_mace' or @id='mp_battania_twohanded_hammer' or @id='mp_battania_mace' or @id='mp_test_mace' or @id='mp_test_twohandedmace' or @id='torch' or @id='peasant_maul_t1' or @id='peasant_maul_t1_2']">
    <CraftedItem name="Clone Riot Baton" crafting_template="SWSCMace" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="mace_clone_riot_baton_head" Type="Blade" scale_factor="100" />
        <Piece id="mace_clone_riot_baton_handle" Type="Handle" scale_factor="100" />
        <Piece id="mace_clone_riot_baton_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='peasant_hammer_1_t1' or @id='peasant_hammer_2_t1' or @id='horse_whip' or @id='bone_crusher_mace_t3' or @id='pernach_mace_t3' or @id='knights_fall_mace_t3' or @id='judgement_mace_t3' or @id='vlandia_mace_1_t2' or @id='empire_mace_1_t2' or @id='aserai_mace_1_t2' or @id='aserai_mace_2_t2' or @id='khuzait_mace_1_t2' or @id='battania_mace_1_t2' or @id='battania_mace_2_t2' or @id='aserai_mace_3_t3' or @id='battania_mace_1_t3' or @id='light_mace_t3' or @id='steel_mace_t3' or @id='morningstar_mace_t3' or @id='vlandia_mace_2_t4' or @id='empire_mace_2_t4' or @id='empire_mace_3_t4' or @id='aserai_mace_4_t4' or @id='khuzait_mace_2_t4']|CraftedItem[@id='peasant_hammer_1_t1' or @id='peasant_hammer_2_t1' or @id='horse_whip' or @id='bone_crusher_mace_t3' or @id='pernach_mace_t3' or @id='knights_fall_mace_t3' or @id='judgement_mace_t3' or @id='vlandia_mace_1_t2' or @id='empire_mace_1_t2' or @id='aserai_mace_1_t2' or @id='aserai_mace_2_t2' or @id='khuzait_mace_1_t2' or @id='battania_mace_1_t2' or @id='battania_mace_2_t2' or @id='aserai_mace_3_t3' or @id='battania_mace_1_t3' or @id='light_mace_t3' or @id='steel_mace_t3' or @id='morningstar_mace_t3' or @id='vlandia_mace_2_t4' or @id='empire_mace_2_t4' or @id='empire_mace_3_t4' or @id='aserai_mace_4_t4' or @id='khuzait_mace_2_t4']">
    <CraftedItem name="Clone Riot Baton" crafting_template="SWSCMace" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="mace_clone_riot_baton_head" Type="Blade" scale_factor="100" />
        <Piece id="mace_clone_riot_baton_handle" Type="Handle" scale_factor="100" />
        <Piece id="mace_clone_riot_baton_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='khuzait_mace_3_t4' or @id='shishpar_mace_t4' or @id='eastern_steel_mace_t4' or @id='vlandia_mace_3_t5' or @id='empire_mace_4_t5' or @id='empire_mace_5_t5' or @id='khuzait_mace_4_t5' or @id='aserai_mace_5_t4' or @id='sturgia_mace_2_t4' or @id='sturgia_mace_1_t3' or @id='flail' or @id='flail_b' or @id='shackle']|CraftedItem[@id='khuzait_mace_3_t4' or @id='shishpar_mace_t4' or @id='eastern_steel_mace_t4' or @id='vlandia_mace_3_t5' or @id='empire_mace_4_t5' or @id='empire_mace_5_t5' or @id='khuzait_mace_4_t5' or @id='aserai_mace_5_t4' or @id='sturgia_mace_2_t4' or @id='sturgia_mace_1_t3' or @id='flail' or @id='flail_b' or @id='shackle']">
    <CraftedItem name="Clone Riot Baton" crafting_template="SWSCMace" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="mace_clone_riot_baton_head" Type="Blade" scale_factor="100" />
        <Piece id="mace_clone_riot_baton_handle" Type="Handle" scale_factor="100" />
        <Piece id="mace_clone_riot_baton_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='mp_crossbow' or @id='mp_crossbow_faster_reload' or @id='mp_light_crossbow' or @id='mp_heavier_crossbow_faster_draw' or @id='mp_heavier_crossbow' or @id='mp_steppe_short_bow' or @id='mp_steppe_fast_short_bow' or @id='mp_steppe_superior_bow' or @id='mp_hunting_bow' or @id='mp_hunting_bow_faster_arrows' or @id='mp_fast_hunting_bow' or @id='mp_nomad_bow' or @id='mp_short_bow' or @id='mp_hunting_long_bow' or @id='mp_recurve_bow' or @id='mp_guards_bow' or @id='mp_superior_bow' or @id='mp_mountain_hunting_bow' or @id='mp_nordic_short_bow' or @id='mp_fast_short_bow' or @id='mp_strong_recurve_bow' or @id='mp_long_bow' or @id='mp_imperial_recurve_bow' or @id='mp_lowland_long_bow']|CraftedItem[@id='mp_crossbow' or @id='mp_crossbow_faster_reload' or @id='mp_light_crossbow' or @id='mp_heavier_crossbow_faster_draw' or @id='mp_heavier_crossbow' or @id='mp_steppe_short_bow' or @id='mp_steppe_fast_short_bow' or @id='mp_steppe_superior_bow' or @id='mp_hunting_bow' or @id='mp_hunting_bow_faster_arrows' or @id='mp_fast_hunting_bow' or @id='mp_nomad_bow' or @id='mp_short_bow' or @id='mp_hunting_long_bow' or @id='mp_recurve_bow' or @id='mp_guards_bow' or @id='mp_superior_bow' or @id='mp_mountain_hunting_bow' or @id='mp_nordic_short_bow' or @id='mp_fast_short_bow' or @id='mp_strong_recurve_bow' or @id='mp_long_bow' or @id='mp_imperial_recurve_bow' or @id='mp_lowland_long_bow']">
    <Item name="Model 73 Blaster Pistol" value="2200" body_name="bo_cross_bow_heavy" mesh="swsc_wgstd_model_73_pistol" culture="Culture.empire" weight="1.2" appearance="1" difficulty="0" Type="Crossbow" AmmoOffset="-0.328673, -0.027563, 0.164631" item_holsters="swsc_forward_mace_right_hip:swsc_forward_dagger_right_hip:swsc_forward_dagger_left_hip" holster_position_shift="0,0.05,0" is_merchandise="false"><xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute><ItemComponent><Weapon weapon_class="Crossbow" ammo_class="Bolt" ammo_limit="18" thrust_speed="75" speed_rating="63" missile_speed="260" weapon_length="43" accuracy="100" thrust_damage="85" thrust_damage_type="Pierce" item_usage="swsc_tripo_worn_galactic_pistol_usage" physics_material="wood_weapon" center_of_mass="0,0,0.2" position="0.1,0.04,-0.06" rotation="5,-74,35"><WeaponFlags RangedWeapon="true" HasString="true" CanPenetrateShield="false" NotUsableWithOneHand="false" TwoHandIdleOnMount="false" MultiplePenetration="true" /></Weapon></ItemComponent><Flags /></Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_woodland_long_bow' or @id='mp_tribesman_long_bow' or @id='mp_yeow_long_bow' or @id='mp_hunting_bow_captain' or @id='mp_recurve_bow_captain' or @id='crossbow_a_blunt' or @id='training_bow' or @id='training_longbow' or @id='hunting_bow' or @id='mountain_hunting_bow' or @id='steppe_bow' or @id='glen_ranger_bow' or @id='highland_ranger_bow' or @id='composite_bow' or @id='composite_steppe_bow' or @id='steppe_heavy_bow' or @id='nordic_shortbow' or @id='lowland_longbow' or @id='tribal_bow' or @id='steppe_war_bow' or @id='woodland_yew_bow' or @id='woodland_longbow' or @id='longbow_recurve_desert_bow' or @id='nomad_bow']|CraftedItem[@id='mp_woodland_long_bow' or @id='mp_tribesman_long_bow' or @id='mp_yeow_long_bow' or @id='mp_hunting_bow_captain' or @id='mp_recurve_bow_captain' or @id='crossbow_a_blunt' or @id='training_bow' or @id='training_longbow' or @id='hunting_bow' or @id='mountain_hunting_bow' or @id='steppe_bow' or @id='glen_ranger_bow' or @id='highland_ranger_bow' or @id='composite_bow' or @id='composite_steppe_bow' or @id='steppe_heavy_bow' or @id='nordic_shortbow' or @id='lowland_longbow' or @id='tribal_bow' or @id='steppe_war_bow' or @id='woodland_yew_bow' or @id='woodland_longbow' or @id='longbow_recurve_desert_bow' or @id='nomad_bow']">
    <Item name="Model 73 Blaster Pistol" value="2200" body_name="bo_cross_bow_heavy" mesh="swsc_wgstd_model_73_pistol" culture="Culture.empire" weight="1.2" appearance="1" difficulty="0" Type="Crossbow" AmmoOffset="-0.328673, -0.027563, 0.164631" item_holsters="swsc_forward_mace_right_hip:swsc_forward_dagger_right_hip:swsc_forward_dagger_left_hip" holster_position_shift="0,0.05,0" is_merchandise="false"><xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute><ItemComponent><Weapon weapon_class="Crossbow" ammo_class="Bolt" ammo_limit="18" thrust_speed="75" speed_rating="63" missile_speed="260" weapon_length="43" accuracy="100" thrust_damage="85" thrust_damage_type="Pierce" item_usage="swsc_tripo_worn_galactic_pistol_usage" physics_material="wood_weapon" center_of_mass="0,0,0.2" position="0.1,0.04,-0.06" rotation="5,-74,35"><WeaponFlags RangedWeapon="true" HasString="true" CanPenetrateShield="false" NotUsableWithOneHand="false" TwoHandIdleOnMount="false" MultiplePenetration="true" /></Weapon></ItemComponent><Flags /></Item>
  </xsl:template>
  <xsl:template match="Item[@id='lowland_yew_bow' or @id='noble_bow' or @id='noble_long_bow' or @id='crossbow_a' or @id='crossbow_h' or @id='crossbow_b' or @id='crossbow_i' or @id='crossbow_c' or @id='crossbow_e' or @id='crossbow_d' or @id='crossbow_g' or @id='crossbow_f']|CraftedItem[@id='lowland_yew_bow' or @id='noble_bow' or @id='noble_long_bow' or @id='crossbow_a' or @id='crossbow_h' or @id='crossbow_b' or @id='crossbow_i' or @id='crossbow_c' or @id='crossbow_e' or @id='crossbow_d' or @id='crossbow_g' or @id='crossbow_f']">
    <Item name="Model 73 Blaster Pistol" value="2200" body_name="bo_cross_bow_heavy" mesh="swsc_wgstd_model_73_pistol" culture="Culture.empire" weight="1.2" appearance="1" difficulty="0" Type="Crossbow" AmmoOffset="-0.328673, -0.027563, 0.164631" item_holsters="swsc_forward_mace_right_hip:swsc_forward_dagger_right_hip:swsc_forward_dagger_left_hip" holster_position_shift="0,0.05,0" is_merchandise="false"><xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute><ItemComponent><Weapon weapon_class="Crossbow" ammo_class="Bolt" ammo_limit="18" thrust_speed="75" speed_rating="63" missile_speed="260" weapon_length="43" accuracy="100" thrust_damage="85" thrust_damage_type="Pierce" item_usage="swsc_tripo_worn_galactic_pistol_usage" physics_material="wood_weapon" center_of_mass="0,0,0.2" position="0.1,0.04,-0.06" rotation="5,-74,35"><WeaponFlags RangedWeapon="true" HasString="true" CanPenetrateShield="false" NotUsableWithOneHand="false" TwoHandIdleOnMount="false" MultiplePenetration="true" /></Weapon></ItemComponent><Flags /></Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_bolts_western' or @id='mp_bolts_western_extra' or @id='mp_bolts_western_extra_captain' or @id='mp_bolts_strong' or @id='mp_bolts_imperial' or @id='mp_arrows_steppe' or @id='mp_arrows_steppe_extra' or @id='mp_arrows_steppe_strong' or @id='mp_arrows_steppe_mounted' or @id='mp_arrows_steppe_extra_mounted' or @id='mp_arrows_steppe_strong_mounted' or @id='mp_arrows_bodkin' or @id='mp_arrows_bodkin_extra' or @id='mp_arrows_bodkin_strong' or @id='mp_arrows_barbed' or @id='mp_arrows_barbed_extra' or @id='mp_arrows_barbed_mounted' or @id='mp_arrows_barbed_strong' or @id='ballista_projectile' or @id='ballista_projectile_burning' or @id='sling_stoneammo' or @id='sling_chiseledammo' or @id='sling_leadammo' or @id='vlandic_arrows']|CraftedItem[@id='mp_bolts_western' or @id='mp_bolts_western_extra' or @id='mp_bolts_western_extra_captain' or @id='mp_bolts_strong' or @id='mp_bolts_imperial' or @id='mp_arrows_steppe' or @id='mp_arrows_steppe_extra' or @id='mp_arrows_steppe_strong' or @id='mp_arrows_steppe_mounted' or @id='mp_arrows_steppe_extra_mounted' or @id='mp_arrows_steppe_strong_mounted' or @id='mp_arrows_bodkin' or @id='mp_arrows_bodkin_extra' or @id='mp_arrows_bodkin_strong' or @id='mp_arrows_barbed' or @id='mp_arrows_barbed_extra' or @id='mp_arrows_barbed_mounted' or @id='mp_arrows_barbed_strong' or @id='ballista_projectile' or @id='ballista_projectile_burning' or @id='sling_stoneammo' or @id='sling_chiseledammo' or @id='sling_leadammo' or @id='vlandic_arrows']">
    <Item name="Red Tibanna Cannister" body_name="bo_capsule_arrow" holster_body_name="bo_axe_short" mesh="blaster_bolt_invisible" holster_mesh="tibanna_magazine_red" holster_mesh_with_weapon="tibanna_magazine_red" flying_mesh="blaster_bolt_long_red" weight="0.05" appearance="1" Type="Bolts" item_holsters="quiver_bolts:quiver_bolts_2:quiver_back_middle:quiver_back_top" is_merchandise="false" tier_override="1">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Weapon weapon_class="Bolt" stack_amount="80" thrust_speed="0" thrust_damage_type="Pierce" thrust_damage="2" speed_rating="0" missile_speed="100" weapon_length="153" item_usage="" passby_sound_code="event:/mission/combat/missile/passby" rotation="180, 0, 0" physics_material="missile" trail_particle_name="blaster_flying_particle_2" sticking_position="0,-0.37,0" sticking_rotation="90,0,0" center_of_mass="0,0,-0.1">
          <WeaponFlags AttachAmmoToVisual="false" Consumable="true" AmmoSticksWhenShot="false" AmmoBreaksOnBounceBack="true" />
        </Weapon>
      </ItemComponent>
      <Flags ForceAttachOffHandPrimaryItemBone="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='arrow_emp_1_a' or @id='piercing_arrows' or @id='bodkin_arrows_a' or @id='bodkin_arrows_b' or @id='bodkin_arrows_c' or @id='steppe_arrows' or @id='heavy_steppe_arrows' or @id='barbed_arrows' or @id='range_arrows' or @id='tournament_arrows' or @id='default_arrows' or @id='tournament_bolts' or @id='bolt_a' or @id='bolt_b' or @id='bolt_c' or @id='bolt_d' or @id='bolt_e' or @id='blunt_arrows']|CraftedItem[@id='arrow_emp_1_a' or @id='piercing_arrows' or @id='bodkin_arrows_a' or @id='bodkin_arrows_b' or @id='bodkin_arrows_c' or @id='steppe_arrows' or @id='heavy_steppe_arrows' or @id='barbed_arrows' or @id='range_arrows' or @id='tournament_arrows' or @id='default_arrows' or @id='tournament_bolts' or @id='bolt_a' or @id='bolt_b' or @id='bolt_c' or @id='bolt_d' or @id='bolt_e' or @id='blunt_arrows']">
    <Item name="Red Tibanna Cannister" body_name="bo_capsule_arrow" holster_body_name="bo_axe_short" mesh="blaster_bolt_invisible" holster_mesh="tibanna_magazine_red" holster_mesh_with_weapon="tibanna_magazine_red" flying_mesh="blaster_bolt_long_red" weight="0.05" appearance="1" Type="Bolts" item_holsters="quiver_bolts:quiver_bolts_2:quiver_back_middle:quiver_back_top" is_merchandise="false" tier_override="1">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Weapon weapon_class="Bolt" stack_amount="80" thrust_speed="0" thrust_damage_type="Pierce" thrust_damage="2" speed_rating="0" missile_speed="100" weapon_length="153" item_usage="" passby_sound_code="event:/mission/combat/missile/passby" rotation="180, 0, 0" physics_material="missile" trail_particle_name="blaster_flying_particle_2" sticking_position="0,-0.37,0" sticking_rotation="90,0,0" center_of_mass="0,0,-0.1">
          <WeaponFlags AttachAmmoToVisual="false" Consumable="true" AmmoSticksWhenShot="false" AmmoBreaksOnBounceBack="true" />
        </Weapon>
      </ItemComponent>
      <Flags ForceAttachOffHandPrimaryItemBone="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_strapped_round_shield' or @id='mp_noyans_shield' or @id='mp_wide_heater_shield' or @id='mp_worn_kite_shield' or @id='mp_old_kite_sparring_shield' or @id='mp_heavy_heater_shield' or @id='mp_western_kite_shield' or @id='mp_tall_heater_shield' or @id='mp_tall_heater_shield_light' or @id='mp_pavise_shield' or @id='mp_western_riders_kite_shield' or @id='mp_heavy_horsemans_kite_shield' or @id='mp_viking_round_shield' or @id='mp_worn_horsemans_kite_shield' or @id='mp_ironrim_kite_shield' or @id='mp_highland_scouts_shield' or @id='mp_leather_round_shield' or @id='mp_leather_round_shield_light' or @id='mp_curved_round_shield' or @id='mp_decorated_steppe_shield' or @id='mp_studded_round_shield' or @id='mp_northern_scouts_shield' or @id='mp_ironrim_riders_kite_shield' or @id='mp_leather_bound_kite_shield']|CraftedItem[@id='mp_strapped_round_shield' or @id='mp_noyans_shield' or @id='mp_wide_heater_shield' or @id='mp_worn_kite_shield' or @id='mp_old_kite_sparring_shield' or @id='mp_heavy_heater_shield' or @id='mp_western_kite_shield' or @id='mp_tall_heater_shield' or @id='mp_tall_heater_shield_light' or @id='mp_pavise_shield' or @id='mp_western_riders_kite_shield' or @id='mp_heavy_horsemans_kite_shield' or @id='mp_viking_round_shield' or @id='mp_worn_horsemans_kite_shield' or @id='mp_ironrim_kite_shield' or @id='mp_highland_scouts_shield' or @id='mp_leather_round_shield' or @id='mp_leather_round_shield_light' or @id='mp_curved_round_shield' or @id='mp_decorated_steppe_shield' or @id='mp_studded_round_shield' or @id='mp_northern_scouts_shield' or @id='mp_ironrim_riders_kite_shield' or @id='mp_leather_bound_kite_shield']">
    <Item name="Mandalorian Melee Shield" body_name="bo_cap_heater_shield_g" shield_body_name="bo_heater_shield_g" recalculate_body="false" mesh="mandalorian_energy_shield" culture="Culture.republic" using_tableau="false" weight="4.6" appearance="1" Type="Shield" item_holsters="shield:shield_2:shield_3:shield_4" has_lower_holster_priority="true" holster_position_shift="-0.1,0,0.025" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Weapon weapon_class="LargeShield" body_armor="10" thrust_speed="82" thrust_damage_type="Blunt" speed_rating="87" physics_material="wood_shield" item_usage="shield" position="0, 0, 0.15" rotation="0.0,0.0,0.0" weapon_length="33" center_of_mass="0.0,0.05,0.05" hit_points="510">
          <WeaponFlags CanBlockRanged="true" HasHitPoints="true" />
        </Weapon>
      </ItemComponent>
      <Flags WoodenParry="true" HeldInOffHand="true" ForceAttachOffHandSecondaryItemBone="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_tribal_steppe_shield' or @id='mp_footmans_wicker_shield' or @id='mp_battania_targe_b' or @id='mp_small_flat_heater_shield' or @id='mp_bound_desert_round_shield' or @id='mp_battania_large_shield_a' or @id='mp_battania_large_shield_b' or @id='mp_desert_oval_shield' or @id='mp_oval_shield' or @id='mp_bound_adarga' or @id='mp_desert_round_shield' or @id='mp_old_horsemans_kite_shield' or @id='mp_northern_round_shield' or @id='mp_sturgia_old_shield_a' or @id='mp_sturgia_old_shield_b' or @id='mp_reinforced_horsemans_kite_shield' or @id='mp_steel_round_shield' or @id='mp_heavy_oval_shield' or @id='mp_light_oval_shield' or @id='mp_highland_riders_shield' or @id='mp_northern_horsemans_shield' or @id='mp_emirs_oval_shield' or @id='mp_southern_oval_shield' or @id='mp_stronger_reinforced_kite_shield']|CraftedItem[@id='mp_tribal_steppe_shield' or @id='mp_footmans_wicker_shield' or @id='mp_battania_targe_b' or @id='mp_small_flat_heater_shield' or @id='mp_bound_desert_round_shield' or @id='mp_battania_large_shield_a' or @id='mp_battania_large_shield_b' or @id='mp_desert_oval_shield' or @id='mp_oval_shield' or @id='mp_bound_adarga' or @id='mp_desert_round_shield' or @id='mp_old_horsemans_kite_shield' or @id='mp_northern_round_shield' or @id='mp_sturgia_old_shield_a' or @id='mp_sturgia_old_shield_b' or @id='mp_reinforced_horsemans_kite_shield' or @id='mp_steel_round_shield' or @id='mp_heavy_oval_shield' or @id='mp_light_oval_shield' or @id='mp_highland_riders_shield' or @id='mp_northern_horsemans_shield' or @id='mp_emirs_oval_shield' or @id='mp_southern_oval_shield' or @id='mp_stronger_reinforced_kite_shield']">
    <Item name="Mandalorian Melee Shield" body_name="bo_cap_heater_shield_g" shield_body_name="bo_heater_shield_g" recalculate_body="false" mesh="mandalorian_energy_shield" culture="Culture.republic" using_tableau="false" weight="4.6" appearance="1" Type="Shield" item_holsters="shield:shield_2:shield_3:shield_4" has_lower_holster_priority="true" holster_position_shift="-0.1,0,0.025" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Weapon weapon_class="LargeShield" body_armor="10" thrust_speed="82" thrust_damage_type="Blunt" speed_rating="87" physics_material="wood_shield" item_usage="shield" position="0, 0, 0.15" rotation="0.0,0.0,0.0" weapon_length="33" center_of_mass="0.0,0.05,0.05" hit_points="510">
          <WeaponFlags CanBlockRanged="true" HasHitPoints="true" />
        </Weapon>
      </ItemComponent>
      <Flags WoodenParry="true" HeldInOffHand="true" ForceAttachOffHandSecondaryItemBone="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_reinforced_flat_kite_shield' or @id='mp_lighter_reinforced_kite_shield' or @id='mp_steppe_guardian_shield' or @id='mp_eastern_wicker_shield' or @id='mp_stronger_eastern_wicker_shield' or @id='heavy_round_shield' or @id='leather_round_shield' or @id='strapped_round_shield' or @id='sturgia_old_shield_a' or @id='sturgia_old_shield_b' or @id='sturgia_old_shield_c' or @id='oval_shield' or @id='desert_round_shield' or @id='bound_desert_round_shield' or @id='curved_round_shield' or @id='studded_round_shield' or @id='steel_round_shield' or @id='bound_adarga' or @id='battania_targe_b' or @id='battania_shield_targe_a' or @id='large_adarga' or @id='battania_large_shield_a' or @id='battania_large_shield_b' or @id='battania_large_shield_c']|CraftedItem[@id='mp_reinforced_flat_kite_shield' or @id='mp_lighter_reinforced_kite_shield' or @id='mp_steppe_guardian_shield' or @id='mp_eastern_wicker_shield' or @id='mp_stronger_eastern_wicker_shield' or @id='heavy_round_shield' or @id='leather_round_shield' or @id='strapped_round_shield' or @id='sturgia_old_shield_a' or @id='sturgia_old_shield_b' or @id='sturgia_old_shield_c' or @id='oval_shield' or @id='desert_round_shield' or @id='bound_desert_round_shield' or @id='curved_round_shield' or @id='studded_round_shield' or @id='steel_round_shield' or @id='bound_adarga' or @id='battania_targe_b' or @id='battania_shield_targe_a' or @id='large_adarga' or @id='battania_large_shield_a' or @id='battania_large_shield_b' or @id='battania_large_shield_c']">
    <Item name="Mandalorian Melee Shield" body_name="bo_cap_heater_shield_g" shield_body_name="bo_heater_shield_g" recalculate_body="false" mesh="mandalorian_energy_shield" culture="Culture.republic" using_tableau="false" weight="4.6" appearance="1" Type="Shield" item_holsters="shield:shield_2:shield_3:shield_4" has_lower_holster_priority="true" holster_position_shift="-0.1,0,0.025" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Weapon weapon_class="LargeShield" body_armor="10" thrust_speed="82" thrust_damage_type="Blunt" speed_rating="87" physics_material="wood_shield" item_usage="shield" position="0, 0, 0.15" rotation="0.0,0.0,0.0" weapon_length="33" center_of_mass="0.0,0.05,0.05" hit_points="510">
          <WeaponFlags CanBlockRanged="true" HasHitPoints="true" />
        </Weapon>
      </ItemComponent>
      <Flags WoodenParry="true" HeldInOffHand="true" ForceAttachOffHandSecondaryItemBone="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='old_kite_shield' or @id='worn_kite_shield' or @id='leather_bound_kite_shield' or @id='reinforced_kite_shield' or @id='stronger_reinforced_kite_shield' or @id='pavise_shield' or @id='old_horsemans_kite_shield' or @id='worn_horsemans_kite_shield' or @id='bound_horsemans_kite_shield' or @id='reinforced_horsemans_kite_shield' or @id='battered_horsemans_kite_shield' or @id='light_horsemans_kite_shield' or @id='heavy_horsemans_kite_shield' or @id='battered_kite_shield' or @id='reinforced_flat_kite_shield' or @id='studded_bound_kite_shield' or @id='fortified_kite_shield' or @id='horsemans_heater_shield' or @id='small_heater_shield' or @id='jousting_shield' or @id='heater_shield_with_cutout' or @id='flat_heater_shield' or @id='heavy_heater_shield' or @id='small_flat_heater_shield']|CraftedItem[@id='old_kite_shield' or @id='worn_kite_shield' or @id='leather_bound_kite_shield' or @id='reinforced_kite_shield' or @id='stronger_reinforced_kite_shield' or @id='pavise_shield' or @id='old_horsemans_kite_shield' or @id='worn_horsemans_kite_shield' or @id='bound_horsemans_kite_shield' or @id='reinforced_horsemans_kite_shield' or @id='battered_horsemans_kite_shield' or @id='light_horsemans_kite_shield' or @id='heavy_horsemans_kite_shield' or @id='battered_kite_shield' or @id='reinforced_flat_kite_shield' or @id='studded_bound_kite_shield' or @id='fortified_kite_shield' or @id='horsemans_heater_shield' or @id='small_heater_shield' or @id='jousting_shield' or @id='heater_shield_with_cutout' or @id='flat_heater_shield' or @id='heavy_heater_shield' or @id='small_flat_heater_shield']">
    <Item name="Mandalorian Melee Shield" body_name="bo_cap_heater_shield_g" shield_body_name="bo_heater_shield_g" recalculate_body="false" mesh="mandalorian_energy_shield" culture="Culture.republic" using_tableau="false" weight="4.6" appearance="1" Type="Shield" item_holsters="shield:shield_2:shield_3:shield_4" has_lower_holster_priority="true" holster_position_shift="-0.1,0,0.025" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Weapon weapon_class="LargeShield" body_armor="10" thrust_speed="82" thrust_damage_type="Blunt" speed_rating="87" physics_material="wood_shield" item_usage="shield" position="0, 0, 0.15" rotation="0.0,0.0,0.0" weapon_length="33" center_of_mass="0.0,0.05,0.05" hit_points="510">
          <WeaponFlags CanBlockRanged="true" HasHitPoints="true" />
        </Weapon>
      </ItemComponent>
      <Flags WoodenParry="true" HeldInOffHand="true" ForceAttachOffHandSecondaryItemBone="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='wide_heater_shield' or @id='bracketed_heater_shield' or @id='tall_heater_shield' or @id='adarga' or @id='studded_adarga' or @id='ornate_adarga' or @id='desert_oval_shield' or @id='southern_oval_shield' or @id='emirs_oval_shield' or @id='highland_scouts_shield' or @id='highland_riders_shield' or @id='tribal_steppe_shield' or @id='decorated_steppe_shield' or @id='noyans_shield' or @id='steppe_guardian_shield' or @id='eastern_wicker_shield' or @id='stronger_eastern_wicker_shield' or @id='footmans_wicker_shield' or @id='stronger_footmans_wicker_shield' or @id='northern_scouts_shield' or @id='northern_horsemans_shield' or @id='viking_round_shield' or @id='northern_round_shield' or @id='western_riders_kite_shield']|CraftedItem[@id='wide_heater_shield' or @id='bracketed_heater_shield' or @id='tall_heater_shield' or @id='adarga' or @id='studded_adarga' or @id='ornate_adarga' or @id='desert_oval_shield' or @id='southern_oval_shield' or @id='emirs_oval_shield' or @id='highland_scouts_shield' or @id='highland_riders_shield' or @id='tribal_steppe_shield' or @id='decorated_steppe_shield' or @id='noyans_shield' or @id='steppe_guardian_shield' or @id='eastern_wicker_shield' or @id='stronger_eastern_wicker_shield' or @id='footmans_wicker_shield' or @id='stronger_footmans_wicker_shield' or @id='northern_scouts_shield' or @id='northern_horsemans_shield' or @id='viking_round_shield' or @id='northern_round_shield' or @id='western_riders_kite_shield']">
    <Item name="Mandalorian Melee Shield" body_name="bo_cap_heater_shield_g" shield_body_name="bo_heater_shield_g" recalculate_body="false" mesh="mandalorian_energy_shield" culture="Culture.republic" using_tableau="false" weight="4.6" appearance="1" Type="Shield" item_holsters="shield:shield_2:shield_3:shield_4" has_lower_holster_priority="true" holster_position_shift="-0.1,0,0.025" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Weapon weapon_class="LargeShield" body_armor="10" thrust_speed="82" thrust_damage_type="Blunt" speed_rating="87" physics_material="wood_shield" item_usage="shield" position="0, 0, 0.15" rotation="0.0,0.0,0.0" weapon_length="33" center_of_mass="0.0,0.05,0.05" hit_points="510">
          <WeaponFlags CanBlockRanged="true" HasHitPoints="true" />
        </Weapon>
      </ItemComponent>
      <Flags WoodenParry="true" HeldInOffHand="true" ForceAttachOffHandSecondaryItemBone="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='ironrim_riders_kite_shield' or @id='chivalric_kite_shield' or @id='western_kite_shield' or @id='ironrim_kite_shield' or @id='sturgia_infantry_shield_a' or @id='sturgia_infantry_shield_b' or @id='vlandia_infantry_shield_a' or @id='steel_druzhinnik_kite_shield' or @id='bound_desert_round_sparring_shield' or @id='battania_targe_b_sparring' or @id='old_kite_sparring_shield' or @id='eastern_wicker_sparring_shield' or @id='northern_round_sparring_shield' or @id='western_riders_kite_sparring_shield' or @id='western_kite_sparring_shield']|CraftedItem[@id='ironrim_riders_kite_shield' or @id='chivalric_kite_shield' or @id='western_kite_shield' or @id='ironrim_kite_shield' or @id='sturgia_infantry_shield_a' or @id='sturgia_infantry_shield_b' or @id='vlandia_infantry_shield_a' or @id='steel_druzhinnik_kite_shield' or @id='bound_desert_round_sparring_shield' or @id='battania_targe_b_sparring' or @id='old_kite_sparring_shield' or @id='eastern_wicker_sparring_shield' or @id='northern_round_sparring_shield' or @id='western_riders_kite_sparring_shield' or @id='western_kite_sparring_shield']">
    <Item name="Mandalorian Melee Shield" body_name="bo_cap_heater_shield_g" shield_body_name="bo_heater_shield_g" recalculate_body="false" mesh="mandalorian_energy_shield" culture="Culture.republic" using_tableau="false" weight="4.6" appearance="1" Type="Shield" item_holsters="shield:shield_2:shield_3:shield_4" has_lower_holster_priority="true" holster_position_shift="-0.1,0,0.025" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Weapon weapon_class="LargeShield" body_armor="10" thrust_speed="82" thrust_damage_type="Blunt" speed_rating="87" physics_material="wood_shield" item_usage="shield" position="0, 0, 0.15" rotation="0.0,0.0,0.0" weapon_length="33" center_of_mass="0.0,0.05,0.05" hit_points="510">
          <WeaponFlags CanBlockRanged="true" HasHitPoints="true" />
        </Weapon>
      </ItemComponent>
      <Flags WoodenParry="true" HeldInOffHand="true" ForceAttachOffHandSecondaryItemBone="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_throwing_stone' or @id='boulder' or @id='boulder_projectile' or @id='pot' or @id='pot_projectile' or @id='grapeshot_stack' or @id='grapeshot_fire_stack' or @id='grapeshot_projectile' or @id='grapeshot_fire_projectile' or @id='mp_sling_stone' or @id='sling_wool' or @id='sling_braided' or @id='sling_reinforced' or @id='throwing_stone' or @id='stealth_throwing_stone']|CraftedItem[@id='mp_throwing_stone' or @id='boulder' or @id='boulder_projectile' or @id='pot' or @id='pot_projectile' or @id='grapeshot_stack' or @id='grapeshot_fire_stack' or @id='grapeshot_projectile' or @id='grapeshot_fire_projectile' or @id='mp_sling_stone' or @id='sling_wool' or @id='sling_braided' or @id='sling_reinforced' or @id='throwing_stone' or @id='stealth_throwing_stone']">
    <Item name="{{=1CPdu9K0}}Thermal Detonator" is_merchandise="false" body_name="bo_throwing_stone" holster_body_name="bo_axe_short" holster_mesh="thermal_detonator_pack" holster_mesh_with_weapon="thermal_detonator_pack" mesh="thermal_detonator" AmmoOffset="0.0, 0.0, 0.0" value="4600" weight="0.1" appearance="0.1" Type="Thrown" item_holsters="throwing_stone:throwing_stone_2">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Weapon weapon_class="Stone" ammo_class="Stone" stack_amount="4" physics_material="missile" accuracy="90" thrust_speed="102" speed_rating="102" missile_speed="50" weapon_length="10" thrust_damage="400" item_usage="stone" rotation="100,30,20" passby_sound_code="event:/mission/combat/boulder/passby" trail_particle_name="psys_game_burning_agent" rotation_speed="0, -3.0, 0">
          <WeaponFlags RangedWeapon="true" Consumable="true" CanPenetrateShield="true" AutoReload="true" Burning="true" AffectsAreaBig="true" UnloadWhenSheathed="true" UseHandAsThrowBase="true" />
        </Weapon>
      </ItemComponent>
      <Flags />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='standard_of_fury_t1']|CraftedItem[@id='standard_of_fury_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="IncreasedMeleeDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='standard_of_rage_t2']|CraftedItem[@id='standard_of_rage_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="IncreasedMeleeDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='standard_of_wrath_t3']|CraftedItem[@id='standard_of_wrath_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="IncreasedMeleeDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='deer_bane_flag_t1']|CraftedItem[@id='deer_bane_flag_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="IncreasedMeleeDamageAgainstMountedTroops" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='boar_bane_flag_t2']|CraftedItem[@id='boar_bane_flag_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="IncreasedMeleeDamageAgainstMountedTroops" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='horse_bane_flag_t3']|CraftedItem[@id='horse_bane_flag_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="IncreasedMeleeDamageAgainstMountedTroops" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='spear_bracing_banner_t1']|CraftedItem[@id='spear_bracing_banner_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="IncreasedMeleeDamageAgainstMountedTroops" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='spear_wall_banner_t2']|CraftedItem[@id='spear_wall_banner_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="IncreasedMeleeDamageAgainstMountedTroops" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='pike_wall_banner_t3']|CraftedItem[@id='pike_wall_banner_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="IncreasedMeleeDamageAgainstMountedTroops" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='archers_flag_t1']|CraftedItem[@id='archers_flag_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="IncreasedRangedDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='bowmans_flag_t2']|CraftedItem[@id='bowmans_flag_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="IncreasedRangedDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='marksmans_flag_t3']|CraftedItem[@id='marksmans_flag_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="IncreasedRangedDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_faris_falcon_t1']|CraftedItem[@id='banner_of_faris_falcon_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="DecreasedRangedAccuracyPenalty" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_emirs_hawk_t2']|CraftedItem[@id='banner_of_emirs_hawk_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="DecreasedRangedAccuracyPenalty" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_sultans_eagle_t3']|CraftedItem[@id='banner_of_sultans_eagle_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="DecreasedRangedAccuracyPenalty" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='tug_of_wooden_arrow_t1']|CraftedItem[@id='tug_of_wooden_arrow_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="DecreasedRangedAccuracyPenalty" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='tug_of_bone_arrow_t2']|CraftedItem[@id='tug_of_bone_arrow_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="DecreasedRangedAccuracyPenalty" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='tug_of_whistling_arrow_t3']|CraftedItem[@id='tug_of_whistling_arrow_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="DecreasedRangedAccuracyPenalty" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_the_horseman_t1']|CraftedItem[@id='banner_of_the_horseman_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="IncreasedChargeDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_the_squire_t2']|CraftedItem[@id='banner_of_the_squire_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="IncreasedChargeDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_the_knight_t3']|CraftedItem[@id='banner_of_the_knight_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="IncreasedChargeDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='standard_of_duty_t1']|CraftedItem[@id='standard_of_duty_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="DecreasedMoraleShock" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='standard_of_courage_t2']|CraftedItem[@id='standard_of_courage_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="DecreasedMoraleShock" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='standard_of_discipline_t3']|CraftedItem[@id='standard_of_discipline_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="DecreasedMoraleShock" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='stone_banner_t1']|CraftedItem[@id='stone_banner_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="DecreasedMeleeAttackDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='iron_banner_t2']|CraftedItem[@id='iron_banner_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="DecreasedMeleeAttackDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='steel_banner_t3']|CraftedItem[@id='steel_banner_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="DecreasedMeleeAttackDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='phalanx_standard_t1']|CraftedItem[@id='phalanx_standard_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="DecreasedRangedAttackDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='fulcum_standard_t2']|CraftedItem[@id='fulcum_standard_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="DecreasedRangedAttackDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='testudo_standard_t3']|CraftedItem[@id='testudo_standard_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="DecreasedRangedAttackDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='close_shields_banner_t1']|CraftedItem[@id='close_shields_banner_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="DecreasedRangedAttackDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='shield_wall_banner_t2']|CraftedItem[@id='shield_wall_banner_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="DecreasedRangedAttackDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='locked_shields_banner_t3']|CraftedItem[@id='locked_shields_banner_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="DecreasedRangedAttackDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_oaken_shields_t1']|CraftedItem[@id='banner_of_oaken_shields_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="DecreasedShieldDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_iron_shields_t2']|CraftedItem[@id='banner_of_iron_shields_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="DecreasedShieldDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_steel_shields_t3']|CraftedItem[@id='banner_of_steel_shields_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="DecreasedShieldDamage" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_desert_winds_t1']|CraftedItem[@id='banner_of_desert_winds_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="IncreasedTroopMovementSpeed" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_shifting_sands_t2']|CraftedItem[@id='banner_of_shifting_sands_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="IncreasedTroopMovementSpeed" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='banner_of_dust_devils_t3']|CraftedItem[@id='banner_of_dust_devils_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="IncreasedTroopMovementSpeed" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='scouts_flag_t1']|CraftedItem[@id='scouts_flag_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="IncreasedTroopMovementSpeed" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='rangers_flag_t2']|CraftedItem[@id='rangers_flag_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="IncreasedTroopMovementSpeed" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='striders_flag_t3']|CraftedItem[@id='striders_flag_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="IncreasedTroopMovementSpeed" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
</xsl:stylesheet>