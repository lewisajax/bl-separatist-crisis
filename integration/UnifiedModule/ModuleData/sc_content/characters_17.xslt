<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='stu_noncom_template_flamboyant']">
    <NPCCharacter id="stu_noncom_template_flamboyant" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_sturgia" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='stu_noncom_template_woods']">
    <NPCCharacter id="stu_noncom_template_woods" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_sturgia" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='ase_bat_template_medium']">
    <NPCCharacter id="ase_bat_template_medium" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='ase_bat_template_flamboyant']">
    <NPCCharacter id="ase_bat_template_flamboyant" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='ase_bat_template_heavy']">
    <NPCCharacter id="ase_bat_template_heavy" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='ase_bat_template_bedouin']">
    <NPCCharacter id="ase_bat_template_bedouin" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='ase_bat_template_lady']">
    <NPCCharacter id="ase_bat_template_lady" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='ase_civ_template_flamboyant']">
    <NPCCharacter id="ase_civ_template_flamboyant" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='ase_civ_template_default']">
    <NPCCharacter id="ase_civ_template_default" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='ase_noncom_template_flamboyant']">
    <NPCCharacter id="ase_noncom_template_flamboyant" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='ase_noncom_template_default']">
    <NPCCharacter id="ase_noncom_template_default" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='ase_noncom_template_bedouin']">
    <NPCCharacter id="ase_noncom_template_bedouin" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='vla_bat_template_medium']">
    <NPCCharacter id="vla_bat_template_medium" default_group="Infantry" is_hero="false" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='vla_bat_template_heavy']">
    <NPCCharacter id="vla_bat_template_heavy" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='vla_bat_template_flamboyant']">
    <NPCCharacter id="vla_bat_template_flamboyant" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='vla_bat_template_lady']">
    <NPCCharacter id="vla_bat_template_lady" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='vla_civ_template_default']">
    <NPCCharacter id="vla_civ_template_default" default_group="Infantry" is_hero="false" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='vla_civ_template_flamboyant']">
    <NPCCharacter id="vla_civ_template_flamboyant" default_group="Infantry" is_hero="false" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='vla_civ_template_heavy']">
    <NPCCharacter id="vla_civ_template_heavy" default_group="Infantry" is_hero="false" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='vla_noncom_template_default']">
    <NPCCharacter id="vla_noncom_template_default" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='vla_noncom_template_flamboyant']">
    <NPCCharacter id="vla_noncom_template_flamboyant" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_bat_template_medium']">
    <NPCCharacter id="bat_bat_template_medium" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_bat_template_heavy']">
    <NPCCharacter id="bat_bat_template_heavy" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_bat_template_flamboyant']">
    <NPCCharacter id="bat_bat_template_flamboyant" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_bat_template_wild']">
    <NPCCharacter id="bat_bat_template_wild" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_bat_template_lady']">
    <NPCCharacter id="bat_bat_template_lady" default_group="Infantry" is_hero="false" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_civ_template_default']">
    <NPCCharacter id="bat_civ_template_default" default_group="Infantry" is_hero="false" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_civ_template_flamboyant']">
    <NPCCharacter id="bat_civ_template_flamboyant" default_group="Infantry" is_hero="false" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_civ_template_heavy']">
    <NPCCharacter id="bat_civ_template_heavy" default_group="Infantry" is_hero="false" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_civ_template_wild']">
    <NPCCharacter id="bat_civ_template_wild" default_group="Infantry" is_hero="false" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_noncom_template_default']">
    <NPCCharacter id="bat_noncom_template_default" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_noncom_template_wild']">
    <NPCCharacter id="bat_noncom_template_wild" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bat_noncom_template_flamboyant']">
    <NPCCharacter id="bat_noncom_template_flamboyant" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='khu_bat_template_medium']">
    <NPCCharacter id="khu_bat_template_medium" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='khu_bat_template_flamboyant']">
    <NPCCharacter id="khu_bat_template_flamboyant" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='khu_bat_template_heavy']">
    <NPCCharacter id="khu_bat_template_heavy" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='khu_bat_template_nomad']">
    <NPCCharacter id="khu_bat_template_nomad" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='khu_bat_template_lady']">
    <NPCCharacter id="khu_bat_template_lady" default_group="Infantry" is_hero="false" is_female="true" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='khu_civ_template_default']">
    <NPCCharacter id="khu_civ_template_default" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='khu_civ_template_flamboyant']">
    <NPCCharacter id="khu_civ_template_flamboyant" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='khu_civ_template_heavy']">
    <NPCCharacter id="khu_civ_template_heavy" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='khu_civ_template_nomad']">
    <NPCCharacter id="khu_civ_template_nomad" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='khu_noncom_template_default']">
    <NPCCharacter id="khu_noncom_template_default" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='khu_noncom_template_flamboyant']">
    <NPCCharacter id="khu_noncom_template_flamboyant" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
      <Traits />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_aserai_one_participant_set_v1']">
    <NPCCharacter id="tournament_template_aserai_one_participant_set_v1" default_group="Infantry" level="6" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_aserai_two_participant_set_v1']">
    <NPCCharacter id="tournament_template_aserai_two_participant_set_v1" default_group="Infantry" level="6" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_aserai_two_participant_set_v2']">
    <NPCCharacter id="tournament_template_aserai_two_participant_set_v2" default_group="Infantry" level="6" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_aserai_two_participant_set_v3']">
    <NPCCharacter id="tournament_template_aserai_two_participant_set_v3" default_group="Infantry" level="6" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_aserai_four_participant_set_v1']">
    <NPCCharacter id="tournament_template_aserai_four_participant_set_v1" default_group="Infantry" level="6" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_aserai_four_participant_set_v2']">
    <NPCCharacter id="tournament_template_aserai_four_participant_set_v2" default_group="Infantry" level="6" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_aserai_four_participant_set_v3']">
    <NPCCharacter id="tournament_template_aserai_four_participant_set_v3" default_group="Infantry" level="6" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_aserai_four_participant_set_v4']">
    <NPCCharacter id="tournament_template_aserai_four_participant_set_v4" default_group="Infantry" level="6" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_battania_one_participant_set_v1']">
    <NPCCharacter id="tournament_template_battania_one_participant_set_v1" default_group="Infantry" level="6" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_battania_one_participant_set_v2']">
    <NPCCharacter id="tournament_template_battania_one_participant_set_v2" default_group="Infantry" level="6" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_battania_two_participant_set_v1']">
    <NPCCharacter id="tournament_template_battania_two_participant_set_v1" default_group="Infantry" level="6" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_battania_two_participant_set_v2']">
    <NPCCharacter id="tournament_template_battania_two_participant_set_v2" default_group="Infantry" level="6" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_battania_two_participant_set_v3']">
    <NPCCharacter id="tournament_template_battania_two_participant_set_v3" default_group="Infantry" level="6" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_battania_two_participant_set_v4']">
    <NPCCharacter id="tournament_template_battania_two_participant_set_v4" default_group="Infantry" level="6" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_battania_two_participant_set_v5']">
    <NPCCharacter id="tournament_template_battania_two_participant_set_v5" default_group="Infantry" level="6" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_battania_four_participant_set_v1']">
    <NPCCharacter id="tournament_template_battania_four_participant_set_v1" default_group="Infantry" level="6" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_battania_four_participant_set_v2']">
    <NPCCharacter id="tournament_template_battania_four_participant_set_v2" default_group="Infantry" level="6" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_battania_four_participant_set_v3']">
    <NPCCharacter id="tournament_template_battania_four_participant_set_v3" default_group="Infantry" level="6" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_empire_one_participant_set_v1']">
    <NPCCharacter id="tournament_template_empire_one_participant_set_v1" default_group="Infantry" level="6" name="Republic Civilian" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='tournament_template_empire_two_participant_set_v1']">
    <NPCCharacter id="tournament_template_empire_two_participant_set_v1" default_group="Infantry" level="6" name="Republic Civilian" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
</xsl:stylesheet>