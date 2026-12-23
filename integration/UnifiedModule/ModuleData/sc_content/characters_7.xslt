<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_keeper']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_keeper</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.shop_worker_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_shop_worker_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavernkeeper_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavernkeeper_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.taverngamehost_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_taverngamehost_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.musician_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_musician_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tavern_wench_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tavern_wench_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.armorer_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_armorer_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.horseMerchant_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_horseMerchant_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.beggar_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_beggar_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_beggar_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_beggar_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_beggar_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_beggar_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_beggar_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_beggar_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.female_beggar_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_female_beggar_vlandia</xsl:attribute>
  </xsl:template>
</xsl:stylesheet>