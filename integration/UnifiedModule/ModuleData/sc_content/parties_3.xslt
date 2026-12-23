<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_stoic']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_stoic</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_southfrontier']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_southfrontier</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_civ_template_northfrontier']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_civ_template_northfrontier</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_noncom_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_noncom_template_stoic']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_noncom_template_stoic</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_noncom_template_southfrontier']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_noncom_template_southfrontier</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.emp_noncom_template_northfrontier']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_emp_noncom_template_northfrontier</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_bat_template_medium']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_bat_template_medium</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_bat_template_lady']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_bat_template_lady</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_bat_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_bat_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_bat_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_bat_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_bat_template_woodsman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_bat_template_woodsman</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_civ_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_civ_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_civ_template_woodsman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_civ_template_woodsman</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_noncom_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stu_noncom_template_woods']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stu_noncom_template_woods</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_bat_template_medium']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_bat_template_medium</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_bat_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_bat_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_bat_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_bat_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_bat_template_bedouin']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_bat_template_bedouin</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_bat_template_lady']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_bat_template_lady</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_noncom_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.ase_noncom_template_bedouin']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_ase_noncom_template_bedouin</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_bat_template_medium']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_bat_template_medium</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_bat_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_bat_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_bat_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_bat_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_bat_template_lady']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_bat_template_lady</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_civ_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_civ_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_noncom_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vla_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_vla_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_bat_template_medium']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_bat_template_medium</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_bat_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_bat_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_bat_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_bat_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_bat_template_wild']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_bat_template_wild</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_bat_template_lady']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_bat_template_lady</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_civ_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_civ_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_civ_template_wild']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_civ_template_wild</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_noncom_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_noncom_template_wild']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_noncom_template_wild</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.bat_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_bat_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_bat_template_medium']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_bat_template_medium</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_bat_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_bat_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_bat_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_bat_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_bat_template_nomad']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_bat_template_nomad</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_bat_template_lady']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_bat_template_lady</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_civ_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_civ_template_default</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_civ_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_civ_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_civ_template_heavy']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_civ_template_heavy</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_civ_template_nomad']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_civ_template_nomad</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_noncom_template_default']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_noncom_template_default</xsl:attribute>
  </xsl:template>
</xsl:stylesheet>