<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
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
</xsl:stylesheet>