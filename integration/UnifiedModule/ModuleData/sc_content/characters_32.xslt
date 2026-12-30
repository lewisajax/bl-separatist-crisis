<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='npc_wanderer_equipment_empire']">
    <NPCCharacter id="npc_wanderer_equipment_empire" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Republic Civilian" occupation="NotAssigned" culture="Culture.republic" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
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
  <xsl:template match="NPCCharacter[@id='npc_wanderer_equipment_vlandia']">
    <NPCCharacter id="npc_wanderer_equipment_vlandia" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Mandalorian Civilian" occupation="NotAssigned" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='npc_wanderer_equipment_battania']">
    <NPCCharacter id="npc_wanderer_equipment_battania" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Independent Civilian" occupation="NotAssigned" culture="Culture.neutral_systems" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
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
  <xsl:template match="NPCCharacter[@id='npc_wanderer_equipment_sturgia']">
    <NPCCharacter id="npc_wanderer_equipment_sturgia" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Mandalorian Civilian" occupation="NotAssigned" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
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
  <xsl:template match="NPCCharacter[@id='npc_wanderer_equipment_aserai']">
    <NPCCharacter id="npc_wanderer_equipment_aserai" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Outer Rim Civilian" occupation="NotAssigned" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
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
  <xsl:template match="NPCCharacter[@id='npc_poor_wanderer_khuzait']">
    <NPCCharacter id="npc_poor_wanderer_khuzait" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Outer Rim Civilian" occupation="NotAssigned" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='npc_artisan_equipment_empire']">
    <NPCCharacter id="npc_artisan_equipment_empire" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Republic Civilian" occupation="NotAssigned" culture="Culture.republic" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_artisan_equipment_aserai']">
    <NPCCharacter id="npc_artisan_equipment_aserai" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Outer Rim Civilian" occupation="NotAssigned" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_artisan_equipment_khuzait']">
    <NPCCharacter id="npc_artisan_equipment_khuzait" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Outer Rim Civilian" occupation="NotAssigned" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_artisan_equipment_battania']">
    <NPCCharacter id="npc_artisan_equipment_battania" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Independent Civilian" occupation="NotAssigned" culture="Culture.neutral_systems" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_artisan_equipment_sturgia']">
    <NPCCharacter id="npc_artisan_equipment_sturgia" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Mandalorian Civilian" occupation="NotAssigned" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_artisan_equipment_vlandia']">
    <NPCCharacter id="npc_artisan_equipment_vlandia" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Mandalorian Civilian" occupation="NotAssigned" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_gang_leader_equipment_empire']">
    <NPCCharacter id="npc_gang_leader_equipment_empire" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Republic Civilian" occupation="NotAssigned" culture="Culture.republic" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_gang_leader_equipment_aserai']">
    <NPCCharacter id="npc_gang_leader_equipment_aserai" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Outer Rim Civilian" occupation="NotAssigned" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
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
  <xsl:template match="NPCCharacter[@id='npc_gang_leader_equipment_khuzait']">
    <NPCCharacter id="npc_gang_leader_equipment_khuzait" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Outer Rim Civilian" occupation="NotAssigned" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='npc_gang_leader_equipment_battania']">
    <NPCCharacter id="npc_gang_leader_equipment_battania" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Independent Civilian" occupation="NotAssigned" culture="Culture.neutral_systems" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_gang_leader_equipment_sturgia']">
    <NPCCharacter id="npc_gang_leader_equipment_sturgia" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Mandalorian Civilian" occupation="NotAssigned" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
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
  <xsl:template match="NPCCharacter[@id='npc_gang_leader_equipment_vlandia']">
    <NPCCharacter id="npc_gang_leader_equipment_vlandia" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Mandalorian Civilian" occupation="NotAssigned" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='npc_preacher_equipment_empire']">
    <NPCCharacter id="npc_preacher_equipment_empire" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Republic Civilian" occupation="NotAssigned" culture="Culture.republic" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_preacher_equipment_aserai']">
    <NPCCharacter id="npc_preacher_equipment_aserai" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Outer Rim Civilian" occupation="NotAssigned" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_preacher_equipment_khuzait']">
    <NPCCharacter id="npc_preacher_equipment_khuzait" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Outer Rim Civilian" occupation="NotAssigned" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_preacher_equipment_battania']">
    <NPCCharacter id="npc_preacher_equipment_battania" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Independent Civilian" occupation="NotAssigned" culture="Culture.neutral_systems" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_preacher_equipment_sturgia']">
    <NPCCharacter id="npc_preacher_equipment_sturgia" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Mandalorian Civilian" occupation="NotAssigned" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_preacher_equipment_vlandia']">
    <NPCCharacter id="npc_preacher_equipment_vlandia" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Mandalorian Civilian" occupation="NotAssigned" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_merchant_equipment_empire']">
    <NPCCharacter id="npc_merchant_equipment_empire" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Republic Civilian" occupation="NotAssigned" culture="Culture.republic" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_merchant_equipment_aserai']">
    <NPCCharacter id="npc_merchant_equipment_aserai" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Outer Rim Civilian" occupation="NotAssigned" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_merchant_equipment_khuzait']">
    <NPCCharacter id="npc_merchant_equipment_khuzait" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Outer Rim Civilian" occupation="NotAssigned" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_merchant_equipment_battania']">
    <NPCCharacter id="npc_merchant_equipment_battania" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Independent Civilian" occupation="NotAssigned" culture="Culture.neutral_systems" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_merchant_equipment_sturgia']">
    <NPCCharacter id="npc_merchant_equipment_sturgia" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Mandalorian Civilian" occupation="NotAssigned" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_merchant_equipment_vlandia']">
    <NPCCharacter id="npc_merchant_equipment_vlandia" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Mandalorian Civilian" occupation="NotAssigned" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_gentry_equipment_empire']">
    <NPCCharacter id="npc_gentry_equipment_empire" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Republic Civilian" occupation="NotAssigned" culture="Culture.republic" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_gentry_equipment_vlandia']">
    <NPCCharacter id="npc_gentry_equipment_vlandia" default_group="Infantry" is_template="true" is_hero="false" level="16" name="Mandalorian Civilian" occupation="NotAssigned" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='poacher']">
    <NPCCharacter id="poacher" default_group="Infantry" name="{{=C8DE6L73}}Deserter" level="11" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.looter" />
      </face>
      <skills>
        <skill id="Athletics" value="40" />
        <skill id="Bow" value="15" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="20" />
        <skill id="Riding" value="30" />
        <skill id="Throwing" value="30" />
        <skill id="TwoHanded" value="10" />
      <skill id="Crossbow" value="33" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.ancient_vibrosword" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.clone_riot_baton" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.clone_riot_baton" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.clone_riot_baton" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.clone_riot_baton" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='company_of_trouble_character']">
    <NPCCharacter id="company_of_trouble_character" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="70" />
        <skill id="Riding" value="40" />
        <skill id="OneHanded" value="70" />
        <skill id="TwoHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Bow" value="10" />
        <skill id="Crossbow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_sergeant" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.clone_riot_shield" />
          <equipment slot="Head" id="Item.p1_clone_helmet_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_trooper" />
        </EquipmentRoster>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.bothan_stun_stick" />
          <equipment slot="Head" id="Item.p1_clone_helmet_shadow_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_shadow_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_shadow_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_shadow_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_shadow_trooper" />
        </EquipmentRoster>
        <EquipmentSet id="republic_clone_civilian_template_t1" equipmentType="Civilian" />
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='hardy_contender_easy']">
    <NPCCharacter id="hardy_contender_easy" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="70" />
        <skill id="Riding" value="40" />
        <skill id="OneHanded" value="70" />
        <skill id="TwoHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Bow" value="10" />
        <skill id="Crossbow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_sergeant" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.clone_riot_shield" />
          <equipment slot="Head" id="Item.p1_clone_helmet_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_trooper" />
        </EquipmentRoster>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.bothan_stun_stick" />
          <equipment slot="Head" id="Item.p1_clone_helmet_shadow_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_shadow_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_shadow_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_shadow_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_shadow_trooper" />
        </EquipmentRoster>
        <EquipmentSet id="republic_clone_civilian_template_t1" equipmentType="Civilian" />
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='hardy_contender_normal']">
    <NPCCharacter id="hardy_contender_normal" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="70" />
        <skill id="Riding" value="40" />
        <skill id="OneHanded" value="70" />
        <skill id="TwoHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Bow" value="10" />
        <skill id="Crossbow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_sergeant" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.clone_riot_shield" />
          <equipment slot="Head" id="Item.p1_clone_helmet_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_trooper" />
        </EquipmentRoster>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.bothan_stun_stick" />
          <equipment slot="Head" id="Item.p1_clone_helmet_shadow_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_shadow_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_shadow_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_shadow_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_shadow_trooper" />
        </EquipmentRoster>
        <EquipmentSet id="republic_clone_civilian_template_t1" equipmentType="Civilian" />
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='hardy_contender_hard']">
    <NPCCharacter id="hardy_contender_hard" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="70" />
        <skill id="Riding" value="40" />
        <skill id="OneHanded" value="70" />
        <skill id="TwoHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Bow" value="10" />
        <skill id="Crossbow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_sergeant" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.clone_riot_shield" />
          <equipment slot="Head" id="Item.p1_clone_helmet_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_trooper" />
        </EquipmentRoster>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.bothan_stun_stick" />
          <equipment slot="Head" id="Item.p1_clone_helmet_shadow_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_shadow_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_shadow_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_shadow_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_shadow_trooper" />
        </EquipmentRoster>
        <EquipmentSet id="republic_clone_civilian_template_t1" equipmentType="Civilian" />
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='hardy_contender_very_hard']">
    <NPCCharacter id="hardy_contender_very_hard" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="70" />
        <skill id="Riding" value="40" />
        <skill id="OneHanded" value="70" />
        <skill id="TwoHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Bow" value="10" />
        <skill id="Crossbow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_sergeant" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.clone_riot_shield" />
          <equipment slot="Head" id="Item.p1_clone_helmet_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_trooper" />
        </EquipmentRoster>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.bothan_stun_stick" />
          <equipment slot="Head" id="Item.p1_clone_helmet_shadow_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_shadow_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_shadow_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_shadow_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_shadow_trooper" />
        </EquipmentRoster>
        <EquipmentSet id="republic_clone_civilian_template_t1" equipmentType="Civilian" />
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='dignified_contender_easy']">
    <NPCCharacter id="dignified_contender_easy" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='dignified_contender_normal']">
    <NPCCharacter id="dignified_contender_normal" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='dignified_contender_hard']">
    <NPCCharacter id="dignified_contender_hard" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='dignified_contender_very_hard']">
    <NPCCharacter id="dignified_contender_very_hard" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='confident_contender_easy']">
    <NPCCharacter id="confident_contender_easy" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='confident_contender_normal']">
    <NPCCharacter id="confident_contender_normal" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='confident_contender_hard']">
    <NPCCharacter id="confident_contender_hard" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='confident_contender_very_hard']">
    <NPCCharacter id="confident_contender_very_hard" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bold_contender_easy']">
    <NPCCharacter id="bold_contender_easy" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bold_contender_normal']">
    <NPCCharacter id="bold_contender_normal" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bold_contender_hard']">
    <NPCCharacter id="bold_contender_hard" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bold_contender_very_hard']">
    <NPCCharacter id="bold_contender_very_hard" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='hardy_contender']">
    <NPCCharacter id="hardy_contender" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="70" />
        <skill id="Riding" value="40" />
        <skill id="OneHanded" value="70" />
        <skill id="TwoHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Bow" value="10" />
        <skill id="Crossbow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_sergeant" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.clone_riot_shield" />
          <equipment slot="Head" id="Item.p1_clone_helmet_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_trooper" />
        </EquipmentRoster>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.bothan_stun_stick" />
          <equipment slot="Head" id="Item.p1_clone_helmet_shadow_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_shadow_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_shadow_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_shadow_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_shadow_trooper" />
        </EquipmentRoster>
        <EquipmentSet id="republic_clone_civilian_template_t1" equipmentType="Civilian" />
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='dignified_contender']">
    <NPCCharacter id="dignified_contender" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='confident_contender']">
    <NPCCharacter id="confident_contender" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='bold_contender']">
    <NPCCharacter id="bold_contender" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="120" />
        <skill id="OneHanded" value="120" />
        <skill id="Athletics" value="120" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Head" id="Item.dw_helmet_t4" />
          <equipment slot="Body" id="Item.dw_armor_t4" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t4" />
          <equipment slot="Gloves" id="Item.dw_gauntlets_t4" />
          <equipment slot="Leg" id="Item.dw_boots_t4" />
          <equipment slot="Item0" id="Item.swsc_gingy_mandalorian_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.aran_beskad_durasteel" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='betting_fraud_thug_male']">
    <NPCCharacter id="betting_fraud_thug_male" default_group="Infantry" is_hero="false" is_female="false" culture="Culture.republic" name="Republic Syndicate Enforcer" banner_symbol_mesh_name="test_symbol_a" occupation="Gangster" banner_symbol_color="FF000000" level="16" is_hidden_encyclopedia="true" skill_template="SkillSet.spy_among_us_quest_very_hard_template_skills">
      <face>
        <BodyProperties version="4" age="27" weight="0.2415" build="0.2948" key="0005C00FC000000F5D1EECC2AC8071348894884B1977499893998C797E69979501B006140BEB54490000000000000000000000000000000000000000017C8045" />
        <BodyPropertiesMax version="4" age="37" weight="0.2415" build="0.2948" key="0005C00FC000000F5D1EECC2AC8071348894884B1977499893998C797E69979501B006140BEB54490000000000000000000000000000000000000000017C8045" />
        <hair_tags>
          <hair_tag name="empire" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="empire" />
        </beard_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
      </face>
      <skills>
        <skill id="Athletics" value="90" />
        <skill id="Bow" value="90" />
        <skill id="OneHanded" value="90" />
        <skill id="Polearm" value="90" />
        <skill id="Riding" value="90" />
        <skill id="Throwing" value="90" />
        <skill id="TwoHanded" value="90" />
      </skills>
      <Traits>
        <Trait id="Commander" value="7" />
        <Trait id="Valor" value="1" />
        <Trait id="Calculating" value="1" />
      </Traits>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.clone_riot_baton" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.clone_riot_baton" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='betting_fraud_thug_female']">
    <NPCCharacter id="betting_fraud_thug_female" default_group="Infantry" is_hero="false" is_female="true" culture="Culture.republic" name="Republic Syndicate Enforcer" banner_symbol_mesh_name="test_symbol_a" occupation="Gangster" banner_symbol_color="FF000000" level="16" is_hidden_encyclopedia="true" skill_template="SkillSet.spy_among_us_quest_very_hard_template_skills">
      <face>
        <BodyProperties version="4" age="27" weight="0.2415" build="0.2948" key="0005C00FC000000F5D1EECC2AC8071348894884B1977499893998C797E69979501B006140BEB54490000000000000000000000000000000000000000017C8045" />
        <BodyPropertiesMax version="4" age="37" weight="0.2415" build="0.2948" key="0005C00FC000000F5D1EECC2AC8071348894884B1977499893998C797E69979501B006140BEB54490000000000000000000000000000000000000000017C8045" />
        <hair_tags>
          <hair_tag name="empire" />
        </hair_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
      </face>
      <skills>
        <skill id="Athletics" value="90" />
        <skill id="Bow" value="90" />
        <skill id="OneHanded" value="90" />
        <skill id="Polearm" value="90" />
        <skill id="Riding" value="90" />
        <skill id="Throwing" value="90" />
        <skill id="TwoHanded" value="90" />
      </skills>
      <Traits>
        <Trait id="Commander" value="7" />
        <Trait id="Valor" value="1" />
        <Trait id="Calculating" value="1" />
      </Traits>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.clone_riot_baton" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Item2" id="Item.clone_riot_baton" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='borrowed_troop']">
    <NPCCharacter id="borrowed_troop" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="70" />
        <skill id="Riding" value="40" />
        <skill id="OneHanded" value="70" />
        <skill id="TwoHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Bow" value="10" />
        <skill id="Crossbow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_sergeant" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.clone_riot_shield" />
          <equipment slot="Head" id="Item.p1_clone_helmet_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_trooper" />
        </EquipmentRoster>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.bothan_stun_stick" />
          <equipment slot="Head" id="Item.p1_clone_helmet_shadow_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_shadow_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_shadow_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_shadow_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_shadow_trooper" />
        </EquipmentRoster>
        <EquipmentSet id="republic_clone_civilian_template_t1" equipmentType="Civilian" />
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='veteran_borrowed_troop']">
    <NPCCharacter id="veteran_borrowed_troop" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="70" />
        <skill id="Riding" value="40" />
        <skill id="OneHanded" value="70" />
        <skill id="TwoHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Bow" value="10" />
        <skill id="Crossbow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_sergeant" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.clone_riot_shield" />
          <equipment slot="Head" id="Item.p1_clone_helmet_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_trooper" />
        </EquipmentRoster>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.bothan_stun_stick" />
          <equipment slot="Head" id="Item.p1_clone_helmet_shadow_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_shadow_trooper" />
          <equipment slot="Body" id="Item.p1_clone_armor_shadow_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_shadow_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_shadow_trooper" />
        </EquipmentRoster>
        <EquipmentSet id="republic_clone_civilian_template_t1" equipmentType="Civilian" />
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='cutscene_midwife']">
    <NPCCharacter id="cutscene_midwife" default_group="Infantry" is_female="true" level="1" name="Mandalorian Citizen" occupation="Townsfolk" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="50.57" weight="0.2731" build="0.4583" key="0000000800CC000A1060001110120111120961121030121122215410710110120057460305111102000000000000000000000000000000000000000006A40003" />
        <BodyPropertiesMax version="4" age="61.06" weight="0.8596" build="0.8503" key="0013D80E40CC0010EF7FFFFEDEEEEEEEFEFF7EFEFEF7FFEEEEEEFEEE8FFEEEFF06BDD6670BEEFEEE0000000000000000000000000000000000000000717440C3" />
        <hair_tags>
          <hair_tag name="vlandia" />
        </hair_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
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
  <xsl:template match="NPCCharacter[@id='cutscene_monk']">
    <NPCCharacter id="cutscene_monk" default_group="Infantry" level="1" name="Mandalorian Citizen" occupation="Townsfolk" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="90.8" weight="0.7454" build="0.178" key="0008D004002C0A4848DA6C5888588CD84762A6762D85B76377895735A7473CBE0073B6030788D97600000000000000000000000000000000000000005EDC5102" />
        <BodyPropertiesMax version="4" age="92.8" weight="0.7454" build="0.178" key="0008D004002C0A4848DA6C5888588CD84762A6762D85B76377895735A7473CBE0073B6030788D97600000000000000000000000000000000000000005EDC5102" />
        <hair_tags>
          <hair_tag name="vlandia" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="vlandia" />
        </beard_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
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
  <xsl:template match="NPCCharacter[@id='sp_hermit']">
    <NPCCharacter id="sp_hermit" default_group="Infantry" level="1" name="Mandalorian Civilian" occupation="Special" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="100" weight="0.3554" build="0.3009" key="0002A80FC0A02440A6AA7651BB7C5379805428748A3868C5868969378A6666450045F60304BBAA1B00000000000000000000000000000000000000007A8C70C2" />
        <BodyPropertiesMax version="4" age="100" weight="0.3554" build="0.3009" key="0002A80FC0A02440A6AA7651BB7C5379805428748A3868C5868969378A6666450045F60304BBAA1B00000000000000000000000000000000000000007A8C70C2" />
        <hair_tags>
          <hair_tag name="vlandia" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="vlandia" />
        </beard_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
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
  <xsl:template match="NPCCharacter[@id='nervous_caravanmaster_1']">
    <NPCCharacter id="nervous_caravanmaster_1" default_group="Infantry" level="26" name="Outer Rim Supply Trader" occupation="GoodsTrader" is_basic_troop="true" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" weight="0.4" build="0.3" key="000AAC06C08837CDEE6E785C7719A070866AD94A89C588F665E057513DE46AC900005603005D610500000000000000000000000000000000000000003C0420C2" />
        <hair_tags>
          <hair_tag name="aserai" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="aserai" />
        </beard_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
      </face>
      <skills>
        <skill id="Athletics" value="80" />
        <skill id="Riding" value="30" />
        <skill id="OneHanded" value="70" />
        <skill id="TwoHanded" value="30" />
        <skill id="Polearm" value="30" />
        <skill id="Bow" value="70" />
        <skill id="Crossbow" value="10" />
        <skill id="Throwing" value="40" />
      </skills>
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
  <xsl:template match="NPCCharacter[@id='nervous_caravanmaster_2']">
    <NPCCharacter id="nervous_caravanmaster_2" default_group="Infantry" level="26" name="Outer Rim Supply Trader" occupation="GoodsTrader" is_basic_troop="true" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" weight="0.5" build="0.7" key="000ADC098088380FEE6E785C77170F707611D94A89C588F6851050DA3D568F70000056030056910B00000000000000000000000000000000000000003C0420C2" />
        <hair_tags>
          <hair_tag name="aserai" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="aserai" />
        </beard_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
      </face>
      <skills>
        <skill id="Athletics" value="80" />
        <skill id="Riding" value="30" />
        <skill id="OneHanded" value="70" />
        <skill id="TwoHanded" value="30" />
        <skill id="Polearm" value="30" />
        <skill id="Bow" value="70" />
        <skill id="Crossbow" value="10" />
        <skill id="Throwing" value="40" />
      </skills>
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
  <xsl:template match="NPCCharacter[@id='nervous_caravanmaster_3']">
    <NPCCharacter id="nervous_caravanmaster_3" default_group="Infantry" level="26" name="Outer Rim Supply Trader" occupation="GoodsTrader" is_basic_troop="true" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" weight="0.6" build="0.6" key="000ADC09808836D2EE85614B679F01F0B651DC3A89C588F6851050DA3DE46AC5000056030056940B00000000000000000000000000000000000000003C0420C2" />
        <hair_tags>
          <hair_tag name="aserai" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="aserai" />
        </beard_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
      </face>
      <skills>
        <skill id="Athletics" value="80" />
        <skill id="Riding" value="30" />
        <skill id="OneHanded" value="70" />
        <skill id="TwoHanded" value="30" />
        <skill id="Polearm" value="30" />
        <skill id="Bow" value="70" />
        <skill id="Crossbow" value="10" />
        <skill id="Throwing" value="40" />
      </skills>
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