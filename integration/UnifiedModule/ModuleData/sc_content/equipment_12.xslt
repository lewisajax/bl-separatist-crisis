<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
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
</xsl:stylesheet>