<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.empire']">
    <xsl:attribute name="culture">Culture.republic</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.aserai']">
    <xsl:attribute name="culture">Culture.hutt</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.sturgia']">
    <xsl:attribute name="culture">Culture.new_mandalorians</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.vlandia']">
    <xsl:attribute name="culture">Culture.new_mandalorians</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.battania']">
    <xsl:attribute name="culture">Culture.neutral_systems</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.khuzait']">
    <xsl:attribute name="culture">Culture.hutt</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.nord']">
    <xsl:attribute name="culture">Culture.new_mandalorians</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.vakken']">
    <xsl:attribute name="culture">Culture.republic</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.darshi']">
    <xsl:attribute name="culture">Culture.hutt</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.sea_raiders']">
    <xsl:attribute name="culture">Culture.quarren_raiders</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.mountain_bandits']">
    <xsl:attribute name="culture">Culture.weequay_pirates</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.forest_bandits']">
    <xsl:attribute name="culture">Culture.weequay_pirates</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.desert_bandits']">
    <xsl:attribute name="culture">Culture.zygerrian_slavers</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.steppe_bandits']">
    <xsl:attribute name="culture">Culture.trandoshan_slavers</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.neutral_culture']">
    <xsl:attribute name="culture">Culture.republic</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.separatistalliance']">
    <xsl:attribute name="culture">Culture.separatist</xsl:attribute>
  </xsl:template>
  <xsl:template match="@culture[.='Culture.neutral_faction']">
    <xsl:attribute name="culture">Culture.neutral_systems</xsl:attribute>
  </xsl:template>
</xsl:stylesheet>