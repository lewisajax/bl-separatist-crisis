<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='townsman_child_sturgia']">
    <NPCCharacter id="townsman_child_sturgia" name="Mandalorian Citizen" age="6" is_female="false" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_teenager_sturgia']">
    <NPCCharacter id="townsman_teenager_sturgia" name="Mandalorian Citizen" age="14" is_female="false" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_sturgia']">
    <NPCCharacter id="townsman_sturgia" default_group="Infantry" name="Mandalorian Citizen" occupation="Townsfolk" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_infant_vlandia']">
    <NPCCharacter id="townsman_infant_vlandia" name="Mandalorian Citizen" age="3" is_female="false" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_child_vlandia']">
    <NPCCharacter id="townsman_child_vlandia" name="Mandalorian Citizen" age="6" is_female="false" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_teenager_vlandia']">
    <NPCCharacter id="townsman_teenager_vlandia" name="Mandalorian Citizen" age="14" is_female="false" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_vlandia']">
    <NPCCharacter id="townsman_vlandia" default_group="Infantry" name="Mandalorian Citizen" occupation="Townsfolk" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_infant_battania']">
    <NPCCharacter id="townsman_infant_battania" name="Independent Citizen" age="3" is_female="false" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_child_battania']">
    <NPCCharacter id="townsman_child_battania" name="Independent Citizen" age="6" is_female="false" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_teenager_battania']">
    <NPCCharacter id="townsman_teenager_battania" name="Independent Citizen" age="14" is_female="false" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_battania']">
    <NPCCharacter id="townsman_battania" default_group="Infantry" name="Independent Citizen" occupation="Townsfolk" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_infant_khuzait']">
    <NPCCharacter id="townsman_infant_khuzait" name="Outer Rim Citizen" age="3" is_female="false" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_child_khuzait']">
    <NPCCharacter id="townsman_child_khuzait" name="Outer Rim Citizen" age="6" is_female="false" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_teenager_khuzait']">
    <NPCCharacter id="townsman_teenager_khuzait" name="Outer Rim Citizen" age="14" is_female="false" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='townsman_khuzait']">
    <NPCCharacter id="townsman_khuzait" default_group="Infantry" name="Outer Rim Citizen" occupation="Townsfolk" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='shop_keeper']">
    <NPCCharacter id="shop_keeper" default_group="Infantry" is_hero="false" name="Republic Shop Assistant" occupation="ShopWorker" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='shop_worker_empire']">
    <NPCCharacter id="shop_worker_empire" default_group="Infantry" name="Republic Shop Assistant" occupation="ShopWorker" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='shop_worker_aserai']">
    <NPCCharacter id="shop_worker_aserai" default_group="Infantry" name="Outer Rim Shop Assistant" occupation="ShopWorker" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='shop_worker_sturgia']">
    <NPCCharacter id="shop_worker_sturgia" default_group="Infantry" name="Mandalorian Shop Assistant" occupation="ShopWorker" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='shop_worker_vlandia']">
    <NPCCharacter id="shop_worker_vlandia" default_group="Infantry" name="Mandalorian Shop Assistant" occupation="ShopWorker" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='shop_worker_battania']">
    <NPCCharacter id="shop_worker_battania" default_group="Infantry" name="Independent Shop Assistant" occupation="ShopWorker" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='shop_worker_khuzait']">
    <NPCCharacter id="shop_worker_khuzait" default_group="Infantry" name="Outer Rim Shop Assistant" occupation="ShopWorker" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavernkeeper_empire']">
    <NPCCharacter id="tavernkeeper_empire" default_group="Infantry" is_hero="false" name="Republic Cantina Proprietor" occupation="Tavernkeeper" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavernkeeper_aserai']">
    <NPCCharacter id="tavernkeeper_aserai" default_group="Infantry" is_hero="false" name="Outer Rim Cantina Proprietor" occupation="Tavernkeeper" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavernkeeper_sturgia']">
    <NPCCharacter id="tavernkeeper_sturgia" default_group="Infantry" is_hero="false" name="Mandalorian Cantina Proprietor" occupation="Tavernkeeper" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavernkeeper_vlandia']">
    <NPCCharacter id="tavernkeeper_vlandia" default_group="Infantry" is_hero="false" name="Mandalorian Cantina Proprietor" occupation="Tavernkeeper" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavernkeeper_battania']">
    <NPCCharacter id="tavernkeeper_battania" default_group="Infantry" is_hero="false" name="Independent Cantina Proprietor" occupation="Tavernkeeper" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavernkeeper_khuzait']">
    <NPCCharacter id="tavernkeeper_khuzait" default_group="Infantry" is_hero="false" name="Outer Rim Cantina Proprietor" occupation="Tavernkeeper" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='taverngamehost_empire']">
    <NPCCharacter id="taverngamehost_empire" default_group="Infantry" is_hero="false" name="Republic Cantina Game Host" occupation="TavernGameHost" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='taverngamehost_khuzait']">
    <NPCCharacter id="taverngamehost_khuzait" default_group="Infantry" is_hero="false" name="Outer Rim Cantina Game Host" occupation="TavernGameHost" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='taverngamehost_aserai']">
    <NPCCharacter id="taverngamehost_aserai" default_group="Infantry" is_hero="false" name="Outer Rim Cantina Game Host" occupation="TavernGameHost" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='taverngamehost_sturgia']">
    <NPCCharacter id="taverngamehost_sturgia" default_group="Infantry" is_hero="false" name="Mandalorian Cantina Game Host" occupation="TavernGameHost" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='taverngamehost_vlandia']">
    <NPCCharacter id="taverngamehost_vlandia" default_group="Infantry" is_hero="false" name="Mandalorian Cantina Game Host" occupation="TavernGameHost" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='taverngamehost_battania']">
    <NPCCharacter id="taverngamehost_battania" default_group="Infantry" is_hero="false" name="Independent Cantina Game Host" occupation="TavernGameHost" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='musician_empire']">
    <NPCCharacter id="musician_empire" default_group="Infantry" is_hero="false" name="Republic Cantina Musician" occupation="Musician" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='musician_khuzait']">
    <NPCCharacter id="musician_khuzait" default_group="Infantry" is_hero="false" name="Outer Rim Cantina Musician" occupation="Musician" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='musician_aserai']">
    <NPCCharacter id="musician_aserai" default_group="Infantry" is_hero="false" name="Outer Rim Cantina Musician" occupation="Musician" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='musician_sturgia']">
    <NPCCharacter id="musician_sturgia" default_group="Infantry" is_hero="false" name="Mandalorian Cantina Musician" occupation="Musician" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='musician_vlandia']">
    <NPCCharacter id="musician_vlandia" default_group="Infantry" is_hero="false" name="Mandalorian Cantina Musician" occupation="Musician" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='musician_battania']">
    <NPCCharacter id="musician_battania" default_group="Infantry" is_hero="false" name="Independent Cantina Musician" occupation="Musician" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavern_wench_empire']">
    <NPCCharacter id="tavern_wench_empire" default_group="Infantry" name="Republic Cantina Attendant" is_female="true" is_hero="false" occupation="TavernWench" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavern_wench_aserai']">
    <NPCCharacter id="tavern_wench_aserai" default_group="Infantry" name="Outer Rim Cantina Attendant" is_female="true" is_hero="false" occupation="TavernWench" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavern_wench_sturgia']">
    <NPCCharacter id="tavern_wench_sturgia" default_group="Infantry" name="Mandalorian Cantina Attendant" is_female="true" is_hero="false" occupation="TavernWench" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavern_wench_vlandia']">
    <NPCCharacter id="tavern_wench_vlandia" default_group="Infantry" name="Mandalorian Cantina Attendant" is_female="true" is_hero="false" occupation="TavernWench" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavern_wench_battania']">
    <NPCCharacter id="tavern_wench_battania" default_group="Infantry" name="Independent Cantina Attendant" is_female="true" is_hero="false" occupation="TavernWench" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='tavern_wench_khuzait']">
    <NPCCharacter id="tavern_wench_khuzait" default_group="Infantry" name="Outer Rim Cantina Attendant" is_female="true" is_hero="false" occupation="TavernWench" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='armorer_empire']">
    <NPCCharacter id="armorer_empire" default_group="Infantry" is_hero="false" occupation="Armorer" culture="Culture.republic" name="Republic Armor Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='armorer_aserai']">
    <NPCCharacter id="armorer_aserai" default_group="Infantry" is_hero="false" occupation="Armorer" culture="Culture.hutt" name="Outer Rim Armor Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='armorer_sturgia']">
    <NPCCharacter id="armorer_sturgia" default_group="Infantry" is_hero="false" occupation="Armorer" culture="Culture.new_mandalorians" name="Mandalorian Armor Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='armorer_vlandia']">
    <NPCCharacter id="armorer_vlandia" default_group="Infantry" is_hero="false" occupation="Armorer" culture="Culture.new_mandalorians" name="Mandalorian Armor Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='armorer_battania']">
    <NPCCharacter id="armorer_battania" default_group="Infantry" is_hero="false" occupation="Armorer" culture="Culture.neutral_systems" name="Independent Armor Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='armorer_khuzait']">
    <NPCCharacter id="armorer_khuzait" default_group="Infantry" is_hero="false" occupation="Armorer" culture="Culture.hutt" name="Outer Rim Armor Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='horseMerchant_empire']">
    <NPCCharacter id="horseMerchant_empire" default_group="Infantry" is_hero="false" occupation="HorseTrader" culture="Culture.republic" name="Republic Transport Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='horseMerchant_aserai']">
    <NPCCharacter id="horseMerchant_aserai" default_group="Infantry" is_hero="false" occupation="HorseTrader" culture="Culture.hutt" name="Outer Rim Transport Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='horseMerchant_sturgia']">
    <NPCCharacter id="horseMerchant_sturgia" default_group="Infantry" is_hero="false" occupation="HorseTrader" culture="Culture.new_mandalorians" name="Mandalorian Transport Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='horseMerchant_vlandia']">
    <NPCCharacter id="horseMerchant_vlandia" default_group="Infantry" is_hero="false" occupation="HorseTrader" culture="Culture.new_mandalorians" name="Mandalorian Transport Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='horseMerchant_battania']">
    <NPCCharacter id="horseMerchant_battania" default_group="Infantry" is_hero="false" occupation="HorseTrader" culture="Culture.neutral_systems" name="Independent Transport Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='horseMerchant_khuzait']">
    <NPCCharacter id="horseMerchant_khuzait" default_group="Infantry" is_hero="false" occupation="HorseTrader" culture="Culture.hutt" name="Outer Rim Transport Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='merchant_empire']">
    <NPCCharacter id="merchant_empire" default_group="Infantry" is_hero="true" occupation="GoodsTrader" culture="Culture.republic" name="Republic Supply Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='merchant_aserai']">
    <NPCCharacter id="merchant_aserai" default_group="Infantry" is_hero="false" occupation="GoodsTrader" culture="Culture.hutt" name="Outer Rim Supply Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='merchant_sturgia']">
    <NPCCharacter id="merchant_sturgia" default_group="Infantry" is_hero="false" occupation="GoodsTrader" culture="Culture.new_mandalorians" name="Mandalorian Supply Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='merchant_vlandia']">
    <NPCCharacter id="merchant_vlandia" default_group="Infantry" is_hero="false" occupation="GoodsTrader" culture="Culture.new_mandalorians" name="Mandalorian Supply Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='merchant_battania']">
    <NPCCharacter id="merchant_battania" default_group="Infantry" is_hero="false" occupation="GoodsTrader" culture="Culture.neutral_systems" name="Independent Supply Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='merchant_khuzait']">
    <NPCCharacter id="merchant_khuzait" default_group="Infantry" is_hero="false" occupation="GoodsTrader" culture="Culture.hutt" name="Outer Rim Supply Trader" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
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