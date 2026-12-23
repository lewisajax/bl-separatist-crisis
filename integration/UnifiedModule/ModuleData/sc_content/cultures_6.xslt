<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ransom_broker_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ransom_broker_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangleader_bodyguard_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangleader_bodyguard_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.merchant_notary_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_merchant_notary_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.artisan_notary_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_artisan_notary_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.preacher_notary_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_preacher_notary_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.rural_notable_notary_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_rural_notable_notary_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_infant_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_infant_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_child_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_child_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townsman_teenager_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townsman_teenager_battania</xsl:attribute>
  </xsl:template>
</xsl:stylesheet>