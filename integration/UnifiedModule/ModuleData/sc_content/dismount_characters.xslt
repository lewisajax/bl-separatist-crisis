<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="equipment[@slot='Horse' or @slot='HorseHarness']|Equipment[@slot='Horse' or @slot='HorseHarness']" />
  <xsl:template match="@default_group[.='Cavalry']">
    <xsl:attribute name="default_group">Infantry</xsl:attribute>
  </xsl:template>
  <xsl:template match="@default_group[.='HeavyCavalry']">
    <xsl:attribute name="default_group">Infantry</xsl:attribute>
  </xsl:template>
  <xsl:template match="@default_group[.='LightCavalry']">
    <xsl:attribute name="default_group">Infantry</xsl:attribute>
  </xsl:template>
  <xsl:template match="@default_group[.='HorseArcher']">
    <xsl:attribute name="default_group">Ranged</xsl:attribute>
  </xsl:template>
  <xsl:template match="@upgrade_requires|@upgrade_requires_item_from_category[.='horse' or .='war_horse' or .='noble_horse']" />
</xsl:stylesheet>