<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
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
</xsl:stylesheet>