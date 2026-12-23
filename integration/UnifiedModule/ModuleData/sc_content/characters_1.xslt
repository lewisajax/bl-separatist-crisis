<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="@*[.='Item.wide_heater_shield' or .='Item.bracketed_heater_shield' or .='Item.tall_heater_shield' or .='Item.adarga' or .='Item.studded_adarga' or .='Item.ornate_adarga' or .='Item.desert_oval_shield' or .='Item.southern_oval_shield' or .='Item.emirs_oval_shield' or .='Item.highland_scouts_shield' or .='Item.highland_riders_shield' or .='Item.tribal_steppe_shield' or .='Item.decorated_steppe_shield' or .='Item.noyans_shield' or .='Item.steppe_guardian_shield' or .='Item.eastern_wicker_shield' or .='Item.stronger_eastern_wicker_shield' or .='Item.footmans_wicker_shield' or .='Item.stronger_footmans_wicker_shield' or .='Item.northern_scouts_shield' or .='Item.northern_horsemans_shield' or .='Item.viking_round_shield' or .='Item.northern_round_shield' or .='Item.western_riders_kite_shield' or .='Item.ironrim_riders_kite_shield' or .='Item.chivalric_kite_shield' or .='Item.western_kite_shield' or .='Item.ironrim_kite_shield' or .='Item.sturgia_infantry_shield_a' or .='Item.sturgia_infantry_shield_b' or .='Item.vlandia_infantry_shield_a' or .='Item.steel_druzhinnik_kite_shield']">
    <xsl:attribute name="{name()}">Item.mandalorian_energy_shield</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.bound_desert_round_sparring_shield' or .='Item.battania_targe_b_sparring' or .='Item.old_kite_sparring_shield' or .='Item.eastern_wicker_sparring_shield' or .='Item.northern_round_sparring_shield' or .='Item.western_riders_kite_sparring_shield' or .='Item.western_kite_sparring_shield']">
    <xsl:attribute name="{name()}">Item.mandalorian_energy_shield</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_throwing_stone' or .='Item.boulder' or .='Item.boulder_projectile' or .='Item.pot' or .='Item.pot_projectile' or .='Item.grapeshot_stack' or .='Item.grapeshot_fire_stack' or .='Item.grapeshot_projectile' or .='Item.grapeshot_fire_projectile' or .='Item.mp_sling_stone' or .='Item.sling_wool' or .='Item.sling_braided' or .='Item.sling_reinforced' or .='Item.throwing_stone' or .='Item.stealth_throwing_stone']">
    <xsl:attribute name="{name()}">Item.thermal_detonator</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.standard_of_fury_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_standard_of_fury_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.standard_of_rage_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_standard_of_rage_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.standard_of_wrath_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_standard_of_wrath_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.deer_bane_flag_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_deer_bane_flag_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.boar_bane_flag_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_boar_bane_flag_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.horse_bane_flag_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_horse_bane_flag_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.spear_bracing_banner_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_spear_bracing_banner_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.spear_wall_banner_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_spear_wall_banner_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.pike_wall_banner_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_pike_wall_banner_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.archers_flag_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_archers_flag_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.bowmans_flag_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_bowmans_flag_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.marksmans_flag_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_marksmans_flag_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_faris_falcon_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_faris_falcon_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_emirs_hawk_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_emirs_hawk_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_sultans_eagle_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_sultans_eagle_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.tug_of_wooden_arrow_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_tug_of_wooden_arrow_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.tug_of_bone_arrow_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_tug_of_bone_arrow_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.tug_of_whistling_arrow_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_tug_of_whistling_arrow_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_the_horseman_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_the_horseman_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_the_squire_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_the_squire_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_the_knight_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_the_knight_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.standard_of_duty_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_standard_of_duty_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.standard_of_courage_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_standard_of_courage_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.standard_of_discipline_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_standard_of_discipline_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.stone_banner_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_stone_banner_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.iron_banner_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_iron_banner_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.steel_banner_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_steel_banner_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.phalanx_standard_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_phalanx_standard_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.fulcum_standard_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_fulcum_standard_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.testudo_standard_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_testudo_standard_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.close_shields_banner_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_close_shields_banner_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.shield_wall_banner_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_shield_wall_banner_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.locked_shields_banner_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_locked_shields_banner_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_oaken_shields_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_oaken_shields_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_iron_shields_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_iron_shields_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_steel_shields_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_steel_shields_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_desert_winds_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_desert_winds_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_shifting_sands_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_shifting_sands_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.banner_of_dust_devils_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_banner_of_dust_devils_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.scouts_flag_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_scouts_flag_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.rangers_flag_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_rangers_flag_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.striders_flag_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_striders_flag_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.tug_of_the_roaming_horse_t1']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_tug_of_the_roaming_horse_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.tug_of_the_boundless_horde_t2']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_tug_of_the_boundless_horde_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.tug_of_the_endless_steppe_t3']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_tug_of_the_endless_steppe_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.campaign_banner_small']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_campaign_banner_small</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.dragon_banner']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_dragon_banner</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.dragon_banner_center']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_dragon_banner_center</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.dragon_banner_dragonhead']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_dragon_banner_dragonhead</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.dragon_banner_handle']">
    <xsl:attribute name="{name()}">Item.sc_command_beacon_dragon_banner_handle</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.facgen_template_test_char_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_facgen_template_test_char_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.facgen_template_test_char_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_facgen_template_test_char_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.facgen_template_test_char_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_facgen_template_test_char_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.facgen_template_test_char_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_facgen_template_test_char_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.facgen_template_test_char_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_facgen_template_test_char_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.facgen_template_test_char_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_facgen_template_test_char_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.facgen_template_test_char_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_facgen_template_test_char_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.facgen_template_test_char_7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_facgen_template_test_char_7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.facgen_template_test_char_8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_facgen_template_test_char_8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.facgen_template_test_char_9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_facgen_template_test_char_9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_wanderer_equipment_template_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_wanderer_equipment_template_battania</xsl:attribute>
  </xsl:template>
</xsl:stylesheet>