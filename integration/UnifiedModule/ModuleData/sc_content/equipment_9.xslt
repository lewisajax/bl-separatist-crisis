<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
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
</xsl:stylesheet>