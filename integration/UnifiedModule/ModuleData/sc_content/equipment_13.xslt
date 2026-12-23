<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_artisan_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_artisan_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_artisan_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_artisan_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_headman_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_headman_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_headman_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_headman_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_battania_headman_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_battania_headman_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_merchant_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_merchant_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_0b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_0b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_1b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_1b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_1c']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_1c</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_2b']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_2b</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_notable_khuzait_4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_notable_khuzait_4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_gangleader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_gangleader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_gangleader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_gangleader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_gangleader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_gangleader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_rural_notable_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_rural_notable_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_rural_notable_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_rural_notable_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_artisan_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_artisan_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_artisan_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_artisan_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_artisan_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_artisan_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_headman_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_headman_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_headman_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_headman_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_khuzait_headman_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_khuzait_headman_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_skolderbrotva_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_skolderbrotva_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_skolderbrotva_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_skolderbrotva_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_skolderbrotva_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_skolderbrotva_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_skolderbrotva_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_skolderbrotva_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_ghilman_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_ghilman_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_ghilman_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_ghilman_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_ghilman_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_ghilman_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_ghilman_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_ghilman_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_legion_of_the_betrayed_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_legion_of_the_betrayed_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_legion_of_the_betrayed_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_legion_of_the_betrayed_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_company_of_the_boar_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_company_of_the_boar_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_company_of_the_boar_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_company_of_the_boar_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_company_of_the_boar_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_company_of_the_boar_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_company_of_the_boar_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_company_of_the_boar_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wolfskins_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wolfskins_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wolfskins_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wolfskins_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wolfskins_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wolfskins_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_wolfskins_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_wolfskins_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_beni_zilal_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_beni_zilal_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_beni_zilal_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_beni_zilal_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_beni_zilal_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_beni_zilal_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_beni_zilal_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_beni_zilal_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_brotherhood_of_woods_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_brotherhood_of_woods_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_brotherhood_of_woods_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_brotherhood_of_woods_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_brotherhood_of_woods_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_brotherhood_of_woods_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_brotherhood_of_woods_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_brotherhood_of_woods_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_chosen_of_the_sky_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_chosen_of_the_sky_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_chosen_of_the_sky_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_chosen_of_the_sky_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_chosen_of_the_sky_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_chosen_of_the_sky_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_chosen_of_the_sky_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_chosen_of_the_sky_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_lakepike_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_lakepike_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_lakepike_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_lakepike_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_lakepike_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_lakepike_leader_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_lakepike_leader_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_lakepike_leader_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_hidden_hand_leader_0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_hidden_hand_leader_0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_hidden_hand_leader_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_hidden_hand_leader_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.spc_hidden_hand_leader_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_spc_hidden_hand_leader_2</xsl:attribute>
  </xsl:template>
</xsl:stylesheet>