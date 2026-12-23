<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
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
</xsl:stylesheet>