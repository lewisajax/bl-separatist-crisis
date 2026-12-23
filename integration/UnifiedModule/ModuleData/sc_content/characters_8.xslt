<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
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
</xsl:stylesheet>