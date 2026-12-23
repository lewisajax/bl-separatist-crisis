<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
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
</xsl:stylesheet>