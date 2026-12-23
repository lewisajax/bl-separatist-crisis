<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Item[@id='mp_pointed_skullcap_over_cloth_headwrap' or @id='mp_aserai_civil_c_head' or @id='mp_aserai_civil_d_hscarf' or @id='mp_aserai_civil_hscarf_b' or @id='mp_aserai_civil_hscarf_a' or @id='mp_aserai_civil_e_hscarf' or @id='mp_wrapped_desert_cap' or @id='mp_desert_helmet' or @id='mp_aserai_lord_helmet_a' or @id='mp_southern_noble_helmet' or @id='mp_southern_lord_helmet' or @id='mp_nomad_padded_hood' or @id='mp_nordic_fur_cap' or @id='mp_pointed_skullcap_over_mail' or @id='mp_nasal_cervelliere_over_padded_cap' or @id='mp_nasal_cervelliere_over_mail_coif' or @id='mp_padded_leather_cape' or @id='mp_nasal_cervelliere_over_padded_coif' or @id='mp_merchants_hat' or @id='mp_segmented_cervelliere_over_padded_cloth' or @id='mp_heavy_nasalhelm_over_imperial_leather' or @id='mp_battania_civil_hood' or @id='mp_nasalhelm_over_mail' or @id='mp_khuzait_noble_helmet_with_neckguard']|CraftedItem[@id='mp_pointed_skullcap_over_cloth_headwrap' or @id='mp_aserai_civil_c_head' or @id='mp_aserai_civil_d_hscarf' or @id='mp_aserai_civil_hscarf_b' or @id='mp_aserai_civil_hscarf_a' or @id='mp_aserai_civil_e_hscarf' or @id='mp_wrapped_desert_cap' or @id='mp_desert_helmet' or @id='mp_aserai_lord_helmet_a' or @id='mp_southern_noble_helmet' or @id='mp_southern_lord_helmet' or @id='mp_nomad_padded_hood' or @id='mp_nordic_fur_cap' or @id='mp_pointed_skullcap_over_mail' or @id='mp_nasal_cervelliere_over_padded_cap' or @id='mp_nasal_cervelliere_over_mail_coif' or @id='mp_padded_leather_cape' or @id='mp_nasal_cervelliere_over_padded_coif' or @id='mp_merchants_hat' or @id='mp_segmented_cervelliere_over_padded_cloth' or @id='mp_heavy_nasalhelm_over_imperial_leather' or @id='mp_battania_civil_hood' or @id='mp_nasalhelm_over_mail' or @id='mp_khuzait_noble_helmet_with_neckguard']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_laced_coif' or @id='mp_arming_coif' or @id='mp_imperial_leather_coif' or @id='mp_khuzait_noble_helmet_with_fur' or @id='mp_fur_hood' or @id='mp_peaked_fur_hood' or @id='mp_closed_head_scarf' or @id='mp_trailed_desert_helmet' or @id='mp_desert_mail_coif' or @id='mp_woven_turban' or @id='mp_desert_cap' or @id='mp_open_head_scarf' or @id='mp_turban' or @id='mp_desert_headdress' or @id='mp_tuareg' or @id='mp_kettle_helmet_over_mail' or @id='mp_nordic_leather_cap' or @id='mp_roughhide_cap' or @id='mp_northern_fur_cap' or @id='mp_thinhide_coif' or @id='mp_wrapped_headcloth' or @id='mp_leather_studdedhelm' or @id='mp_tied_head_wrapping' or @id='mp_tight_head_scarf']|CraftedItem[@id='mp_laced_coif' or @id='mp_arming_coif' or @id='mp_imperial_leather_coif' or @id='mp_khuzait_noble_helmet_with_fur' or @id='mp_fur_hood' or @id='mp_peaked_fur_hood' or @id='mp_closed_head_scarf' or @id='mp_trailed_desert_helmet' or @id='mp_desert_mail_coif' or @id='mp_woven_turban' or @id='mp_desert_cap' or @id='mp_open_head_scarf' or @id='mp_turban' or @id='mp_desert_headdress' or @id='mp_tuareg' or @id='mp_kettle_helmet_over_mail' or @id='mp_nordic_leather_cap' or @id='mp_roughhide_cap' or @id='mp_northern_fur_cap' or @id='mp_thinhide_coif' or @id='mp_wrapped_headcloth' or @id='mp_leather_studdedhelm' or @id='mp_tied_head_wrapping' or @id='mp_tight_head_scarf']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_pilgrim_hood' or @id='mp_leather_cap' or @id='mp_imperial_cloth_coif' or @id='mp_fur_hat' or @id='mp_eastern_cap' or @id='mp_steppe_helmet' or @id='mp_upturned_fur_cap' or @id='mp_padded_cap' or @id='mp_ironlame_feathered_spangenhelm_over_leather' or @id='mp_leatherlame_feathered_spangenhelm_over_leather' or @id='mp_ironlame_spiked_kettle_over_mail' or @id='mp_guards_kettle_over_laced_coif' or @id='mp_kettle_helmet_with_leather' or @id='mp_peaked_helmet_over_laced_coif' or @id='mp_peaked_helmet_over_padded_cloth' or @id='mp_peaked_helmet_over_mail_coif' or @id='mp_peaked_helmet_over_mail' or @id='mp_nasal_helmet_over_padded_cloth' or @id='mp_kettle_hat_over_padded_cloth' or @id='mp_segmented_skullcap_over_padded_cloth' or @id='mp_kettle_helmet_over_laced_coif' or @id='mp_decorated_nomad_cap' or @id='mp_spangenhelm_with_padded_cloth' or @id='mp_visored_helmet_over_padded_coif']|CraftedItem[@id='mp_pilgrim_hood' or @id='mp_leather_cap' or @id='mp_imperial_cloth_coif' or @id='mp_fur_hat' or @id='mp_eastern_cap' or @id='mp_steppe_helmet' or @id='mp_upturned_fur_cap' or @id='mp_padded_cap' or @id='mp_ironlame_feathered_spangenhelm_over_leather' or @id='mp_leatherlame_feathered_spangenhelm_over_leather' or @id='mp_ironlame_spiked_kettle_over_mail' or @id='mp_guards_kettle_over_laced_coif' or @id='mp_kettle_helmet_with_leather' or @id='mp_peaked_helmet_over_laced_coif' or @id='mp_peaked_helmet_over_padded_cloth' or @id='mp_peaked_helmet_over_mail_coif' or @id='mp_peaked_helmet_over_mail' or @id='mp_nasal_helmet_over_padded_cloth' or @id='mp_kettle_hat_over_padded_cloth' or @id='mp_segmented_skullcap_over_padded_cloth' or @id='mp_kettle_helmet_over_laced_coif' or @id='mp_decorated_nomad_cap' or @id='mp_spangenhelm_with_padded_cloth' or @id='mp_visored_helmet_over_padded_coif']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_plumed_nomad_helmet' or @id='mp_wolfhead' or @id='mp_roundkettle_over_laced_cloth' or @id='mp_roundkettle_over_imperial_leather' or @id='mp_sturgia_heavy_cavalry_helmet' or @id='mp_imperial_nasal_helm' or @id='mp_tall_helmet' or @id='mp_nomad_helmet' or @id='mp_plumed_fur_lined_helmet' or @id='mp_northern_warlord_helmet' or @id='mp_open_desert_helmet' or @id='mp_loose_wrapped_desert_helmet' or @id='mp_closed_desert_helmet' or @id='mp_battania_fur_helmet' or @id='mp_leather_studdedhelm_over_thinhide' or @id='mp_leather_studdedhelm_over_headcloth' or @id='mp_leather_studdedhelm_over_roughscale' or @id='mp_ridged_northernhelm' or @id='mp_vlandia_bandit_cape_a' or @id='mp_vlandia_bandit_cape_b' or @id='mp_leatherlame_nasalhelm_over_imperial_leather' or @id='mp_helmet_with_faceguard' or @id='mp_roundkettle_over_imperial_cloth' or @id='mp_goggled_helmet_over_leather']|CraftedItem[@id='mp_plumed_nomad_helmet' or @id='mp_wolfhead' or @id='mp_roundkettle_over_laced_cloth' or @id='mp_roundkettle_over_imperial_leather' or @id='mp_sturgia_heavy_cavalry_helmet' or @id='mp_imperial_nasal_helm' or @id='mp_tall_helmet' or @id='mp_nomad_helmet' or @id='mp_plumed_fur_lined_helmet' or @id='mp_northern_warlord_helmet' or @id='mp_open_desert_helmet' or @id='mp_loose_wrapped_desert_helmet' or @id='mp_closed_desert_helmet' or @id='mp_battania_fur_helmet' or @id='mp_leather_studdedhelm_over_thinhide' or @id='mp_leather_studdedhelm_over_headcloth' or @id='mp_leather_studdedhelm_over_roughscale' or @id='mp_ridged_northernhelm' or @id='mp_vlandia_bandit_cape_a' or @id='mp_vlandia_bandit_cape_b' or @id='mp_leatherlame_nasalhelm_over_imperial_leather' or @id='mp_helmet_with_faceguard' or @id='mp_roundkettle_over_imperial_cloth' or @id='mp_goggled_helmet_over_leather']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_nasal_helmet' or @id='mp_nordic_helmet' or @id='mp_nasal_helmet_over_laced_coif' or @id='mp_kettle_helmet_over_arming_coif' or @id='mp_kettle_helmet_over_padded_coif' or @id='mp_segmented_skullcap_over_laced_coif' or @id='mp_cervelliere_over_arming_coif' or @id='mp_segmented_cervelliere_over_mail_coif' or @id='mp_full_helm_over_mail_coif' or @id='mp_western_crowned_plated_helmet' or @id='mp_nasal_helmet_over_mail_coif' or @id='mp_kettle_hat_over_mail_coif' or @id='mp_open_mail_coif' or @id='mp_mail_coif' or @id='mp_visored_helmet_over_mail_coif' or @id='mp_segmented_skullcap_over_mail_coif' or @id='mp_segmented_skullcap_over_padded_coif' or @id='mp_plumed_helmet' or @id='mp_imperial_goggled_helmet' or @id='mp_decorated_goggled_helmet' or @id='mp_roundkettle_over_imperial_mail' or @id='mp_leatherlame_feathered_spangenhelm_over_mail' or @id='mp_plumed_lamellar_helmet' or @id='mp_eastern_vendel_helmet']|CraftedItem[@id='mp_nasal_helmet' or @id='mp_nordic_helmet' or @id='mp_nasal_helmet_over_laced_coif' or @id='mp_kettle_helmet_over_arming_coif' or @id='mp_kettle_helmet_over_padded_coif' or @id='mp_segmented_skullcap_over_laced_coif' or @id='mp_cervelliere_over_arming_coif' or @id='mp_segmented_cervelliere_over_mail_coif' or @id='mp_full_helm_over_mail_coif' or @id='mp_western_crowned_plated_helmet' or @id='mp_nasal_helmet_over_mail_coif' or @id='mp_kettle_hat_over_mail_coif' or @id='mp_open_mail_coif' or @id='mp_mail_coif' or @id='mp_visored_helmet_over_mail_coif' or @id='mp_segmented_skullcap_over_mail_coif' or @id='mp_segmented_skullcap_over_padded_coif' or @id='mp_plumed_helmet' or @id='mp_imperial_goggled_helmet' or @id='mp_decorated_goggled_helmet' or @id='mp_roundkettle_over_imperial_mail' or @id='mp_leatherlame_feathered_spangenhelm_over_mail' or @id='mp_plumed_lamellar_helmet' or @id='mp_eastern_vendel_helmet']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_spiked_helmet' or @id='mp_spiked_helmet_with_facemask' or @id='mp_pointed_skullcap_with_mail' or @id='mp_closed_desert_helmet_with_mail' or @id='mp_emirs_helmet' or @id='mp_northern_goggled_helmet' or @id='mp_lendman_helmet_over_mail' or @id='mp_sturgian_lord_helmet_b' or @id='mp_goggled_helmet_over_full_mail' or @id='mp_empire_battle_crown_west' or @id='mp_empire_battle_crown_north' or @id='mp_battania_battle_crown' or @id='mp_khuzait_battle_crown' or @id='mp_aserai_battle_crown' or @id='mp_aserai_crown' or @id='mp_sturgian_lord_helmet_c' or @id='mp_battanian_plated_noble_helmet' or @id='mp_battanian_noble_helmet_with_feather' or @id='mp_battanian_crowned_helmet' or @id='mp_roughscale_helmet' or @id='mp_closed_goggled_helmet' or @id='mp_goggled_helmet_over_mail' or @id='mp_lendman_helmet_over_full_mail' or @id='mp_ironlame_feathered_spangenhelm']|CraftedItem[@id='mp_spiked_helmet' or @id='mp_spiked_helmet_with_facemask' or @id='mp_pointed_skullcap_with_mail' or @id='mp_closed_desert_helmet_with_mail' or @id='mp_emirs_helmet' or @id='mp_northern_goggled_helmet' or @id='mp_lendman_helmet_over_mail' or @id='mp_sturgian_lord_helmet_b' or @id='mp_goggled_helmet_over_full_mail' or @id='mp_empire_battle_crown_west' or @id='mp_empire_battle_crown_north' or @id='mp_battania_battle_crown' or @id='mp_khuzait_battle_crown' or @id='mp_aserai_battle_crown' or @id='mp_aserai_crown' or @id='mp_sturgian_lord_helmet_c' or @id='mp_battanian_plated_noble_helmet' or @id='mp_battanian_noble_helmet_with_feather' or @id='mp_battanian_crowned_helmet' or @id='mp_roughscale_helmet' or @id='mp_closed_goggled_helmet' or @id='mp_goggled_helmet_over_mail' or @id='mp_lendman_helmet_over_full_mail' or @id='mp_ironlame_feathered_spangenhelm']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_ironlame_feathered_spangenhelm_over_mail' or @id='mp_feathered_spangenhelm_over_imperial_coif' or @id='mp_spangenhelm_with_leather' or @id='mp_nasalhelm_over_leather' or @id='mp_nasal_helmet_with_leather' or @id='mp_sturgian_lord_helmet_a' or @id='mp_nasal_helmet_with_mail' or @id='mp_full_helm_over_cloth_headwrap' or @id='mp_full_helm_over_arming_coif' or @id='mp_full_helm_over_padded_cap' or @id='mp_full_helm_over_laced_coif' or @id='mp_guards_kettle_over_padded_coif' or @id='mp_kettle_helmet_over_padded_cloth' or @id='mp_nasal_helmet_over_cloth_headwrap' or @id='mp_nasal_helmet_over_mail' or @id='mp_spiked_kettle_over_imperial_padding' or @id='mp_bearhead' or @id='mp_kettle_helmet_over_padded_cap' or @id='mp_empire_helmet_with_metal_strips' or @id='mp_pointed_skullcap_over_laced_coif' or @id='mp_empire_guarded_lord_helmet' or @id='mp_heavy_nasalhelm_over_imperial_mail' or @id='mp_leatherlame_nasalhelm_over_imperial_mail' or @id='mp_heavy_nasalhelm_over_laced_cloth']|CraftedItem[@id='mp_ironlame_feathered_spangenhelm_over_mail' or @id='mp_feathered_spangenhelm_over_imperial_coif' or @id='mp_spangenhelm_with_leather' or @id='mp_nasalhelm_over_leather' or @id='mp_nasal_helmet_with_leather' or @id='mp_sturgian_lord_helmet_a' or @id='mp_nasal_helmet_with_mail' or @id='mp_full_helm_over_cloth_headwrap' or @id='mp_full_helm_over_arming_coif' or @id='mp_full_helm_over_padded_cap' or @id='mp_full_helm_over_laced_coif' or @id='mp_guards_kettle_over_padded_coif' or @id='mp_kettle_helmet_over_padded_cloth' or @id='mp_nasal_helmet_over_cloth_headwrap' or @id='mp_nasal_helmet_over_mail' or @id='mp_spiked_kettle_over_imperial_padding' or @id='mp_bearhead' or @id='mp_kettle_helmet_over_padded_cap' or @id='mp_empire_helmet_with_metal_strips' or @id='mp_pointed_skullcap_over_laced_coif' or @id='mp_empire_guarded_lord_helmet' or @id='mp_heavy_nasalhelm_over_imperial_mail' or @id='mp_leatherlame_nasalhelm_over_imperial_mail' or @id='mp_heavy_nasalhelm_over_laced_cloth']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_empire_lord_helmet' or @id='mp_laced_cloth_coif' or @id='mp_ironlame_roundkettle_over_imperial_mail' or @id='mp_ironlame_nasalhelm_over_imperial_mail' or @id='mp_desert_helmet_with_mail' or @id='mp_cervelliere_over_padded_cap' or @id='mp_cloth_headwrap' or @id='mp_full_helm_over_padded_cloth' or @id='mp_guards_kettle_over_mail_coif' or @id='mp_kettle_hat_over_padded_coif' or @id='mp_nasal_cervelliere_over_laced_coif' or @id='mp_nasal_helmet_over_padded_coif' or @id='mp_open_padded_coif' or @id='mp_padded_coif' or @id='mp_segmented_cervelliere_over_laced_coif' or @id='mp_segmented_cervelliere_over_mail' or @id='mp_visored_helmet_over_laced_coif' or @id='mp_visored_helmet_over_padded_cloth' or @id='mp_vlandian_faceguard_helmet_a' or @id='mp_vlandian_faceguard_helmet_b' or @id='mp_battania_earmuff_helmet_a' or @id='mp_battania_earmuff_helmet_a_brnz' or @id='mp_battania_earmuff_helmet_b' or @id='mp_battania_earmuff_helmet_b_brnz']|CraftedItem[@id='mp_empire_lord_helmet' or @id='mp_laced_cloth_coif' or @id='mp_ironlame_roundkettle_over_imperial_mail' or @id='mp_ironlame_nasalhelm_over_imperial_mail' or @id='mp_desert_helmet_with_mail' or @id='mp_cervelliere_over_padded_cap' or @id='mp_cloth_headwrap' or @id='mp_full_helm_over_padded_cloth' or @id='mp_guards_kettle_over_mail_coif' or @id='mp_kettle_hat_over_padded_coif' or @id='mp_nasal_cervelliere_over_laced_coif' or @id='mp_nasal_helmet_over_padded_coif' or @id='mp_open_padded_coif' or @id='mp_padded_coif' or @id='mp_segmented_cervelliere_over_laced_coif' or @id='mp_segmented_cervelliere_over_mail' or @id='mp_visored_helmet_over_laced_coif' or @id='mp_visored_helmet_over_padded_cloth' or @id='mp_vlandian_faceguard_helmet_a' or @id='mp_vlandian_faceguard_helmet_b' or @id='mp_battania_earmuff_helmet_a' or @id='mp_battania_earmuff_helmet_a_brnz' or @id='mp_battania_earmuff_helmet_b' or @id='mp_battania_earmuff_helmet_b_brnz']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_battania_earmuff_helmet_c' or @id='mp_battania_earmuff_helmet_c_brnz' or @id='mp_battania_earmuff_helmet_c_cpr' or @id='mp_battania_earmuff_helmet_d' or @id='mp_battania_earmuff_helmet_d_brnz' or @id='mp_khuzait_noble_helmet_with_feathers' or @id='mp_sturgian_helmet_base' or @id='mp_sturgian_helmet_b_open' or @id='mp_sturgian_helmet_b_close' or @id='mp_sturgian_helmet_open' or @id='mp_sturgian_helmet_closed' or @id='headscarf_d' or @id='open_head_scarf' or @id='woven_turban' or @id='turban' or @id='desert_cap' or @id='wrapped_desert_cap' or @id='aserai_villager_female_headdress' or @id='tuareg' or @id='head_scarf' or @id='desert_headdress' or @id='female_head_wrap' or @id='aserai_female_civil_hscarf' or @id='aserai_female_civil_hscarf_b']|CraftedItem[@id='mp_battania_earmuff_helmet_c' or @id='mp_battania_earmuff_helmet_c_brnz' or @id='mp_battania_earmuff_helmet_c_cpr' or @id='mp_battania_earmuff_helmet_d' or @id='mp_battania_earmuff_helmet_d_brnz' or @id='mp_khuzait_noble_helmet_with_feathers' or @id='mp_sturgian_helmet_base' or @id='mp_sturgian_helmet_b_open' or @id='mp_sturgian_helmet_b_close' or @id='mp_sturgian_helmet_open' or @id='mp_sturgian_helmet_closed' or @id='headscarf_d' or @id='open_head_scarf' or @id='woven_turban' or @id='turban' or @id='desert_cap' or @id='wrapped_desert_cap' or @id='aserai_villager_female_headdress' or @id='tuareg' or @id='head_scarf' or @id='desert_headdress' or @id='female_head_wrap' or @id='aserai_female_civil_hscarf' or @id='aserai_female_civil_hscarf_b']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='aserai_civil_c_head' or @id='aserai_civil_f_cape' or @id='aserai_civil_d_hscarf' or @id='aserai_civil_e_hscarf' or @id='aserai_civil_hscarf_b' or @id='aserai_civil_hscarf_a' or @id='tied_head_wrapping' or @id='tight_head_scarf' or @id='closed_head_scarf' or @id='open_desert_helmet' or @id='closed_desert_helmet' or @id='loose_wrapped_desert_helmet' or @id='trailed_desert_helmet' or @id='desert_helmet_with_mail' or @id='desert_helmet' or @id='pointed_skullcap_over_mail' or @id='pointed_skullcap_over_laced_coif' or @id='pointed_skullcap_over_cloth_headwrap' or @id='aserai_crown' or @id='pointed_skullcap_over_mail_coif' or @id='closed_desert_helmet_with_mail' or @id='emirs_helmet' or @id='desert_mail_coif' or @id='aserai_lord_helmet_a']|CraftedItem[@id='aserai_civil_c_head' or @id='aserai_civil_f_cape' or @id='aserai_civil_d_hscarf' or @id='aserai_civil_e_hscarf' or @id='aserai_civil_hscarf_b' or @id='aserai_civil_hscarf_a' or @id='tied_head_wrapping' or @id='tight_head_scarf' or @id='closed_head_scarf' or @id='open_desert_helmet' or @id='closed_desert_helmet' or @id='loose_wrapped_desert_helmet' or @id='trailed_desert_helmet' or @id='desert_helmet_with_mail' or @id='desert_helmet' or @id='pointed_skullcap_over_mail' or @id='pointed_skullcap_over_laced_coif' or @id='pointed_skullcap_over_cloth_headwrap' or @id='aserai_crown' or @id='pointed_skullcap_over_mail_coif' or @id='closed_desert_helmet_with_mail' or @id='emirs_helmet' or @id='desert_mail_coif' or @id='aserai_lord_helmet_a']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='southern_noble_helmet' or @id='southern_lord_helmet' or @id='pointed_skullcap_with_mail' or @id='aserai_battle_crown' or @id='brass_aserai_helmet_closed' or @id='brass_aserai_helmet_b_closed' or @id='brass_aserai_helmet_open' or @id='brass_aserai_helmet_b_open' or @id='brass_aserai_helmet_leather' or @id='brass_aserai_helmet_b_leather' or @id='thinhide_coif' or @id='wrapped_headcloth' or @id='leather_studdedhelm' or @id='battania_civil_hood' or @id='wolfhead' or @id='battania_fur_helmet' or @id='bearhead' or @id='leather_studdedhelm_over_thinhide' or @id='leather_studdedhelm_over_headcloth' or @id='roughscale_helmet' or @id='battania_crown' or @id='ridged_northernhelm' or @id='leather_studdedhelm_over_roughscale' or @id='battanian_crowned_helmet']|CraftedItem[@id='southern_noble_helmet' or @id='southern_lord_helmet' or @id='pointed_skullcap_with_mail' or @id='aserai_battle_crown' or @id='brass_aserai_helmet_closed' or @id='brass_aserai_helmet_b_closed' or @id='brass_aserai_helmet_open' or @id='brass_aserai_helmet_b_open' or @id='brass_aserai_helmet_leather' or @id='brass_aserai_helmet_b_leather' or @id='thinhide_coif' or @id='wrapped_headcloth' or @id='leather_studdedhelm' or @id='battania_civil_hood' or @id='wolfhead' or @id='battania_fur_helmet' or @id='bearhead' or @id='leather_studdedhelm_over_thinhide' or @id='leather_studdedhelm_over_headcloth' or @id='roughscale_helmet' or @id='battania_crown' or @id='ridged_northernhelm' or @id='leather_studdedhelm_over_roughscale' or @id='battanian_crowned_helmet']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='battanian_noble_helmet_with_feather' or @id='battanian_plated_noble_helmet' or @id='battania_earmuff_helmet_a' or @id='battania_earmuff_helmet_a_brnz' or @id='battania_earmuff_helmet_b' or @id='battania_earmuff_helmet_b_brnz' or @id='battania_earmuff_helmet_c' or @id='battania_earmuff_helmet_c_brnz' or @id='battania_earmuff_helmet_c_cpr' or @id='battania_earmuff_helmet_d' or @id='battania_earmuff_helmet_d_brnz' or @id='battania_battle_crown' or @id='upturned_fur_cap' or @id='fur_hood' or @id='peaked_fur_hood' or @id='nomad_cap' or @id='decorated_nomad_cap' or @id='eastern_cap' or @id='fur_hat' or @id='nomad_padded_hood' or @id='khuzait_crown' or @id='plumed_fur_lined_helmet' or @id='nomad_helmet' or @id='plumed_nomad_helmet']|CraftedItem[@id='battanian_noble_helmet_with_feather' or @id='battanian_plated_noble_helmet' or @id='battania_earmuff_helmet_a' or @id='battania_earmuff_helmet_a_brnz' or @id='battania_earmuff_helmet_b' or @id='battania_earmuff_helmet_b_brnz' or @id='battania_earmuff_helmet_c' or @id='battania_earmuff_helmet_c_brnz' or @id='battania_earmuff_helmet_c_cpr' or @id='battania_earmuff_helmet_d' or @id='battania_earmuff_helmet_d_brnz' or @id='battania_battle_crown' or @id='upturned_fur_cap' or @id='fur_hood' or @id='peaked_fur_hood' or @id='nomad_cap' or @id='decorated_nomad_cap' or @id='eastern_cap' or @id='fur_hat' or @id='nomad_padded_hood' or @id='khuzait_crown' or @id='plumed_fur_lined_helmet' or @id='nomad_helmet' or @id='plumed_nomad_helmet']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='steppe_helmet' or @id='plumed_lamellar_helmet' or @id='spiked_helmet_with_facemask' or @id='spiked_helmet' or @id='eastern_vendel_helmet' or @id='khuzait_noble_helmet_with_feathers' or @id='khuzait_noble_helmet_with_fur' or @id='khuzait_noble_helmet_with_neckguard' or @id='khuzait_battle_crown' or @id='arming_cap' or @id='padded_coif' or @id='laced_coif' or @id='cloth_headwrap' or @id='padded_cap' or @id='arming_coif' or @id='open_padded_coif' or @id='head_piece' or @id='head_wrapped' or @id='headscarf' or @id='headscarf_c' or @id='womens_headwrap_c' or @id='head_wrapping' or @id='cervelliere_over_arming_coif' or @id='kettle_helmet_with_leather']|CraftedItem[@id='steppe_helmet' or @id='plumed_lamellar_helmet' or @id='spiked_helmet_with_facemask' or @id='spiked_helmet' or @id='eastern_vendel_helmet' or @id='khuzait_noble_helmet_with_feathers' or @id='khuzait_noble_helmet_with_fur' or @id='khuzait_noble_helmet_with_neckguard' or @id='khuzait_battle_crown' or @id='arming_cap' or @id='padded_coif' or @id='laced_coif' or @id='cloth_headwrap' or @id='padded_cap' or @id='arming_coif' or @id='open_padded_coif' or @id='head_piece' or @id='head_wrapped' or @id='headscarf' or @id='headscarf_c' or @id='womens_headwrap_c' or @id='head_wrapping' or @id='cervelliere_over_arming_coif' or @id='kettle_helmet_with_leather']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='kettle_helmet_over_padded_coif' or @id='kettle_helmet_over_laced_coif' or @id='kettle_helmet_over_padded_cap' or @id='kettle_helmet_over_padded_cloth' or @id='kettle_hat_over_padded_coif' or @id='guards_kettle_over_padded_coif' or @id='guards_kettle_over_laced_coif' or @id='nasal_helmet_over_padded_coif' or @id='nasal_helmet_over_laced_coif' or @id='nasal_helmet_over_cloth_headwrap' or @id='nasal_helmet_over_padded_cloth' or @id='segmented_skullcap_over_padded_coif' or @id='segmented_skullcap_over_laced_coif' or @id='segmented_skullcap_over_padded_cloth' or @id='peaked_helmet_over_laced_coif' or @id='peaked_helmet_over_padded_cloth' or @id='segmented_cervelliere_over_padded_cloth' or @id='cervelliere_over_cloth_headwrap' or @id='cervelliere_over_laced_coif' or @id='cervelliere_over_padded_cap' or @id='nasal_cervelliere_over_padded_coif' or @id='nasal_cervelliere_over_laced_coif' or @id='nasal_cervelliere_over_padded_cap' or @id='padded_leather_cape']|CraftedItem[@id='kettle_helmet_over_padded_coif' or @id='kettle_helmet_over_laced_coif' or @id='kettle_helmet_over_padded_cap' or @id='kettle_helmet_over_padded_cloth' or @id='kettle_hat_over_padded_coif' or @id='guards_kettle_over_padded_coif' or @id='guards_kettle_over_laced_coif' or @id='nasal_helmet_over_padded_coif' or @id='nasal_helmet_over_laced_coif' or @id='nasal_helmet_over_cloth_headwrap' or @id='nasal_helmet_over_padded_cloth' or @id='segmented_skullcap_over_padded_coif' or @id='segmented_skullcap_over_laced_coif' or @id='segmented_skullcap_over_padded_cloth' or @id='peaked_helmet_over_laced_coif' or @id='peaked_helmet_over_padded_cloth' or @id='segmented_cervelliere_over_padded_cloth' or @id='cervelliere_over_cloth_headwrap' or @id='cervelliere_over_laced_coif' or @id='cervelliere_over_padded_cap' or @id='nasal_cervelliere_over_padded_coif' or @id='nasal_cervelliere_over_laced_coif' or @id='nasal_cervelliere_over_padded_cap' or @id='padded_leather_cape']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='kettle_helmet_over_arming_coif' or @id='peaked_helmet_over_mail_coif' or @id='nasal_cervelliere_over_mail_coif' or @id='guards_kettle_over_mail_coif' or @id='full_helm_over_arming_coif' or @id='visored_helmet_over_padded_cloth' or @id='visored_helmet_over_padded_coif' or @id='segmented_cervelliere_over_laced_coif' or @id='kettle_hat_over_padded_cloth' or @id='kettle_hat_over_mail_coif' or @id='visored_helmet_over_mail_coif' or @id='visored_helmet_over_laced_coif' or @id='nasal_helmet_over_mail_coif' or @id='full_helm_over_mail_coif' or @id='full_helm_over_laced_coif' or @id='full_helm_over_cloth_headwrap' or @id='full_helm_over_padded_cap' or @id='full_helm_over_padded_cloth' or @id='segmented_cervelliere_over_mail_coif' or @id='kettle_helmet_over_mail' or @id='nasal_helmet_over_mail' or @id='segmented_skullcap_over_mail_coif' or @id='peaked_helmet_over_mail' or @id='segmented_cervelliere_over_mail']|CraftedItem[@id='kettle_helmet_over_arming_coif' or @id='peaked_helmet_over_mail_coif' or @id='nasal_cervelliere_over_mail_coif' or @id='guards_kettle_over_mail_coif' or @id='full_helm_over_arming_coif' or @id='visored_helmet_over_padded_cloth' or @id='visored_helmet_over_padded_coif' or @id='segmented_cervelliere_over_laced_coif' or @id='kettle_hat_over_padded_cloth' or @id='kettle_hat_over_mail_coif' or @id='visored_helmet_over_mail_coif' or @id='visored_helmet_over_laced_coif' or @id='nasal_helmet_over_mail_coif' or @id='full_helm_over_mail_coif' or @id='full_helm_over_laced_coif' or @id='full_helm_over_cloth_headwrap' or @id='full_helm_over_padded_cap' or @id='full_helm_over_padded_cloth' or @id='segmented_cervelliere_over_mail_coif' or @id='kettle_helmet_over_mail' or @id='nasal_helmet_over_mail' or @id='segmented_skullcap_over_mail_coif' or @id='peaked_helmet_over_mail' or @id='segmented_cervelliere_over_mail']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='western_crowned_helmet' or @id='western_plated_helmet' or @id='vlandia_lord_helmet_b2' or @id='western_crowned_plated_helmet' or @id='kettle_helmet_with_mail' or @id='vlandian_faceguard_helmet_a' or @id='vlandian_faceguard_helmet_b' or @id='womens_headwrap_b' or @id='nordic_leather_cap' or @id='nordic_fur_cap' or @id='northern_fur_cap' or @id='roughhide_cap' or @id='goggled_helmet_over_leather' or @id='nasalhelm_over_leather' or @id='sturgia_heavy_cavalary_helmet' or @id='nasal_helmet' or @id='spangenhelm_with_leather' or @id='nasal_helmet_with_leather' or @id='nasal_helmet_with_mail' or @id='spangenhelm_with_padded_cloth' or @id='sturgian_crown' or @id='nordic_helmet' or @id='decorated_goggled_helmet' or @id='closed_goggled_helmet']|CraftedItem[@id='western_crowned_helmet' or @id='western_plated_helmet' or @id='vlandia_lord_helmet_b2' or @id='western_crowned_plated_helmet' or @id='kettle_helmet_with_mail' or @id='vlandian_faceguard_helmet_a' or @id='vlandian_faceguard_helmet_b' or @id='womens_headwrap_b' or @id='nordic_leather_cap' or @id='nordic_fur_cap' or @id='northern_fur_cap' or @id='roughhide_cap' or @id='goggled_helmet_over_leather' or @id='nasalhelm_over_leather' or @id='sturgia_heavy_cavalary_helmet' or @id='nasal_helmet' or @id='spangenhelm_with_leather' or @id='nasal_helmet_with_leather' or @id='nasal_helmet_with_mail' or @id='spangenhelm_with_padded_cloth' or @id='sturgian_crown' or @id='nordic_helmet' or @id='decorated_goggled_helmet' or @id='closed_goggled_helmet']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='goggled_helmet_over_full_mail' or @id='lendman_helmet_over_full_mail' or @id='northern_warlord_helmet' or @id='sturgian_lord_helmet_a' or @id='sturgian_lord_helmet_b' or @id='sturgian_lord_helmet_c' or @id='nasalhelm_over_mail' or @id='goggled_helmet_over_mail' or @id='lendman_helmet_over_mail' or @id='northern_goggled_helmet' or @id='sturgian_helmet_closed' or @id='sturgian_helmet_open' or @id='sturgian_helmet_base' or @id='sturgian_helmet_b_open' or @id='sturgian_helmet_b_close' or @id='sturgian_battle_crown' or @id='imperial_padded_coif' or @id='laced_cloth_coif' or @id='imperial_leather_coif' or @id='imperial_cloth_coif' or @id='leather_cap' or @id='pilgrim_hood' or @id='tall_helmet' or @id='imperial_mail_coif']|CraftedItem[@id='goggled_helmet_over_full_mail' or @id='lendman_helmet_over_full_mail' or @id='northern_warlord_helmet' or @id='sturgian_lord_helmet_a' or @id='sturgian_lord_helmet_b' or @id='sturgian_lord_helmet_c' or @id='nasalhelm_over_mail' or @id='goggled_helmet_over_mail' or @id='lendman_helmet_over_mail' or @id='northern_goggled_helmet' or @id='sturgian_helmet_closed' or @id='sturgian_helmet_open' or @id='sturgian_helmet_base' or @id='sturgian_helmet_b_open' or @id='sturgian_helmet_b_close' or @id='sturgian_battle_crown' or @id='imperial_padded_coif' or @id='laced_cloth_coif' or @id='imperial_leather_coif' or @id='imperial_cloth_coif' or @id='leather_cap' or @id='pilgrim_hood' or @id='tall_helmet' or @id='imperial_mail_coif']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='imperial_nasal_helm' or @id='leatherlame_nasalhelm_over_imperial_leather' or @id='leatherlame_feathered_spangenhelm_over_leather' or @id='leatherlame_roundkettle' or @id='roundkettle_over_imperial_padding' or @id='roundkettle_over_laced_cloth' or @id='roundkettle_over_imperial_leather' or @id='leatherlame_roundkettle_over_imperial_leather' or @id='roundkettle_over_imperial_cloth' or @id='spiked_kettle_over_imperial_padding' or @id='imperial_open_mail_coif' or @id='mail_coif' or @id='open_mail_coif' or @id='ironlame_roundkettle_over_imperial_leather' or @id='empire_crown' or @id='empire_crown_v2' or @id='empire_crown_north' or @id='empire_crown_west' or @id='vlandia_crown' or @id='imperial_goggled_helmet' or @id='heavy_nasalhelm_over_imperial_mail' or @id='ironlame_nasalhelm_over_imperial_coif' or @id='leatherlame_nasalhelm_over_imperial_mail' or @id='ironlame_nasalhelm_over_imperial_mail']|CraftedItem[@id='imperial_nasal_helm' or @id='leatherlame_nasalhelm_over_imperial_leather' or @id='leatherlame_feathered_spangenhelm_over_leather' or @id='leatherlame_roundkettle' or @id='roundkettle_over_imperial_padding' or @id='roundkettle_over_laced_cloth' or @id='roundkettle_over_imperial_leather' or @id='leatherlame_roundkettle_over_imperial_leather' or @id='roundkettle_over_imperial_cloth' or @id='spiked_kettle_over_imperial_padding' or @id='imperial_open_mail_coif' or @id='mail_coif' or @id='open_mail_coif' or @id='ironlame_roundkettle_over_imperial_leather' or @id='empire_crown' or @id='empire_crown_v2' or @id='empire_crown_north' or @id='empire_crown_west' or @id='vlandia_crown' or @id='imperial_goggled_helmet' or @id='heavy_nasalhelm_over_imperial_mail' or @id='ironlame_nasalhelm_over_imperial_coif' or @id='leatherlame_nasalhelm_over_imperial_mail' or @id='ironlame_nasalhelm_over_imperial_mail']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='ironlame_feathered_spangenhelm' or @id='feathered_spangenhelm_over_imperial_coif' or @id='leatherlame_feathered_spangenhelm_over_mail' or @id='ironlame_feathered_spangenhelm_over_mail' or @id='roundkettle_over_imperial_mail' or @id='helmet_with_faceguard' or @id='heavy_nasalhelm_over_imperial_padding' or @id='heavy_nasalhelm_over_laced_cloth' or @id='heavy_nasalhelm_over_imperial_leather' or @id='ironlame_feathered_spangenhelm_over_leather' or @id='leatherlame_roundkettle_over_imperial_mail' or @id='ironlame_roundkettle_over_imperial_mail' or @id='spiked_kettle_over_imperial_mail' or @id='ironlame_spiked_kettle_over_mail' or @id='empire_lord_helmet' or @id='empire_guarded_lord_helmet' or @id='empire_jewelled_helmet' or @id='empire_helmet_with_metal_strips' or @id='ironlame_nasalhelm_over_imperial_padding' or @id='ironlame_nasalhelm_over_imperial_cloth' or @id='plumed_helmet' or @id='empire_battle_crown_west' or @id='empire_battle_crown_north' or @id='vlandia_bandit_cape_a']|CraftedItem[@id='ironlame_feathered_spangenhelm' or @id='feathered_spangenhelm_over_imperial_coif' or @id='leatherlame_feathered_spangenhelm_over_mail' or @id='ironlame_feathered_spangenhelm_over_mail' or @id='roundkettle_over_imperial_mail' or @id='helmet_with_faceguard' or @id='heavy_nasalhelm_over_imperial_padding' or @id='heavy_nasalhelm_over_laced_cloth' or @id='heavy_nasalhelm_over_imperial_leather' or @id='ironlame_feathered_spangenhelm_over_leather' or @id='leatherlame_roundkettle_over_imperial_mail' or @id='ironlame_roundkettle_over_imperial_mail' or @id='spiked_kettle_over_imperial_mail' or @id='ironlame_spiked_kettle_over_mail' or @id='empire_lord_helmet' or @id='empire_guarded_lord_helmet' or @id='empire_jewelled_helmet' or @id='empire_helmet_with_metal_strips' or @id='ironlame_nasalhelm_over_imperial_padding' or @id='ironlame_nasalhelm_over_imperial_cloth' or @id='plumed_helmet' or @id='empire_battle_crown_west' or @id='empire_battle_crown_north' or @id='vlandia_bandit_cape_a']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='vlandia_bandit_cape_b' or @id='merchants_hat' or @id='assassin_hood']|CraftedItem[@id='vlandia_bandit_cape_b' or @id='merchants_hat' or @id='assassin_hood']">
    <Item name="Spacer Service Cap" mesh="republic_officer_hat" weight="0.3" appearance="1" Type="HeadArmor" value="30" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor head_armor="6" covers_head="false" hair_cover_type="all" modifier_group="cloth" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_brass_scale_shoulders' or @id='mp_desert_fabric_shoulderpad' or @id='mp_rough_bearskin' or @id='mp_mail_shoulders' or @id='mp_woven_leather_shoulders' or @id='mp_hood' or @id='mp_peasant_hood' or @id='mp_scarf' or @id='mp_padded_leather_shoulders' or @id='mp_studded_imperial_neckguard' or @id='mp_wolf_shoulder' or @id='mp_imperial_lamellar_shoulders' or @id='mp_eastern_studded_shoulders' or @id='mp_khuzait_leather_pauldron' or @id='mp_wrapped_scarf' or @id='mp_desert_leather_shoulderpad' or @id='mp_aserai_horseman_shoulder' or @id='mp_stitched_leather_shoulders' or @id='mp_leopard_pelt' or @id='mp_bearskin' or @id='mp_battania_cloak' or @id='mp_battania_shoulder_furr' or @id='mp_battania_woodland_cloak' or @id='mp_battania_shoulder_strap_cloak']|CraftedItem[@id='mp_brass_scale_shoulders' or @id='mp_desert_fabric_shoulderpad' or @id='mp_rough_bearskin' or @id='mp_mail_shoulders' or @id='mp_woven_leather_shoulders' or @id='mp_hood' or @id='mp_peasant_hood' or @id='mp_scarf' or @id='mp_padded_leather_shoulders' or @id='mp_studded_imperial_neckguard' or @id='mp_wolf_shoulder' or @id='mp_imperial_lamellar_shoulders' or @id='mp_eastern_studded_shoulders' or @id='mp_khuzait_leather_pauldron' or @id='mp_wrapped_scarf' or @id='mp_desert_leather_shoulderpad' or @id='mp_aserai_horseman_shoulder' or @id='mp_stitched_leather_shoulders' or @id='mp_leopard_pelt' or @id='mp_bearskin' or @id='mp_battania_cloak' or @id='mp_battania_shoulder_furr' or @id='mp_battania_woodland_cloak' or @id='mp_battania_shoulder_strap_cloak']">
    <Item name="Death Watch Tier 3 Pauldrons" mesh="dw_pauldrons_t3" culture="Culture.new_mandalorians" weight="4" appearance="1" Type="Cape" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="18" arm_armor="9" modifier_group="plate" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_battania_cloak_furr' or @id='mp_pauldron_cape_a' or @id='mp_pauldron_cape_b' or @id='mp_leather_lamellar_shoulders' or @id='mp_steppe_leather_shoulders' or @id='mp_reinforced_suede_shoulders' or @id='mp_green_hood' or @id='mp_battania_civil_cape' or @id='mp_battanian_leather_shoulder_a' or @id='mp_a_battania_cloak_a' or @id='mp_battanian_chainmail_shoulder_b' or @id='mp_battanian_chainmail_shoulder_a' or @id='mp_imperial_studded_strip_shoulders' or @id='mp_a_aserai_scale_b_shoulder_d' or @id='mp_empire_warrior_padded_armor_shoulder' or @id='mp_lamellar_shoulders' or @id='mp_brass_lamellar_shoulder' or @id='mp_brass_lamellar_shoulder_white' or @id='mp_battania_warlord_pauldrons' or @id='mp_battania_civil_cloak' or @id='mp_armored_bearskin' or @id='mp_varangian_bra_basic' or @id='mp_varangian_bra_royal' or @id='mp_varangian_bra_padded']|CraftedItem[@id='mp_battania_cloak_furr' or @id='mp_pauldron_cape_a' or @id='mp_pauldron_cape_b' or @id='mp_leather_lamellar_shoulders' or @id='mp_steppe_leather_shoulders' or @id='mp_reinforced_suede_shoulders' or @id='mp_green_hood' or @id='mp_battania_civil_cape' or @id='mp_battanian_leather_shoulder_a' or @id='mp_a_battania_cloak_a' or @id='mp_battanian_chainmail_shoulder_b' or @id='mp_battanian_chainmail_shoulder_a' or @id='mp_imperial_studded_strip_shoulders' or @id='mp_a_aserai_scale_b_shoulder_d' or @id='mp_empire_warrior_padded_armor_shoulder' or @id='mp_lamellar_shoulders' or @id='mp_brass_lamellar_shoulder' or @id='mp_brass_lamellar_shoulder_white' or @id='mp_battania_warlord_pauldrons' or @id='mp_battania_civil_cloak' or @id='mp_armored_bearskin' or @id='mp_varangian_bra_basic' or @id='mp_varangian_bra_royal' or @id='mp_varangian_bra_padded']">
    <Item name="Death Watch Tier 3 Pauldrons" mesh="dw_pauldrons_t3" culture="Culture.new_mandalorians" weight="4" appearance="1" Type="Cape" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="18" arm_armor="9" modifier_group="plate" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_varangian_bra_scale' or @id='mp_battania_scarf_a' or @id='mp_battania_cloak_b' or @id='mp_battania_shoulder_strap' or @id='mp_desert_scale_shoulders' or @id='southern_shawl' or @id='desert_fabric_shoulderpad' or @id='aserai_horseman_shoulder' or @id='leopard_pelt' or @id='desert_leather_shoulderpad' or @id='desert_scale_shoulders' or @id='a_aserai_scale_b_shoulder_a' or @id='a_aserai_scale_b_shoulder_b' or @id='a_aserai_scale_b_shoulder_c' or @id='a_aserai_scale_b_shoulder_d' or @id='a_aserai_scale_b_shoulder_e' or @id='aserai_scale_shoulder_a' or @id='aserai_scale_shoulder_b' or @id='aserai_scale_shoulder_c' or @id='aserai_scale_shoulder_d' or @id='aserai_scale_shoulder_e' or @id='battania_shoulder_strap' or @id='battania_shoulder_strap_cloak' or @id='battania_cloak']|CraftedItem[@id='mp_varangian_bra_scale' or @id='mp_battania_scarf_a' or @id='mp_battania_cloak_b' or @id='mp_battania_shoulder_strap' or @id='mp_desert_scale_shoulders' or @id='southern_shawl' or @id='desert_fabric_shoulderpad' or @id='aserai_horseman_shoulder' or @id='leopard_pelt' or @id='desert_leather_shoulderpad' or @id='desert_scale_shoulders' or @id='a_aserai_scale_b_shoulder_a' or @id='a_aserai_scale_b_shoulder_b' or @id='a_aserai_scale_b_shoulder_c' or @id='a_aserai_scale_b_shoulder_d' or @id='a_aserai_scale_b_shoulder_e' or @id='aserai_scale_shoulder_a' or @id='aserai_scale_shoulder_b' or @id='aserai_scale_shoulder_c' or @id='aserai_scale_shoulder_d' or @id='aserai_scale_shoulder_e' or @id='battania_shoulder_strap' or @id='battania_shoulder_strap_cloak' or @id='battania_cloak']">
    <Item name="Death Watch Tier 3 Pauldrons" mesh="dw_pauldrons_t3" culture="Culture.new_mandalorians" weight="4" appearance="1" Type="Cape" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="18" arm_armor="9" modifier_group="plate" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='a_battania_cloak_a' or @id='wolf_shoulder' or @id='battania_woodland_cloak' or @id='bearskin' or @id='armored_bearskin' or @id='battania_cloak_furr' or @id='battania_warlord_pauldrons' or @id='battania_civil_cloak' or @id='battania_cloak_b' or @id='battania_scarf_a' or @id='battania_shoulder_furr' or @id='rough_bearskin' or @id='battania_civil_cape' or @id='battanian_chainmail_shoulder_b' or @id='battanian_chainmail_shoulder_a' or @id='battanian_leather_shoulder_a' or @id='bolted_leather_strips' or @id='steppe_leather_shoulders' or @id='reinforced_suede_shoulders' or @id='eastern_studded_shoulders' or @id='a_khuzait_leather_shoulder_b_a' or @id='a_khuzait_leather_shoulder_b_b' or @id='khuzait_leather_pauldron' or @id='lamellar_shoulders']|CraftedItem[@id='a_battania_cloak_a' or @id='wolf_shoulder' or @id='battania_woodland_cloak' or @id='bearskin' or @id='armored_bearskin' or @id='battania_cloak_furr' or @id='battania_warlord_pauldrons' or @id='battania_civil_cloak' or @id='battania_cloak_b' or @id='battania_scarf_a' or @id='battania_shoulder_furr' or @id='rough_bearskin' or @id='battania_civil_cape' or @id='battanian_chainmail_shoulder_b' or @id='battanian_chainmail_shoulder_a' or @id='battanian_leather_shoulder_a' or @id='bolted_leather_strips' or @id='steppe_leather_shoulders' or @id='reinforced_suede_shoulders' or @id='eastern_studded_shoulders' or @id='a_khuzait_leather_shoulder_b_a' or @id='a_khuzait_leather_shoulder_b_b' or @id='khuzait_leather_pauldron' or @id='lamellar_shoulders']">
    <Item name="Death Watch Tier 3 Pauldrons" mesh="dw_pauldrons_t3" culture="Culture.new_mandalorians" weight="4" appearance="1" Type="Cape" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="18" arm_armor="9" modifier_group="plate" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='a_metal_lamellar_armor_shoulder_a' or @id='brass_lamellar_shoulder' or @id='a_brass_lamellar_shoulder_a' or @id='a_brass_lamellar_shoulder_b' or @id='brass_lamellar_shoulder_white' or @id='a_brass_lamellar_shoulder_white_a' or @id='a_brass_lamellar_shoulder_white_b' or @id='green_hood' or @id='leather_lamellar_shoulders' or @id='a_leather_lamellar_armor_shoulder_a' or @id='hood' or @id='padded_leather_shoulders' or @id='chainmail_shoulder_armor' or @id='noble_pauldron' or @id='noble_pauldron_with_cape' or @id='noble_pauldron_with_scarf' or @id='pauldron_over_scale_armor' or @id='pauldron_with_cape' or @id='scale_shoulder_armor' or @id='stitched_leather_shoulders' or @id='mail_shoulders' or @id='brass_scale_shoulders' or @id='pauldron_cape_a' or @id='a_pauldron_cape_b']|CraftedItem[@id='a_metal_lamellar_armor_shoulder_a' or @id='brass_lamellar_shoulder' or @id='a_brass_lamellar_shoulder_a' or @id='a_brass_lamellar_shoulder_b' or @id='brass_lamellar_shoulder_white' or @id='a_brass_lamellar_shoulder_white_a' or @id='a_brass_lamellar_shoulder_white_b' or @id='green_hood' or @id='leather_lamellar_shoulders' or @id='a_leather_lamellar_armor_shoulder_a' or @id='hood' or @id='padded_leather_shoulders' or @id='chainmail_shoulder_armor' or @id='noble_pauldron' or @id='noble_pauldron_with_cape' or @id='noble_pauldron_with_scarf' or @id='pauldron_over_scale_armor' or @id='pauldron_with_cape' or @id='scale_shoulder_armor' or @id='stitched_leather_shoulders' or @id='mail_shoulders' or @id='brass_scale_shoulders' or @id='pauldron_cape_a' or @id='a_pauldron_cape_b']">
    <Item name="Death Watch Tier 3 Pauldrons" mesh="dw_pauldrons_t3" culture="Culture.new_mandalorians" weight="4" appearance="1" Type="Cape" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="18" arm_armor="9" modifier_group="plate" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='a_pauldron_cape_c' or @id='empire_warrior_padded_armor_shoulder' or @id='woven_leather_shoulders' or @id='imperial_studded_strip_shoulders' or @id='a_empire_plated_shoulder_a' or @id='a_empire_plated_shoulder_b' or @id='varangian_bra_basic' or @id='varangian_bra_royal' or @id='varangian_bra_padded' or @id='imperial_lamellar_shoulders' or @id='studded_imperial_neckguard' or @id='empire_plate_armor_shoulder_a' or @id='empire_plate_armor_shoulder_b' or @id='varangian_bra_mail' or @id='varangian_bra_scale' or @id='female_hood' or @id='female_scarf' or @id='scarf' or @id='wrapped_scarf' or @id='empire_cape_a' or @id='fur_cloak_a' or @id='fur_cloak_b' or @id='fur_cloak_c' or @id='assassin_shoulder']|CraftedItem[@id='a_pauldron_cape_c' or @id='empire_warrior_padded_armor_shoulder' or @id='woven_leather_shoulders' or @id='imperial_studded_strip_shoulders' or @id='a_empire_plated_shoulder_a' or @id='a_empire_plated_shoulder_b' or @id='varangian_bra_basic' or @id='varangian_bra_royal' or @id='varangian_bra_padded' or @id='imperial_lamellar_shoulders' or @id='studded_imperial_neckguard' or @id='empire_plate_armor_shoulder_a' or @id='empire_plate_armor_shoulder_b' or @id='varangian_bra_mail' or @id='varangian_bra_scale' or @id='female_hood' or @id='female_scarf' or @id='scarf' or @id='wrapped_scarf' or @id='empire_cape_a' or @id='fur_cloak_a' or @id='fur_cloak_b' or @id='fur_cloak_c' or @id='assassin_shoulder']">
    <Item name="Death Watch Tier 3 Pauldrons" mesh="dw_pauldrons_t3" culture="Culture.new_mandalorians" weight="4" appearance="1" Type="Cape" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="18" arm_armor="9" modifier_group="plate" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_southern_lamellar_armor' or @id='mp_tassled_southern_robes' or @id='mp_kilt_over_plated_leather' or @id='mp_northern_lamellar_armor' or @id='mp_khuzait_civil_coat_b' or @id='mp_red_coat_over_mail' or @id='mp_northern_brass_lamellar_over_mail' or @id='mp_imperial_mail_vest' or @id='mp_dummy_armor_min' or @id='mp_dummy_armor_lower_average' or @id='mp_dummy_armor_higher_average' or @id='mp_dummy_armor_max' or @id='mp_northern_tunic' or @id='mp_studded_fur_armor' or @id='mp_vlandia_bandit_b' or @id='mp_bandit_fur_a' or @id='mp_buckled_wildsman_armor' or @id='mp_battania_civil_a' or @id='mp_battania_civil_b' or @id='mp_battania_civil_c' or @id='mp_bandit_envelope_dress_v1' or @id='mp_tundra_tunic' or @id='mp_bandit_envelope_dress_v2' or @id='mp_thick_sleeved_robe']|CraftedItem[@id='mp_southern_lamellar_armor' or @id='mp_tassled_southern_robes' or @id='mp_kilt_over_plated_leather' or @id='mp_northern_lamellar_armor' or @id='mp_khuzait_civil_coat_b' or @id='mp_red_coat_over_mail' or @id='mp_northern_brass_lamellar_over_mail' or @id='mp_imperial_mail_vest' or @id='mp_dummy_armor_min' or @id='mp_dummy_armor_lower_average' or @id='mp_dummy_armor_higher_average' or @id='mp_dummy_armor_max' or @id='mp_northern_tunic' or @id='mp_studded_fur_armor' or @id='mp_vlandia_bandit_b' or @id='mp_bandit_fur_a' or @id='mp_buckled_wildsman_armor' or @id='mp_battania_civil_a' or @id='mp_battania_civil_b' or @id='mp_battania_civil_c' or @id='mp_bandit_envelope_dress_v1' or @id='mp_tundra_tunic' or @id='mp_bandit_envelope_dress_v2' or @id='mp_thick_sleeved_robe']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_layered_robe' or @id='mp_hemp_tunic' or @id='mp_long_hemp_tunic' or @id='mp_northern_leather_vest' or @id='mp_empire_warrior_padded_armor_f' or @id='mp_battanian_savage_armor' or @id='mp_empire_warrior_padded_armor_g' or @id='mp_nordic_padded_cloth' or @id='mp_baggy_trunks' or @id='mp_fur_waistcoat_over_tunic' or @id='mp_khuzait_fortified_armor' or @id='mp_khuzait_sturdy_armor' or @id='mp_sleeveless_studded_fur_armor' or @id='mp_aserai_civil_b' or @id='mp_aserai_civil_e' or @id='mp_aserai_civil_c' or @id='mp_fur_armor_with_strap' or @id='mp_tied_cloth_tunic' or @id='mp_khuzait_belt_leather' or @id='mp_rough_fur_over_chain' or @id='mp_padded_leather_overcoat' or @id='mp_burlap_sack_dress' or @id='mp_cloth_tunic' or @id='mp_long_fur_coat']|CraftedItem[@id='mp_layered_robe' or @id='mp_hemp_tunic' or @id='mp_long_hemp_tunic' or @id='mp_northern_leather_vest' or @id='mp_empire_warrior_padded_armor_f' or @id='mp_battanian_savage_armor' or @id='mp_empire_warrior_padded_armor_g' or @id='mp_nordic_padded_cloth' or @id='mp_baggy_trunks' or @id='mp_fur_waistcoat_over_tunic' or @id='mp_khuzait_fortified_armor' or @id='mp_khuzait_sturdy_armor' or @id='mp_sleeveless_studded_fur_armor' or @id='mp_aserai_civil_b' or @id='mp_aserai_civil_e' or @id='mp_aserai_civil_c' or @id='mp_fur_armor_with_strap' or @id='mp_tied_cloth_tunic' or @id='mp_khuzait_belt_leather' or @id='mp_rough_fur_over_chain' or @id='mp_padded_leather_overcoat' or @id='mp_burlap_sack_dress' or @id='mp_cloth_tunic' or @id='mp_long_fur_coat']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_sleeveless_fur_coat' or @id='mp_armored_baggy_trunks' or @id='mp_roughcloth_shortcoat' or @id='mp_heavy_nordic_coat' or @id='mp_heavy_nordic_tunic' or @id='mp_nordic_tunic' or @id='mp_leather_tunic' or @id='mp_layered_leather_tunic' or @id='mp_highland_cloth' or @id='mp_fur_armor' or @id='mp_desert_robe' or @id='mp_long_desert_robe' or @id='mp_burlap_waistcoat' or @id='mp_fur_skirt' or @id='mp_ragged_robes' or @id='mp_bandit_leather_water_flask' or @id='mp_vlandia_bandit_c' or @id='mp_footmans_tunic' or @id='mp_tunic_with_shoulder_pads' or @id='mp_steppe_armor' or @id='mp_khuzait_leather_stitched' or @id='mp_steppe_robe' or @id='mp_northern_padded_cloth' or @id='mp_bandit_gambeson']|CraftedItem[@id='mp_sleeveless_fur_coat' or @id='mp_armored_baggy_trunks' or @id='mp_roughcloth_shortcoat' or @id='mp_heavy_nordic_coat' or @id='mp_heavy_nordic_tunic' or @id='mp_nordic_tunic' or @id='mp_leather_tunic' or @id='mp_layered_leather_tunic' or @id='mp_highland_cloth' or @id='mp_fur_armor' or @id='mp_desert_robe' or @id='mp_long_desert_robe' or @id='mp_burlap_waistcoat' or @id='mp_fur_skirt' or @id='mp_ragged_robes' or @id='mp_bandit_leather_water_flask' or @id='mp_vlandia_bandit_c' or @id='mp_footmans_tunic' or @id='mp_tunic_with_shoulder_pads' or @id='mp_steppe_armor' or @id='mp_khuzait_leather_stitched' or @id='mp_steppe_robe' or @id='mp_northern_padded_cloth' or @id='mp_bandit_gambeson']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_northern_padded_gambeson' or @id='mp_vlandia_bandit_a' or @id='mp_stitched_leather_vest' or @id='mp_sleeveless_padded_short_coat' or @id='mp_padded_coat' or @id='mp_sleeveless_padded_coat' or @id='mp_sackcloth_tunic' or @id='mp_aserai_civil_a' or @id='mp_imperial_mail_over_leather' or @id='mp_empire_warrior_padded_armor_e' or @id='mp_plated_leather_coat' or @id='mp_legionary_mail' or @id='mp_battania_woodland_outfit' or @id='mp_padded_short_coat' or @id='mp_gambeson_b' or @id='mp_patched_gambeson' or @id='mp_woven_leather_vest' or @id='mp_long_woolen_tunic' or @id='mp_leather_scale_armor' or @id='mp_tunic_with_rolled_cloth' or @id='mp_belted_leather_cuirass' or @id='mp_crude_leather_armor' or @id='mp_khuzait_lamellar_strapped' or @id='mp_reinforced_suede_armor']|CraftedItem[@id='mp_northern_padded_gambeson' or @id='mp_vlandia_bandit_a' or @id='mp_stitched_leather_vest' or @id='mp_sleeveless_padded_short_coat' or @id='mp_padded_coat' or @id='mp_sleeveless_padded_coat' or @id='mp_sackcloth_tunic' or @id='mp_aserai_civil_a' or @id='mp_imperial_mail_over_leather' or @id='mp_empire_warrior_padded_armor_e' or @id='mp_plated_leather_coat' or @id='mp_legionary_mail' or @id='mp_battania_woodland_outfit' or @id='mp_padded_short_coat' or @id='mp_gambeson_b' or @id='mp_patched_gambeson' or @id='mp_woven_leather_vest' or @id='mp_long_woolen_tunic' or @id='mp_leather_scale_armor' or @id='mp_tunic_with_rolled_cloth' or @id='mp_belted_leather_cuirass' or @id='mp_crude_leather_armor' or @id='mp_khuzait_lamellar_strapped' or @id='mp_reinforced_suede_armor']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_eastern_silk_clothing' or @id='mp_studded_leather_coat' or @id='mp_light_armor' or @id='mp_battania_mercenary_armor' or @id='mp_aserai_robe_c_chain' or @id='mp_short_padded_robe' or @id='mp_long_padded_robe' or @id='mp_desert_padded_cloth' or @id='mp_ringed_desert_armor' or @id='mp_battania_woodland_chainmail' or @id='mp_ranger_mail' or @id='mp_bandit_fur_b' or @id='mp_rough_fur_armor' or @id='mp_scale_armor' or @id='mp_empire_warrior_padded_armor_a' or @id='mp_empire_warrior_padded_armor_b' or @id='mp_nordic_sloven_leather' or @id='mp_nordic_sloven_over_mail' or @id='mp_decorated_nordic_hauberk' or @id='mp_empire_warrior_padded_armor_d' or @id='mp_eastern_studded_leather' or @id='mp_eastern_plated_leather' or @id='mp_leather_lamellar_armor' or @id='mp_empire_short_dress']|CraftedItem[@id='mp_eastern_silk_clothing' or @id='mp_studded_leather_coat' or @id='mp_light_armor' or @id='mp_battania_mercenary_armor' or @id='mp_aserai_robe_c_chain' or @id='mp_short_padded_robe' or @id='mp_long_padded_robe' or @id='mp_desert_padded_cloth' or @id='mp_ringed_desert_armor' or @id='mp_battania_woodland_chainmail' or @id='mp_ranger_mail' or @id='mp_bandit_fur_b' or @id='mp_rough_fur_armor' or @id='mp_scale_armor' or @id='mp_empire_warrior_padded_armor_a' or @id='mp_empire_warrior_padded_armor_b' or @id='mp_nordic_sloven_leather' or @id='mp_nordic_sloven_over_mail' or @id='mp_decorated_nordic_hauberk' or @id='mp_empire_warrior_padded_armor_d' or @id='mp_eastern_studded_leather' or @id='mp_eastern_plated_leather' or @id='mp_leather_lamellar_armor' or @id='mp_empire_short_dress']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_leather_strips_over_padded_robe' or @id='mp_studded_steppe_leather' or @id='mp_studded_leather_over_aketon' or @id='mp_eastern_stitched_leather_coat' or @id='mp_northern_leather_tabard' or @id='mp_aketon' or @id='mp_white_coat_over_mail' or @id='mp_leather_coat' or @id='mp_leather_coat_over_cloth' or @id='mp_padded_leather_shirt' or @id='mp_desert_scale_armor' or @id='mp_banded_leather_over_mail' or @id='mp_western_scale_mail' or @id='mp_vlandia_chainmail' or @id='mp_mail_shirt' or @id='mp_fur_skirt_with_tunic' or @id='mp_coat_of_plates_over_mail' or @id='mp_sturgian_fortified_armor' or @id='mp_battanian_chainmail_armor_d' or @id='mp_battanian_chainmail_armor_c' or @id='mp_veteran_mercenary_armor' or @id='mp_aserai_armor_02' or @id='mp_aserai_armor_02_b' or @id='mp_imperial_robes']|CraftedItem[@id='mp_leather_strips_over_padded_robe' or @id='mp_studded_steppe_leather' or @id='mp_studded_leather_over_aketon' or @id='mp_eastern_stitched_leather_coat' or @id='mp_northern_leather_tabard' or @id='mp_aketon' or @id='mp_white_coat_over_mail' or @id='mp_leather_coat' or @id='mp_leather_coat_over_cloth' or @id='mp_padded_leather_shirt' or @id='mp_desert_scale_armor' or @id='mp_banded_leather_over_mail' or @id='mp_western_scale_mail' or @id='mp_vlandia_chainmail' or @id='mp_mail_shirt' or @id='mp_fur_skirt_with_tunic' or @id='mp_coat_of_plates_over_mail' or @id='mp_sturgian_fortified_armor' or @id='mp_battanian_chainmail_armor_d' or @id='mp_battanian_chainmail_armor_c' or @id='mp_veteran_mercenary_armor' or @id='mp_aserai_armor_02' or @id='mp_aserai_armor_02_b' or @id='mp_imperial_robes']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_hauberk' or @id='mp_padded_cloth_with_strips' or @id='mp_empire_warrior_padded_armor_c' or @id='mp_fine_town_tunic' or @id='mp_imperial_lamellar_over_leather' or @id='mp_nordic_hauberk' or @id='mp_northern_coat_of_plates' or @id='mp_woven_leather_coat' or @id='mp_imperial_mail_over_stripped_leather' or @id='mp_battanian_chainmail_armor_a' or @id='mp_battania_light_armor_c' or @id='mp_aserai_scale_armor_on_cloth' or @id='mp_empire_legion_b' or @id='mp_empire_legion_a' or @id='mp_battania_light_armor_e' or @id='mp_battania_light_armor_d' or @id='mp_basic_imperial_leather_armor' or @id='mp_imperial_lamellar' or @id='mp_eastern_lamellar_armor' or @id='mp_eastern_plated_leather_vest' or @id='mp_brass_lamellar_over_mail' or @id='mp_desert_lamellar' or @id='mp_aserai_archer_armor' or @id='mp_aserai_horseman_armor']|CraftedItem[@id='mp_hauberk' or @id='mp_padded_cloth_with_strips' or @id='mp_empire_warrior_padded_armor_c' or @id='mp_fine_town_tunic' or @id='mp_imperial_lamellar_over_leather' or @id='mp_nordic_hauberk' or @id='mp_northern_coat_of_plates' or @id='mp_woven_leather_coat' or @id='mp_imperial_mail_over_stripped_leather' or @id='mp_battanian_chainmail_armor_a' or @id='mp_battania_light_armor_c' or @id='mp_aserai_scale_armor_on_cloth' or @id='mp_empire_legion_b' or @id='mp_empire_legion_a' or @id='mp_battania_light_armor_e' or @id='mp_battania_light_armor_d' or @id='mp_basic_imperial_leather_armor' or @id='mp_imperial_lamellar' or @id='mp_eastern_lamellar_armor' or @id='mp_eastern_plated_leather_vest' or @id='mp_brass_lamellar_over_mail' or @id='mp_desert_lamellar' or @id='mp_aserai_archer_armor' or @id='mp_aserai_horseman_armor']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_stitched_leather_over_mail' or @id='mp_desert_robe_over_mail' or @id='mp_heavy_skirt' or @id='mp_medium_skirt' or @id='mp_nordic_lamellar_vest' or @id='mp_nordic_lamellar_armor' or @id='mp_battania_noble_armor' or @id='mp_battanian_chainmail_armor_b' or @id='mp_battania_warlord_armor' or @id='mp_imperial_scale_armor' or @id='mp_lamellar_with_scale_skirt' or @id='mp_battanian_scale_armor_a' or @id='mp_battanian_scale_armor_b' or @id='mp_aserai_civil_d' or @id='mp_sturgian_chainmale_longsleeve' or @id='mp_sturgian_chainmale_shortsleeve' or @id='mp_sturgian_lamellar_base' or @id='mp_sturgian_lamellar_gambeson' or @id='mp_sturgian_lamellar_fortified' or @id='mp_sturgian_lamellar_gambeson_heavy' or @id='mp_sturgia_light_armor_a' or @id='mp_sturgia_light_armor_b' or @id='mp_sturgia_light_armor_c' or @id='mp_sturgia_light_armor_d']|CraftedItem[@id='mp_stitched_leather_over_mail' or @id='mp_desert_robe_over_mail' or @id='mp_heavy_skirt' or @id='mp_medium_skirt' or @id='mp_nordic_lamellar_vest' or @id='mp_nordic_lamellar_armor' or @id='mp_battania_noble_armor' or @id='mp_battanian_chainmail_armor_b' or @id='mp_battania_warlord_armor' or @id='mp_imperial_scale_armor' or @id='mp_lamellar_with_scale_skirt' or @id='mp_battanian_scale_armor_a' or @id='mp_battanian_scale_armor_b' or @id='mp_aserai_civil_d' or @id='mp_sturgian_chainmale_longsleeve' or @id='mp_sturgian_chainmale_shortsleeve' or @id='mp_sturgian_lamellar_base' or @id='mp_sturgian_lamellar_gambeson' or @id='mp_sturgian_lamellar_fortified' or @id='mp_sturgian_lamellar_gambeson_heavy' or @id='mp_sturgia_light_armor_a' or @id='mp_sturgia_light_armor_b' or @id='mp_sturgia_light_armor_c' or @id='mp_sturgia_light_armor_d']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_sturgia_light_armor_e' or @id='long_desert_robe' or @id='layered_robe' or @id='desert_robe' or @id='aserai_tunic_waistcoat' or @id='thick_sleeved_robe' or @id='aserai_villager_female_dress' or @id='fine_southern_dress' or @id='aserai_female_civil_a' or @id='aserai_female_civil_b' or @id='aserai_civil_a' or @id='aserai_civil_b' or @id='aserai_civil_c' or @id='aserai_civil_d' or @id='aserai_civil_e' or @id='aserai_civil_f' or @id='tassled_southern_robes' or @id='eastern_silk_clothing' or @id='short_padded_robe' or @id='desert_padded_cloth' or @id='studded_leather_coat' or @id='leather_strips_over_padded_robe' or @id='aserai_robe_c_chain' or @id='long_padded_robe']|CraftedItem[@id='mp_sturgia_light_armor_e' or @id='long_desert_robe' or @id='layered_robe' or @id='desert_robe' or @id='aserai_tunic_waistcoat' or @id='thick_sleeved_robe' or @id='aserai_villager_female_dress' or @id='fine_southern_dress' or @id='aserai_female_civil_a' or @id='aserai_female_civil_b' or @id='aserai_civil_a' or @id='aserai_civil_b' or @id='aserai_civil_c' or @id='aserai_civil_d' or @id='aserai_civil_e' or @id='aserai_civil_f' or @id='tassled_southern_robes' or @id='eastern_silk_clothing' or @id='short_padded_robe' or @id='desert_padded_cloth' or @id='studded_leather_coat' or @id='leather_strips_over_padded_robe' or @id='aserai_robe_c_chain' or @id='long_padded_robe']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='aserai_horseman_armor' or @id='ringed_desert_armor' or @id='aserai_archer_armor' or @id='desert_robe_over_mail' or @id='desert_lamellar' or @id='sturgia_cavalry_armor' or @id='desert_scale_armor' or @id='stitched_leather_over_mail' or @id='southern_lamellar_armor' or @id='aserai_armor_02' or @id='aserai_armor_02_b' or @id='aserai_scale_armor_on_cloth' or @id='aserai_full_scale_armor_on_chain' or @id='aserai_scale_armor_on_chain' or @id='aserai_chain_plate_armor_a' or @id='aserai_chain_plate_armor_b' or @id='aserai_chain_plate_armor_c' or @id='aserai_chain_plate_armor_d' or @id='aserai_brass_plate_a' or @id='aserai_brass_plate_b' or @id='baggy_trunks' or @id='armored_baggy_trunks' or @id='sleeveless_studded_fur_armor' or @id='studded_fur_armor']|CraftedItem[@id='aserai_horseman_armor' or @id='ringed_desert_armor' or @id='aserai_archer_armor' or @id='desert_robe_over_mail' or @id='desert_lamellar' or @id='sturgia_cavalry_armor' or @id='desert_scale_armor' or @id='stitched_leather_over_mail' or @id='southern_lamellar_armor' or @id='aserai_armor_02' or @id='aserai_armor_02_b' or @id='aserai_scale_armor_on_cloth' or @id='aserai_full_scale_armor_on_chain' or @id='aserai_scale_armor_on_chain' or @id='aserai_chain_plate_armor_a' or @id='aserai_chain_plate_armor_b' or @id='aserai_chain_plate_armor_c' or @id='aserai_chain_plate_armor_d' or @id='aserai_brass_plate_a' or @id='aserai_brass_plate_b' or @id='baggy_trunks' or @id='armored_baggy_trunks' or @id='sleeveless_studded_fur_armor' or @id='studded_fur_armor']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='burlap_waistcoat' or @id='battania_woodland_outfit' or @id='battania_dress_a' or @id='battania_dress_b' or @id='battania_dress_c' or @id='battania_civil_a' or @id='battania_civil_b' or @id='battania_civil_c' or @id='battania_female_civil_a' or @id='battania_female_civil_b' or @id='fur_armor_with_strap' or @id='fur_armor' or @id='long_fur_coat' or @id='highland_cloth' or @id='battanian_savage_armor' or @id='western_scale_mail' or @id='kilt_over_plated_leather' or @id='battania_woodland_chainmail' or @id='ranger_mail' or @id='battania_mercenary_armor' or @id='scale_armor' or @id='battanian_chainmail_armor_a' or @id='battanian_chainmail_armor_b' or @id='battanian_chainmail_armor_c']|CraftedItem[@id='burlap_waistcoat' or @id='battania_woodland_outfit' or @id='battania_dress_a' or @id='battania_dress_b' or @id='battania_dress_c' or @id='battania_civil_a' or @id='battania_civil_b' or @id='battania_civil_c' or @id='battania_female_civil_a' or @id='battania_female_civil_b' or @id='fur_armor_with_strap' or @id='fur_armor' or @id='long_fur_coat' or @id='highland_cloth' or @id='battanian_savage_armor' or @id='western_scale_mail' or @id='kilt_over_plated_leather' or @id='battania_woodland_chainmail' or @id='ranger_mail' or @id='battania_mercenary_armor' or @id='scale_armor' or @id='battanian_chainmail_armor_a' or @id='battanian_chainmail_armor_b' or @id='battanian_chainmail_armor_c']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='battanian_chainmail_armor_d' or @id='battania_noble_armor' or @id='battania_warlord_armor' or @id='battanian_scale_armor_a' or @id='battanian_scale_armor_b' or @id='battania_light_armor_a' or @id='battania_light_armor_b' or @id='battania_light_armor_c' or @id='battania_light_armor_d' or @id='battania_light_armor_e' or @id='battania_brass_plate_armor' or @id='steppe_armor' or @id='steppe_robe' or @id='studded_leather_waistcoat' or @id='khuzait_dress' or @id='khuzait_dress_b' or @id='steppe_dress' or @id='khuzait_civil_coat' or @id='khuzait_civil_coat_b' or @id='reinforced_suede_armor' or @id='studded_steppe_leather' or @id='belted_leather_cuirass' or @id='crude_leather_armor' or @id='khuzait_belt_leather']|CraftedItem[@id='battanian_chainmail_armor_d' or @id='battania_noble_armor' or @id='battania_warlord_armor' or @id='battanian_scale_armor_a' or @id='battanian_scale_armor_b' or @id='battania_light_armor_a' or @id='battania_light_armor_b' or @id='battania_light_armor_c' or @id='battania_light_armor_d' or @id='battania_light_armor_e' or @id='battania_brass_plate_armor' or @id='steppe_armor' or @id='steppe_robe' or @id='studded_leather_waistcoat' or @id='khuzait_dress' or @id='khuzait_dress_b' or @id='steppe_dress' or @id='khuzait_civil_coat' or @id='khuzait_civil_coat_b' or @id='reinforced_suede_armor' or @id='studded_steppe_leather' or @id='belted_leather_cuirass' or @id='crude_leather_armor' or @id='khuzait_belt_leather']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='khuzait_fortified_armor' or @id='khuzait_sturdy_armor' or @id='eastern_stitched_leather_coat' or @id='leather_lamellar_armor' or @id='studded_leather_over_aketon' or @id='eastern_lamellar_armor' or @id='khuzait_lamellar_strapped' or @id='eastern_plated_leather_vest' or @id='brass_lamellar_over_mail' or @id='eastern_plated_leather' or @id='khuzait_heavy_armor' or @id='sackcloth_tunic' or @id='cloth_tunic' or @id='long_hemp_tunic' or @id='long_woolen_tunic' or @id='vlandian_noble_woman_dress' or @id='vlandian_woman_dress' or @id='vlandian_corset_dress' or @id='monk_robe' or @id='padded_leather_shirt' or @id='padded_coat' or @id='leather_coat_over_cloth' or @id='gambeson_b' or @id='aketon']|CraftedItem[@id='khuzait_fortified_armor' or @id='khuzait_sturdy_armor' or @id='eastern_stitched_leather_coat' or @id='leather_lamellar_armor' or @id='studded_leather_over_aketon' or @id='eastern_lamellar_armor' or @id='khuzait_lamellar_strapped' or @id='eastern_plated_leather_vest' or @id='brass_lamellar_over_mail' or @id='eastern_plated_leather' or @id='khuzait_heavy_armor' or @id='sackcloth_tunic' or @id='cloth_tunic' or @id='long_hemp_tunic' or @id='long_woolen_tunic' or @id='vlandian_noble_woman_dress' or @id='vlandian_woman_dress' or @id='vlandian_corset_dress' or @id='monk_robe' or @id='padded_leather_shirt' or @id='padded_coat' or @id='leather_coat_over_cloth' or @id='gambeson_b' or @id='aketon']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='leather_coat' or @id='sleeveless_padded_short_coat' or @id='sleeveless_padded_coat' or @id='padded_short_coat' or @id='leather_scale_armor' or @id='woven_leather_vest' or @id='vlandia_chainmail' or @id='hauberk' or @id='white_coat_over_mail' or @id='red_coat_over_mail' or @id='veteran_mercenary_armor' or @id='mail_shirt' or @id='plated_leather_coat' or @id='coat_of_plates_over_mail' or @id='banded_leather_over_mail' or @id='northern_tunic' or @id='nordic_tunic' or @id='tundra_tunic' or @id='roughcloth_shortcoat' or @id='northern_dress' or @id='laced_dress' or @id='cut_dress' or @id='cut_dress_with_pouch' or @id='dress_with_overall']|CraftedItem[@id='leather_coat' or @id='sleeveless_padded_short_coat' or @id='sleeveless_padded_coat' or @id='padded_short_coat' or @id='leather_scale_armor' or @id='woven_leather_vest' or @id='vlandia_chainmail' or @id='hauberk' or @id='white_coat_over_mail' or @id='red_coat_over_mail' or @id='veteran_mercenary_armor' or @id='mail_shirt' or @id='plated_leather_coat' or @id='coat_of_plates_over_mail' or @id='banded_leather_over_mail' or @id='northern_tunic' or @id='nordic_tunic' or @id='tundra_tunic' or @id='roughcloth_shortcoat' or @id='northern_dress' or @id='laced_dress' or @id='cut_dress' or @id='cut_dress_with_pouch' or @id='dress_with_overall']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='plain_dress' or @id='heavy_nordic_tunic' or @id='light_tunic' or @id='fur_trimmed_tunic' or @id='fur_trimmed_short_tunic' or @id='decorated_short_tunic' or @id='sturgia_light_tunic' or @id='nordic_sloven_leather' or @id='heavy_nordic_coat' or @id='northern_padded_gambeson' or @id='northern_padded_cloth' or @id='nordic_padded_cloth' or @id='northern_leather_vest' or @id='stitched_leather_vest' or @id='nordic_sloven' or @id='layered_leather_tunic' or @id='northern_leather_tabard' or @id='northern_lamellar_armor' or @id='decorated_nordic_hauberk' or @id='nordic_sloven_over_mail' or @id='nordic_hauberk' or @id='leather_and_iron_plate_armor' or @id='northern_coat_of_plates' or @id='nordic_lamellar_armor']|CraftedItem[@id='plain_dress' or @id='heavy_nordic_tunic' or @id='light_tunic' or @id='fur_trimmed_tunic' or @id='fur_trimmed_short_tunic' or @id='decorated_short_tunic' or @id='sturgia_light_tunic' or @id='nordic_sloven_leather' or @id='heavy_nordic_coat' or @id='northern_padded_gambeson' or @id='northern_padded_cloth' or @id='nordic_padded_cloth' or @id='northern_leather_vest' or @id='stitched_leather_vest' or @id='nordic_sloven' or @id='layered_leather_tunic' or @id='northern_leather_tabard' or @id='northern_lamellar_armor' or @id='decorated_nordic_hauberk' or @id='nordic_sloven_over_mail' or @id='nordic_hauberk' or @id='leather_and_iron_plate_armor' or @id='northern_coat_of_plates' or @id='nordic_lamellar_armor']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='nordic_lamellar_vest' or @id='sturgian_fortified_armor' or @id='northern_brass_lamellar_over_mail' or @id='sturgian_lamellar_base' or @id='sturgian_lamellar_fortified' or @id='sturgian_chainmale_longsleeve' or @id='sturgian_chainmale_shortsleeve' or @id='sturgian_lamellar_gambeson_heavy' or @id='sturgian_lamellar_gambeson' or @id='peasant_costume' or @id='fine_town_tunic' or @id='hemp_tunic' or @id='tied_cloth_tunic' or @id='vlandian_dress' or @id='empire_dress' or @id='empire_dress_b' or @id='footmans_tunic' or @id='tunic_with_shoulder_pads' or @id='tunic_with_rolled_cloth' or @id='imperial_robes' or @id='padded_cloth_with_strips' or @id='leather_tunic' or @id='patched_gambeson' or @id='imperial_padded_cloth']|CraftedItem[@id='nordic_lamellar_vest' or @id='sturgian_fortified_armor' or @id='northern_brass_lamellar_over_mail' or @id='sturgian_lamellar_base' or @id='sturgian_lamellar_fortified' or @id='sturgian_chainmale_longsleeve' or @id='sturgian_chainmale_shortsleeve' or @id='sturgian_lamellar_gambeson_heavy' or @id='sturgian_lamellar_gambeson' or @id='peasant_costume' or @id='fine_town_tunic' or @id='hemp_tunic' or @id='tied_cloth_tunic' or @id='vlandian_dress' or @id='empire_dress' or @id='empire_dress_b' or @id='footmans_tunic' or @id='tunic_with_shoulder_pads' or @id='tunic_with_rolled_cloth' or @id='imperial_robes' or @id='padded_cloth_with_strips' or @id='leather_tunic' or @id='patched_gambeson' or @id='imperial_padded_cloth']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='khuzait_leather_stitched' or @id='empire_warrior_padded_armor_a' or @id='empire_warrior_padded_armor_c' or @id='empire_warrior_padded_armor_d' or @id='empire_warrior_padded_armor_e' or @id='empire_warrior_padded_armor_f' or @id='empire_warrior_padded_armor_g' or @id='eastern_studded_leather' or @id='basic_imperial_leather_armor' or @id='woven_leather_coat' or @id='empire_warrior_padded_armor_b' or @id='imperial_mail_over_stripped_leather' or @id='empire_horseman_armor' or @id='imperial_mail_over_leather' or @id='imperial_mail_vest' or @id='imperial_scale_armor' or @id='imperial_lamellar_over_leather' or @id='lamellar_with_scale_skirt' or @id='legionary_mail' or @id='imperial_lamellar' or @id='empire_legion_a' or @id='empire_legion_b' or @id='empire_plate_vest_armor' or @id='dummy_armor_min']|CraftedItem[@id='khuzait_leather_stitched' or @id='empire_warrior_padded_armor_a' or @id='empire_warrior_padded_armor_c' or @id='empire_warrior_padded_armor_d' or @id='empire_warrior_padded_armor_e' or @id='empire_warrior_padded_armor_f' or @id='empire_warrior_padded_armor_g' or @id='eastern_studded_leather' or @id='basic_imperial_leather_armor' or @id='woven_leather_coat' or @id='empire_warrior_padded_armor_b' or @id='imperial_mail_over_stripped_leather' or @id='empire_horseman_armor' or @id='imperial_mail_over_leather' or @id='imperial_mail_vest' or @id='imperial_scale_armor' or @id='imperial_lamellar_over_leather' or @id='lamellar_with_scale_skirt' or @id='legionary_mail' or @id='imperial_lamellar' or @id='empire_legion_a' or @id='empire_legion_b' or @id='empire_plate_vest_armor' or @id='dummy_armor_min']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='dummy_armor_lower_average' or @id='dummy_armor_higher_average' or @id='dummy_armor_max' or @id='burlap_sack_dress' or @id='tattered_rags' or @id='bandit_leather_water_flask' or @id='torn_bandit_clothes' or @id='bandit_envelope_dress_v1' or @id='bandit_envelope_dress_v2' or @id='bandit_fur_a' or @id='bandit_fur_b' or @id='empire_short_dress' or @id='fur_skirt' or @id='fur_skirt_with_tunic' or @id='ragged_robes' or @id='fur_waistcoat_over_tunic' or @id='sleeveless_fur_coat' or @id='fur_coat_over_tunic' or @id='bandit_gambeson' or @id='rough_fur_armor' or @id='padded_leather_overcoat' or @id='vlandia_bandit_a' or @id='vlandia_bandit_b' or @id='vlandia_bandit_c']|CraftedItem[@id='dummy_armor_lower_average' or @id='dummy_armor_higher_average' or @id='dummy_armor_max' or @id='burlap_sack_dress' or @id='tattered_rags' or @id='bandit_leather_water_flask' or @id='torn_bandit_clothes' or @id='bandit_envelope_dress_v1' or @id='bandit_envelope_dress_v2' or @id='bandit_fur_a' or @id='bandit_fur_b' or @id='empire_short_dress' or @id='fur_skirt' or @id='fur_skirt_with_tunic' or @id='ragged_robes' or @id='fur_waistcoat_over_tunic' or @id='sleeveless_fur_coat' or @id='fur_coat_over_tunic' or @id='bandit_gambeson' or @id='rough_fur_armor' or @id='padded_leather_overcoat' or @id='vlandia_bandit_a' or @id='vlandia_bandit_b' or @id='vlandia_bandit_c']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='rough_fur_over_chain' or @id='buckled_wildsman_armor' or @id='cloth_apron' or @id='half_apron' or @id='merchants_fur_coat' or @id='leather_apron' or @id='assassin_armor' or @id='aso_beggar_robe']|CraftedItem[@id='rough_fur_over_chain' or @id='buckled_wildsman_armor' or @id='cloth_apron' or @id='half_apron' or @id='merchants_fur_coat' or @id='leather_apron' or @id='assassin_armor' or @id='aso_beggar_robe']">
    <Item name="Spacer Utility Suit" mesh="clone_bodysuit" weight="2.3" appearance="1" Type="BodyArmor" value="120" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor body_armor="6" leg_armor="2" arm_armor="2" covers_body="true" covers_hands="false" covers_legs="false" modifier_group="cloth" material_type="Cloth" />
      </ItemComponent>
      <Flags Civilian="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_strapped_leather_bracers' or @id='mp_reinforced_leather_vambraces' or @id='mp_buttoned_leather_bracers' or @id='mp_decorated_imperial_gauntlets' or @id='mp_padded_vambrace' or @id='mp_leather_gloves' or @id='mp_reinforced_mail_mitten' or @id='mp_mail_mitten' or @id='mp_reinforced_padded_mitten' or @id='mp_padded_mitten' or @id='mp_woven_leather_bracers' or @id='mp_guarded_padded_vambrace' or @id='mp_eastern_wrapped_armguards' or @id='mp_rough_tied_bracers' or @id='mp_studded_leather_vambraces' or @id='mp_steppe_leather_vambraces' or @id='mp_armwraps' or @id='mp_studded_vambraces' or @id='mp_highland_gloves' or @id='mp_guarded_armwraps' or @id='mp_ragged_armwraps' or @id='mp_battania_noble_bracers' or @id='mp_lordly_mail_mitten' or @id='mp_northern_brass_bracers']|CraftedItem[@id='mp_strapped_leather_bracers' or @id='mp_reinforced_leather_vambraces' or @id='mp_buttoned_leather_bracers' or @id='mp_decorated_imperial_gauntlets' or @id='mp_padded_vambrace' or @id='mp_leather_gloves' or @id='mp_reinforced_mail_mitten' or @id='mp_mail_mitten' or @id='mp_reinforced_padded_mitten' or @id='mp_padded_mitten' or @id='mp_woven_leather_bracers' or @id='mp_guarded_padded_vambrace' or @id='mp_eastern_wrapped_armguards' or @id='mp_rough_tied_bracers' or @id='mp_studded_leather_vambraces' or @id='mp_steppe_leather_vambraces' or @id='mp_armwraps' or @id='mp_studded_vambraces' or @id='mp_highland_gloves' or @id='mp_guarded_armwraps' or @id='mp_ragged_armwraps' or @id='mp_battania_noble_bracers' or @id='mp_lordly_mail_mitten' or @id='mp_northern_brass_bracers']">
    <Item name="Spacer Utility Gloves" mesh="clone_cadet_gauntlets" weight="3" appearance="1" Type="HandArmor" is_merchandise="false" value="35">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor arm_armor="6" covers_hands="true" modifier_group="plate" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" UseTeamColor="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_northern_plated_gloves' or @id='mp_lamellar_plate_gauntlets' or @id='mp_eastern_plated_leather_vambraces' or @id='mp_battania_warlord_bracers' or @id='mp_plated_strip_gauntlets' or @id='mp_roughtied_leather_bracers' or @id='guarded_padded_vambrace' or @id='ragged_armwraps' or @id='armwraps' or @id='guarded_armwraps' or @id='rough_tied_bracers' or @id='buttoned_leather_bracers' or @id='strapped_leather_bracers' or @id='roughtied_leather_bracers' or @id='battania_noble_bracers' or @id='highland_gloves' or @id='battania_warlord_bracers' or @id='eastern_wrapped_armguards' or @id='steppe_leather_vambraces' or @id='studded_leather_vambraces' or @id='studded_vambraces' or @id='eastern_plated_leather_vambraces' or @id='mail_mitten' or @id='reinforced_mail_mitten']|CraftedItem[@id='mp_northern_plated_gloves' or @id='mp_lamellar_plate_gauntlets' or @id='mp_eastern_plated_leather_vambraces' or @id='mp_battania_warlord_bracers' or @id='mp_plated_strip_gauntlets' or @id='mp_roughtied_leather_bracers' or @id='guarded_padded_vambrace' or @id='ragged_armwraps' or @id='armwraps' or @id='guarded_armwraps' or @id='rough_tied_bracers' or @id='buttoned_leather_bracers' or @id='strapped_leather_bracers' or @id='roughtied_leather_bracers' or @id='battania_noble_bracers' or @id='highland_gloves' or @id='battania_warlord_bracers' or @id='eastern_wrapped_armguards' or @id='steppe_leather_vambraces' or @id='studded_leather_vambraces' or @id='studded_vambraces' or @id='eastern_plated_leather_vambraces' or @id='mail_mitten' or @id='reinforced_mail_mitten']">
    <Item name="Spacer Utility Gloves" mesh="clone_cadet_gauntlets" weight="3" appearance="1" Type="HandArmor" is_merchandise="false" value="35">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor arm_armor="6" covers_hands="true" modifier_group="plate" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" UseTeamColor="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='lordly_mail_mitten' or @id='mail_mitten_e' or @id='mail_mitten_f' or @id='mail_mitten_h' or @id='reinforced_leather_vambraces' or @id='khuzait_heavy_armor_bracer' or @id='northern_plated_gloves' or @id='northern_brass_bracers' or @id='woven_leather_bracers' or @id='padded_mitten' or @id='plated_strip_gauntlets' or @id='lamellar_plate_gauntlets' or @id='decorated_imperial_gauntlets' or @id='lordly_padded_mitten' or @id='reinforced_padded_mitten' or @id='leather_gloves' or @id='padded_vambrace']|CraftedItem[@id='lordly_mail_mitten' or @id='mail_mitten_e' or @id='mail_mitten_f' or @id='mail_mitten_h' or @id='reinforced_leather_vambraces' or @id='khuzait_heavy_armor_bracer' or @id='northern_plated_gloves' or @id='northern_brass_bracers' or @id='woven_leather_bracers' or @id='padded_mitten' or @id='plated_strip_gauntlets' or @id='lamellar_plate_gauntlets' or @id='decorated_imperial_gauntlets' or @id='lordly_padded_mitten' or @id='reinforced_padded_mitten' or @id='leather_gloves' or @id='padded_vambrace']">
    <Item name="Spacer Utility Gloves" mesh="clone_cadet_gauntlets" weight="3" appearance="1" Type="HandArmor" is_merchandise="false" value="35">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor arm_armor="6" covers_hands="true" modifier_group="plate" material_type="Plate" />
      </ItemComponent>
      <Flags Civilian="true" UseTeamColor="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_ragged_boots' or @id='mp_folded_town_boots' or @id='mp_decorated_imperial_boots' or @id='mp_strapped_shoes' or @id='mp_leather_cavalier_boots' or @id='mp_woven_leather_boots' or @id='mp_strapped_leather_boots' or @id='mp_leather_shoes' or @id='mp_empire_horseman_boots' or @id='mp_steppe_leather_boots' or @id='mp_eastern_leather_boots' or @id='mp_reinforced_suede_boots' or @id='mp_khuzait_curved_boots' or @id='mp_leather_boots' or @id='mp_wrapped_shoes' or @id='mp_fine_town_boots' or @id='mp_battania_fur_boots' or @id='mp_rough_tied_boots' or @id='mp_highland_leg_wrappings' or @id='mp_highland_boots' or @id='mp_wrapped_leather_boots' or @id='mp_battania_warlord_boots' or @id='mp_battania_woodland_boots' or @id='mp_mail_cavalier_boots']|CraftedItem[@id='mp_ragged_boots' or @id='mp_folded_town_boots' or @id='mp_decorated_imperial_boots' or @id='mp_strapped_shoes' or @id='mp_leather_cavalier_boots' or @id='mp_woven_leather_boots' or @id='mp_strapped_leather_boots' or @id='mp_leather_shoes' or @id='mp_empire_horseman_boots' or @id='mp_steppe_leather_boots' or @id='mp_eastern_leather_boots' or @id='mp_reinforced_suede_boots' or @id='mp_khuzait_curved_boots' or @id='mp_leather_boots' or @id='mp_wrapped_shoes' or @id='mp_fine_town_boots' or @id='mp_battania_fur_boots' or @id='mp_rough_tied_boots' or @id='mp_highland_leg_wrappings' or @id='mp_highland_boots' or @id='mp_wrapped_leather_boots' or @id='mp_battania_warlord_boots' or @id='mp_battania_woodland_boots' or @id='mp_mail_cavalier_boots']">
    <Item name="Spacer Utility Boots" mesh="clone_cadet_boots" weight="1.8" appearance="1" Type="LegArmor" value="45" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor leg_armor="6" covers_legs="true" modifier_group="leather" material_type="Leather" />
      </ItemComponent>
      <Flags Civilian="true" UseTeamColor="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_lamellar_plate_boots' or @id='mp_northern_plated_boots' or @id='mp_strapped_mail_chausses' or @id='mp_battania_leather_boots' or @id='mp_mail_chausses' or @id='mp_plated_strip_boots' or @id='southern_moccasins' or @id='wrapped_shoes' or @id='highland_leg_wrappings' or @id='rough_tied_boots' or @id='battania_leather_boots' or @id='battania_woodland_boots' or @id='battania_fur_boots' or @id='highland_boots' or @id='wrapped_leather_boots' or @id='belted_leather_boots' or @id='turndown_leather_boots' or @id='battania_warlord_boots' or @id='eastern_leather_boots' or @id='khuzait_curved_boots' or @id='woven_leather_boots' or @id='steppe_leather_boots' or @id='reinforced_suede_boots' or @id='leather_boots']|CraftedItem[@id='mp_lamellar_plate_boots' or @id='mp_northern_plated_boots' or @id='mp_strapped_mail_chausses' or @id='mp_battania_leather_boots' or @id='mp_mail_chausses' or @id='mp_plated_strip_boots' or @id='southern_moccasins' or @id='wrapped_shoes' or @id='highland_leg_wrappings' or @id='rough_tied_boots' or @id='battania_leather_boots' or @id='battania_woodland_boots' or @id='battania_fur_boots' or @id='highland_boots' or @id='wrapped_leather_boots' or @id='belted_leather_boots' or @id='turndown_leather_boots' or @id='battania_warlord_boots' or @id='eastern_leather_boots' or @id='khuzait_curved_boots' or @id='woven_leather_boots' or @id='steppe_leather_boots' or @id='reinforced_suede_boots' or @id='leather_boots']">
    <Item name="Spacer Utility Boots" mesh="clone_cadet_boots" weight="1.8" appearance="1" Type="LegArmor" value="45" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor leg_armor="6" covers_legs="true" modifier_group="leather" material_type="Leather" />
      </ItemComponent>
      <Flags Civilian="true" UseTeamColor="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mail_chausses' or @id='strapped_mail_chausses' or @id='leather_cavalier_boots' or @id='mail_cavalier_boots' or @id='sturgia_boots_a' or @id='sturgia_boots_b' or @id='sturgia_boots_c' or @id='sturgia_boots_d' or @id='northern_plated_boots' or @id='fine_town_boots' or @id='folded_town_boots' or @id='empire_horseman_boots' or @id='strapped_leather_boots' or @id='plated_strip_boots' or @id='decorated_imperial_boots' or @id='lamellar_plate_boots' or @id='ladys_shoe' or @id='leather_shoes' or @id='ragged_boots' or @id='strapped_shoes' or @id='assassin_boot']|CraftedItem[@id='mail_chausses' or @id='strapped_mail_chausses' or @id='leather_cavalier_boots' or @id='mail_cavalier_boots' or @id='sturgia_boots_a' or @id='sturgia_boots_b' or @id='sturgia_boots_c' or @id='sturgia_boots_d' or @id='northern_plated_boots' or @id='fine_town_boots' or @id='folded_town_boots' or @id='empire_horseman_boots' or @id='strapped_leather_boots' or @id='plated_strip_boots' or @id='decorated_imperial_boots' or @id='lamellar_plate_boots' or @id='ladys_shoe' or @id='leather_shoes' or @id='ragged_boots' or @id='strapped_shoes' or @id='assassin_boot']">
    <Item name="Spacer Utility Boots" mesh="clone_cadet_boots" weight="1.8" appearance="1" Type="LegArmor" value="45" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Armor leg_armor="6" covers_legs="true" modifier_group="leather" material_type="Leather" />
      </ItemComponent>
      <Flags Civilian="true" UseTeamColor="true" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='mp_hatchet_axe' or @id='mp_aserai_axe' or @id='mp_empire_axe' or @id='mp_empire_heavy_axe' or @id='mp_empire_battle_axe' or @id='mp_vlandian_billhook' or @id='mp_empire_long_twohandedaxe' or @id='mp_empire_short_twohandedaxe' or @id='mp_battania_woodcutters_axe' or @id='mp_aserai_twohanded_axe' or @id='mp_aserai_strong_twohanded_axe' or @id='mp_sturgia_axe' or @id='mp_sturgia_heavy_axe' or @id='mp_sturgia_noble_axe' or @id='mp_sturgia_cavalry_axe' or @id='mp_sturgia_twohanded_axe' or @id='mp_sturgia_long_twohanded_axe' or @id='mp_khuzait_light_axe' or @id='mp_khuzait_sichel' or @id='mp_sturgia_woodsplitter_axe' or @id='mp_vlandian_axe' or @id='mp_vlandian_bastard_axe' or @id='mp_battania_axe' or @id='mp_vlandian_halberd_lol']|CraftedItem[@id='mp_hatchet_axe' or @id='mp_aserai_axe' or @id='mp_empire_axe' or @id='mp_empire_heavy_axe' or @id='mp_empire_battle_axe' or @id='mp_vlandian_billhook' or @id='mp_empire_long_twohandedaxe' or @id='mp_empire_short_twohandedaxe' or @id='mp_battania_woodcutters_axe' or @id='mp_aserai_twohanded_axe' or @id='mp_aserai_strong_twohanded_axe' or @id='mp_sturgia_axe' or @id='mp_sturgia_heavy_axe' or @id='mp_sturgia_noble_axe' or @id='mp_sturgia_cavalry_axe' or @id='mp_sturgia_twohanded_axe' or @id='mp_sturgia_long_twohanded_axe' or @id='mp_khuzait_light_axe' or @id='mp_khuzait_sichel' or @id='mp_sturgia_woodsplitter_axe' or @id='mp_vlandian_axe' or @id='mp_vlandian_bastard_axe' or @id='mp_battania_axe' or @id='mp_vlandian_halberd_lol']">
    <CraftedItem name="BD-1 Cutter Vibro-Ax" crafting_template="SWSCTwoHandedAxe" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibroax_bd1_cutter_head" Type="Blade" scale_factor="100" />
        <Piece id="vibroax_bd1_cutter_shaft" Type="Handle" scale_factor="100" />
        <Piece id="vibroax_bd1_cutter_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='mp_test_axe' or @id='mp_test_twohandedaxe' or @id='mp_battanian_throwing_axe' or @id='mp_vlandian_throwing_axe' or @id='mp_vlandian_throwing_axe_extra' or @id='mp_sturgia_throwing_axe' or @id='mp_sturgia_throwing_axe_captain' or @id='mp_aserai_throwing_axe' or @id='execution_axe' or @id='aserai_axe_2_t2_blunt' or @id='battania_2haxe_1_t2_blunt' or @id='sturgia_axe_2_t2_blunt' or @id='northern_throwing_axe_1_t1_blunt' or @id='peasant_pickaxe_1_t1' or @id='peasant_hatchet_1_t1' or @id='peasant_sickle_1_t1' or @id='peasant_2haxe_1_t1' or @id='black_heart_2haxe_t3' or @id='avalanche_2haxe' or @id='aserai_axe_1_t2' or @id='aserai_axe_2_t2' or @id='sturgia_axe_2_t2' or @id='battania_axe_1_t2' or @id='small_spurred_axe_t2']|CraftedItem[@id='mp_test_axe' or @id='mp_test_twohandedaxe' or @id='mp_battanian_throwing_axe' or @id='mp_vlandian_throwing_axe' or @id='mp_vlandian_throwing_axe_extra' or @id='mp_sturgia_throwing_axe' or @id='mp_sturgia_throwing_axe_captain' or @id='mp_aserai_throwing_axe' or @id='execution_axe' or @id='aserai_axe_2_t2_blunt' or @id='battania_2haxe_1_t2_blunt' or @id='sturgia_axe_2_t2_blunt' or @id='northern_throwing_axe_1_t1_blunt' or @id='peasant_pickaxe_1_t1' or @id='peasant_hatchet_1_t1' or @id='peasant_sickle_1_t1' or @id='peasant_2haxe_1_t1' or @id='black_heart_2haxe_t3' or @id='avalanche_2haxe' or @id='aserai_axe_1_t2' or @id='aserai_axe_2_t2' or @id='sturgia_axe_2_t2' or @id='battania_axe_1_t2' or @id='small_spurred_axe_t2']">
    <CraftedItem name="BD-1 Cutter Vibro-Ax" crafting_template="SWSCTwoHandedAxe" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibroax_bd1_cutter_head" Type="Blade" scale_factor="100" />
        <Piece id="vibroax_bd1_cutter_shaft" Type="Handle" scale_factor="100" />
        <Piece id="vibroax_bd1_cutter_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='southern_small_axe_t2' or @id='small_bit_axe_t2' or @id='northern_battle_axe_t3' or @id='vlandia_axe_1_t3' or @id='sturgia_axe_3_t3' or @id='imperial_axe_t3' or @id='woodland_axe_t3' or @id='tzkurion_axe_t3' or @id='large_franziskaa_axe_t3' or @id='vlandia_axe_2_t4' or @id='sturgia_axe_4_t4' or @id='battania_axe_2_t4' or @id='bamboo_axe_t4' or @id='battle_axe_t4' or @id='sturgia_axe_5_t5' or @id='battania_axe_3_t5' or @id='battania_2haxe_1_t2' or @id='simple_sparth_axe_t2' or @id='aserai_2haxe_2_t3' or @id='aserai_2haxe_1_t3' or @id='bearded_axe_t3' or @id='northern_axe_t3' or @id='vlandia_2haxe_1_t4' or @id='aserai_2haxe_2_t4']|CraftedItem[@id='southern_small_axe_t2' or @id='small_bit_axe_t2' or @id='northern_battle_axe_t3' or @id='vlandia_axe_1_t3' or @id='sturgia_axe_3_t3' or @id='imperial_axe_t3' or @id='woodland_axe_t3' or @id='tzkurion_axe_t3' or @id='large_franziskaa_axe_t3' or @id='vlandia_axe_2_t4' or @id='sturgia_axe_4_t4' or @id='battania_axe_2_t4' or @id='bamboo_axe_t4' or @id='battle_axe_t4' or @id='sturgia_axe_5_t5' or @id='battania_axe_3_t5' or @id='battania_2haxe_1_t2' or @id='simple_sparth_axe_t2' or @id='aserai_2haxe_2_t3' or @id='aserai_2haxe_1_t3' or @id='bearded_axe_t3' or @id='northern_axe_t3' or @id='vlandia_2haxe_1_t4' or @id='aserai_2haxe_2_t4']">
    <CraftedItem name="BD-1 Cutter Vibro-Ax" crafting_template="SWSCTwoHandedAxe" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibroax_bd1_cutter_head" Type="Blade" scale_factor="100" />
        <Piece id="vibroax_bd1_cutter_shaft" Type="Handle" scale_factor="100" />
        <Piece id="vibroax_bd1_cutter_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='sturgia_2haxe_1_t4' or @id='hooked_axe_t4' or @id='aserai_2haxe_3_t5' or @id='sturgia_2haxe_2_t5' or @id='highland_throwing_axe_1_t2' or @id='southern_throwing_axe_1_t4' or @id='northern_throwing_axe_1_t1' or @id='woodland_throwing_axe_1_t1' or @id='western_throwing_axe_1_t1']|CraftedItem[@id='sturgia_2haxe_1_t4' or @id='hooked_axe_t4' or @id='aserai_2haxe_3_t5' or @id='sturgia_2haxe_2_t5' or @id='highland_throwing_axe_1_t2' or @id='southern_throwing_axe_1_t4' or @id='northern_throwing_axe_1_t1' or @id='woodland_throwing_axe_1_t1' or @id='western_throwing_axe_1_t1']">
    <CraftedItem name="BD-1 Cutter Vibro-Ax" crafting_template="SWSCTwoHandedAxe" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibroax_bd1_cutter_head" Type="Blade" scale_factor="100" />
        <Piece id="vibroax_bd1_cutter_shaft" Type="Handle" scale_factor="100" />
        <Piece id="vibroax_bd1_cutter_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='mp_vlandian_sickle' or @id='mp_vlandian_pick_axe' or @id='mp_aserai_pike' or @id='mp_vlandian_pike' or @id='mp_khuzait_pike' or @id='mp_battania_pike' or @id='mp_test_pike' or @id='mp_vlandian_short_sword' or @id='mp_empire_pugio' or @id='mp_empire_gladius' or @id='mp_sturgia_northern_sword' or @id='mp_sturgia_sword' or @id='mp_sturgia_cavalry_sword' or @id='mp_vlandia_cavalry_sword' or @id='mp_vlandian_arming_sword' or @id='mp_khuzait_sabre' or @id='mp_khuzait_heavy_sabre' or @id='mp_khuzait_cavalry_sabre' or @id='mp_empire_spatha' or @id='mp_empire_long_spatha' or @id='mp_empire_paramerion' or @id='mp_empire_long_paramerion' or @id='mp_aserai_sword' or @id='mp_aserai_ranger_sword']|CraftedItem[@id='mp_vlandian_sickle' or @id='mp_vlandian_pick_axe' or @id='mp_aserai_pike' or @id='mp_vlandian_pike' or @id='mp_khuzait_pike' or @id='mp_battania_pike' or @id='mp_test_pike' or @id='mp_vlandian_short_sword' or @id='mp_empire_pugio' or @id='mp_empire_gladius' or @id='mp_sturgia_northern_sword' or @id='mp_sturgia_sword' or @id='mp_sturgia_cavalry_sword' or @id='mp_vlandia_cavalry_sword' or @id='mp_vlandian_arming_sword' or @id='mp_khuzait_sabre' or @id='mp_khuzait_heavy_sabre' or @id='mp_khuzait_cavalry_sabre' or @id='mp_empire_spatha' or @id='mp_empire_long_spatha' or @id='mp_empire_paramerion' or @id='mp_empire_long_paramerion' or @id='mp_aserai_sword' or @id='mp_aserai_ranger_sword']">
    <CraftedItem name="Ancient Vibrosword" crafting_template="Vibrosword" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibrosword_ancient_blade" Type="Blade" scale_factor="100" />
        <Piece id="vibrosword_ancient_guard" Type="Guard" scale_factor="100" />
        <Piece id="vibrosword_ancient_handle" Type="Handle" scale_factor="100" />
        <Piece id="vibrosword_ancient_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='mp_aserai_fast_sword' or @id='mp_vlandia_fast_sword' or @id='mp_aserai_curved_long_sword' or @id='mp_aserai_noble_curved_long_sword' or @id='mp_vlandian_long_sword' or @id='mp_vlandian_two_handed_sword' or @id='mp_aserai_two_handed_sword' or @id='mp_vlandian_noble_two_handed_sword' or @id='mp_western_bastard_sword' or @id='mp_vlandian_noble_bastard_sword' or @id='mp_battania_short_sword' or @id='mp_battania_cavalry_sword' or @id='mp_battania_long_sword' or @id='mp_battania_noble_sword' or @id='mp_battania_cleaver' or @id='mp_battania_bastard_sword' or @id='mp_battania_falx' or @id='mp_battania_long_falx' or @id='mp_battania_polearm_falx' or @id='mp_battania_two_handed_sword' or @id='mp_battania_noble_two_handed_sword' or @id='mp_test_sword' or @id='mp_test_twohandedsword' or @id='mp_sturgia_harpoon']|CraftedItem[@id='mp_aserai_fast_sword' or @id='mp_vlandia_fast_sword' or @id='mp_aserai_curved_long_sword' or @id='mp_aserai_noble_curved_long_sword' or @id='mp_vlandian_long_sword' or @id='mp_vlandian_two_handed_sword' or @id='mp_aserai_two_handed_sword' or @id='mp_vlandian_noble_two_handed_sword' or @id='mp_western_bastard_sword' or @id='mp_vlandian_noble_bastard_sword' or @id='mp_battania_short_sword' or @id='mp_battania_cavalry_sword' or @id='mp_battania_long_sword' or @id='mp_battania_noble_sword' or @id='mp_battania_cleaver' or @id='mp_battania_bastard_sword' or @id='mp_battania_falx' or @id='mp_battania_long_falx' or @id='mp_battania_polearm_falx' or @id='mp_battania_two_handed_sword' or @id='mp_battania_noble_two_handed_sword' or @id='mp_test_sword' or @id='mp_test_twohandedsword' or @id='mp_sturgia_harpoon']">
    <CraftedItem name="Ancient Vibrosword" crafting_template="Vibrosword" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibrosword_ancient_blade" Type="Blade" scale_factor="100" />
        <Piece id="vibrosword_ancient_guard" Type="Guard" scale_factor="100" />
        <Piece id="vibrosword_ancient_handle" Type="Handle" scale_factor="100" />
        <Piece id="vibrosword_ancient_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='mp_sturgia_harpoon_extra' or @id='mp_sturgia_harpoon_strong' or @id='mp_sturgia_harpoon_captain' or @id='mp_sturgia_harpoon_extra_captain' or @id='mp_sturgia_harpoon_strong_captain' or @id='mp_javelin' or @id='mp_javelin_extraammo' or @id='mp_javelin_captain' or @id='mp_javelin_extraammo_captain' or @id='mp_empire_javelin' or @id='mp_empire_javelin_captain' or @id='mp_light_javelin' or @id='mp_plumbata' or @id='mp_jereed' or @id='mp_jereed_extra' or @id='mp_jereed_captain' or @id='mp_jereed_extra_captain' or @id='mp_battania_javelin' or @id='mp_battania_javelin_extra' or @id='mp_battania_javelin_captain' or @id='mp_battania_javelin_extra_captain' or @id='aserai_sword_1_t2_blunt' or @id='aserai_sword_2_t2_blunt' or @id='desert_throwing_knife_blunt']|CraftedItem[@id='mp_sturgia_harpoon_extra' or @id='mp_sturgia_harpoon_strong' or @id='mp_sturgia_harpoon_captain' or @id='mp_sturgia_harpoon_extra_captain' or @id='mp_sturgia_harpoon_strong_captain' or @id='mp_javelin' or @id='mp_javelin_extraammo' or @id='mp_javelin_captain' or @id='mp_javelin_extraammo_captain' or @id='mp_empire_javelin' or @id='mp_empire_javelin_captain' or @id='mp_light_javelin' or @id='mp_plumbata' or @id='mp_jereed' or @id='mp_jereed_extra' or @id='mp_jereed_captain' or @id='mp_jereed_extra_captain' or @id='mp_battania_javelin' or @id='mp_battania_javelin_extra' or @id='mp_battania_javelin_captain' or @id='mp_battania_javelin_extra_captain' or @id='aserai_sword_1_t2_blunt' or @id='aserai_sword_2_t2_blunt' or @id='desert_throwing_knife_blunt']">
    <CraftedItem name="Ancient Vibrosword" crafting_template="Vibrosword" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibrosword_ancient_blade" Type="Blade" scale_factor="100" />
        <Piece id="vibrosword_ancient_guard" Type="Guard" scale_factor="100" />
        <Piece id="vibrosword_ancient_handle" Type="Handle" scale_factor="100" />
        <Piece id="vibrosword_ancient_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='eastern_javelin_1_t2_blunt' or @id='battania_2hsword_1_t2_blunt' or @id='battania_sword_1_t2_blunt' or @id='empire_sword_1_t2_blunt' or @id='western_javelin_1_t2_blunt' or @id='khuzait_sword_1_t2_blunt' or @id='vlandia_sword_1_t2_blunt' or @id='sturgia_sword_1_t2_blunt' or @id='wooden_sword_t1' or @id='wooden_sword_t2' or @id='wooden_2hsword_t1' or @id='winds_fury_sword_t3' or @id='tyrhung_sword_t3' or @id='the_scalpel_sword_t3' or @id='dawnbreaker_sword_t3' or @id='ambassador_sword_t3' or @id='early_retirement_2hsword_t3' or @id='reaper_falx' or @id='justicier_2hsword' or @id='sentinel_2hsword' or @id='simple_pike_t2' or @id='military_fork_pike_t3' or @id='thamaskene_pike_t4' or @id='fine_pike_t4']|CraftedItem[@id='eastern_javelin_1_t2_blunt' or @id='battania_2hsword_1_t2_blunt' or @id='battania_sword_1_t2_blunt' or @id='empire_sword_1_t2_blunt' or @id='western_javelin_1_t2_blunt' or @id='khuzait_sword_1_t2_blunt' or @id='vlandia_sword_1_t2_blunt' or @id='sturgia_sword_1_t2_blunt' or @id='wooden_sword_t1' or @id='wooden_sword_t2' or @id='wooden_2hsword_t1' or @id='winds_fury_sword_t3' or @id='tyrhung_sword_t3' or @id='the_scalpel_sword_t3' or @id='dawnbreaker_sword_t3' or @id='ambassador_sword_t3' or @id='early_retirement_2hsword_t3' or @id='reaper_falx' or @id='justicier_2hsword' or @id='sentinel_2hsword' or @id='simple_pike_t2' or @id='military_fork_pike_t3' or @id='thamaskene_pike_t4' or @id='fine_pike_t4']">
    <CraftedItem name="Ancient Vibrosword" crafting_template="Vibrosword" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibrosword_ancient_blade" Type="Blade" scale_factor="100" />
        <Piece id="vibrosword_ancient_guard" Type="Guard" scale_factor="100" />
        <Piece id="vibrosword_ancient_handle" Type="Handle" scale_factor="100" />
        <Piece id="vibrosword_ancient_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='vlandia_pike_1_t5' or @id='vlandia_sword_1_t2' or @id='empire_sword_1_t2' or @id='aserai_sword_1_t2' or @id='aserai_sword_2_t2' or @id='khuzait_sword_1_t2' or @id='sturgia_sword_1_t2' or @id='battania_sword_1_t2' or @id='falchion_sword_t2' or @id='simple_sabre_sword_t2' or @id='simple_back_sword_t2' or @id='iron_spatha_sword_t2' or @id='vlandia_sword_2_t3' or @id='empire_sword_2_t3' or @id='empire_sword_3_t3' or @id='aserai_sword_3_t3' or @id='khuzait_sword_2_t3' or @id='khuzait_sword_3_t3' or @id='sturgia_sword_2_t3' or @id='sturgia_sword_3_t3' or @id='battania_sword_2_t3' or @id='battania_sword_3_t3' or @id='star_falchion_sword_t3' or @id='broad_falchion_sword_t3']|CraftedItem[@id='vlandia_pike_1_t5' or @id='vlandia_sword_1_t2' or @id='empire_sword_1_t2' or @id='aserai_sword_1_t2' or @id='aserai_sword_2_t2' or @id='khuzait_sword_1_t2' or @id='sturgia_sword_1_t2' or @id='battania_sword_1_t2' or @id='falchion_sword_t2' or @id='simple_sabre_sword_t2' or @id='simple_back_sword_t2' or @id='iron_spatha_sword_t2' or @id='vlandia_sword_2_t3' or @id='empire_sword_2_t3' or @id='empire_sword_3_t3' or @id='aserai_sword_3_t3' or @id='khuzait_sword_2_t3' or @id='khuzait_sword_3_t3' or @id='sturgia_sword_2_t3' or @id='sturgia_sword_3_t3' or @id='battania_sword_2_t3' or @id='battania_sword_3_t3' or @id='star_falchion_sword_t3' or @id='broad_falchion_sword_t3']">
    <CraftedItem name="Ancient Vibrosword" crafting_template="Vibrosword" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibrosword_ancient_blade" Type="Blade" scale_factor="100" />
        <Piece id="vibrosword_ancient_guard" Type="Guard" scale_factor="100" />
        <Piece id="vibrosword_ancient_handle" Type="Handle" scale_factor="100" />
        <Piece id="vibrosword_ancient_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='broad_ild_sword_t3' or @id='short_sword_t3' or @id='narrow_sword_t3' or @id='cleaver_sword_t3' or @id='vlandia_sword_3_t4' or @id='vlandia_sword_4_t4' or @id='empire_sword_4_t4' or @id='empire_sword_5_t4' or @id='aserai_sword_4_t4' or @id='aserai_sword_5_t4' or @id='aserai_sword_6_t4' or @id='khuzait_sword_4_t4' or @id='khuzait_sword_5_t4' or @id='sturgia_sword_4_t4' or @id='sturgia_sword_5_t4' or @id='battania_sword_4_t4' or @id='pointed_falchion_sword_t4' or @id='ridged_sabre_sword_t4' or @id='broad_arming_sword_t4' or @id='desert_long_sword_t4' or @id='vlandia_sword_5_t5' or @id='empire_sword_6_t5' or @id='empire_sword_7_t2' or @id='aserai_sword_7_t5']|CraftedItem[@id='broad_ild_sword_t3' or @id='short_sword_t3' or @id='narrow_sword_t3' or @id='cleaver_sword_t3' or @id='vlandia_sword_3_t4' or @id='vlandia_sword_4_t4' or @id='empire_sword_4_t4' or @id='empire_sword_5_t4' or @id='aserai_sword_4_t4' or @id='aserai_sword_5_t4' or @id='aserai_sword_6_t4' or @id='khuzait_sword_4_t4' or @id='khuzait_sword_5_t4' or @id='sturgia_sword_4_t4' or @id='sturgia_sword_5_t4' or @id='battania_sword_4_t4' or @id='pointed_falchion_sword_t4' or @id='ridged_sabre_sword_t4' or @id='broad_arming_sword_t4' or @id='desert_long_sword_t4' or @id='vlandia_sword_5_t5' or @id='empire_sword_6_t5' or @id='empire_sword_7_t2' or @id='aserai_sword_7_t5']">
    <CraftedItem name="Ancient Vibrosword" crafting_template="Vibrosword" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibrosword_ancient_blade" Type="Blade" scale_factor="100" />
        <Piece id="vibrosword_ancient_guard" Type="Guard" scale_factor="100" />
        <Piece id="vibrosword_ancient_handle" Type="Handle" scale_factor="100" />
        <Piece id="vibrosword_ancient_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='sturgia_sword_5_t5' or @id='battania_sword_5_t5' or @id='vlandia_noble_sword_1_t5' or @id='vlandia_noble_sword_2_t5' or @id='vlandia_noble_sword_3_t5' or @id='vlandia_noble_sword_4_t5' or @id='empire_noble_sword_1_t5' or @id='empire_noble_sword_2_t5' or @id='empire_noble_sword_3_t5' or @id='aserai_noble_sword_1_t5' or @id='aserai_noble_sword_2_t5' or @id='aserai_noble_sword_3_t5' or @id='aserai_noble_sword_4_t5' or @id='khuzait_noble_sword_1_t5' or @id='khuzait_noble_sword_2_t5' or @id='khuzait_noble_sword_3_t5' or @id='sturgia_noble_sword_1_t5' or @id='sturgia_noble_sword_2_t5' or @id='sturgia_noble_sword_3_t5' or @id='sturgia_noble_sword_4_t5' or @id='battania_noble_sword_1_t5' or @id='battania_noble_sword_2_t5' or @id='battania_noble_sword_3_t5' or @id='battania_2hsword_1_t2']|CraftedItem[@id='sturgia_sword_5_t5' or @id='battania_sword_5_t5' or @id='vlandia_noble_sword_1_t5' or @id='vlandia_noble_sword_2_t5' or @id='vlandia_noble_sword_3_t5' or @id='vlandia_noble_sword_4_t5' or @id='empire_noble_sword_1_t5' or @id='empire_noble_sword_2_t5' or @id='empire_noble_sword_3_t5' or @id='aserai_noble_sword_1_t5' or @id='aserai_noble_sword_2_t5' or @id='aserai_noble_sword_3_t5' or @id='aserai_noble_sword_4_t5' or @id='khuzait_noble_sword_1_t5' or @id='khuzait_noble_sword_2_t5' or @id='khuzait_noble_sword_3_t5' or @id='sturgia_noble_sword_1_t5' or @id='sturgia_noble_sword_2_t5' or @id='sturgia_noble_sword_3_t5' or @id='sturgia_noble_sword_4_t5' or @id='battania_noble_sword_1_t5' or @id='battania_noble_sword_2_t5' or @id='battania_noble_sword_3_t5' or @id='battania_2hsword_1_t2']">
    <CraftedItem name="Ancient Vibrosword" crafting_template="Vibrosword" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibrosword_ancient_blade" Type="Blade" scale_factor="100" />
        <Piece id="vibrosword_ancient_guard" Type="Guard" scale_factor="100" />
        <Piece id="vibrosword_ancient_handle" Type="Handle" scale_factor="100" />
        <Piece id="vibrosword_ancient_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='bastard_sword_t2' or @id='battania_2hsword_2_t3' or @id='battania_2hsword_3_t3' or @id='cleaver_2hsword_t3' or @id='western_2hsword_t3' or @id='kaskara_2hsword_t3' or @id='battania_2hsword_4_t4' or @id='battania_2hsword_6' or @id='northern_2hsword_t4' or @id='battania_2hsword_5_t4' or @id='western_2hsword_t4' or @id='ridged_2hsword_t4' or @id='war_razor_2hsword_t4' or @id='southern_broad_2hsword_t4' or @id='battania_2hsword_5_t5' or @id='vlandia_2hsword_1_t5' or @id='vlandia_2hsword_2_t5' or @id='western_javelin_1_t2' or @id='northern_javelin_1_t2' or @id='eastern_javelin_1_t2' or @id='western_javelin_2_t3' or @id='generic_javelin_1_t3' or @id='northern_javelin_2_t3' or @id='eastern_javelin_2_t3']|CraftedItem[@id='bastard_sword_t2' or @id='battania_2hsword_2_t3' or @id='battania_2hsword_3_t3' or @id='cleaver_2hsword_t3' or @id='western_2hsword_t3' or @id='kaskara_2hsword_t3' or @id='battania_2hsword_4_t4' or @id='battania_2hsword_6' or @id='northern_2hsword_t4' or @id='battania_2hsword_5_t4' or @id='western_2hsword_t4' or @id='ridged_2hsword_t4' or @id='war_razor_2hsword_t4' or @id='southern_broad_2hsword_t4' or @id='battania_2hsword_5_t5' or @id='vlandia_2hsword_1_t5' or @id='vlandia_2hsword_2_t5' or @id='western_javelin_1_t2' or @id='northern_javelin_1_t2' or @id='eastern_javelin_1_t2' or @id='western_javelin_2_t3' or @id='generic_javelin_1_t3' or @id='northern_javelin_2_t3' or @id='eastern_javelin_2_t3']">
    <CraftedItem name="Ancient Vibrosword" crafting_template="Vibrosword" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibrosword_ancient_blade" Type="Blade" scale_factor="100" />
        <Piece id="vibrosword_ancient_guard" Type="Guard" scale_factor="100" />
        <Piece id="vibrosword_ancient_handle" Type="Handle" scale_factor="100" />
        <Piece id="vibrosword_ancient_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
  <xsl:template match="Item[@id='western_javelin_3_t4' or @id='northern_javelin_3_t4' or @id='eastern_javelin_3_t4' or @id='lowland_throwing_knife' or @id='leafblade_throwing_knife' or @id='desert_throwing_knife' or @id='celtic_throwing_dagger' or @id='empire_throwingknife_t5' or @id='aso_beggar_sword']|CraftedItem[@id='western_javelin_3_t4' or @id='northern_javelin_3_t4' or @id='eastern_javelin_3_t4' or @id='lowland_throwing_knife' or @id='leafblade_throwing_knife' or @id='desert_throwing_knife' or @id='celtic_throwing_dagger' or @id='empire_throwingknife_t5' or @id='aso_beggar_sword']">
    <CraftedItem name="Ancient Vibrosword" crafting_template="Vibrosword" is_merchandise="false">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <Pieces>
        <Piece id="vibrosword_ancient_blade" Type="Blade" scale_factor="100" />
        <Piece id="vibrosword_ancient_guard" Type="Guard" scale_factor="100" />
        <Piece id="vibrosword_ancient_handle" Type="Handle" scale_factor="100" />
        <Piece id="vibrosword_ancient_pommel" Type="Pommel" scale_factor="100" />
      </Pieces>
    </CraftedItem>
  </xsl:template>
</xsl:stylesheet>