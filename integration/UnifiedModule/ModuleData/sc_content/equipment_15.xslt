<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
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
  <xsl:template match="@*[.='Culture.battania' or .='Culture.neutral_faction']">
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
  <xsl:template match="@*[.='Culture.separatistalliance']">
    <xsl:attribute name="{name()}">Culture.separatist</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='EquipmentRoster.default_stealth_equipment_roster']">
    <xsl:attribute name="{name()}">EquipmentRoster.sc_default_stealth_equipment_roster</xsl:attribute>
  </xsl:template>
</xsl:stylesheet>