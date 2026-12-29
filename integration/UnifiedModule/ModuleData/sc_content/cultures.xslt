<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_pointed_skullcap_over_cloth_headwrap' or .='Item.mp_aserai_civil_c_head' or .='Item.mp_aserai_civil_d_hscarf' or .='Item.mp_aserai_civil_hscarf_b' or .='Item.mp_aserai_civil_hscarf_a' or .='Item.mp_aserai_civil_e_hscarf' or .='Item.mp_wrapped_desert_cap' or .='Item.mp_desert_helmet' or .='Item.mp_aserai_lord_helmet_a' or .='Item.mp_southern_noble_helmet' or .='Item.mp_southern_lord_helmet' or .='Item.mp_nomad_padded_hood' or .='Item.mp_nordic_fur_cap' or .='Item.mp_pointed_skullcap_over_mail' or .='Item.mp_nasal_cervelliere_over_padded_cap' or .='Item.mp_nasal_cervelliere_over_mail_coif' or .='Item.mp_padded_leather_cape' or .='Item.mp_nasal_cervelliere_over_padded_coif' or .='Item.mp_merchants_hat' or .='Item.mp_segmented_cervelliere_over_padded_cloth' or .='Item.mp_heavy_nasalhelm_over_imperial_leather' or .='Item.mp_battania_civil_hood' or .='Item.mp_nasalhelm_over_mail' or .='Item.mp_khuzait_noble_helmet_with_neckguard' or .='Item.mp_laced_coif' or .='Item.mp_arming_coif' or .='Item.mp_imperial_leather_coif' or .='Item.mp_khuzait_noble_helmet_with_fur' or .='Item.mp_fur_hood' or .='Item.mp_peaked_fur_hood' or .='Item.mp_closed_head_scarf' or .='Item.mp_trailed_desert_helmet']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_desert_mail_coif' or .='Item.mp_woven_turban' or .='Item.mp_desert_cap' or .='Item.mp_open_head_scarf' or .='Item.mp_turban' or .='Item.mp_desert_headdress' or .='Item.mp_tuareg' or .='Item.mp_kettle_helmet_over_mail' or .='Item.mp_nordic_leather_cap' or .='Item.mp_roughhide_cap' or .='Item.mp_northern_fur_cap' or .='Item.mp_thinhide_coif' or .='Item.mp_wrapped_headcloth' or .='Item.mp_leather_studdedhelm' or .='Item.mp_tied_head_wrapping' or .='Item.mp_tight_head_scarf' or .='Item.mp_pilgrim_hood' or .='Item.mp_leather_cap' or .='Item.mp_imperial_cloth_coif' or .='Item.mp_fur_hat' or .='Item.mp_eastern_cap' or .='Item.mp_steppe_helmet' or .='Item.mp_upturned_fur_cap' or .='Item.mp_padded_cap' or .='Item.mp_ironlame_feathered_spangenhelm_over_leather' or .='Item.mp_leatherlame_feathered_spangenhelm_over_leather' or .='Item.mp_ironlame_spiked_kettle_over_mail' or .='Item.mp_guards_kettle_over_laced_coif' or .='Item.mp_kettle_helmet_with_leather' or .='Item.mp_peaked_helmet_over_laced_coif' or .='Item.mp_peaked_helmet_over_padded_cloth' or .='Item.mp_peaked_helmet_over_mail_coif']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_peaked_helmet_over_mail' or .='Item.mp_nasal_helmet_over_padded_cloth' or .='Item.mp_kettle_hat_over_padded_cloth' or .='Item.mp_segmented_skullcap_over_padded_cloth' or .='Item.mp_kettle_helmet_over_laced_coif' or .='Item.mp_decorated_nomad_cap' or .='Item.mp_spangenhelm_with_padded_cloth' or .='Item.mp_visored_helmet_over_padded_coif' or .='Item.mp_plumed_nomad_helmet' or .='Item.mp_wolfhead' or .='Item.mp_roundkettle_over_laced_cloth' or .='Item.mp_roundkettle_over_imperial_leather' or .='Item.mp_sturgia_heavy_cavalry_helmet' or .='Item.mp_imperial_nasal_helm' or .='Item.mp_tall_helmet' or .='Item.mp_nomad_helmet' or .='Item.mp_plumed_fur_lined_helmet' or .='Item.mp_northern_warlord_helmet' or .='Item.mp_open_desert_helmet' or .='Item.mp_loose_wrapped_desert_helmet' or .='Item.mp_closed_desert_helmet' or .='Item.mp_battania_fur_helmet' or .='Item.mp_leather_studdedhelm_over_thinhide' or .='Item.mp_leather_studdedhelm_over_headcloth' or .='Item.mp_leather_studdedhelm_over_roughscale' or .='Item.mp_ridged_northernhelm' or .='Item.mp_vlandia_bandit_cape_a' or .='Item.mp_vlandia_bandit_cape_b' or .='Item.mp_leatherlame_nasalhelm_over_imperial_leather' or .='Item.mp_helmet_with_faceguard' or .='Item.mp_roundkettle_over_imperial_cloth' or .='Item.mp_goggled_helmet_over_leather']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_nasal_helmet' or .='Item.mp_nordic_helmet' or .='Item.mp_nasal_helmet_over_laced_coif' or .='Item.mp_kettle_helmet_over_arming_coif' or .='Item.mp_kettle_helmet_over_padded_coif' or .='Item.mp_segmented_skullcap_over_laced_coif' or .='Item.mp_cervelliere_over_arming_coif' or .='Item.mp_segmented_cervelliere_over_mail_coif' or .='Item.mp_full_helm_over_mail_coif' or .='Item.mp_western_crowned_plated_helmet' or .='Item.mp_nasal_helmet_over_mail_coif' or .='Item.mp_kettle_hat_over_mail_coif' or .='Item.mp_open_mail_coif' or .='Item.mp_mail_coif' or .='Item.mp_visored_helmet_over_mail_coif' or .='Item.mp_segmented_skullcap_over_mail_coif' or .='Item.mp_segmented_skullcap_over_padded_coif' or .='Item.mp_plumed_helmet' or .='Item.mp_imperial_goggled_helmet' or .='Item.mp_decorated_goggled_helmet' or .='Item.mp_roundkettle_over_imperial_mail' or .='Item.mp_leatherlame_feathered_spangenhelm_over_mail' or .='Item.mp_plumed_lamellar_helmet' or .='Item.mp_eastern_vendel_helmet' or .='Item.mp_spiked_helmet' or .='Item.mp_spiked_helmet_with_facemask' or .='Item.mp_pointed_skullcap_with_mail' or .='Item.mp_closed_desert_helmet_with_mail' or .='Item.mp_emirs_helmet' or .='Item.mp_northern_goggled_helmet' or .='Item.mp_lendman_helmet_over_mail' or .='Item.mp_sturgian_lord_helmet_b']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_goggled_helmet_over_full_mail' or .='Item.mp_empire_battle_crown_west' or .='Item.mp_empire_battle_crown_north' or .='Item.mp_battania_battle_crown' or .='Item.mp_khuzait_battle_crown' or .='Item.mp_aserai_battle_crown' or .='Item.mp_aserai_crown' or .='Item.mp_sturgian_lord_helmet_c' or .='Item.mp_battanian_plated_noble_helmet' or .='Item.mp_battanian_noble_helmet_with_feather' or .='Item.mp_battanian_crowned_helmet' or .='Item.mp_roughscale_helmet' or .='Item.mp_closed_goggled_helmet' or .='Item.mp_goggled_helmet_over_mail' or .='Item.mp_lendman_helmet_over_full_mail' or .='Item.mp_ironlame_feathered_spangenhelm' or .='Item.mp_ironlame_feathered_spangenhelm_over_mail' or .='Item.mp_feathered_spangenhelm_over_imperial_coif' or .='Item.mp_spangenhelm_with_leather' or .='Item.mp_nasalhelm_over_leather' or .='Item.mp_nasal_helmet_with_leather' or .='Item.mp_sturgian_lord_helmet_a' or .='Item.mp_nasal_helmet_with_mail' or .='Item.mp_full_helm_over_cloth_headwrap' or .='Item.mp_full_helm_over_arming_coif' or .='Item.mp_full_helm_over_padded_cap' or .='Item.mp_full_helm_over_laced_coif' or .='Item.mp_guards_kettle_over_padded_coif' or .='Item.mp_kettle_helmet_over_padded_cloth' or .='Item.mp_nasal_helmet_over_cloth_headwrap' or .='Item.mp_nasal_helmet_over_mail' or .='Item.mp_spiked_kettle_over_imperial_padding']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_bearhead' or .='Item.mp_kettle_helmet_over_padded_cap' or .='Item.mp_empire_helmet_with_metal_strips' or .='Item.mp_pointed_skullcap_over_laced_coif' or .='Item.mp_empire_guarded_lord_helmet' or .='Item.mp_heavy_nasalhelm_over_imperial_mail' or .='Item.mp_leatherlame_nasalhelm_over_imperial_mail' or .='Item.mp_heavy_nasalhelm_over_laced_cloth' or .='Item.mp_empire_lord_helmet' or .='Item.mp_laced_cloth_coif' or .='Item.mp_ironlame_roundkettle_over_imperial_mail' or .='Item.mp_ironlame_nasalhelm_over_imperial_mail' or .='Item.mp_desert_helmet_with_mail' or .='Item.mp_cervelliere_over_padded_cap' or .='Item.mp_cloth_headwrap' or .='Item.mp_full_helm_over_padded_cloth' or .='Item.mp_guards_kettle_over_mail_coif' or .='Item.mp_kettle_hat_over_padded_coif' or .='Item.mp_nasal_cervelliere_over_laced_coif' or .='Item.mp_nasal_helmet_over_padded_coif' or .='Item.mp_open_padded_coif' or .='Item.mp_padded_coif' or .='Item.mp_segmented_cervelliere_over_laced_coif' or .='Item.mp_segmented_cervelliere_over_mail' or .='Item.mp_visored_helmet_over_laced_coif' or .='Item.mp_visored_helmet_over_padded_cloth' or .='Item.mp_vlandian_faceguard_helmet_a' or .='Item.mp_vlandian_faceguard_helmet_b' or .='Item.mp_battania_earmuff_helmet_a' or .='Item.mp_battania_earmuff_helmet_a_brnz' or .='Item.mp_battania_earmuff_helmet_b' or .='Item.mp_battania_earmuff_helmet_b_brnz']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_battania_earmuff_helmet_c' or .='Item.mp_battania_earmuff_helmet_c_brnz' or .='Item.mp_battania_earmuff_helmet_c_cpr' or .='Item.mp_battania_earmuff_helmet_d' or .='Item.mp_battania_earmuff_helmet_d_brnz' or .='Item.mp_khuzait_noble_helmet_with_feathers' or .='Item.mp_sturgian_helmet_base' or .='Item.mp_sturgian_helmet_b_open' or .='Item.mp_sturgian_helmet_b_close' or .='Item.mp_sturgian_helmet_open' or .='Item.mp_sturgian_helmet_closed' or .='Item.headscarf_d' or .='Item.open_head_scarf' or .='Item.woven_turban' or .='Item.turban' or .='Item.desert_cap' or .='Item.wrapped_desert_cap' or .='Item.aserai_villager_female_headdress' or .='Item.tuareg' or .='Item.head_scarf' or .='Item.desert_headdress' or .='Item.female_head_wrap' or .='Item.aserai_female_civil_hscarf' or .='Item.aserai_female_civil_hscarf_b' or .='Item.aserai_civil_c_head' or .='Item.aserai_civil_f_cape' or .='Item.aserai_civil_d_hscarf' or .='Item.aserai_civil_e_hscarf' or .='Item.aserai_civil_hscarf_b' or .='Item.aserai_civil_hscarf_a' or .='Item.tied_head_wrapping' or .='Item.tight_head_scarf']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.closed_head_scarf' or .='Item.open_desert_helmet' or .='Item.closed_desert_helmet' or .='Item.loose_wrapped_desert_helmet' or .='Item.trailed_desert_helmet' or .='Item.desert_helmet_with_mail' or .='Item.desert_helmet' or .='Item.pointed_skullcap_over_mail' or .='Item.pointed_skullcap_over_laced_coif' or .='Item.pointed_skullcap_over_cloth_headwrap' or .='Item.aserai_crown' or .='Item.pointed_skullcap_over_mail_coif' or .='Item.closed_desert_helmet_with_mail' or .='Item.emirs_helmet' or .='Item.desert_mail_coif' or .='Item.aserai_lord_helmet_a' or .='Item.southern_noble_helmet' or .='Item.southern_lord_helmet' or .='Item.pointed_skullcap_with_mail' or .='Item.aserai_battle_crown' or .='Item.brass_aserai_helmet_closed' or .='Item.brass_aserai_helmet_b_closed' or .='Item.brass_aserai_helmet_open' or .='Item.brass_aserai_helmet_b_open' or .='Item.brass_aserai_helmet_leather' or .='Item.brass_aserai_helmet_b_leather' or .='Item.thinhide_coif' or .='Item.wrapped_headcloth' or .='Item.leather_studdedhelm' or .='Item.battania_civil_hood' or .='Item.wolfhead' or .='Item.battania_fur_helmet']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.bearhead' or .='Item.leather_studdedhelm_over_thinhide' or .='Item.leather_studdedhelm_over_headcloth' or .='Item.roughscale_helmet' or .='Item.battania_crown' or .='Item.ridged_northernhelm' or .='Item.leather_studdedhelm_over_roughscale' or .='Item.battanian_crowned_helmet' or .='Item.battanian_noble_helmet_with_feather' or .='Item.battanian_plated_noble_helmet' or .='Item.battania_earmuff_helmet_a' or .='Item.battania_earmuff_helmet_a_brnz' or .='Item.battania_earmuff_helmet_b' or .='Item.battania_earmuff_helmet_b_brnz' or .='Item.battania_earmuff_helmet_c' or .='Item.battania_earmuff_helmet_c_brnz' or .='Item.battania_earmuff_helmet_c_cpr' or .='Item.battania_earmuff_helmet_d' or .='Item.battania_earmuff_helmet_d_brnz' or .='Item.battania_battle_crown' or .='Item.upturned_fur_cap' or .='Item.fur_hood' or .='Item.peaked_fur_hood' or .='Item.nomad_cap' or .='Item.decorated_nomad_cap' or .='Item.eastern_cap' or .='Item.fur_hat' or .='Item.nomad_padded_hood' or .='Item.khuzait_crown' or .='Item.plumed_fur_lined_helmet' or .='Item.nomad_helmet' or .='Item.plumed_nomad_helmet']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.steppe_helmet' or .='Item.plumed_lamellar_helmet' or .='Item.spiked_helmet_with_facemask' or .='Item.spiked_helmet' or .='Item.eastern_vendel_helmet' or .='Item.khuzait_noble_helmet_with_feathers' or .='Item.khuzait_noble_helmet_with_fur' or .='Item.khuzait_noble_helmet_with_neckguard' or .='Item.khuzait_battle_crown' or .='Item.arming_cap' or .='Item.padded_coif' or .='Item.laced_coif' or .='Item.cloth_headwrap' or .='Item.padded_cap' or .='Item.arming_coif' or .='Item.open_padded_coif' or .='Item.head_piece' or .='Item.head_wrapped' or .='Item.headscarf' or .='Item.headscarf_c' or .='Item.womens_headwrap_c' or .='Item.head_wrapping' or .='Item.cervelliere_over_arming_coif' or .='Item.kettle_helmet_with_leather' or .='Item.kettle_helmet_over_padded_coif' or .='Item.kettle_helmet_over_laced_coif' or .='Item.kettle_helmet_over_padded_cap' or .='Item.kettle_helmet_over_padded_cloth' or .='Item.kettle_hat_over_padded_coif' or .='Item.guards_kettle_over_padded_coif' or .='Item.guards_kettle_over_laced_coif' or .='Item.nasal_helmet_over_padded_coif']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.nasal_helmet_over_laced_coif' or .='Item.nasal_helmet_over_cloth_headwrap' or .='Item.nasal_helmet_over_padded_cloth' or .='Item.segmented_skullcap_over_padded_coif' or .='Item.segmented_skullcap_over_laced_coif' or .='Item.segmented_skullcap_over_padded_cloth' or .='Item.peaked_helmet_over_laced_coif' or .='Item.peaked_helmet_over_padded_cloth' or .='Item.segmented_cervelliere_over_padded_cloth' or .='Item.cervelliere_over_cloth_headwrap' or .='Item.cervelliere_over_laced_coif' or .='Item.cervelliere_over_padded_cap' or .='Item.nasal_cervelliere_over_padded_coif' or .='Item.nasal_cervelliere_over_laced_coif' or .='Item.nasal_cervelliere_over_padded_cap' or .='Item.padded_leather_cape' or .='Item.kettle_helmet_over_arming_coif' or .='Item.peaked_helmet_over_mail_coif' or .='Item.nasal_cervelliere_over_mail_coif' or .='Item.guards_kettle_over_mail_coif' or .='Item.full_helm_over_arming_coif' or .='Item.visored_helmet_over_padded_cloth' or .='Item.visored_helmet_over_padded_coif' or .='Item.segmented_cervelliere_over_laced_coif' or .='Item.kettle_hat_over_padded_cloth' or .='Item.kettle_hat_over_mail_coif' or .='Item.visored_helmet_over_mail_coif' or .='Item.visored_helmet_over_laced_coif' or .='Item.nasal_helmet_over_mail_coif' or .='Item.full_helm_over_mail_coif' or .='Item.full_helm_over_laced_coif' or .='Item.full_helm_over_cloth_headwrap']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.full_helm_over_padded_cap' or .='Item.full_helm_over_padded_cloth' or .='Item.segmented_cervelliere_over_mail_coif' or .='Item.kettle_helmet_over_mail' or .='Item.nasal_helmet_over_mail' or .='Item.segmented_skullcap_over_mail_coif' or .='Item.peaked_helmet_over_mail' or .='Item.segmented_cervelliere_over_mail' or .='Item.western_crowned_helmet' or .='Item.western_plated_helmet' or .='Item.vlandia_lord_helmet_b2' or .='Item.western_crowned_plated_helmet' or .='Item.kettle_helmet_with_mail' or .='Item.vlandian_faceguard_helmet_a' or .='Item.vlandian_faceguard_helmet_b' or .='Item.womens_headwrap_b' or .='Item.nordic_leather_cap' or .='Item.nordic_fur_cap' or .='Item.northern_fur_cap' or .='Item.roughhide_cap' or .='Item.goggled_helmet_over_leather' or .='Item.nasalhelm_over_leather' or .='Item.sturgia_heavy_cavalary_helmet' or .='Item.nasal_helmet' or .='Item.spangenhelm_with_leather' or .='Item.nasal_helmet_with_leather' or .='Item.nasal_helmet_with_mail' or .='Item.spangenhelm_with_padded_cloth' or .='Item.sturgian_crown' or .='Item.nordic_helmet' or .='Item.decorated_goggled_helmet' or .='Item.closed_goggled_helmet']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.goggled_helmet_over_full_mail' or .='Item.lendman_helmet_over_full_mail' or .='Item.northern_warlord_helmet' or .='Item.sturgian_lord_helmet_a' or .='Item.sturgian_lord_helmet_b' or .='Item.sturgian_lord_helmet_c' or .='Item.nasalhelm_over_mail' or .='Item.goggled_helmet_over_mail' or .='Item.lendman_helmet_over_mail' or .='Item.northern_goggled_helmet' or .='Item.sturgian_helmet_closed' or .='Item.sturgian_helmet_open' or .='Item.sturgian_helmet_base' or .='Item.sturgian_helmet_b_open' or .='Item.sturgian_helmet_b_close' or .='Item.sturgian_battle_crown' or .='Item.imperial_padded_coif' or .='Item.laced_cloth_coif' or .='Item.imperial_leather_coif' or .='Item.imperial_cloth_coif' or .='Item.leather_cap' or .='Item.pilgrim_hood' or .='Item.tall_helmet' or .='Item.imperial_mail_coif' or .='Item.imperial_nasal_helm' or .='Item.leatherlame_nasalhelm_over_imperial_leather' or .='Item.leatherlame_feathered_spangenhelm_over_leather' or .='Item.leatherlame_roundkettle' or .='Item.roundkettle_over_imperial_padding' or .='Item.roundkettle_over_laced_cloth' or .='Item.roundkettle_over_imperial_leather' or .='Item.leatherlame_roundkettle_over_imperial_leather']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.roundkettle_over_imperial_cloth' or .='Item.spiked_kettle_over_imperial_padding' or .='Item.imperial_open_mail_coif' or .='Item.mail_coif' or .='Item.open_mail_coif' or .='Item.ironlame_roundkettle_over_imperial_leather' or .='Item.empire_crown' or .='Item.empire_crown_v2' or .='Item.empire_crown_north' or .='Item.empire_crown_west' or .='Item.vlandia_crown' or .='Item.imperial_goggled_helmet' or .='Item.heavy_nasalhelm_over_imperial_mail' or .='Item.ironlame_nasalhelm_over_imperial_coif' or .='Item.leatherlame_nasalhelm_over_imperial_mail' or .='Item.ironlame_nasalhelm_over_imperial_mail' or .='Item.ironlame_feathered_spangenhelm' or .='Item.feathered_spangenhelm_over_imperial_coif' or .='Item.leatherlame_feathered_spangenhelm_over_mail' or .='Item.ironlame_feathered_spangenhelm_over_mail' or .='Item.roundkettle_over_imperial_mail' or .='Item.helmet_with_faceguard' or .='Item.heavy_nasalhelm_over_imperial_padding' or .='Item.heavy_nasalhelm_over_laced_cloth' or .='Item.heavy_nasalhelm_over_imperial_leather' or .='Item.ironlame_feathered_spangenhelm_over_leather' or .='Item.leatherlame_roundkettle_over_imperial_mail' or .='Item.ironlame_roundkettle_over_imperial_mail' or .='Item.spiked_kettle_over_imperial_mail' or .='Item.ironlame_spiked_kettle_over_mail' or .='Item.empire_lord_helmet' or .='Item.empire_guarded_lord_helmet']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.empire_jewelled_helmet' or .='Item.empire_helmet_with_metal_strips' or .='Item.ironlame_nasalhelm_over_imperial_padding' or .='Item.ironlame_nasalhelm_over_imperial_cloth' or .='Item.plumed_helmet' or .='Item.empire_battle_crown_west' or .='Item.empire_battle_crown_north' or .='Item.vlandia_bandit_cape_a' or .='Item.vlandia_bandit_cape_b' or .='Item.merchants_hat' or .='Item.assassin_hood']">
    <xsl:attribute name="{name()}">Item.sc_civilian_cap</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_brass_scale_shoulders' or .='Item.mp_desert_fabric_shoulderpad' or .='Item.mp_rough_bearskin' or .='Item.mp_mail_shoulders' or .='Item.mp_woven_leather_shoulders' or .='Item.mp_hood' or .='Item.mp_peasant_hood' or .='Item.mp_scarf' or .='Item.mp_padded_leather_shoulders' or .='Item.mp_studded_imperial_neckguard' or .='Item.mp_wolf_shoulder' or .='Item.mp_imperial_lamellar_shoulders' or .='Item.mp_eastern_studded_shoulders' or .='Item.mp_khuzait_leather_pauldron' or .='Item.mp_wrapped_scarf' or .='Item.mp_desert_leather_shoulderpad' or .='Item.mp_aserai_horseman_shoulder' or .='Item.mp_stitched_leather_shoulders' or .='Item.mp_leopard_pelt' or .='Item.mp_bearskin' or .='Item.mp_battania_cloak' or .='Item.mp_battania_shoulder_furr' or .='Item.mp_battania_woodland_cloak' or .='Item.mp_battania_shoulder_strap_cloak' or .='Item.mp_battania_cloak_furr' or .='Item.mp_pauldron_cape_a' or .='Item.mp_pauldron_cape_b' or .='Item.mp_leather_lamellar_shoulders' or .='Item.mp_steppe_leather_shoulders' or .='Item.mp_reinforced_suede_shoulders' or .='Item.mp_green_hood' or .='Item.mp_battania_civil_cape']">
    <xsl:attribute name="{name()}">Item.dw_pauldrons_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_battanian_leather_shoulder_a' or .='Item.mp_a_battania_cloak_a' or .='Item.mp_battanian_chainmail_shoulder_b' or .='Item.mp_battanian_chainmail_shoulder_a' or .='Item.mp_imperial_studded_strip_shoulders' or .='Item.mp_a_aserai_scale_b_shoulder_d' or .='Item.mp_empire_warrior_padded_armor_shoulder' or .='Item.mp_lamellar_shoulders' or .='Item.mp_brass_lamellar_shoulder' or .='Item.mp_brass_lamellar_shoulder_white' or .='Item.mp_battania_warlord_pauldrons' or .='Item.mp_battania_civil_cloak' or .='Item.mp_armored_bearskin' or .='Item.mp_varangian_bra_basic' or .='Item.mp_varangian_bra_royal' or .='Item.mp_varangian_bra_padded' or .='Item.mp_varangian_bra_scale' or .='Item.mp_battania_scarf_a' or .='Item.mp_battania_cloak_b' or .='Item.mp_battania_shoulder_strap' or .='Item.mp_desert_scale_shoulders' or .='Item.southern_shawl' or .='Item.desert_fabric_shoulderpad' or .='Item.aserai_horseman_shoulder' or .='Item.leopard_pelt' or .='Item.desert_leather_shoulderpad' or .='Item.desert_scale_shoulders' or .='Item.a_aserai_scale_b_shoulder_a' or .='Item.a_aserai_scale_b_shoulder_b' or .='Item.a_aserai_scale_b_shoulder_c' or .='Item.a_aserai_scale_b_shoulder_d' or .='Item.a_aserai_scale_b_shoulder_e']">
    <xsl:attribute name="{name()}">Item.dw_pauldrons_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.aserai_scale_shoulder_a' or .='Item.aserai_scale_shoulder_b' or .='Item.aserai_scale_shoulder_c' or .='Item.aserai_scale_shoulder_d' or .='Item.aserai_scale_shoulder_e' or .='Item.battania_shoulder_strap' or .='Item.battania_shoulder_strap_cloak' or .='Item.battania_cloak' or .='Item.a_battania_cloak_a' or .='Item.wolf_shoulder' or .='Item.battania_woodland_cloak' or .='Item.bearskin' or .='Item.armored_bearskin' or .='Item.battania_cloak_furr' or .='Item.battania_warlord_pauldrons' or .='Item.battania_civil_cloak' or .='Item.battania_cloak_b' or .='Item.battania_scarf_a' or .='Item.battania_shoulder_furr' or .='Item.rough_bearskin' or .='Item.battania_civil_cape' or .='Item.battanian_chainmail_shoulder_b' or .='Item.battanian_chainmail_shoulder_a' or .='Item.battanian_leather_shoulder_a' or .='Item.bolted_leather_strips' or .='Item.steppe_leather_shoulders' or .='Item.reinforced_suede_shoulders' or .='Item.eastern_studded_shoulders' or .='Item.a_khuzait_leather_shoulder_b_a' or .='Item.a_khuzait_leather_shoulder_b_b' or .='Item.khuzait_leather_pauldron' or .='Item.lamellar_shoulders']">
    <xsl:attribute name="{name()}">Item.dw_pauldrons_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.a_metal_lamellar_armor_shoulder_a' or .='Item.brass_lamellar_shoulder' or .='Item.a_brass_lamellar_shoulder_a' or .='Item.a_brass_lamellar_shoulder_b' or .='Item.brass_lamellar_shoulder_white' or .='Item.a_brass_lamellar_shoulder_white_a' or .='Item.a_brass_lamellar_shoulder_white_b' or .='Item.green_hood' or .='Item.leather_lamellar_shoulders' or .='Item.a_leather_lamellar_armor_shoulder_a' or .='Item.hood' or .='Item.padded_leather_shoulders' or .='Item.chainmail_shoulder_armor' or .='Item.noble_pauldron' or .='Item.noble_pauldron_with_cape' or .='Item.noble_pauldron_with_scarf' or .='Item.pauldron_over_scale_armor' or .='Item.pauldron_with_cape' or .='Item.scale_shoulder_armor' or .='Item.stitched_leather_shoulders' or .='Item.mail_shoulders' or .='Item.brass_scale_shoulders' or .='Item.pauldron_cape_a' or .='Item.a_pauldron_cape_b' or .='Item.a_pauldron_cape_c' or .='Item.empire_warrior_padded_armor_shoulder' or .='Item.woven_leather_shoulders' or .='Item.imperial_studded_strip_shoulders' or .='Item.a_empire_plated_shoulder_a' or .='Item.a_empire_plated_shoulder_b' or .='Item.varangian_bra_basic' or .='Item.varangian_bra_royal']">
    <xsl:attribute name="{name()}">Item.dw_pauldrons_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.varangian_bra_padded' or .='Item.imperial_lamellar_shoulders' or .='Item.studded_imperial_neckguard' or .='Item.empire_plate_armor_shoulder_a' or .='Item.empire_plate_armor_shoulder_b' or .='Item.varangian_bra_mail' or .='Item.varangian_bra_scale' or .='Item.female_hood' or .='Item.female_scarf' or .='Item.scarf' or .='Item.wrapped_scarf' or .='Item.empire_cape_a' or .='Item.fur_cloak_a' or .='Item.fur_cloak_b' or .='Item.fur_cloak_c' or .='Item.assassin_shoulder']">
    <xsl:attribute name="{name()}">Item.dw_pauldrons_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_southern_lamellar_armor' or .='Item.mp_tassled_southern_robes' or .='Item.mp_kilt_over_plated_leather' or .='Item.mp_northern_lamellar_armor' or .='Item.mp_khuzait_civil_coat_b' or .='Item.mp_red_coat_over_mail' or .='Item.mp_northern_brass_lamellar_over_mail' or .='Item.mp_imperial_mail_vest' or .='Item.mp_dummy_armor_min' or .='Item.mp_dummy_armor_lower_average' or .='Item.mp_dummy_armor_higher_average' or .='Item.mp_dummy_armor_max' or .='Item.mp_northern_tunic' or .='Item.mp_studded_fur_armor' or .='Item.mp_vlandia_bandit_b' or .='Item.mp_bandit_fur_a' or .='Item.mp_buckled_wildsman_armor' or .='Item.mp_battania_civil_a' or .='Item.mp_battania_civil_b' or .='Item.mp_battania_civil_c' or .='Item.mp_bandit_envelope_dress_v1' or .='Item.mp_tundra_tunic' or .='Item.mp_bandit_envelope_dress_v2' or .='Item.mp_thick_sleeved_robe' or .='Item.mp_layered_robe' or .='Item.mp_hemp_tunic' or .='Item.mp_long_hemp_tunic' or .='Item.mp_northern_leather_vest' or .='Item.mp_empire_warrior_padded_armor_f' or .='Item.mp_battanian_savage_armor' or .='Item.mp_empire_warrior_padded_armor_g' or .='Item.mp_nordic_padded_cloth']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_baggy_trunks' or .='Item.mp_fur_waistcoat_over_tunic' or .='Item.mp_khuzait_fortified_armor' or .='Item.mp_khuzait_sturdy_armor' or .='Item.mp_sleeveless_studded_fur_armor' or .='Item.mp_aserai_civil_b' or .='Item.mp_aserai_civil_e' or .='Item.mp_aserai_civil_c' or .='Item.mp_fur_armor_with_strap' or .='Item.mp_tied_cloth_tunic' or .='Item.mp_khuzait_belt_leather' or .='Item.mp_rough_fur_over_chain' or .='Item.mp_padded_leather_overcoat' or .='Item.mp_burlap_sack_dress' or .='Item.mp_cloth_tunic' or .='Item.mp_long_fur_coat' or .='Item.mp_sleeveless_fur_coat' or .='Item.mp_armored_baggy_trunks' or .='Item.mp_roughcloth_shortcoat' or .='Item.mp_heavy_nordic_coat' or .='Item.mp_heavy_nordic_tunic' or .='Item.mp_nordic_tunic' or .='Item.mp_leather_tunic' or .='Item.mp_layered_leather_tunic' or .='Item.mp_highland_cloth' or .='Item.mp_fur_armor' or .='Item.mp_desert_robe' or .='Item.mp_long_desert_robe' or .='Item.mp_burlap_waistcoat' or .='Item.mp_fur_skirt' or .='Item.mp_ragged_robes' or .='Item.mp_bandit_leather_water_flask']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_vlandia_bandit_c' or .='Item.mp_footmans_tunic' or .='Item.mp_tunic_with_shoulder_pads' or .='Item.mp_steppe_armor' or .='Item.mp_khuzait_leather_stitched' or .='Item.mp_steppe_robe' or .='Item.mp_northern_padded_cloth' or .='Item.mp_bandit_gambeson' or .='Item.mp_northern_padded_gambeson' or .='Item.mp_vlandia_bandit_a' or .='Item.mp_stitched_leather_vest' or .='Item.mp_sleeveless_padded_short_coat' or .='Item.mp_padded_coat' or .='Item.mp_sleeveless_padded_coat' or .='Item.mp_sackcloth_tunic' or .='Item.mp_aserai_civil_a' or .='Item.mp_imperial_mail_over_leather' or .='Item.mp_empire_warrior_padded_armor_e' or .='Item.mp_plated_leather_coat' or .='Item.mp_legionary_mail' or .='Item.mp_battania_woodland_outfit' or .='Item.mp_padded_short_coat' or .='Item.mp_gambeson_b' or .='Item.mp_patched_gambeson' or .='Item.mp_woven_leather_vest' or .='Item.mp_long_woolen_tunic' or .='Item.mp_leather_scale_armor' or .='Item.mp_tunic_with_rolled_cloth' or .='Item.mp_belted_leather_cuirass' or .='Item.mp_crude_leather_armor' or .='Item.mp_khuzait_lamellar_strapped' or .='Item.mp_reinforced_suede_armor']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_eastern_silk_clothing' or .='Item.mp_studded_leather_coat' or .='Item.mp_light_armor' or .='Item.mp_battania_mercenary_armor' or .='Item.mp_aserai_robe_c_chain' or .='Item.mp_short_padded_robe' or .='Item.mp_long_padded_robe' or .='Item.mp_desert_padded_cloth' or .='Item.mp_ringed_desert_armor' or .='Item.mp_battania_woodland_chainmail' or .='Item.mp_ranger_mail' or .='Item.mp_bandit_fur_b' or .='Item.mp_rough_fur_armor' or .='Item.mp_scale_armor' or .='Item.mp_empire_warrior_padded_armor_a' or .='Item.mp_empire_warrior_padded_armor_b' or .='Item.mp_nordic_sloven_leather' or .='Item.mp_nordic_sloven_over_mail' or .='Item.mp_decorated_nordic_hauberk' or .='Item.mp_empire_warrior_padded_armor_d' or .='Item.mp_eastern_studded_leather' or .='Item.mp_eastern_plated_leather' or .='Item.mp_leather_lamellar_armor' or .='Item.mp_empire_short_dress' or .='Item.mp_leather_strips_over_padded_robe' or .='Item.mp_studded_steppe_leather' or .='Item.mp_studded_leather_over_aketon' or .='Item.mp_eastern_stitched_leather_coat' or .='Item.mp_northern_leather_tabard' or .='Item.mp_aketon' or .='Item.mp_white_coat_over_mail' or .='Item.mp_leather_coat']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_leather_coat_over_cloth' or .='Item.mp_padded_leather_shirt' or .='Item.mp_desert_scale_armor' or .='Item.mp_banded_leather_over_mail' or .='Item.mp_western_scale_mail' or .='Item.mp_vlandia_chainmail' or .='Item.mp_mail_shirt' or .='Item.mp_fur_skirt_with_tunic' or .='Item.mp_coat_of_plates_over_mail' or .='Item.mp_sturgian_fortified_armor' or .='Item.mp_battanian_chainmail_armor_d' or .='Item.mp_battanian_chainmail_armor_c' or .='Item.mp_veteran_mercenary_armor' or .='Item.mp_aserai_armor_02' or .='Item.mp_aserai_armor_02_b' or .='Item.mp_imperial_robes' or .='Item.mp_hauberk' or .='Item.mp_padded_cloth_with_strips' or .='Item.mp_empire_warrior_padded_armor_c' or .='Item.mp_fine_town_tunic' or .='Item.mp_imperial_lamellar_over_leather' or .='Item.mp_nordic_hauberk' or .='Item.mp_northern_coat_of_plates' or .='Item.mp_woven_leather_coat' or .='Item.mp_imperial_mail_over_stripped_leather' or .='Item.mp_battanian_chainmail_armor_a' or .='Item.mp_battania_light_armor_c' or .='Item.mp_aserai_scale_armor_on_cloth' or .='Item.mp_empire_legion_b' or .='Item.mp_empire_legion_a' or .='Item.mp_battania_light_armor_e' or .='Item.mp_battania_light_armor_d']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_basic_imperial_leather_armor' or .='Item.mp_imperial_lamellar' or .='Item.mp_eastern_lamellar_armor' or .='Item.mp_eastern_plated_leather_vest' or .='Item.mp_brass_lamellar_over_mail' or .='Item.mp_desert_lamellar' or .='Item.mp_aserai_archer_armor' or .='Item.mp_aserai_horseman_armor' or .='Item.mp_stitched_leather_over_mail' or .='Item.mp_desert_robe_over_mail' or .='Item.mp_heavy_skirt' or .='Item.mp_medium_skirt' or .='Item.mp_nordic_lamellar_vest' or .='Item.mp_nordic_lamellar_armor' or .='Item.mp_battania_noble_armor' or .='Item.mp_battanian_chainmail_armor_b' or .='Item.mp_battania_warlord_armor' or .='Item.mp_imperial_scale_armor' or .='Item.mp_lamellar_with_scale_skirt' or .='Item.mp_battanian_scale_armor_a' or .='Item.mp_battanian_scale_armor_b' or .='Item.mp_aserai_civil_d' or .='Item.mp_sturgian_chainmale_longsleeve' or .='Item.mp_sturgian_chainmale_shortsleeve' or .='Item.mp_sturgian_lamellar_base' or .='Item.mp_sturgian_lamellar_gambeson' or .='Item.mp_sturgian_lamellar_fortified' or .='Item.mp_sturgian_lamellar_gambeson_heavy' or .='Item.mp_sturgia_light_armor_a' or .='Item.mp_sturgia_light_armor_b' or .='Item.mp_sturgia_light_armor_c' or .='Item.mp_sturgia_light_armor_d']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_sturgia_light_armor_e' or .='Item.long_desert_robe' or .='Item.layered_robe' or .='Item.desert_robe' or .='Item.aserai_tunic_waistcoat' or .='Item.thick_sleeved_robe' or .='Item.aserai_villager_female_dress' or .='Item.fine_southern_dress' or .='Item.aserai_female_civil_a' or .='Item.aserai_female_civil_b' or .='Item.aserai_civil_a' or .='Item.aserai_civil_b' or .='Item.aserai_civil_c' or .='Item.aserai_civil_d' or .='Item.aserai_civil_e' or .='Item.aserai_civil_f' or .='Item.tassled_southern_robes' or .='Item.eastern_silk_clothing' or .='Item.short_padded_robe' or .='Item.desert_padded_cloth' or .='Item.studded_leather_coat' or .='Item.leather_strips_over_padded_robe' or .='Item.aserai_robe_c_chain' or .='Item.long_padded_robe' or .='Item.aserai_horseman_armor' or .='Item.ringed_desert_armor' or .='Item.aserai_archer_armor' or .='Item.desert_robe_over_mail' or .='Item.desert_lamellar' or .='Item.sturgia_cavalry_armor' or .='Item.desert_scale_armor' or .='Item.stitched_leather_over_mail']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.southern_lamellar_armor' or .='Item.aserai_armor_02' or .='Item.aserai_armor_02_b' or .='Item.aserai_scale_armor_on_cloth' or .='Item.aserai_full_scale_armor_on_chain' or .='Item.aserai_scale_armor_on_chain' or .='Item.aserai_chain_plate_armor_a' or .='Item.aserai_chain_plate_armor_b' or .='Item.aserai_chain_plate_armor_c' or .='Item.aserai_chain_plate_armor_d' or .='Item.aserai_brass_plate_a' or .='Item.aserai_brass_plate_b' or .='Item.baggy_trunks' or .='Item.armored_baggy_trunks' or .='Item.sleeveless_studded_fur_armor' or .='Item.studded_fur_armor' or .='Item.burlap_waistcoat' or .='Item.battania_woodland_outfit' or .='Item.battania_dress_a' or .='Item.battania_dress_b' or .='Item.battania_dress_c' or .='Item.battania_civil_a' or .='Item.battania_civil_b' or .='Item.battania_civil_c' or .='Item.battania_female_civil_a' or .='Item.battania_female_civil_b' or .='Item.fur_armor_with_strap' or .='Item.fur_armor' or .='Item.long_fur_coat' or .='Item.highland_cloth' or .='Item.battanian_savage_armor' or .='Item.western_scale_mail']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.kilt_over_plated_leather' or .='Item.battania_woodland_chainmail' or .='Item.ranger_mail' or .='Item.battania_mercenary_armor' or .='Item.scale_armor' or .='Item.battanian_chainmail_armor_a' or .='Item.battanian_chainmail_armor_b' or .='Item.battanian_chainmail_armor_c' or .='Item.battanian_chainmail_armor_d' or .='Item.battania_noble_armor' or .='Item.battania_warlord_armor' or .='Item.battanian_scale_armor_a' or .='Item.battanian_scale_armor_b' or .='Item.battania_light_armor_a' or .='Item.battania_light_armor_b' or .='Item.battania_light_armor_c' or .='Item.battania_light_armor_d' or .='Item.battania_light_armor_e' or .='Item.battania_brass_plate_armor' or .='Item.steppe_armor' or .='Item.steppe_robe' or .='Item.studded_leather_waistcoat' or .='Item.khuzait_dress' or .='Item.khuzait_dress_b' or .='Item.steppe_dress' or .='Item.khuzait_civil_coat' or .='Item.khuzait_civil_coat_b' or .='Item.reinforced_suede_armor' or .='Item.studded_steppe_leather' or .='Item.belted_leather_cuirass' or .='Item.crude_leather_armor' or .='Item.khuzait_belt_leather']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.khuzait_fortified_armor' or .='Item.khuzait_sturdy_armor' or .='Item.eastern_stitched_leather_coat' or .='Item.leather_lamellar_armor' or .='Item.studded_leather_over_aketon' or .='Item.eastern_lamellar_armor' or .='Item.khuzait_lamellar_strapped' or .='Item.eastern_plated_leather_vest' or .='Item.brass_lamellar_over_mail' or .='Item.eastern_plated_leather' or .='Item.khuzait_heavy_armor' or .='Item.sackcloth_tunic' or .='Item.cloth_tunic' or .='Item.long_hemp_tunic' or .='Item.long_woolen_tunic' or .='Item.vlandian_noble_woman_dress' or .='Item.vlandian_woman_dress' or .='Item.vlandian_corset_dress' or .='Item.monk_robe' or .='Item.padded_leather_shirt' or .='Item.padded_coat' or .='Item.leather_coat_over_cloth' or .='Item.gambeson_b' or .='Item.aketon' or .='Item.leather_coat' or .='Item.sleeveless_padded_short_coat' or .='Item.sleeveless_padded_coat' or .='Item.padded_short_coat' or .='Item.leather_scale_armor' or .='Item.woven_leather_vest' or .='Item.vlandia_chainmail' or .='Item.hauberk']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.white_coat_over_mail' or .='Item.red_coat_over_mail' or .='Item.veteran_mercenary_armor' or .='Item.mail_shirt' or .='Item.plated_leather_coat' or .='Item.coat_of_plates_over_mail' or .='Item.banded_leather_over_mail' or .='Item.northern_tunic' or .='Item.nordic_tunic' or .='Item.tundra_tunic' or .='Item.roughcloth_shortcoat' or .='Item.northern_dress' or .='Item.laced_dress' or .='Item.cut_dress' or .='Item.cut_dress_with_pouch' or .='Item.dress_with_overall' or .='Item.plain_dress' or .='Item.heavy_nordic_tunic' or .='Item.light_tunic' or .='Item.fur_trimmed_tunic' or .='Item.fur_trimmed_short_tunic' or .='Item.decorated_short_tunic' or .='Item.sturgia_light_tunic' or .='Item.nordic_sloven_leather' or .='Item.heavy_nordic_coat' or .='Item.northern_padded_gambeson' or .='Item.northern_padded_cloth' or .='Item.nordic_padded_cloth' or .='Item.northern_leather_vest' or .='Item.stitched_leather_vest' or .='Item.nordic_sloven' or .='Item.layered_leather_tunic']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.northern_leather_tabard' or .='Item.northern_lamellar_armor' or .='Item.decorated_nordic_hauberk' or .='Item.nordic_sloven_over_mail' or .='Item.nordic_hauberk' or .='Item.leather_and_iron_plate_armor' or .='Item.northern_coat_of_plates' or .='Item.nordic_lamellar_armor' or .='Item.nordic_lamellar_vest' or .='Item.sturgian_fortified_armor' or .='Item.northern_brass_lamellar_over_mail' or .='Item.sturgian_lamellar_base' or .='Item.sturgian_lamellar_fortified' or .='Item.sturgian_chainmale_longsleeve' or .='Item.sturgian_chainmale_shortsleeve' or .='Item.sturgian_lamellar_gambeson_heavy' or .='Item.sturgian_lamellar_gambeson' or .='Item.peasant_costume' or .='Item.fine_town_tunic' or .='Item.hemp_tunic' or .='Item.tied_cloth_tunic' or .='Item.vlandian_dress' or .='Item.empire_dress' or .='Item.empire_dress_b' or .='Item.footmans_tunic' or .='Item.tunic_with_shoulder_pads' or .='Item.tunic_with_rolled_cloth' or .='Item.imperial_robes' or .='Item.padded_cloth_with_strips' or .='Item.leather_tunic' or .='Item.patched_gambeson' or .='Item.imperial_padded_cloth']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.khuzait_leather_stitched' or .='Item.empire_warrior_padded_armor_a' or .='Item.empire_warrior_padded_armor_c' or .='Item.empire_warrior_padded_armor_d' or .='Item.empire_warrior_padded_armor_e' or .='Item.empire_warrior_padded_armor_f' or .='Item.empire_warrior_padded_armor_g' or .='Item.eastern_studded_leather' or .='Item.basic_imperial_leather_armor' or .='Item.woven_leather_coat' or .='Item.empire_warrior_padded_armor_b' or .='Item.imperial_mail_over_stripped_leather' or .='Item.empire_horseman_armor' or .='Item.imperial_mail_over_leather' or .='Item.imperial_mail_vest' or .='Item.imperial_scale_armor' or .='Item.imperial_lamellar_over_leather' or .='Item.lamellar_with_scale_skirt' or .='Item.legionary_mail' or .='Item.imperial_lamellar' or .='Item.empire_legion_a' or .='Item.empire_legion_b' or .='Item.empire_plate_vest_armor' or .='Item.dummy_armor_min' or .='Item.dummy_armor_lower_average' or .='Item.dummy_armor_higher_average' or .='Item.dummy_armor_max' or .='Item.burlap_sack_dress' or .='Item.tattered_rags' or .='Item.bandit_leather_water_flask' or .='Item.torn_bandit_clothes' or .='Item.bandit_envelope_dress_v1']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.bandit_envelope_dress_v2' or .='Item.bandit_fur_a' or .='Item.bandit_fur_b' or .='Item.empire_short_dress' or .='Item.fur_skirt' or .='Item.fur_skirt_with_tunic' or .='Item.ragged_robes' or .='Item.fur_waistcoat_over_tunic' or .='Item.sleeveless_fur_coat' or .='Item.fur_coat_over_tunic' or .='Item.bandit_gambeson' or .='Item.rough_fur_armor' or .='Item.padded_leather_overcoat' or .='Item.vlandia_bandit_a' or .='Item.vlandia_bandit_b' or .='Item.vlandia_bandit_c' or .='Item.rough_fur_over_chain' or .='Item.buckled_wildsman_armor' or .='Item.cloth_apron' or .='Item.half_apron' or .='Item.merchants_fur_coat' or .='Item.leather_apron' or .='Item.assassin_armor' or .='Item.aso_beggar_robe']">
    <xsl:attribute name="{name()}">Item.sc_civilian_suit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_strapped_leather_bracers' or .='Item.mp_reinforced_leather_vambraces' or .='Item.mp_buttoned_leather_bracers' or .='Item.mp_decorated_imperial_gauntlets' or .='Item.mp_padded_vambrace' or .='Item.mp_leather_gloves' or .='Item.mp_reinforced_mail_mitten' or .='Item.mp_mail_mitten' or .='Item.mp_reinforced_padded_mitten' or .='Item.mp_padded_mitten' or .='Item.mp_woven_leather_bracers' or .='Item.mp_guarded_padded_vambrace' or .='Item.mp_eastern_wrapped_armguards' or .='Item.mp_rough_tied_bracers' or .='Item.mp_studded_leather_vambraces' or .='Item.mp_steppe_leather_vambraces' or .='Item.mp_armwraps' or .='Item.mp_studded_vambraces' or .='Item.mp_highland_gloves' or .='Item.mp_guarded_armwraps' or .='Item.mp_ragged_armwraps' or .='Item.mp_battania_noble_bracers' or .='Item.mp_lordly_mail_mitten' or .='Item.mp_northern_brass_bracers' or .='Item.mp_northern_plated_gloves' or .='Item.mp_lamellar_plate_gauntlets' or .='Item.mp_eastern_plated_leather_vambraces' or .='Item.mp_battania_warlord_bracers' or .='Item.mp_plated_strip_gauntlets' or .='Item.mp_roughtied_leather_bracers' or .='Item.guarded_padded_vambrace' or .='Item.ragged_armwraps']">
    <xsl:attribute name="{name()}">Item.sc_civilian_gloves</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.armwraps' or .='Item.guarded_armwraps' or .='Item.rough_tied_bracers' or .='Item.buttoned_leather_bracers' or .='Item.strapped_leather_bracers' or .='Item.roughtied_leather_bracers' or .='Item.battania_noble_bracers' or .='Item.highland_gloves' or .='Item.battania_warlord_bracers' or .='Item.eastern_wrapped_armguards' or .='Item.steppe_leather_vambraces' or .='Item.studded_leather_vambraces' or .='Item.studded_vambraces' or .='Item.eastern_plated_leather_vambraces' or .='Item.mail_mitten' or .='Item.reinforced_mail_mitten' or .='Item.lordly_mail_mitten' or .='Item.mail_mitten_e' or .='Item.mail_mitten_f' or .='Item.mail_mitten_h' or .='Item.reinforced_leather_vambraces' or .='Item.khuzait_heavy_armor_bracer' or .='Item.northern_plated_gloves' or .='Item.northern_brass_bracers' or .='Item.woven_leather_bracers' or .='Item.padded_mitten' or .='Item.plated_strip_gauntlets' or .='Item.lamellar_plate_gauntlets' or .='Item.decorated_imperial_gauntlets' or .='Item.lordly_padded_mitten' or .='Item.reinforced_padded_mitten' or .='Item.leather_gloves']">
    <xsl:attribute name="{name()}">Item.sc_civilian_gloves</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.padded_vambrace']">
    <xsl:attribute name="{name()}">Item.sc_civilian_gloves</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_ragged_boots' or .='Item.mp_folded_town_boots' or .='Item.mp_decorated_imperial_boots' or .='Item.mp_strapped_shoes' or .='Item.mp_leather_cavalier_boots' or .='Item.mp_woven_leather_boots' or .='Item.mp_strapped_leather_boots' or .='Item.mp_leather_shoes' or .='Item.mp_empire_horseman_boots' or .='Item.mp_steppe_leather_boots' or .='Item.mp_eastern_leather_boots' or .='Item.mp_reinforced_suede_boots' or .='Item.mp_khuzait_curved_boots' or .='Item.mp_leather_boots' or .='Item.mp_wrapped_shoes' or .='Item.mp_fine_town_boots' or .='Item.mp_battania_fur_boots' or .='Item.mp_rough_tied_boots' or .='Item.mp_highland_leg_wrappings' or .='Item.mp_highland_boots' or .='Item.mp_wrapped_leather_boots' or .='Item.mp_battania_warlord_boots' or .='Item.mp_battania_woodland_boots' or .='Item.mp_mail_cavalier_boots' or .='Item.mp_lamellar_plate_boots' or .='Item.mp_northern_plated_boots' or .='Item.mp_strapped_mail_chausses' or .='Item.mp_battania_leather_boots' or .='Item.mp_mail_chausses' or .='Item.mp_plated_strip_boots' or .='Item.southern_moccasins' or .='Item.wrapped_shoes']">
    <xsl:attribute name="{name()}">Item.sc_civilian_boots</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.highland_leg_wrappings' or .='Item.rough_tied_boots' or .='Item.battania_leather_boots' or .='Item.battania_woodland_boots' or .='Item.battania_fur_boots' or .='Item.highland_boots' or .='Item.wrapped_leather_boots' or .='Item.belted_leather_boots' or .='Item.turndown_leather_boots' or .='Item.battania_warlord_boots' or .='Item.eastern_leather_boots' or .='Item.khuzait_curved_boots' or .='Item.woven_leather_boots' or .='Item.steppe_leather_boots' or .='Item.reinforced_suede_boots' or .='Item.leather_boots' or .='Item.mail_chausses' or .='Item.strapped_mail_chausses' or .='Item.leather_cavalier_boots' or .='Item.mail_cavalier_boots' or .='Item.sturgia_boots_a' or .='Item.sturgia_boots_b' or .='Item.sturgia_boots_c' or .='Item.sturgia_boots_d' or .='Item.northern_plated_boots' or .='Item.fine_town_boots' or .='Item.folded_town_boots' or .='Item.empire_horseman_boots' or .='Item.strapped_leather_boots' or .='Item.plated_strip_boots' or .='Item.decorated_imperial_boots' or .='Item.lamellar_plate_boots']">
    <xsl:attribute name="{name()}">Item.sc_civilian_boots</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.ladys_shoe' or .='Item.leather_shoes' or .='Item.ragged_boots' or .='Item.strapped_shoes' or .='Item.assassin_boot']">
    <xsl:attribute name="{name()}">Item.sc_civilian_boots</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_hatchet_axe' or .='Item.mp_aserai_axe' or .='Item.mp_empire_axe' or .='Item.mp_empire_heavy_axe' or .='Item.mp_empire_battle_axe' or .='Item.mp_vlandian_billhook' or .='Item.mp_empire_long_twohandedaxe' or .='Item.mp_empire_short_twohandedaxe' or .='Item.mp_battania_woodcutters_axe' or .='Item.mp_aserai_twohanded_axe' or .='Item.mp_aserai_strong_twohanded_axe' or .='Item.mp_sturgia_axe' or .='Item.mp_sturgia_heavy_axe' or .='Item.mp_sturgia_noble_axe' or .='Item.mp_sturgia_cavalry_axe' or .='Item.mp_sturgia_twohanded_axe' or .='Item.mp_sturgia_long_twohanded_axe' or .='Item.mp_khuzait_light_axe' or .='Item.mp_khuzait_sichel' or .='Item.mp_sturgia_woodsplitter_axe' or .='Item.mp_vlandian_axe' or .='Item.mp_vlandian_bastard_axe' or .='Item.mp_battania_axe' or .='Item.mp_vlandian_halberd_lol' or .='Item.mp_test_axe' or .='Item.mp_test_twohandedaxe' or .='Item.mp_battanian_throwing_axe' or .='Item.mp_vlandian_throwing_axe' or .='Item.mp_vlandian_throwing_axe_extra' or .='Item.mp_sturgia_throwing_axe' or .='Item.mp_sturgia_throwing_axe_captain' or .='Item.mp_aserai_throwing_axe']">
    <xsl:attribute name="{name()}">Item.bd1_cutter_vibroax</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.execution_axe' or .='Item.aserai_axe_2_t2_blunt' or .='Item.battania_2haxe_1_t2_blunt' or .='Item.sturgia_axe_2_t2_blunt' or .='Item.northern_throwing_axe_1_t1_blunt' or .='Item.peasant_pickaxe_1_t1' or .='Item.peasant_hatchet_1_t1' or .='Item.peasant_sickle_1_t1' or .='Item.peasant_2haxe_1_t1' or .='Item.black_heart_2haxe_t3' or .='Item.avalanche_2haxe' or .='Item.aserai_axe_1_t2' or .='Item.aserai_axe_2_t2' or .='Item.sturgia_axe_2_t2' or .='Item.battania_axe_1_t2' or .='Item.small_spurred_axe_t2' or .='Item.southern_small_axe_t2' or .='Item.small_bit_axe_t2' or .='Item.northern_battle_axe_t3' or .='Item.vlandia_axe_1_t3' or .='Item.sturgia_axe_3_t3' or .='Item.imperial_axe_t3' or .='Item.woodland_axe_t3' or .='Item.tzkurion_axe_t3' or .='Item.large_franziskaa_axe_t3' or .='Item.vlandia_axe_2_t4' or .='Item.sturgia_axe_4_t4' or .='Item.battania_axe_2_t4' or .='Item.bamboo_axe_t4' or .='Item.battle_axe_t4' or .='Item.sturgia_axe_5_t5' or .='Item.battania_axe_3_t5']">
    <xsl:attribute name="{name()}">Item.bd1_cutter_vibroax</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.battania_2haxe_1_t2' or .='Item.simple_sparth_axe_t2' or .='Item.aserai_2haxe_2_t3' or .='Item.aserai_2haxe_1_t3' or .='Item.bearded_axe_t3' or .='Item.northern_axe_t3' or .='Item.vlandia_2haxe_1_t4' or .='Item.aserai_2haxe_2_t4' or .='Item.sturgia_2haxe_1_t4' or .='Item.hooked_axe_t4' or .='Item.aserai_2haxe_3_t5' or .='Item.sturgia_2haxe_2_t5' or .='Item.highland_throwing_axe_1_t2' or .='Item.southern_throwing_axe_1_t4' or .='Item.northern_throwing_axe_1_t1' or .='Item.woodland_throwing_axe_1_t1' or .='Item.western_throwing_axe_1_t1']">
    <xsl:attribute name="{name()}">Item.bd1_cutter_vibroax</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_vlandian_sickle' or .='Item.mp_vlandian_pick_axe' or .='Item.mp_aserai_pike' or .='Item.mp_vlandian_pike' or .='Item.mp_khuzait_pike' or .='Item.mp_battania_pike' or .='Item.mp_test_pike' or .='Item.mp_vlandian_short_sword' or .='Item.mp_empire_pugio' or .='Item.mp_empire_gladius' or .='Item.mp_sturgia_northern_sword' or .='Item.mp_sturgia_sword' or .='Item.mp_sturgia_cavalry_sword' or .='Item.mp_vlandia_cavalry_sword' or .='Item.mp_vlandian_arming_sword' or .='Item.mp_khuzait_sabre' or .='Item.mp_khuzait_heavy_sabre' or .='Item.mp_khuzait_cavalry_sabre' or .='Item.mp_empire_spatha' or .='Item.mp_empire_long_spatha' or .='Item.mp_empire_paramerion' or .='Item.mp_empire_long_paramerion' or .='Item.mp_aserai_sword' or .='Item.mp_aserai_ranger_sword' or .='Item.mp_aserai_fast_sword' or .='Item.mp_vlandia_fast_sword' or .='Item.mp_aserai_curved_long_sword' or .='Item.mp_aserai_noble_curved_long_sword' or .='Item.mp_vlandian_long_sword' or .='Item.mp_vlandian_two_handed_sword' or .='Item.mp_aserai_two_handed_sword' or .='Item.mp_vlandian_noble_two_handed_sword']">
    <xsl:attribute name="{name()}">Item.ancient_vibrosword</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_western_bastard_sword' or .='Item.mp_vlandian_noble_bastard_sword' or .='Item.mp_battania_short_sword' or .='Item.mp_battania_cavalry_sword' or .='Item.mp_battania_long_sword' or .='Item.mp_battania_noble_sword' or .='Item.mp_battania_cleaver' or .='Item.mp_battania_bastard_sword' or .='Item.mp_battania_falx' or .='Item.mp_battania_long_falx' or .='Item.mp_battania_polearm_falx' or .='Item.mp_battania_two_handed_sword' or .='Item.mp_battania_noble_two_handed_sword' or .='Item.mp_test_sword' or .='Item.mp_test_twohandedsword' or .='Item.mp_sturgia_harpoon' or .='Item.mp_sturgia_harpoon_extra' or .='Item.mp_sturgia_harpoon_strong' or .='Item.mp_sturgia_harpoon_captain' or .='Item.mp_sturgia_harpoon_extra_captain' or .='Item.mp_sturgia_harpoon_strong_captain' or .='Item.mp_javelin' or .='Item.mp_javelin_extraammo' or .='Item.mp_javelin_captain' or .='Item.mp_javelin_extraammo_captain' or .='Item.mp_empire_javelin' or .='Item.mp_empire_javelin_captain' or .='Item.mp_light_javelin' or .='Item.mp_plumbata' or .='Item.mp_jereed' or .='Item.mp_jereed_extra' or .='Item.mp_jereed_captain']">
    <xsl:attribute name="{name()}">Item.ancient_vibrosword</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_jereed_extra_captain' or .='Item.mp_battania_javelin' or .='Item.mp_battania_javelin_extra' or .='Item.mp_battania_javelin_captain' or .='Item.mp_battania_javelin_extra_captain' or .='Item.aserai_sword_1_t2_blunt' or .='Item.aserai_sword_2_t2_blunt' or .='Item.desert_throwing_knife_blunt' or .='Item.eastern_javelin_1_t2_blunt' or .='Item.battania_2hsword_1_t2_blunt' or .='Item.battania_sword_1_t2_blunt' or .='Item.empire_sword_1_t2_blunt' or .='Item.western_javelin_1_t2_blunt' or .='Item.khuzait_sword_1_t2_blunt' or .='Item.vlandia_sword_1_t2_blunt' or .='Item.sturgia_sword_1_t2_blunt' or .='Item.wooden_sword_t1' or .='Item.wooden_sword_t2' or .='Item.wooden_2hsword_t1' or .='Item.winds_fury_sword_t3' or .='Item.tyrhung_sword_t3' or .='Item.the_scalpel_sword_t3' or .='Item.dawnbreaker_sword_t3' or .='Item.ambassador_sword_t3' or .='Item.early_retirement_2hsword_t3' or .='Item.reaper_falx' or .='Item.justicier_2hsword' or .='Item.sentinel_2hsword' or .='Item.simple_pike_t2' or .='Item.military_fork_pike_t3' or .='Item.thamaskene_pike_t4' or .='Item.fine_pike_t4']">
    <xsl:attribute name="{name()}">Item.ancient_vibrosword</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.vlandia_pike_1_t5' or .='Item.vlandia_sword_1_t2' or .='Item.empire_sword_1_t2' or .='Item.aserai_sword_1_t2' or .='Item.aserai_sword_2_t2' or .='Item.khuzait_sword_1_t2' or .='Item.sturgia_sword_1_t2' or .='Item.battania_sword_1_t2' or .='Item.falchion_sword_t2' or .='Item.simple_sabre_sword_t2' or .='Item.simple_back_sword_t2' or .='Item.iron_spatha_sword_t2' or .='Item.vlandia_sword_2_t3' or .='Item.empire_sword_2_t3' or .='Item.empire_sword_3_t3' or .='Item.aserai_sword_3_t3' or .='Item.khuzait_sword_2_t3' or .='Item.khuzait_sword_3_t3' or .='Item.sturgia_sword_2_t3' or .='Item.sturgia_sword_3_t3' or .='Item.battania_sword_2_t3' or .='Item.battania_sword_3_t3' or .='Item.star_falchion_sword_t3' or .='Item.broad_falchion_sword_t3' or .='Item.broad_ild_sword_t3' or .='Item.short_sword_t3' or .='Item.narrow_sword_t3' or .='Item.cleaver_sword_t3' or .='Item.vlandia_sword_3_t4' or .='Item.vlandia_sword_4_t4' or .='Item.empire_sword_4_t4' or .='Item.empire_sword_5_t4']">
    <xsl:attribute name="{name()}">Item.ancient_vibrosword</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.aserai_sword_4_t4' or .='Item.aserai_sword_5_t4' or .='Item.aserai_sword_6_t4' or .='Item.khuzait_sword_4_t4' or .='Item.khuzait_sword_5_t4' or .='Item.sturgia_sword_4_t4' or .='Item.sturgia_sword_5_t4' or .='Item.battania_sword_4_t4' or .='Item.pointed_falchion_sword_t4' or .='Item.ridged_sabre_sword_t4' or .='Item.broad_arming_sword_t4' or .='Item.desert_long_sword_t4' or .='Item.vlandia_sword_5_t5' or .='Item.empire_sword_6_t5' or .='Item.empire_sword_7_t2' or .='Item.aserai_sword_7_t5' or .='Item.sturgia_sword_5_t5' or .='Item.battania_sword_5_t5' or .='Item.vlandia_noble_sword_1_t5' or .='Item.vlandia_noble_sword_2_t5' or .='Item.vlandia_noble_sword_3_t5' or .='Item.vlandia_noble_sword_4_t5' or .='Item.empire_noble_sword_1_t5' or .='Item.empire_noble_sword_2_t5' or .='Item.empire_noble_sword_3_t5' or .='Item.aserai_noble_sword_1_t5' or .='Item.aserai_noble_sword_2_t5' or .='Item.aserai_noble_sword_3_t5' or .='Item.aserai_noble_sword_4_t5' or .='Item.khuzait_noble_sword_1_t5' or .='Item.khuzait_noble_sword_2_t5' or .='Item.khuzait_noble_sword_3_t5']">
    <xsl:attribute name="{name()}">Item.ancient_vibrosword</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.sturgia_noble_sword_1_t5' or .='Item.sturgia_noble_sword_2_t5' or .='Item.sturgia_noble_sword_3_t5' or .='Item.sturgia_noble_sword_4_t5' or .='Item.battania_noble_sword_1_t5' or .='Item.battania_noble_sword_2_t5' or .='Item.battania_noble_sword_3_t5' or .='Item.battania_2hsword_1_t2' or .='Item.bastard_sword_t2' or .='Item.battania_2hsword_2_t3' or .='Item.battania_2hsword_3_t3' or .='Item.cleaver_2hsword_t3' or .='Item.western_2hsword_t3' or .='Item.kaskara_2hsword_t3' or .='Item.battania_2hsword_4_t4' or .='Item.battania_2hsword_6' or .='Item.northern_2hsword_t4' or .='Item.battania_2hsword_5_t4' or .='Item.western_2hsword_t4' or .='Item.ridged_2hsword_t4' or .='Item.war_razor_2hsword_t4' or .='Item.southern_broad_2hsword_t4' or .='Item.battania_2hsword_5_t5' or .='Item.vlandia_2hsword_1_t5' or .='Item.vlandia_2hsword_2_t5' or .='Item.western_javelin_1_t2' or .='Item.northern_javelin_1_t2' or .='Item.eastern_javelin_1_t2' or .='Item.western_javelin_2_t3' or .='Item.generic_javelin_1_t3' or .='Item.northern_javelin_2_t3' or .='Item.eastern_javelin_2_t3']">
    <xsl:attribute name="{name()}">Item.ancient_vibrosword</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.western_javelin_3_t4' or .='Item.northern_javelin_3_t4' or .='Item.eastern_javelin_3_t4' or .='Item.lowland_throwing_knife' or .='Item.leafblade_throwing_knife' or .='Item.desert_throwing_knife' or .='Item.celtic_throwing_dagger' or .='Item.empire_throwingknife_t5' or .='Item.aso_beggar_sword']">
    <xsl:attribute name="{name()}">Item.ancient_vibrosword</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.push_fork' or .='Item.mp_vlandian_polearm' or .='Item.mp_empire_menavlion' or .='Item.mp_empire_cavalry_menavlion' or .='Item.mp_empire_long_menavlion' or .='Item.mp_empire_heavy_menavlion' or .='Item.mp_empire_polearm' or .='Item.mp_khuzait_glaive' or .='Item.mp_khuzait_heavy_glaive' or .='Item.mp_western_long_spear' or .='Item.mp_western_cavalry_spear' or .='Item.mp_western_short_spear' or .='Item.mp_western_spear' or .='Item.mp_western_pitchfork_metal' or .='Item.mp_western_pitchfork_wood' or .='Item.mp_western_scythe' or .='Item.mp_western_2h_sickle' or .='Item.mp_western_2h_shovel' or .='Item.mp_khuzait_spear' or .='Item.mp_khuzait_short_spear' or .='Item.mp_khuzait_long_spear' or .='Item.mp_khuzait_long_infantry_spear' or .='Item.mp_khuzait_cavalry_spear' or .='Item.mp_aserai_spear' or .='Item.mp_aserai_bamboo_spear' or .='Item.mp_aserai_long_spear' or .='Item.mp_sturgia_short_spear' or .='Item.mp_sturgia_spear' or .='Item.mp_sturgia_long_spear' or .='Item.mp_sturgia_long_infantry_spear' or .='Item.mp_western_lance' or .='Item.mp_western_long_lance']">
    <xsl:attribute name="{name()}">Item.rally_master_lance</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_vlandian_heavy_lance' or .='Item.mp_empire_lance' or .='Item.mp_empire_heavy_lance' or .='Item.mp_khuzait_lance' or .='Item.mp_khuzait_lance_heavy' or .='Item.mp_khuzait_lance_long' or .='Item.mp_aserai_long_lance' or .='Item.mp_aserai_heavy_lance' or .='Item.mp_sturgia_lance' or .='Item.mp_sturgia_long_lance' or .='Item.mp_sturgia_heavy_lance' or .='Item.mp_battania_spear' or .='Item.mp_battania_long_spear' or .='Item.mp_battania_long_infantry_spear' or .='Item.mp_battania_cavalry_spear' or .='Item.mp_battania_lance' or .='Item.mp_sturgia_great_spear' or .='Item.mp_test_polearm' or .='Item.mp_test_spear' or .='Item.mp_test_lance' or .='Item.mp_khuzait_throwing_spear' or .='Item.mp_khuzait_extra_throwing_spear' or .='Item.mp_ash_throwing_spear' or .='Item.mp_ash_throwing_spear_extra' or .='Item.mp_pilum' or .='Item.mp_pilum_extraammo' or .='Item.bo_staff' or .='Item.eastern_spear_1_t2_blunt' or .='Item.khuzait_polearm_1_t4_blunt' or .='Item.empire_lance_1_t3_blunt' or .='Item.empire_menavlion_1_t3_blunt' or .='Item.billhook_polearm_t2_blunt']">
    <xsl:attribute name="{name()}">Item.rally_master_lance</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.vlandia_lance_1_t3_blunt' or .='Item.northern_spear_1_t2_blunt' or .='Item.peasant_pitchfork_1_t1' or .='Item.peasant_pitchfork_2_t1' or .='Item.peasant_polearm_1_t1' or .='Item.practice_spear_t1' or .='Item.western_spear_1_t2' or .='Item.western_spear_2_t2' or .='Item.eastern_spear_1_t2' or .='Item.northern_spear_1_t2' or .='Item.imperial_spear_t2' or .='Item.highland_spear_t2' or .='Item.military_fork_t2' or .='Item.western_spear_3_t3' or .='Item.western_spear_4_t3' or .='Item.eastern_spear_2_t3' or .='Item.eastern_spear_3_t3' or .='Item.highland_spear_3_t3' or .='Item.southern_spear_3_t3' or .='Item.southern_spear_4_t3' or .='Item.northern_spear_2_t3' or .='Item.northern_spear_4_t4' or .='Item.eastern_throwing_spear_1_t3' or .='Item.triangluar_spear_t3' or .='Item.western_spear_4_t4' or .='Item.western_spear_5_t4' or .='Item.eastern_spear_4_t4' or .='Item.highland_spear_4_t4' or .='Item.northern_spear_3_t4' or .='Item.southern_spear_3_t4' or .='Item.eastern_throwing_spear_2_t4' or .='Item.imperial_throwing_spear_1_t4']">
    <xsl:attribute name="{name()}">Item.rally_master_lance</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.imperial_throwing_spear_1_t4_2' or .='Item.wide_leaf_spear_t4' or .='Item.eastern_spear_5_t5' or .='Item.northern_spear_4_t5' or .='Item.billhook_polearm_t2' or .='Item.sturgia_polearm_1_t5' or .='Item.empire_polearm_1_t4' or .='Item.khuzait_polearm_1_t4' or .='Item.easter_polesword_t4' or .='Item.battania_polearm_1_t5' or .='Item.vlandia_polearm_1_t5' or .='Item.empire_polearm_2_t5' or .='Item.khuzait_polearm_2_t5' or .='Item.vlandia_lance_1_t3' or .='Item.empire_lance_1_t3' or .='Item.khuzait_lance_1_t3' or .='Item.aserai_lance_1_t5' or .='Item.vlandia_lance_2_t4' or .='Item.empire_lance_2_t4' or .='Item.sturgia_lance_1_t4' or .='Item.khuzait_lance_2_t4' or .='Item.vlandia_lance_3_t5' or .='Item.sturgia_lance_2_t5' or .='Item.empire_lance_3_t5' or .='Item.khuzait_lance_3_t5']">
    <xsl:attribute name="{name()}">Item.rally_master_lance</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_default_dagger' or .='Item.seax_blunt' or .='Item.seax' or .='Item.celtic_dagger' or .='Item.Broad_Skaen' or .='Item.pugio' or .='Item.hooked_cleaver' or .='Item.gladius_b']">
    <xsl:attribute name="{name()}">Item.swept_vibrodagger</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_vlandian_mace' or .='Item.mp_vlandian_cavalry_mace' or .='Item.mp_aserai_cavalry_mace' or .='Item.mp_vlandian_military_pick' or .='Item.mp_sturgia_mace' or .='Item.mp_empire_mace' or .='Item.mp_empire_cavalry_mace' or .='Item.mp_empire_heavy_mace' or .='Item.mp_battnia_heavy_mace' or .='Item.mp_khuzait_mace' or .='Item.mp_khuzait_heavy_mace' or .='Item.mp_khuzait_cavalry_mace' or .='Item.mp_aserai_mace' or .='Item.mp_aserai_heavy_mace' or .='Item.mp_vlandian_hammer' or .='Item.mp_sturgia_twohanded_hammer' or .='Item.mp_aserai_twohanded_mace' or .='Item.mp_battania_twohanded_hammer' or .='Item.mp_battania_mace' or .='Item.mp_test_mace' or .='Item.mp_test_twohandedmace' or .='Item.torch' or .='Item.peasant_maul_t1' or .='Item.peasant_maul_t1_2' or .='Item.peasant_hammer_1_t1' or .='Item.peasant_hammer_2_t1' or .='Item.horse_whip' or .='Item.bone_crusher_mace_t3' or .='Item.pernach_mace_t3' or .='Item.knights_fall_mace_t3' or .='Item.judgement_mace_t3' or .='Item.vlandia_mace_1_t2']">
    <xsl:attribute name="{name()}">Item.clone_riot_baton</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.empire_mace_1_t2' or .='Item.aserai_mace_1_t2' or .='Item.aserai_mace_2_t2' or .='Item.khuzait_mace_1_t2' or .='Item.battania_mace_1_t2' or .='Item.battania_mace_2_t2' or .='Item.aserai_mace_3_t3' or .='Item.battania_mace_1_t3' or .='Item.light_mace_t3' or .='Item.steel_mace_t3' or .='Item.morningstar_mace_t3' or .='Item.vlandia_mace_2_t4' or .='Item.empire_mace_2_t4' or .='Item.empire_mace_3_t4' or .='Item.aserai_mace_4_t4' or .='Item.khuzait_mace_2_t4' or .='Item.khuzait_mace_3_t4' or .='Item.shishpar_mace_t4' or .='Item.eastern_steel_mace_t4' or .='Item.vlandia_mace_3_t5' or .='Item.empire_mace_4_t5' or .='Item.empire_mace_5_t5' or .='Item.khuzait_mace_4_t5' or .='Item.aserai_mace_5_t4' or .='Item.sturgia_mace_2_t4' or .='Item.sturgia_mace_1_t3' or .='Item.flail' or .='Item.flail_b' or .='Item.shackle']">
    <xsl:attribute name="{name()}">Item.clone_riot_baton</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_crossbow' or .='Item.mp_crossbow_faster_reload' or .='Item.mp_light_crossbow' or .='Item.mp_heavier_crossbow_faster_draw' or .='Item.mp_heavier_crossbow' or .='Item.mp_steppe_short_bow' or .='Item.mp_steppe_fast_short_bow' or .='Item.mp_steppe_superior_bow' or .='Item.mp_hunting_bow' or .='Item.mp_hunting_bow_faster_arrows' or .='Item.mp_fast_hunting_bow' or .='Item.mp_nomad_bow' or .='Item.mp_short_bow' or .='Item.mp_hunting_long_bow' or .='Item.mp_recurve_bow' or .='Item.mp_guards_bow' or .='Item.mp_superior_bow' or .='Item.mp_mountain_hunting_bow' or .='Item.mp_nordic_short_bow' or .='Item.mp_fast_short_bow' or .='Item.mp_strong_recurve_bow' or .='Item.mp_long_bow' or .='Item.mp_imperial_recurve_bow' or .='Item.mp_lowland_long_bow' or .='Item.mp_woodland_long_bow' or .='Item.mp_tribesman_long_bow' or .='Item.mp_yeow_long_bow' or .='Item.mp_hunting_bow_captain' or .='Item.mp_recurve_bow_captain' or .='Item.crossbow_a_blunt' or .='Item.training_bow' or .='Item.training_longbow']">
    <xsl:attribute name="{name()}">Item.swsc_gingy_model_73_pistol</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.hunting_bow' or .='Item.mountain_hunting_bow' or .='Item.steppe_bow' or .='Item.glen_ranger_bow' or .='Item.highland_ranger_bow' or .='Item.composite_bow' or .='Item.composite_steppe_bow' or .='Item.steppe_heavy_bow' or .='Item.nordic_shortbow' or .='Item.lowland_longbow' or .='Item.tribal_bow' or .='Item.steppe_war_bow' or .='Item.woodland_yew_bow' or .='Item.woodland_longbow' or .='Item.longbow_recurve_desert_bow' or .='Item.nomad_bow' or .='Item.lowland_yew_bow' or .='Item.noble_bow' or .='Item.noble_long_bow' or .='Item.crossbow_a' or .='Item.crossbow_h' or .='Item.crossbow_b' or .='Item.crossbow_i' or .='Item.crossbow_c' or .='Item.crossbow_e' or .='Item.crossbow_d' or .='Item.crossbow_g' or .='Item.crossbow_f']">
    <xsl:attribute name="{name()}">Item.swsc_gingy_model_73_pistol</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_bolts_western' or .='Item.mp_bolts_western_extra' or .='Item.mp_bolts_western_extra_captain' or .='Item.mp_bolts_strong' or .='Item.mp_bolts_imperial' or .='Item.mp_arrows_steppe' or .='Item.mp_arrows_steppe_extra' or .='Item.mp_arrows_steppe_strong' or .='Item.mp_arrows_steppe_mounted' or .='Item.mp_arrows_steppe_extra_mounted' or .='Item.mp_arrows_steppe_strong_mounted' or .='Item.mp_arrows_bodkin' or .='Item.mp_arrows_bodkin_extra' or .='Item.mp_arrows_bodkin_strong' or .='Item.mp_arrows_barbed' or .='Item.mp_arrows_barbed_extra' or .='Item.mp_arrows_barbed_mounted' or .='Item.mp_arrows_barbed_strong' or .='Item.ballista_projectile' or .='Item.ballista_projectile_burning' or .='Item.sling_stoneammo' or .='Item.sling_chiseledammo' or .='Item.sling_leadammo' or .='Item.vlandic_arrows' or .='Item.arrow_emp_1_a' or .='Item.piercing_arrows' or .='Item.bodkin_arrows_a' or .='Item.bodkin_arrows_b' or .='Item.bodkin_arrows_c' or .='Item.steppe_arrows' or .='Item.heavy_steppe_arrows' or .='Item.barbed_arrows']">
    <xsl:attribute name="{name()}">Item.blaster_bolt_medium_red</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.range_arrows' or .='Item.tournament_arrows' or .='Item.default_arrows' or .='Item.tournament_bolts' or .='Item.bolt_a' or .='Item.bolt_b' or .='Item.bolt_c' or .='Item.bolt_d' or .='Item.bolt_e' or .='Item.blunt_arrows']">
    <xsl:attribute name="{name()}">Item.blaster_bolt_medium_red</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_strapped_round_shield' or .='Item.mp_noyans_shield' or .='Item.mp_wide_heater_shield' or .='Item.mp_worn_kite_shield' or .='Item.mp_old_kite_sparring_shield' or .='Item.mp_heavy_heater_shield' or .='Item.mp_western_kite_shield' or .='Item.mp_tall_heater_shield' or .='Item.mp_tall_heater_shield_light' or .='Item.mp_pavise_shield' or .='Item.mp_western_riders_kite_shield' or .='Item.mp_heavy_horsemans_kite_shield' or .='Item.mp_viking_round_shield' or .='Item.mp_worn_horsemans_kite_shield' or .='Item.mp_ironrim_kite_shield' or .='Item.mp_highland_scouts_shield' or .='Item.mp_leather_round_shield' or .='Item.mp_leather_round_shield_light' or .='Item.mp_curved_round_shield' or .='Item.mp_decorated_steppe_shield' or .='Item.mp_studded_round_shield' or .='Item.mp_northern_scouts_shield' or .='Item.mp_ironrim_riders_kite_shield' or .='Item.mp_leather_bound_kite_shield' or .='Item.mp_tribal_steppe_shield' or .='Item.mp_footmans_wicker_shield' or .='Item.mp_battania_targe_b' or .='Item.mp_small_flat_heater_shield' or .='Item.mp_bound_desert_round_shield' or .='Item.mp_battania_large_shield_a' or .='Item.mp_battania_large_shield_b' or .='Item.mp_desert_oval_shield']">
    <xsl:attribute name="{name()}">Item.mandalorian_energy_shield</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.mp_oval_shield' or .='Item.mp_bound_adarga' or .='Item.mp_desert_round_shield' or .='Item.mp_old_horsemans_kite_shield' or .='Item.mp_northern_round_shield' or .='Item.mp_sturgia_old_shield_a' or .='Item.mp_sturgia_old_shield_b' or .='Item.mp_reinforced_horsemans_kite_shield' or .='Item.mp_steel_round_shield' or .='Item.mp_heavy_oval_shield' or .='Item.mp_light_oval_shield' or .='Item.mp_highland_riders_shield' or .='Item.mp_northern_horsemans_shield' or .='Item.mp_emirs_oval_shield' or .='Item.mp_southern_oval_shield' or .='Item.mp_stronger_reinforced_kite_shield' or .='Item.mp_reinforced_flat_kite_shield' or .='Item.mp_lighter_reinforced_kite_shield' or .='Item.mp_steppe_guardian_shield' or .='Item.mp_eastern_wicker_shield' or .='Item.mp_stronger_eastern_wicker_shield' or .='Item.heavy_round_shield' or .='Item.leather_round_shield' or .='Item.strapped_round_shield' or .='Item.sturgia_old_shield_a' or .='Item.sturgia_old_shield_b' or .='Item.sturgia_old_shield_c' or .='Item.oval_shield' or .='Item.desert_round_shield' or .='Item.bound_desert_round_shield' or .='Item.curved_round_shield' or .='Item.studded_round_shield']">
    <xsl:attribute name="{name()}">Item.mandalorian_energy_shield</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Item.steel_round_shield' or .='Item.bound_adarga' or .='Item.battania_targe_b' or .='Item.battania_shield_targe_a' or .='Item.large_adarga' or .='Item.battania_large_shield_a' or .='Item.battania_large_shield_b' or .='Item.battania_large_shield_c' or .='Item.old_kite_shield' or .='Item.worn_kite_shield' or .='Item.leather_bound_kite_shield' or .='Item.reinforced_kite_shield' or .='Item.stronger_reinforced_kite_shield' or .='Item.pavise_shield' or .='Item.old_horsemans_kite_shield' or .='Item.worn_horsemans_kite_shield' or .='Item.bound_horsemans_kite_shield' or .='Item.reinforced_horsemans_kite_shield' or .='Item.battered_horsemans_kite_shield' or .='Item.light_horsemans_kite_shield' or .='Item.heavy_horsemans_kite_shield' or .='Item.battered_kite_shield' or .='Item.reinforced_flat_kite_shield' or .='Item.studded_bound_kite_shield' or .='Item.fortified_kite_shield' or .='Item.horsemans_heater_shield' or .='Item.small_heater_shield' or .='Item.jousting_shield' or .='Item.heater_shield_with_cutout' or .='Item.flat_heater_shield' or .='Item.heavy_heater_shield' or .='Item.small_flat_heater_shield']">
    <xsl:attribute name="{name()}">Item.mandalorian_energy_shield</xsl:attribute>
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
  <xsl:template match="@*[.='NPCCharacter.npc_armed_wanderer_equipment_template_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_armed_wanderer_equipment_template_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_wanderer_equipment_template_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_wanderer_equipment_template_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_armed_wanderer_equipment_template_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_armed_wanderer_equipment_template_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_wanderer_equipment_template_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_wanderer_equipment_template_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_armed_wanderer_equipment_template_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_armed_wanderer_equipment_template_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_armed_wanderer_equipment_template_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_armed_wanderer_equipment_template_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_companion_equipment_template_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_companion_equipment_template_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_wanderer_equipment_template_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_wanderer_equipment_template_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_armed_wanderer_equipment_template_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_armed_wanderer_equipment_template_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_companion_equipment_template_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_companion_equipment_template_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_companion_equipment_template_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_companion_equipment_template_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_wanderer_equipment_template_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_wanderer_equipment_template_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_armed_wanderer_equipment_template_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_armed_wanderer_equipment_template_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_wanderer_equipment_template_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_wanderer_equipment_template_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.guard']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_guard</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.fighter_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_fighter_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.fighter_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_fighter_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.fighter_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_fighter_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.fighter_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_fighter_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.fighter_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_fighter_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.fighter_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_fighter_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_companion_equipment_template_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_companion_equipment_template_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_companion_equipment_template_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_companion_equipment_template_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.civillian_template_gangster_tier1_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_civillian_template_gangster_tier1_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.civillian_template_gangster_tier2_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_civillian_template_gangster_tier2_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.civillian_template_gangster_tier3_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_civillian_template_gangster_tier3_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.aserai_troop_civilian_template_t1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_aserai_troop_civilian_template_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.aserai_troop_civilian_template_t2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_aserai_troop_civilian_template_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.aserai_troop_civilian_template_t3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_aserai_troop_civilian_template_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battania_troop_civilian_template_t1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_battania_troop_civilian_template_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battania_troop_civilian_template_t2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_battania_troop_civilian_template_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battania_troop_civilian_template_t3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_battania_troop_civilian_template_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.empire_troop_civilian_template_t1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_empire_troop_civilian_template_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.empire_troop_civilian_template_t2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_empire_troop_civilian_template_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.empire_troop_civilian_template_t3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_empire_troop_civilian_template_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khuzait_troop_civilian_template_t1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khuzait_troop_civilian_template_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khuzait_troop_civilian_template_t2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khuzait_troop_civilian_template_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khuzait_troop_civilian_template_t3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khuzait_troop_civilian_template_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.sturgia_troop_civilian_template_t1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_sturgia_troop_civilian_template_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.sturgia_troop_civilian_template_t2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_sturgia_troop_civilian_template_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.sturgia_troop_civilian_template_t3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_sturgia_troop_civilian_template_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vlandia_troop_civilian_template_t1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vlandia_troop_civilian_template_t1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vlandia_troop_civilian_template_t2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vlandia_troop_civilian_template_t2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vlandia_troop_civilian_template_t3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vlandia_troop_civilian_template_t3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_companion_equipment_template_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_companion_equipment_template_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_bat_template_medium']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_bat_template_medium</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_bat_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_bat_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_bat_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_bat_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_bat_template_stoic']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_bat_template_stoic</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_bat_template_southfrontier']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_bat_template_southfrontier</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_bat_template_northfrontier']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_bat_template_northfrontier</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_bat_template_lady']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_bat_template_lady</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_stoic']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_stoic</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_southfrontier']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_southfrontier</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_northfrontier']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_northfrontier</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_noncom_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_noncom_template_stoic']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_noncom_template_stoic</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_noncom_template_southfrontier']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_noncom_template_southfrontier</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_noncom_template_northfrontier']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_noncom_template_northfrontier</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_bat_template_medium']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_bat_template_medium</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_bat_template_lady']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_bat_template_lady</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_bat_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_bat_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_bat_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_bat_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_bat_template_woodsman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_bat_template_woodsman</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_civ_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_civ_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_civ_template_woodsman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_civ_template_woodsman</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_noncom_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_noncom_template_woods']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_noncom_template_woods</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_bat_template_medium']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_bat_template_medium</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_bat_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_bat_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_bat_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_bat_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_bat_template_bedouin']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_bat_template_bedouin</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_bat_template_lady']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_bat_template_lady</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_noncom_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_noncom_template_bedouin']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_noncom_template_bedouin</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_bat_template_medium']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_bat_template_medium</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_bat_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_bat_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_bat_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_bat_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_bat_template_lady']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_bat_template_lady</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_civ_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_civ_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_noncom_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_bat_template_medium']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_bat_template_medium</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_bat_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_bat_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_bat_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_bat_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_bat_template_wild']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_bat_template_wild</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_bat_template_lady']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_bat_template_lady</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_civ_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_civ_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_civ_template_wild']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_civ_template_wild</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_noncom_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_noncom_template_wild']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_noncom_template_wild</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_bat_template_medium']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_bat_template_medium</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_bat_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_bat_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_bat_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_bat_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_bat_template_nomad']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_bat_template_nomad</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_bat_template_lady']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_bat_template_lady</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_civ_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_civ_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_civ_template_nomad']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_civ_template_nomad</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_noncom_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_four_participant_set_v4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_four_participant_set_v4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_one_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_one_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_two_participant_set_v4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_two_participant_set_v4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_two_participant_set_v5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_two_participant_set_v5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_one_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_one_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_one_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_one_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_one_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_one_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_one_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_one_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_two_participant_set_v4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_two_participant_set_v4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_four_participant_set_v4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_four_participant_set_v4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_one_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_one_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.aserai_recruit' or .='NPCCharacter.aserai_tribesman' or .='NPCCharacter.aserai_footman' or .='NPCCharacter.aserai_skirmisher' or .='NPCCharacter.aserai_archer' or .='NPCCharacter.aserai_master_archer' or .='NPCCharacter.aserai_infantry' or .='NPCCharacter.aserai_veteran_infantry' or .='NPCCharacter.aserai_mameluke_soldier' or .='NPCCharacter.aserai_mameluke_regular' or .='NPCCharacter.aserai_mameluke_cavalry' or .='NPCCharacter.aserai_mameluke_heavy_cavalry' or .='NPCCharacter.aserai_mameluke_axeman' or .='NPCCharacter.aserai_mameluke_guard' or .='NPCCharacter.mamluke_palace_guard' or .='NPCCharacter.aserai_youth' or .='NPCCharacter.aserai_tribal_horseman' or .='NPCCharacter.aserai_faris' or .='NPCCharacter.aserai_veteran_faris' or .='NPCCharacter.aserai_vanguard_faris' or .='NPCCharacter.khuzait_nomad' or .='NPCCharacter.khuzait_footman' or .='NPCCharacter.khuzait_tribal_warrior' or .='NPCCharacter.khuzait_noble_son' or .='NPCCharacter.khuzait_hunter' or .='NPCCharacter.khuzait_spearman' or .='NPCCharacter.khuzait_raider' or .='NPCCharacter.khuzait_horseman' or .='NPCCharacter.khuzait_qanqli' or .='NPCCharacter.khuzait_archer' or .='NPCCharacter.khuzait_spear_infantry' or .='NPCCharacter.khuzait_horse_archer']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_hutt</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khuzait_lancer' or .='NPCCharacter.khuzait_torguud' or .='NPCCharacter.khuzait_marksman' or .='NPCCharacter.khuzait_darkhan' or .='NPCCharacter.khuzait_heavy_horse_archer' or .='NPCCharacter.khuzait_heavy_lancer' or .='NPCCharacter.khuzait_kheshig' or .='NPCCharacter.khuzait_khans_guard' or .='NPCCharacter.ghilman_tier_1' or .='NPCCharacter.ghilman_tier_2' or .='NPCCharacter.ghilman_tier_3' or .='NPCCharacter.beni_zilal_tier_1' or .='NPCCharacter.beni_zilal_tier_2' or .='NPCCharacter.beni_zilal_tier_3' or .='NPCCharacter.jawwal_tier_1' or .='NPCCharacter.jawwal_tier_2' or .='NPCCharacter.jawwal_tier_3' or .='NPCCharacter.karakhuzaits_tier_1' or .='NPCCharacter.karakhuzaits_tier_2' or .='NPCCharacter.karakhuzaits_tier_3' or .='NPCCharacter.caravan_master_aserai' or .='NPCCharacter.caravan_master_khuzait' or .='NPCCharacter.armed_trader_aserai' or .='NPCCharacter.armed_trader_khuzait' or .='NPCCharacter.caravan_guard_aserai' or .='NPCCharacter.caravan_guard_khuzait' or .='NPCCharacter.veteran_caravan_guard_aserai' or .='NPCCharacter.veteran_caravan_guard_khuzait' or .='NPCCharacter.aserai_militia_archer' or .='NPCCharacter.aserai_militia_veteran_archer' or .='NPCCharacter.aserai_militia_spearman' or .='NPCCharacter.aserai_militia_veteran_spearman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_hutt</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khuzait_militia_archer' or .='NPCCharacter.khuzait_militia_veteran_archer' or .='NPCCharacter.khuzait_militia_spearman' or .='NPCCharacter.khuzait_militia_veteran_spearman' or .='NPCCharacter.confident_contender_easy' or .='NPCCharacter.confident_contender_normal' or .='NPCCharacter.confident_contender_hard' or .='NPCCharacter.confident_contender_very_hard' or .='NPCCharacter.confident_contender' or .='NPCCharacter.guard_aserai' or .='NPCCharacter.guard_khuzait' or .='NPCCharacter.conspiracy_guardsman' or .='NPCCharacter.conspiracy_guardian' or .='NPCCharacter.conspiracy_trained_bowman' or .='NPCCharacter.conspiracy_horse_archer' or .='NPCCharacter.conspiracy_mounted_master_archer']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_hutt</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_volunteer' or .='NPCCharacter.battanian_clanwarrior' or .='NPCCharacter.battanian_trained_warrior' or .='NPCCharacter.battanian_woodrunner' or .='NPCCharacter.battanian_raider' or .='NPCCharacter.battanian_skirmisher' or .='NPCCharacter.imperial_recruit' or .='NPCCharacter.imperial_infantryman' or .='NPCCharacter.imperial_vigla_recruit' or .='NPCCharacter.imperial_trained_infantryman' or .='NPCCharacter.legion_of_the_betrayed_tier_1' or .='NPCCharacter.legion_of_the_betrayed_tier_2' or .='NPCCharacter.hidden_hand_tier_1' or .='NPCCharacter.hidden_hand_tier_2' or .='NPCCharacter.embers_of_flame_tier_1' or .='NPCCharacter.embers_of_flame_tier_2' or .='NPCCharacter.eastern_mercenary' or .='NPCCharacter.western_mercenary' or .='NPCCharacter.battanian_militia_spearman' or .='NPCCharacter.battanian_militia_veteran_spearman' or .='NPCCharacter.imperial_militia_spearman' or .='NPCCharacter.imperial_militia_veteran_spearman' or .='NPCCharacter.regular_fighter' or .='NPCCharacter.veteran_fighter' or .='NPCCharacter.galloglass_tier_1' or .='NPCCharacter.galloglass_tier_2' or .='NPCCharacter.mercenary_1' or .='NPCCharacter.mercenary_2' or .='NPCCharacter.company_of_trouble_character' or .='NPCCharacter.hardy_contender_easy' or .='NPCCharacter.hardy_contender_normal' or .='NPCCharacter.hardy_contender_hard']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_riot_police</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.hardy_contender_very_hard' or .='NPCCharacter.hardy_contender' or .='NPCCharacter.borrowed_troop' or .='NPCCharacter.veteran_borrowed_troop' or .='NPCCharacter.guard_battania' or .='NPCCharacter.tutorial_npc_basic_melee' or .='NPCCharacter.tutorial_npc_advanced_melee_normal' or .='NPCCharacter.tutorial_npc_advanced_melee_easy' or .='NPCCharacter.tutorial_npc_mounted_ai' or .='NPCCharacter.conspiracy_kern' or .='NPCCharacter.conspiracy_fighter']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_riot_police</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_picked_warrior' or .='NPCCharacter.battanian_falxman' or .='NPCCharacter.battanian_veteran_skirmisher' or .='NPCCharacter.imperial_veteran_infantryman' or .='NPCCharacter.imperial_menavliaton' or .='NPCCharacter.legion_of_the_betrayed_tier_3' or .='NPCCharacter.hidden_hand_tier_3' or .='NPCCharacter.embers_of_flame_tier_3' or .='NPCCharacter.eastern_mercenary_t4' or .='NPCCharacter.western_mercenary_t4' or .='NPCCharacter.champion_fighter' or .='NPCCharacter.sword_sister' or .='NPCCharacter.galloglass_tier_3' or .='NPCCharacter.mercenary_4' or .='NPCCharacter.guard_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_riot_police_sergeant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_oathsworn' or .='NPCCharacter.battanian_wildling' or .='NPCCharacter.battanian_veteran_falxman' or .='NPCCharacter.imperial_legionary' or .='NPCCharacter.imperial_elite_menavliaton' or .='NPCCharacter.eastern_mercenary_t5' or .='NPCCharacter.western_mercenary_t5' or .='NPCCharacter.caravan_master_battania' or .='NPCCharacter.caravan_master_empire' or .='NPCCharacter.mercenary_7' or .='NPCCharacter.conspiracy_warmonger' or .='NPCCharacter.conspiracy_veteran_fighter']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_riot_police_veteran</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_scout' or .='NPCCharacter.imperial_equite' or .='NPCCharacter.imperial_heavy_horseman' or .='NPCCharacter.eleftheroi_tier_1' or .='NPCCharacter.eleftheroi_tier_2' or .='NPCCharacter.eleftheroi_tier_3' or .='NPCCharacter.caravan_guard_battania' or .='NPCCharacter.mercenary_3' or .='NPCCharacter.mercenary_6' or .='NPCCharacter.tutorial_placeholder_volunteer' or .='NPCCharacter.conspiracy_raider' or .='NPCCharacter.conspiracy_noble_horseman']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_speeder</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_mounted_skirmisher' or .='NPCCharacter.battanian_horseman' or .='NPCCharacter.imperial_cataphract' or .='NPCCharacter.imperial_elite_cataphract' or .='NPCCharacter.veteran_caravan_guard_battania' or .='NPCCharacter.veteran_caravan_guard_empire' or .='NPCCharacter.mercenary_9' or .='NPCCharacter.conspiracy_mounted_fighter']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_speeder_sergeant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_highborn_youth' or .='NPCCharacter.imperial_archer' or .='NPCCharacter.wolfskins_tier_1' or .='NPCCharacter.forest_people_tier_1' or .='NPCCharacter.battanian_militia_archer' or .='NPCCharacter.imperial_militia_archer' or .='NPCCharacter.guardians_tier_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_republic_defence_trooper</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_highborn_warrior' or .='NPCCharacter.imperial_trained_archer' or .='NPCCharacter.wolfskins_tier_2' or .='NPCCharacter.forest_people_tier_2' or .='NPCCharacter.sword_sisters_sister_t3' or .='NPCCharacter.armed_trader_battania' or .='NPCCharacter.armed_trader_empire' or .='NPCCharacter.battanian_militia_veteran_archer' or .='NPCCharacter.imperial_militia_veteran_archer' or .='NPCCharacter.guardians_tier_2' or .='NPCCharacter.conspiracy_trained_huntsman' or .='NPCCharacter.conspiracy_mounted_huntsman' or .='NPCCharacter.conspiracy_packmaster']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_republic_defence_corporal</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_hero' or .='NPCCharacter.imperial_veteran_archer' or .='NPCCharacter.imperial_crossbowman' or .='NPCCharacter.wolfskins_tier_3' or .='NPCCharacter.forest_people_tier_3' or .='NPCCharacter.sword_sisters_sister_t4' or .='NPCCharacter.eastern_mounted_mercenary_t4' or .='NPCCharacter.western_crossbow_t4' or .='NPCCharacter.caravan_guard_empire' or .='NPCCharacter.guardians_tier_3' or .='NPCCharacter.mercenary_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_republic_defence_sergeant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_fian' or .='NPCCharacter.bucellarii' or .='NPCCharacter.imperial_palatine_guard' or .='NPCCharacter.imperial_sergeant_crossbowman' or .='NPCCharacter.sword_sisters_sister_t5' or .='NPCCharacter.sword_sisters_sister_infantry_t5' or .='NPCCharacter.eastern_mounted_mercenary_t5' or .='NPCCharacter.western_crossbow_t5' or .='NPCCharacter.mercenary_8' or .='NPCCharacter.conspiracy_longbowman' or .='NPCCharacter.conspiracy_hunt_leader']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_republic_defence_veteran</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_fian_champion']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_republic_defence_officer</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.sturgian_recruit' or .='NPCCharacter.sturgian_warrior' or .='NPCCharacter.sturgian_soldier' or .='NPCCharacter.sturgian_shock_troop' or .='NPCCharacter.sturgian_veteran_warrior' or .='NPCCharacter.sturgian_warrior_son' or .='NPCCharacter.varyag' or .='NPCCharacter.varyag_veteran' or .='NPCCharacter.druzhinnik' or .='NPCCharacter.druzhinnik_champion' or .='NPCCharacter.sturgian_woodsman' or .='NPCCharacter.sturgian_hunter' or .='NPCCharacter.sturgian_archer' or .='NPCCharacter.sturgian_veteran_bowman' or .='NPCCharacter.sturgian_brigand' or .='NPCCharacter.sturgian_hardened_brigand' or .='NPCCharacter.sturgian_horse_raider' or .='NPCCharacter.sturgian_berzerker' or .='NPCCharacter.sturgian_spearman' or .='NPCCharacter.sturgian_ulfhednar' or .='NPCCharacter.vlandian_recruit' or .='NPCCharacter.vlandian_footman' or .='NPCCharacter.vlandian_spearman' or .='NPCCharacter.vlandian_billman' or .='NPCCharacter.vlandian_voulgier' or .='NPCCharacter.vlandian_pikeman' or .='NPCCharacter.vlandian_infantry' or .='NPCCharacter.vlandian_swordsman' or .='NPCCharacter.vlandian_sergeant' or .='NPCCharacter.vlandian_light_cavalry' or .='NPCCharacter.vlandian_cavalry' or .='NPCCharacter.vlandian_vanguard']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_mandalorian</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vlandian_levy_crossbowman' or .='NPCCharacter.vlandian_crossbowman' or .='NPCCharacter.vlandian_hardened_crossbowman' or .='NPCCharacter.vlandian_sharpshooter' or .='NPCCharacter.vlandian_squire' or .='NPCCharacter.vlandian_gallant' or .='NPCCharacter.vlandian_knight' or .='NPCCharacter.vlandian_champion' or .='NPCCharacter.vlandian_banner_knight' or .='NPCCharacter.skolderbrotva_tier_1' or .='NPCCharacter.skolderbrotva_tier_2' or .='NPCCharacter.skolderbrotva_tier_3' or .='NPCCharacter.company_of_the_boar_tier_1' or .='NPCCharacter.company_of_the_boar_tier_2' or .='NPCCharacter.company_of_the_boar_tier_3' or .='NPCCharacter.lakepike_tier_1' or .='NPCCharacter.lakepike_tier_2' or .='NPCCharacter.lakepike_tier_3' or .='NPCCharacter.brotherhood_of_woods_tier_1' or .='NPCCharacter.brotherhood_of_woods_tier_2' or .='NPCCharacter.brotherhood_of_woods_tier_3' or .='NPCCharacter.caravan_master_sturgia' or .='NPCCharacter.caravan_master_vlandia' or .='NPCCharacter.armed_trader_sturgia' or .='NPCCharacter.armed_trader_vlandia' or .='NPCCharacter.caravan_guard_sturgia' or .='NPCCharacter.caravan_guard_vlandia' or .='NPCCharacter.veteran_caravan_guard_sturgia' or .='NPCCharacter.veteran_caravan_guard_vlandia' or .='NPCCharacter.vlandian_militia_archer' or .='NPCCharacter.vlandian_militia_veteran_archer' or .='NPCCharacter.vlandian_militia_spearman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_mandalorian</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vlandian_militia_veteran_spearman' or .='NPCCharacter.sturgian_militia_archer' or .='NPCCharacter.sturgian_militia_veteran_archer' or .='NPCCharacter.sturgian_militia_spearman' or .='NPCCharacter.sturgian_militia_veteran_spearman' or .='NPCCharacter.huskarl_swordsman' or .='NPCCharacter.dignified_contender_easy' or .='NPCCharacter.dignified_contender_normal' or .='NPCCharacter.dignified_contender_hard' or .='NPCCharacter.dignified_contender_very_hard' or .='NPCCharacter.bold_contender_easy' or .='NPCCharacter.bold_contender_normal' or .='NPCCharacter.bold_contender_hard' or .='NPCCharacter.bold_contender_very_hard' or .='NPCCharacter.dignified_contender' or .='NPCCharacter.bold_contender' or .='NPCCharacter.guard_sturgia' or .='NPCCharacter.guard_vlandia' or .='NPCCharacter.conspiracy_wilder' or .='NPCCharacter.conspiracy_berserker' or .='NPCCharacter.conspiracy_hellion' or .='NPCCharacter.conspiracy_battlerider' or .='NPCCharacter.conspiracy_trained_spearman' or .='NPCCharacter.conspiracy_spearmaster' or .='NPCCharacter.conspiracy_knight_trainee' or .='NPCCharacter.conspiracy_knight' or .='NPCCharacter.conspiracy_trained_crossbowman' or .='NPCCharacter.conspiracy_warworn_crossbowman' or .='NPCCharacter.anti_imperial_conspiracy_boss' or .='NPCCharacter.imperial_conspiracy_boss']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_mandalorian</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangster_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangster_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangster_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangster_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangster_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangster_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.unarmed_ai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_unarmed_ai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.unarmed_ai_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_unarmed_ai_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test10']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test10</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test11']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test11</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test12']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test12</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test13']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test13</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test14']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test14</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test15']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test15</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test_without_weapons']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test_without_weapons</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test_naked']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test_naked</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_keeper']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_keeper</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_beggar_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_beggar_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_beggar_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_beggar_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_beggar_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_beggar_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_beggar_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_beggar_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_beggar_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_beggar_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_beggar_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_beggar_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_dancer_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_dancer_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_dancer_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_dancer_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_dancer_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_dancer_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_dancer_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_dancer_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_dancer_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_dancer_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_dancer_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_dancer_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_master_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_master_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_master_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_master_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_master_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_master_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_master_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_master_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_master_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_master_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_master_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_master_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_infant_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_infant_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_child_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_child_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_teenager_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_teenager_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_infant_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_infant_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_child_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_child_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_teenager_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_teenager_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_infant_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_infant_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_child_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_child_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_teenager_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_teenager_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_infant_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_infant_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_child_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_child_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_teenager_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_teenager_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_infant_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_infant_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_child_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_child_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_teenager_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_teenager_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_infant_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_infant_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_child_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_child_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.villager_teenager_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_villager_teenager_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_infant_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_infant_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_child_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_child_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_teenager_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_teenager_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_infant_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_infant_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_child_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_child_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_teenager_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_teenager_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_infant_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_infant_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_child_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_child_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_teenager_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_teenager_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_infant_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_infant_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_child_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_child_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_teenager_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_teenager_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_infant_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_infant_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_child_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_child_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_teenager_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_teenager_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_infant_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_infant_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_child_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_child_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_teenager_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_teenager_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.village_woman_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_village_woman_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_practice_dummy_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_practice_dummy_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_1_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_1_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_2_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_2_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_3_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_3_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_practice_dummy_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_practice_dummy_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_1_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_1_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_2_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_2_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_3_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_3_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_practice_dummy_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_practice_dummy_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_1_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_1_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_2_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_2_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_3_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_3_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_practice_dummy_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_practice_dummy_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_1_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_1_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_2_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_2_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_3_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_3_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_practice_dummy_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_practice_dummy_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_1_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_1_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_2_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_2_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_3_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_3_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_practice_dummy_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_practice_dummy_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_1_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_1_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_2_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_2_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_practice_stage_3_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_practice_stage_3_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.player_char_creation_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_player_char_creation_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.player_char_creation_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_player_char_creation_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.player_char_creation_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_player_char_creation_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.player_char_creation_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_player_char_creation_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.player_char_creation_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_player_char_creation_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.player_char_creation_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_player_char_creation_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.xerina']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_xerina</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.kradus']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_kradus</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.dranton']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_dranton</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_dummy_one_handed']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_dummy_one_handed</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_dummy_two_handed']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_dummy_two_handed</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_dummy_archer']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_dummy_archer</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_dummy_crossbowman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_dummy_crossbowman</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_dummy_horseman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_dummy_horseman</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_dummy_lancer']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_dummy_lancer</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weapon_dummy_horse_archer']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weapon_dummy_horse_archer</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_dummy_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_dummy_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_dummy_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_dummy_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_dummy_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_dummy_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_dummy_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_dummy_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_dummy_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_dummy_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gear_dummy_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gear_dummy_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.duel_style_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_duel_style_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.duel_style_sturgian_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_duel_style_sturgian_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.duel_style_sturgian_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_duel_style_sturgian_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.neutral_lord_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_neutral_lord_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.lord_looters_1' or .='NPCCharacter.lord_sea_raiders_1' or .='NPCCharacter.lord_mountain_bandits_1' or .='NPCCharacter.lord_forest_bandits_1' or .='NPCCharacter.lord_desert_bandits_1' or .='NPCCharacter.lord_steppe_bandits_1' or .='NPCCharacter.storymode_quest_raider']">
    <xsl:attribute name="{name()}">NPCCharacter.looter</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.main_hero']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_main_hero</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.sea_raiders_bandit' or .='NPCCharacter.mountain_bandits_bandit' or .='NPCCharacter.forest_bandits_bandit' or .='NPCCharacter.desert_bandits_bandit' or .='NPCCharacter.mounted_pillager' or .='NPCCharacter.poacher']">
    <xsl:attribute name="{name()}">NPCCharacter.deserter</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.sea_raiders_raider' or .='NPCCharacter.sea_raiders_chief' or .='NPCCharacter.mountain_bandits_raider' or .='NPCCharacter.forest_bandits_raider' or .='NPCCharacter.steppe_bandits_raider']">
    <xsl:attribute name="{name()}">NPCCharacter.weequay_pirates_raider</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.mountain_bandits_chief' or .='NPCCharacter.forest_bandits_chief' or .='NPCCharacter.desert_bandits_raider' or .='NPCCharacter.desert_bandits_chief' or .='NPCCharacter.steppe_bandits_bandit' or .='NPCCharacter.steppe_bandits_chief' or .='NPCCharacter.desert_bandits_boss' or .='NPCCharacter.mounted_ransacker']">
    <xsl:attribute name="{name()}">NPCCharacter.weequay_pirates_chief</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.sea_raiders_boss' or .='NPCCharacter.mountain_bandits_boss' or .='NPCCharacter.forest_bandits_boss' or .='NPCCharacter.steppe_bandits_boss']">
    <xsl:attribute name="{name()}">NPCCharacter.weequay_pirates_boss</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_0_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_0_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_0_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_0_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_0_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_0_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_0_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_0_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_0_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_0_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_0_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_0_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_1_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_1_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_1_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_1_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_1_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_1_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_1_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_1_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_1_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_1_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_1_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_1_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_2_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_2_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_2_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_2_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_2_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_2_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_2_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_2_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_2_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_2_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_2_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_2_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_3_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_3_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_3_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_3_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_3_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_3_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_3_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_3_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_3_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_3_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_3_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_3_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_4_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_4_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_4_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_4_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_4_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_4_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_4_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_4_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_4_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_4_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_4_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_4_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_5_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_5_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_5_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_5_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_5_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_5_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_5_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_5_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_5_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_5_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.child_education_templates_stage_2_page_0_branch_5_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_child_education_templates_stage_2_page_0_branch_5_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.caravan_leader_player_faction']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_caravan_leader_player_faction</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.caravan_leader_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_caravan_leader_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.caravan_leader_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_caravan_leader_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.caravan_leader_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_caravan_leader_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.caravan_leader_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_caravan_leader_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.caravan_leader_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_caravan_leader_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.caravan_leader_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_caravan_leader_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.caravan_leader_world']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_caravan_leader_world</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_10']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_10</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_empire_11']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_empire_11</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_sturgia_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_sturgia_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_sturgia_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_sturgia_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_sturgia_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_sturgia_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_sturgia_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_sturgia_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_sturgia_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_sturgia_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_sturgia_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_sturgia_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_sturgia_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_sturgia_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_sturgia_7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_sturgia_7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_sturgia_8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_sturgia_8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_sturgia_9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_sturgia_9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_battania_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_battania_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_battania_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_battania_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_battania_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_battania_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_battania_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_battania_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_battania_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_battania_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_battania_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_battania_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_battania_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_battania_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_battania_7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_battania_7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_battania_8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_battania_8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_battania_9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_battania_9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_10']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_10</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_11']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_11</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_vlandia_12']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_vlandia_12</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_aserai_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_aserai_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_aserai_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_aserai_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_aserai_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_aserai_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_aserai_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_aserai_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_aserai_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_aserai_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_aserai_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_aserai_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_aserai_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_aserai_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_aserai_7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_aserai_7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_aserai_8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_aserai_8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_aserai_9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_aserai_9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_aserai_10']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_aserai_10</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_khuzait_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_khuzait_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_khuzait_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_khuzait_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_khuzait_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_khuzait_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_khuzait_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_khuzait_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_khuzait_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_khuzait_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_khuzait_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_khuzait_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_khuzait_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_khuzait_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_khuzait_7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_khuzait_7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_khuzait_8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_khuzait_8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_khuzait_9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_khuzait_9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wanderer_khuzait_10']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wanderer_khuzait_10</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_0b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_0b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_1b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_1b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_2b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_2b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_3b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_3b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_4b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_4b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_gl1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_gl1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_10']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_10</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_11']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_11</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_gl4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_gl4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_12']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_12</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_13']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_13</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_21']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_21</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_empire_22']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_empire_22</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_empire_headman_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_empire_headman_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_empire_headman_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_empire_headman_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_empire_headman_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_empire_headman_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_0b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_0b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_1b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_1b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_2b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_2b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_3b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_3b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_10']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_10</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_11']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_11</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_aserai_12']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_aserai_12</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_aserai_headman_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_aserai_headman_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_aserai_headman_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_aserai_headman_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_aserai_headman_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_aserai_headman_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_0b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_0b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_2b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_2b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_3b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_3b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_3c']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_3c</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_sturgia_10']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_sturgia_10</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_sturgia_headman_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_sturgia_headman_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_sturgia_headman_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_sturgia_headman_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_sturgia_headman_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_sturgia_headman_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_merch1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_merch1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_merch2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_merch2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_merch3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_merch3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_merch4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_merch4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_merch5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_merch5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_1b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_1b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_vlandia_gangleader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_vlandia_gangleader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_vlandia_gangleader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_vlandia_gangleader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_vlandia_gangleader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_vlandia_gangleader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_artisan_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_artisan_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_artisan_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_artisan_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_rural_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_rural_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_vlandia_rural_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_vlandia_rural_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_vlandia_headman_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_vlandia_headman_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_vlandia_headman_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_vlandia_headman_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_vlandia_headman_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_vlandia_headman_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_battania_merchant_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_battania_merchant_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_battania_0b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_battania_0b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_battania_0c']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_battania_0c</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_battania_0d']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_battania_0d</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_battania_0e']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_battania_0e</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_battania_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_battania_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_battania_1b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_battania_1b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_battania_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_battania_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_battania_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_battania_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_battania_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_battania_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_battania_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_battania_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_rural_notable_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_rural_notable_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_rural_notable_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_rural_notable_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_artisan_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_artisan_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_artisan_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_artisan_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_artisan_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_artisan_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_headman_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_headman_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_headman_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_headman_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_headman_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_headman_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_merchant_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_merchant_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_0b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_0b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_1b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_1b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_1c']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_1c</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_2b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_2b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_gangleader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_gangleader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_gangleader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_gangleader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_gangleader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_gangleader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_rural_notable_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_rural_notable_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_rural_notable_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_rural_notable_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_artisan_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_artisan_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_artisan_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_artisan_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_artisan_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_artisan_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_headman_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_headman_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_headman_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_headman_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_headman_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_headman_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_skolderbrotva_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_skolderbrotva_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_skolderbrotva_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_skolderbrotva_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_skolderbrotva_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_skolderbrotva_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_skolderbrotva_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_skolderbrotva_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_ghilman_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_ghilman_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_ghilman_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_ghilman_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_ghilman_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_ghilman_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_ghilman_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_ghilman_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_legion_of_the_betrayed_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_legion_of_the_betrayed_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_legion_of_the_betrayed_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_legion_of_the_betrayed_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_company_of_the_boar_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_company_of_the_boar_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_company_of_the_boar_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_company_of_the_boar_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_company_of_the_boar_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_company_of_the_boar_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_company_of_the_boar_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_company_of_the_boar_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wolfskins_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wolfskins_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wolfskins_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wolfskins_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wolfskins_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wolfskins_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wolfskins_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wolfskins_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_beni_zilal_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_beni_zilal_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_beni_zilal_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_beni_zilal_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_beni_zilal_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_beni_zilal_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_beni_zilal_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_beni_zilal_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_brotherhood_of_woods_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_brotherhood_of_woods_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_brotherhood_of_woods_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_brotherhood_of_woods_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_brotherhood_of_woods_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_brotherhood_of_woods_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_brotherhood_of_woods_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_brotherhood_of_woods_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_chosen_of_the_sky_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_chosen_of_the_sky_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_chosen_of_the_sky_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_chosen_of_the_sky_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_chosen_of_the_sky_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_chosen_of_the_sky_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_chosen_of_the_sky_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_chosen_of_the_sky_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_lakepike_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_lakepike_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_lakepike_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_lakepike_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_lakepike_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_lakepike_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_lakepike_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_lakepike_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_hidden_hand_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_hidden_hand_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_hidden_hand_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_hidden_hand_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_hidden_hand_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_hidden_hand_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_hidden_hand_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_hidden_hand_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_embers_of_flame_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_embers_of_flame_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_embers_of_flame_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_embers_of_flame_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_embers_of_flame_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_embers_of_flame_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_embers_of_flame_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_embers_of_flame_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_jawwal_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_jawwal_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_jawwal_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_jawwal_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_jawwal_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_jawwal_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_jawwal_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_jawwal_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_karakhuzaits_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_karakhuzaits_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_karakhuzaits_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_karakhuzaits_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_karakhuzaits_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_karakhuzaits_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_karakhuzaits_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_karakhuzaits_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_forest_people_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_forest_people_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_forest_people_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_forest_people_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_forest_people_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_forest_people_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_forest_people_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_forest_people_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_eleftheroi_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_eleftheroi_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_eleftheroi_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_eleftheroi_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_eleftheroi_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_eleftheroi_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_eleftheroi_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_eleftheroi_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_e3_character_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_e3_character_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_e3_character_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_e3_character_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_e3_character_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_e3_character_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_e3_character_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_e3_character_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_e3_character_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_e3_character_5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_e3_character_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_e3_character_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_wanderer_equipment_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_wanderer_equipment_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_wanderer_equipment_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_wanderer_equipment_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_wanderer_equipment_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_wanderer_equipment_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_wanderer_equipment_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_wanderer_equipment_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_wanderer_equipment_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_wanderer_equipment_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_poor_wanderer_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_poor_wanderer_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_artisan_equipment_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_artisan_equipment_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_artisan_equipment_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_artisan_equipment_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_artisan_equipment_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_artisan_equipment_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_artisan_equipment_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_artisan_equipment_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_artisan_equipment_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_artisan_equipment_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_artisan_equipment_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_artisan_equipment_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_gang_leader_equipment_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_gang_leader_equipment_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_gang_leader_equipment_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_gang_leader_equipment_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_gang_leader_equipment_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_gang_leader_equipment_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_gang_leader_equipment_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_gang_leader_equipment_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_gang_leader_equipment_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_gang_leader_equipment_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_gang_leader_equipment_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_gang_leader_equipment_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_preacher_equipment_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_preacher_equipment_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_preacher_equipment_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_preacher_equipment_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_preacher_equipment_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_preacher_equipment_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_preacher_equipment_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_preacher_equipment_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_preacher_equipment_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_preacher_equipment_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_preacher_equipment_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_preacher_equipment_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_merchant_equipment_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_merchant_equipment_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_merchant_equipment_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_merchant_equipment_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_merchant_equipment_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_merchant_equipment_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_merchant_equipment_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_merchant_equipment_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_merchant_equipment_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_merchant_equipment_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_merchant_equipment_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_merchant_equipment_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_gentry_equipment_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_gentry_equipment_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.npc_gentry_equipment_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_npc_gentry_equipment_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.betting_fraud_thug_male']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_betting_fraud_thug_male</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.betting_fraud_thug_female']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_betting_fraud_thug_female</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.cutscene_midwife']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_cutscene_midwife</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.cutscene_monk']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_cutscene_monk</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.sp_hermit']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_sp_hermit</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.nervous_caravanmaster_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_nervous_caravanmaster_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.nervous_caravanmaster_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_nervous_caravanmaster_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.nervous_caravanmaster_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_nervous_caravanmaster_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stealth_character']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stealth_character</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.disguise_default_character']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_disguise_default_character</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.disguise_contractor_character']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_disguise_contractor_character</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.disguise_officer_character']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_disguise_officer_character</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.disguise_shadow_target']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_disguise_shadow_target</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tutorial_npc_tacitus']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tutorial_npc_tacitus</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tutorial_npc_radagos']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tutorial_npc_radagos</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.storymode_quest_refugee_male']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_storymode_quest_refugee_male</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.storymode_quest_refugee_female']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_storymode_quest_refugee_female</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.storymode_imperial_mentor_istiana']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_storymode_imperial_mentor_istiana</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.storymode_imperial_mentor_arzagos']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_storymode_imperial_mentor_arzagos</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.radagos_henchman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_radagos_henchman</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.conspiracy_caravan_master_antiempire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_conspiracy_caravan_master_antiempire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.conspiracy_caravan_master_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_conspiracy_caravan_master_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.conspiracy_commander_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_conspiracy_commander_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.conspiracy_commander_antiempire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_conspiracy_commander_antiempire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tutorial_npc_captive_headman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tutorial_npc_captive_headman</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tutorial_npc_questgiver_villager']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tutorial_npc_questgiver_villager</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.commander_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_commander_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.empire' or .='Culture.vakken' or .='Culture.neutral_culture']">
    <xsl:attribute name="{name()}">Culture.republic</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.aserai' or .='Culture.khuzait' or .='Culture.darshi']">
    <xsl:attribute name="{name()}">Culture.hutt</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.sturgia' or .='Culture.vlandia' or .='Culture.nord']">
    <xsl:attribute name="{name()}">Culture.new_mandalorians</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.battania']">
    <xsl:attribute name="{name()}">Culture.neutral_systems</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.sea_raiders']">
    <xsl:attribute name="{name()}">Culture.forest_bandits</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.mountain_bandits' or .='Culture.forest_bandits']">
    <xsl:attribute name="{name()}">Culture.sea_raiders</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.desert_bandits']">
    <xsl:attribute name="{name()}">Culture.desert_bandits</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.steppe_bandits']">
    <xsl:attribute name="{name()}">Culture.mountain_bandits</xsl:attribute>
  </xsl:template>
  <xsl:template match="Culture[@id='empire']">
    <Culture id="empire" name="Galactic Republic" is_main_culture="false" color="FF244E94" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_arc_recruit" basic_troop="NPCCharacter.republic_clone_recruit" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9030.9030.4345.4345.764.764.1.0.0.9101.9005.9005.512.512.764.764.1.0.0" text="The Galactic Republic unites thousands of worlds through its Senate, institutions, and planetary defense forces. Your origin opens doors in diplomacy, service, and trade." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_republic" guard="NPCCharacter.sc_guard_republic" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="871.692" start_point_position_y="1158.672">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='aserai']">
    <Culture id="aserai" name="Hutt Cartel" is_main_culture="false" color="FFE6A52A" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9004.9004.4345.4345.764.764.1.0.0.9104.9005.9005.512.512.764.764.1.0.0" text="Hutt-controlled space is defined by powerful kajidics, trade routes, mercenary dealings, and the reach of the underworld." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_hutt" guard="NPCCharacter.sc_guard_hutt" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1555.033" start_point_position_y="927.332">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='sturgia']">
    <Culture id="sturgia" name="Mandalorian" is_main_culture="false" color="FF854DB8" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9003.9003.4345.4345.764.764.1.0.0.9103.9005.9005.512.512.764.764.1.0.0" text="The Mandalorian people are shaped by clans, hard-won traditions, and the competing visions of pacifism and the warrior creed." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_mandalorian" guard="NPCCharacter.sc_guard_mandalorian" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1223.613" start_point_position_y="1392.002">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='vlandia']">
    <Culture id="vlandia" name="Mandalorian" is_main_culture="false" color="FF854DB8" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9003.9003.4345.4345.764.764.1.0.0.9103.9005.9005.512.512.764.764.1.0.0" text="The Mandalorian people are shaped by clans, hard-won traditions, and the competing visions of pacifism and the warrior creed." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_mandalorian" guard="NPCCharacter.sc_guard_mandalorian" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1223.613" start_point_position_y="1392.002">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='battania']">
    <Culture id="battania" name="Neutral Systems" is_main_culture="false" color="FF854DB8" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9003.9003.4345.4345.764.764.1.0.0.9103.9005.9005.512.512.764.764.1.0.0" text="Disavowing the warrior culture of the Mandalorians, the New Mandalorians choose diplomacy over blasters and Beskar'gam. This new way of thinking has been spearheaded by Duchess Satine Kryze who seeks to replace the lust for battle that Mandalorians are notorious for and instead opt for a more diplomatic approach with other governments. This new ideology has spread to much of the culture, leading to new pursuits such as the arts and higher education, creating a society of scholars rather than soldiers." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_local_prison_guard_empire" guard="NPCCharacter.republic_clone_riot_police_sergeant" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="657.95" start_point_position_y="279.08">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='khuzait']">
    <Culture id="khuzait" name="Hutt Cartel" is_main_culture="false" color="FFE6A52A" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9004.9004.4345.4345.764.764.1.0.0.9104.9005.9005.512.512.764.764.1.0.0" text="Hutt-controlled space is defined by powerful kajidics, trade routes, mercenary dealings, and the reach of the underworld." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_hutt" guard="NPCCharacter.sc_guard_hutt" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1555.033" start_point_position_y="927.332">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='nord']">
    <Culture id="nord" name="Mandalorian" is_main_culture="false" color="FF854DB8" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9003.9003.4345.4345.764.764.1.0.0.9103.9005.9005.512.512.764.764.1.0.0" text="The Mandalorian people are shaped by clans, hard-won traditions, and the competing visions of pacifism and the warrior creed." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_mandalorian" guard="NPCCharacter.sc_guard_mandalorian" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1223.613" start_point_position_y="1392.002">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='vakken']">
    <Culture id="vakken" name="Galactic Republic" is_main_culture="false" color="FF244E94" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_arc_recruit" basic_troop="NPCCharacter.republic_clone_recruit" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9030.9030.4345.4345.764.764.1.0.0.9101.9005.9005.512.512.764.764.1.0.0" text="The Galactic Republic unites thousands of worlds through its Senate, institutions, and planetary defense forces. Your origin opens doors in diplomacy, service, and trade." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_republic" guard="NPCCharacter.sc_guard_republic" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="871.692" start_point_position_y="1158.672">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='darshi']">
    <Culture id="darshi" name="Hutt Cartel" is_main_culture="false" color="FFE6A52A" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9004.9004.4345.4345.764.764.1.0.0.9104.9005.9005.512.512.764.764.1.0.0" text="Hutt-controlled space is defined by powerful kajidics, trade routes, mercenary dealings, and the reach of the underworld." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_hutt" guard="NPCCharacter.sc_guard_hutt" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1555.033" start_point_position_y="927.332">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='sea_raiders']">
    <Culture id="sea_raiders" name="Quarren Raiders" bandit_chief="NPCCharacter.quarren_raiders_chief" bandit_raider="NPCCharacter.quarren_raiders_raider" bandit_bandit="NPCCharacter.quarren_raiders_bandit" bandit_boss="NPCCharacter.quarren_raiders_boss" elite_basic_troop="NPCCharacter.quarren_raiders_raider" basic_troop="NPCCharacter.quarren_raiders_bandit" is_bandit="true" can_have_settlement="true" encounter_background_mesh="encounter_mountain_bandit" bandit_boss_party_template="PartyTemplate.quarren_raiders_boss_party_template" is_main_culture="false">
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <male_names>
        <name name="{{=VP9hqkxO}}Aedid" />
        <name name="{{=5oRDaemv}}Aeric" />
        <name name="{{=LpLL0m3O}}Arlech" />
        <name name="{{=Z7GxyIaC}}Borun" />
        <name name="{{=MpZCQ0z1}}Breadan" />
        <name name="{{=RfxXnZ8Z}}Cadugan" />
        <name name="{{=StJ9aR91}}Cadfin" />
        <name name="{{=IkTCwsB8}}Col" />
        <name name="{{=0CQgia2a}}Culharn" />
        <name name="{{=T9bXZA0W}}Cynac" />
        <name name="{{=vDGYMAmm}}Dermot" />
        <name name="{{=9vBp5E0Q}}Derngil" />
        <name name="{{=FNHFzVCU}}Edwain" />
        <name name="{{=TLZKQSb1}}Egan" />
        <name name="{{=cL1lO5iP}}Ergeon" />
        <name name="{{=fydMDGtL}}Fercread" />
        <name name="{{=6bBj5HgU}}Garain" />
        <name name="{{=68JEMvYl}}Griff" />
        <name name="{{=lMrP68Ba}}Grynad" />
        <name name="{{=rTGmgm4b}}Ioren" />
        <name name="{{=074bIPbm}}Llum" />
        <name name="{{=bDMmX9YI}}Luichan" />
        <name name="{{=K4UdL65N}}Lyd" />
        <name name="{{=MNFMqV3n}}Lyfris" />
        <name name="{{=d8D98oFG}}Melidir" />
        <name name="{{=SFybYZNK}}Mengus" />
        <name name="{{=tCTzsaIu}}Muinser" />
        <name name="{{=6AwXDgIK}}Mych" />
        <name name="{{=qhanbPZ9}}Nal" />
        <name name="{{=bbJLOMhl}}Pelisor" />
        <name name="{{=tHtt3HCn}}Pryndor" />
        <name name="{{=rgskh3ve}}Rhagyd" />
        <name name="{{=iTRV8m4Y}}Rhylan" />
        <name name="{{=fG19XSVm}}Rugan" />
        <name name="{{=Xnngcfg9}}Sein" />
        <name name="{{=e52LPp57}}Udris" />
        <name name="{{=TxKnmzwT}}Urien" />
        <name name="{{=uAS832LM}}Ydwin" />
      </male_names>
      <female_names>
        <name name="{{=6pAsFGvw}}Abeil" />
        <name name="{{=WuMGWUJ7}}Addien" />
        <name name="{{=4Vd1TXpN}}Anwyn" />
        <name name="{{=86L9ayRV}}Athlian" />
        <name name="{{=ZgGnqkki}}Beniseth" />
        <name name="{{=Wuiog2eu}}Brigis" />
        <name name="{{=9WMeUGTy}}Caelis" />
        <name name="{{=AYdwWae6}}Ceatra" />
        <name name="{{=xqC8yfah}}Cidre" />
        <name name="{{=gqJUdECJ}}Daellian" />
        <name name="{{=Gwfb6O5O}}Eira" />
        <name name="{{=jwcpnm8K}}Eidenor" />
        <name name="{{=7uj8QoPA}}Fetheir" />
        <name name="{{=w1a9E7a9}}Fiasyn" />
        <name name="{{=2s7Tb4NC}}Fionara" />
        <name name="{{=TWykLiFB}}Gweth" />
        <name name="{{=VWSA8EVV}}Gwennein" />
        <name name="{{=p4BMhcsQ}}Iara" />
        <name name="{{=tTmqewol}}Ifrain" />
        <name name="{{=6LRFHHqT}}Imulir" />
        <name name="{{=Ma855h44}}Iona" />
        <name name="{{=pVGKlS3W}}Istiona" />
        <name name="{{=ODSf45wh}}Leadh" />
        <name name="{{=RZ5bYYmX}}Lisaradh" />
        <name name="{{=WNu6dKHe}}Lliari" />
        <name name="{{=jMPWSzAi}}Loen" />
        <name name="{{=rtljufhM}}Mariwyn" />
        <name name="{{=eCCuztOS}}Moera" />
        <name name="{{=iNFahwv3}}Nia" />
        <name name="{{=gU5cMdTT}}Norena" />
        <name name="{{=YEqDIbir}}Oana" />
        <name name="{{=jCrbe08Y}}Olawyn" />
        <name name="{{=h6dabKXz}}Reissen" />
        <name name="{{=aYr6ovxb}}Rhagin" />
        <name name="{{=ncEWiljT}}Rhia" />
        <name name="{{=SVruYnYb}}Selag" />
        <name name="{{=Y49TwXg4}}Sionna" />
        <name name="{{=Fe90zVYF}}Soeras" />
        <name name="{{=W4VYqLYc}}Veraghid" />
        <name name="{{=UtfVuNN0}}Vivein" />
        <name name="{{=vb2rv3OK}}Una" />
        <name name="{{=PlGiSfwr}}Ylen" />
      </female_names>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='mountain_bandits']">
    <Culture id="mountain_bandits" name="Weequay Pirates" bandit_chief="NPCCharacter.weequay_pirates_chief" bandit_raider="NPCCharacter.weequay_pirates_raider" bandit_bandit="NPCCharacter.weequay_pirates_bandit" bandit_boss="NPCCharacter.weequay_pirates_boss" elite_basic_troop="NPCCharacter.weequay_pirates_raider" basic_troop="NPCCharacter.weequay_pirates_bandit" is_bandit="true" can_have_settlement="true" encounter_background_mesh="encounter_mountain_bandit" bandit_boss_party_template="PartyTemplate.weequay_pirates_boss_party_template" is_main_culture="false">
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <male_names>
        <name name="{{=VP9hqkxO}}Aedid" />
        <name name="{{=5oRDaemv}}Aeric" />
        <name name="{{=LpLL0m3O}}Arlech" />
        <name name="{{=Z7GxyIaC}}Borun" />
        <name name="{{=MpZCQ0z1}}Breadan" />
        <name name="{{=RfxXnZ8Z}}Cadugan" />
        <name name="{{=StJ9aR91}}Cadfin" />
        <name name="{{=IkTCwsB8}}Col" />
        <name name="{{=0CQgia2a}}Culharn" />
        <name name="{{=T9bXZA0W}}Cynac" />
        <name name="{{=vDGYMAmm}}Dermot" />
        <name name="{{=9vBp5E0Q}}Derngil" />
        <name name="{{=FNHFzVCU}}Edwain" />
        <name name="{{=TLZKQSb1}}Egan" />
        <name name="{{=cL1lO5iP}}Ergeon" />
        <name name="{{=fydMDGtL}}Fercread" />
        <name name="{{=6bBj5HgU}}Garain" />
        <name name="{{=68JEMvYl}}Griff" />
        <name name="{{=lMrP68Ba}}Grynad" />
        <name name="{{=rTGmgm4b}}Ioren" />
        <name name="{{=074bIPbm}}Llum" />
        <name name="{{=bDMmX9YI}}Luichan" />
        <name name="{{=K4UdL65N}}Lyd" />
        <name name="{{=MNFMqV3n}}Lyfris" />
        <name name="{{=d8D98oFG}}Melidir" />
        <name name="{{=SFybYZNK}}Mengus" />
        <name name="{{=tCTzsaIu}}Muinser" />
        <name name="{{=6AwXDgIK}}Mych" />
        <name name="{{=qhanbPZ9}}Nal" />
        <name name="{{=bbJLOMhl}}Pelisor" />
        <name name="{{=tHtt3HCn}}Pryndor" />
        <name name="{{=rgskh3ve}}Rhagyd" />
        <name name="{{=iTRV8m4Y}}Rhylan" />
        <name name="{{=fG19XSVm}}Rugan" />
        <name name="{{=Xnngcfg9}}Sein" />
        <name name="{{=e52LPp57}}Udris" />
        <name name="{{=TxKnmzwT}}Urien" />
        <name name="{{=uAS832LM}}Ydwin" />
      </male_names>
      <female_names>
        <name name="{{=6pAsFGvw}}Abeil" />
        <name name="{{=WuMGWUJ7}}Addien" />
        <name name="{{=4Vd1TXpN}}Anwyn" />
        <name name="{{=86L9ayRV}}Athlian" />
        <name name="{{=ZgGnqkki}}Beniseth" />
        <name name="{{=Wuiog2eu}}Brigis" />
        <name name="{{=9WMeUGTy}}Caelis" />
        <name name="{{=AYdwWae6}}Ceatra" />
        <name name="{{=xqC8yfah}}Cidre" />
        <name name="{{=gqJUdECJ}}Daellian" />
        <name name="{{=Gwfb6O5O}}Eira" />
        <name name="{{=jwcpnm8K}}Eidenor" />
        <name name="{{=7uj8QoPA}}Fetheir" />
        <name name="{{=w1a9E7a9}}Fiasyn" />
        <name name="{{=2s7Tb4NC}}Fionara" />
        <name name="{{=TWykLiFB}}Gweth" />
        <name name="{{=VWSA8EVV}}Gwennein" />
        <name name="{{=p4BMhcsQ}}Iara" />
        <name name="{{=tTmqewol}}Ifrain" />
        <name name="{{=6LRFHHqT}}Imulir" />
        <name name="{{=Ma855h44}}Iona" />
        <name name="{{=pVGKlS3W}}Istiona" />
        <name name="{{=ODSf45wh}}Leadh" />
        <name name="{{=RZ5bYYmX}}Lisaradh" />
        <name name="{{=WNu6dKHe}}Lliari" />
        <name name="{{=jMPWSzAi}}Loen" />
        <name name="{{=rtljufhM}}Mariwyn" />
        <name name="{{=eCCuztOS}}Moera" />
        <name name="{{=iNFahwv3}}Nia" />
        <name name="{{=gU5cMdTT}}Norena" />
        <name name="{{=YEqDIbir}}Oana" />
        <name name="{{=jCrbe08Y}}Olawyn" />
        <name name="{{=h6dabKXz}}Reissen" />
        <name name="{{=aYr6ovxb}}Rhagin" />
        <name name="{{=ncEWiljT}}Rhia" />
        <name name="{{=SVruYnYb}}Selag" />
        <name name="{{=Y49TwXg4}}Sionna" />
        <name name="{{=Fe90zVYF}}Soeras" />
        <name name="{{=W4VYqLYc}}Veraghid" />
        <name name="{{=UtfVuNN0}}Vivein" />
        <name name="{{=vb2rv3OK}}Una" />
        <name name="{{=PlGiSfwr}}Ylen" />
      </female_names>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='forest_bandits']">
    <Culture id="forest_bandits" name="Weequay Pirates" bandit_chief="NPCCharacter.weequay_pirates_chief" bandit_raider="NPCCharacter.weequay_pirates_raider" bandit_bandit="NPCCharacter.weequay_pirates_bandit" bandit_boss="NPCCharacter.weequay_pirates_boss" elite_basic_troop="NPCCharacter.weequay_pirates_raider" basic_troop="NPCCharacter.weequay_pirates_bandit" is_bandit="true" can_have_settlement="true" encounter_background_mesh="encounter_mountain_bandit" bandit_boss_party_template="PartyTemplate.weequay_pirates_boss_party_template" is_main_culture="false">
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <male_names>
        <name name="{{=VP9hqkxO}}Aedid" />
        <name name="{{=5oRDaemv}}Aeric" />
        <name name="{{=LpLL0m3O}}Arlech" />
        <name name="{{=Z7GxyIaC}}Borun" />
        <name name="{{=MpZCQ0z1}}Breadan" />
        <name name="{{=RfxXnZ8Z}}Cadugan" />
        <name name="{{=StJ9aR91}}Cadfin" />
        <name name="{{=IkTCwsB8}}Col" />
        <name name="{{=0CQgia2a}}Culharn" />
        <name name="{{=T9bXZA0W}}Cynac" />
        <name name="{{=vDGYMAmm}}Dermot" />
        <name name="{{=9vBp5E0Q}}Derngil" />
        <name name="{{=FNHFzVCU}}Edwain" />
        <name name="{{=TLZKQSb1}}Egan" />
        <name name="{{=cL1lO5iP}}Ergeon" />
        <name name="{{=fydMDGtL}}Fercread" />
        <name name="{{=6bBj5HgU}}Garain" />
        <name name="{{=68JEMvYl}}Griff" />
        <name name="{{=lMrP68Ba}}Grynad" />
        <name name="{{=rTGmgm4b}}Ioren" />
        <name name="{{=074bIPbm}}Llum" />
        <name name="{{=bDMmX9YI}}Luichan" />
        <name name="{{=K4UdL65N}}Lyd" />
        <name name="{{=MNFMqV3n}}Lyfris" />
        <name name="{{=d8D98oFG}}Melidir" />
        <name name="{{=SFybYZNK}}Mengus" />
        <name name="{{=tCTzsaIu}}Muinser" />
        <name name="{{=6AwXDgIK}}Mych" />
        <name name="{{=qhanbPZ9}}Nal" />
        <name name="{{=bbJLOMhl}}Pelisor" />
        <name name="{{=tHtt3HCn}}Pryndor" />
        <name name="{{=rgskh3ve}}Rhagyd" />
        <name name="{{=iTRV8m4Y}}Rhylan" />
        <name name="{{=fG19XSVm}}Rugan" />
        <name name="{{=Xnngcfg9}}Sein" />
        <name name="{{=e52LPp57}}Udris" />
        <name name="{{=TxKnmzwT}}Urien" />
        <name name="{{=uAS832LM}}Ydwin" />
      </male_names>
      <female_names>
        <name name="{{=6pAsFGvw}}Abeil" />
        <name name="{{=WuMGWUJ7}}Addien" />
        <name name="{{=4Vd1TXpN}}Anwyn" />
        <name name="{{=86L9ayRV}}Athlian" />
        <name name="{{=ZgGnqkki}}Beniseth" />
        <name name="{{=Wuiog2eu}}Brigis" />
        <name name="{{=9WMeUGTy}}Caelis" />
        <name name="{{=AYdwWae6}}Ceatra" />
        <name name="{{=xqC8yfah}}Cidre" />
        <name name="{{=gqJUdECJ}}Daellian" />
        <name name="{{=Gwfb6O5O}}Eira" />
        <name name="{{=jwcpnm8K}}Eidenor" />
        <name name="{{=7uj8QoPA}}Fetheir" />
        <name name="{{=w1a9E7a9}}Fiasyn" />
        <name name="{{=2s7Tb4NC}}Fionara" />
        <name name="{{=TWykLiFB}}Gweth" />
        <name name="{{=VWSA8EVV}}Gwennein" />
        <name name="{{=p4BMhcsQ}}Iara" />
        <name name="{{=tTmqewol}}Ifrain" />
        <name name="{{=6LRFHHqT}}Imulir" />
        <name name="{{=Ma855h44}}Iona" />
        <name name="{{=pVGKlS3W}}Istiona" />
        <name name="{{=ODSf45wh}}Leadh" />
        <name name="{{=RZ5bYYmX}}Lisaradh" />
        <name name="{{=WNu6dKHe}}Lliari" />
        <name name="{{=jMPWSzAi}}Loen" />
        <name name="{{=rtljufhM}}Mariwyn" />
        <name name="{{=eCCuztOS}}Moera" />
        <name name="{{=iNFahwv3}}Nia" />
        <name name="{{=gU5cMdTT}}Norena" />
        <name name="{{=YEqDIbir}}Oana" />
        <name name="{{=jCrbe08Y}}Olawyn" />
        <name name="{{=h6dabKXz}}Reissen" />
        <name name="{{=aYr6ovxb}}Rhagin" />
        <name name="{{=ncEWiljT}}Rhia" />
        <name name="{{=SVruYnYb}}Selag" />
        <name name="{{=Y49TwXg4}}Sionna" />
        <name name="{{=Fe90zVYF}}Soeras" />
        <name name="{{=W4VYqLYc}}Veraghid" />
        <name name="{{=UtfVuNN0}}Vivein" />
        <name name="{{=vb2rv3OK}}Una" />
        <name name="{{=PlGiSfwr}}Ylen" />
      </female_names>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='desert_bandits']">
    <Culture id="desert_bandits" name="Zygerrian Slavers" bandit_chief="NPCCharacter.zygerrian_slavers_chief" bandit_raider="NPCCharacter.zygerrian_slavers_raider" bandit_bandit="NPCCharacter.zygerrian_slavers_bandit" bandit_boss="NPCCharacter.zygerrian_slavers_boss" elite_basic_troop="NPCCharacter.zygerrian_slavers_raider" basic_troop="NPCCharacter.zygerrian_slavers_bandit" is_bandit="true" can_have_settlement="true" encounter_background_mesh="encounter_mountain_bandit" bandit_boss_party_template="PartyTemplate.zygerrian_slavers_boss_party_template" is_main_culture="false">
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <male_names>
        <name name="{{=VP9hqkxO}}Aedid" />
        <name name="{{=5oRDaemv}}Aeric" />
        <name name="{{=LpLL0m3O}}Arlech" />
        <name name="{{=Z7GxyIaC}}Borun" />
        <name name="{{=MpZCQ0z1}}Breadan" />
        <name name="{{=RfxXnZ8Z}}Cadugan" />
        <name name="{{=StJ9aR91}}Cadfin" />
        <name name="{{=IkTCwsB8}}Col" />
        <name name="{{=0CQgia2a}}Culharn" />
        <name name="{{=T9bXZA0W}}Cynac" />
        <name name="{{=vDGYMAmm}}Dermot" />
        <name name="{{=9vBp5E0Q}}Derngil" />
        <name name="{{=FNHFzVCU}}Edwain" />
        <name name="{{=TLZKQSb1}}Egan" />
        <name name="{{=cL1lO5iP}}Ergeon" />
        <name name="{{=fydMDGtL}}Fercread" />
        <name name="{{=6bBj5HgU}}Garain" />
        <name name="{{=68JEMvYl}}Griff" />
        <name name="{{=lMrP68Ba}}Grynad" />
        <name name="{{=rTGmgm4b}}Ioren" />
        <name name="{{=074bIPbm}}Llum" />
        <name name="{{=bDMmX9YI}}Luichan" />
        <name name="{{=K4UdL65N}}Lyd" />
        <name name="{{=MNFMqV3n}}Lyfris" />
        <name name="{{=d8D98oFG}}Melidir" />
        <name name="{{=SFybYZNK}}Mengus" />
        <name name="{{=tCTzsaIu}}Muinser" />
        <name name="{{=6AwXDgIK}}Mych" />
        <name name="{{=qhanbPZ9}}Nal" />
        <name name="{{=bbJLOMhl}}Pelisor" />
        <name name="{{=tHtt3HCn}}Pryndor" />
        <name name="{{=rgskh3ve}}Rhagyd" />
        <name name="{{=iTRV8m4Y}}Rhylan" />
        <name name="{{=fG19XSVm}}Rugan" />
        <name name="{{=Xnngcfg9}}Sein" />
        <name name="{{=e52LPp57}}Udris" />
        <name name="{{=TxKnmzwT}}Urien" />
        <name name="{{=uAS832LM}}Ydwin" />
      </male_names>
      <female_names>
        <name name="{{=6pAsFGvw}}Abeil" />
        <name name="{{=WuMGWUJ7}}Addien" />
        <name name="{{=4Vd1TXpN}}Anwyn" />
        <name name="{{=86L9ayRV}}Athlian" />
        <name name="{{=ZgGnqkki}}Beniseth" />
        <name name="{{=Wuiog2eu}}Brigis" />
        <name name="{{=9WMeUGTy}}Caelis" />
        <name name="{{=AYdwWae6}}Ceatra" />
        <name name="{{=xqC8yfah}}Cidre" />
        <name name="{{=gqJUdECJ}}Daellian" />
        <name name="{{=Gwfb6O5O}}Eira" />
        <name name="{{=jwcpnm8K}}Eidenor" />
        <name name="{{=7uj8QoPA}}Fetheir" />
        <name name="{{=w1a9E7a9}}Fiasyn" />
        <name name="{{=2s7Tb4NC}}Fionara" />
        <name name="{{=TWykLiFB}}Gweth" />
        <name name="{{=VWSA8EVV}}Gwennein" />
        <name name="{{=p4BMhcsQ}}Iara" />
        <name name="{{=tTmqewol}}Ifrain" />
        <name name="{{=6LRFHHqT}}Imulir" />
        <name name="{{=Ma855h44}}Iona" />
        <name name="{{=pVGKlS3W}}Istiona" />
        <name name="{{=ODSf45wh}}Leadh" />
        <name name="{{=RZ5bYYmX}}Lisaradh" />
        <name name="{{=WNu6dKHe}}Lliari" />
        <name name="{{=jMPWSzAi}}Loen" />
        <name name="{{=rtljufhM}}Mariwyn" />
        <name name="{{=eCCuztOS}}Moera" />
        <name name="{{=iNFahwv3}}Nia" />
        <name name="{{=gU5cMdTT}}Norena" />
        <name name="{{=YEqDIbir}}Oana" />
        <name name="{{=jCrbe08Y}}Olawyn" />
        <name name="{{=h6dabKXz}}Reissen" />
        <name name="{{=aYr6ovxb}}Rhagin" />
        <name name="{{=ncEWiljT}}Rhia" />
        <name name="{{=SVruYnYb}}Selag" />
        <name name="{{=Y49TwXg4}}Sionna" />
        <name name="{{=Fe90zVYF}}Soeras" />
        <name name="{{=W4VYqLYc}}Veraghid" />
        <name name="{{=UtfVuNN0}}Vivein" />
        <name name="{{=vb2rv3OK}}Una" />
        <name name="{{=PlGiSfwr}}Ylen" />
      </female_names>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='steppe_bandits']">
    <Culture id="steppe_bandits" name="Trandoshan Slavers" bandit_chief="NPCCharacter.trandoshan_slavers_chief" bandit_raider="NPCCharacter.trandoshan_slavers_raider" bandit_bandit="NPCCharacter.trandoshan_slavers_bandit" bandit_boss="NPCCharacter.trandoshan_slavers_boss" elite_basic_troop="NPCCharacter.trandoshan_slavers_raider" basic_troop="NPCCharacter.trandoshan_slavers_bandit" is_bandit="true" can_have_settlement="true" encounter_background_mesh="encounter_mountain_bandit" bandit_boss_party_template="PartyTemplate.trandoshan_slavers_boss_party_template" is_main_culture="false">
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <male_names>
        <name name="{{=VP9hqkxO}}Aedid" />
        <name name="{{=5oRDaemv}}Aeric" />
        <name name="{{=LpLL0m3O}}Arlech" />
        <name name="{{=Z7GxyIaC}}Borun" />
        <name name="{{=MpZCQ0z1}}Breadan" />
        <name name="{{=RfxXnZ8Z}}Cadugan" />
        <name name="{{=StJ9aR91}}Cadfin" />
        <name name="{{=IkTCwsB8}}Col" />
        <name name="{{=0CQgia2a}}Culharn" />
        <name name="{{=T9bXZA0W}}Cynac" />
        <name name="{{=vDGYMAmm}}Dermot" />
        <name name="{{=9vBp5E0Q}}Derngil" />
        <name name="{{=FNHFzVCU}}Edwain" />
        <name name="{{=TLZKQSb1}}Egan" />
        <name name="{{=cL1lO5iP}}Ergeon" />
        <name name="{{=fydMDGtL}}Fercread" />
        <name name="{{=6bBj5HgU}}Garain" />
        <name name="{{=68JEMvYl}}Griff" />
        <name name="{{=lMrP68Ba}}Grynad" />
        <name name="{{=rTGmgm4b}}Ioren" />
        <name name="{{=074bIPbm}}Llum" />
        <name name="{{=bDMmX9YI}}Luichan" />
        <name name="{{=K4UdL65N}}Lyd" />
        <name name="{{=MNFMqV3n}}Lyfris" />
        <name name="{{=d8D98oFG}}Melidir" />
        <name name="{{=SFybYZNK}}Mengus" />
        <name name="{{=tCTzsaIu}}Muinser" />
        <name name="{{=6AwXDgIK}}Mych" />
        <name name="{{=qhanbPZ9}}Nal" />
        <name name="{{=bbJLOMhl}}Pelisor" />
        <name name="{{=tHtt3HCn}}Pryndor" />
        <name name="{{=rgskh3ve}}Rhagyd" />
        <name name="{{=iTRV8m4Y}}Rhylan" />
        <name name="{{=fG19XSVm}}Rugan" />
        <name name="{{=Xnngcfg9}}Sein" />
        <name name="{{=e52LPp57}}Udris" />
        <name name="{{=TxKnmzwT}}Urien" />
        <name name="{{=uAS832LM}}Ydwin" />
      </male_names>
      <female_names>
        <name name="{{=6pAsFGvw}}Abeil" />
        <name name="{{=WuMGWUJ7}}Addien" />
        <name name="{{=4Vd1TXpN}}Anwyn" />
        <name name="{{=86L9ayRV}}Athlian" />
        <name name="{{=ZgGnqkki}}Beniseth" />
        <name name="{{=Wuiog2eu}}Brigis" />
        <name name="{{=9WMeUGTy}}Caelis" />
        <name name="{{=AYdwWae6}}Ceatra" />
        <name name="{{=xqC8yfah}}Cidre" />
        <name name="{{=gqJUdECJ}}Daellian" />
        <name name="{{=Gwfb6O5O}}Eira" />
        <name name="{{=jwcpnm8K}}Eidenor" />
        <name name="{{=7uj8QoPA}}Fetheir" />
        <name name="{{=w1a9E7a9}}Fiasyn" />
        <name name="{{=2s7Tb4NC}}Fionara" />
        <name name="{{=TWykLiFB}}Gweth" />
        <name name="{{=VWSA8EVV}}Gwennein" />
        <name name="{{=p4BMhcsQ}}Iara" />
        <name name="{{=tTmqewol}}Ifrain" />
        <name name="{{=6LRFHHqT}}Imulir" />
        <name name="{{=Ma855h44}}Iona" />
        <name name="{{=pVGKlS3W}}Istiona" />
        <name name="{{=ODSf45wh}}Leadh" />
        <name name="{{=RZ5bYYmX}}Lisaradh" />
        <name name="{{=WNu6dKHe}}Lliari" />
        <name name="{{=jMPWSzAi}}Loen" />
        <name name="{{=rtljufhM}}Mariwyn" />
        <name name="{{=eCCuztOS}}Moera" />
        <name name="{{=iNFahwv3}}Nia" />
        <name name="{{=gU5cMdTT}}Norena" />
        <name name="{{=YEqDIbir}}Oana" />
        <name name="{{=jCrbe08Y}}Olawyn" />
        <name name="{{=h6dabKXz}}Reissen" />
        <name name="{{=aYr6ovxb}}Rhagin" />
        <name name="{{=ncEWiljT}}Rhia" />
        <name name="{{=SVruYnYb}}Selag" />
        <name name="{{=Y49TwXg4}}Sionna" />
        <name name="{{=Fe90zVYF}}Soeras" />
        <name name="{{=W4VYqLYc}}Veraghid" />
        <name name="{{=UtfVuNN0}}Vivein" />
        <name name="{{=vb2rv3OK}}Una" />
        <name name="{{=PlGiSfwr}}Ylen" />
      </female_names>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='neutral_culture']">
    <Culture id="neutral_culture" name="Galactic Republic" is_main_culture="false" color="FF244E94" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_arc_recruit" basic_troop="NPCCharacter.republic_clone_recruit" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9030.9030.4345.4345.764.764.1.0.0.9101.9005.9005.512.512.764.764.1.0.0" text="The Galactic Republic unites thousands of worlds through its Senate, institutions, and planetary defense forces. Your origin opens doors in diplomacy, service, and trade." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_republic" guard="NPCCharacter.sc_guard_republic" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="871.692" start_point_position_y="1158.672">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="equipment[@slot='Head' and (@id='Item.sw_hut_thug_helmet' or @id='Item.head_wrapped')]" priority="10" />
</xsl:stylesheet>