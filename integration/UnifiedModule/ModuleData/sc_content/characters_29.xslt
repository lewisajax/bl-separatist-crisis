<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='spc_wanderer_khuzait_7']">
    <NPCCharacter id="spc_wanderer_khuzait_7" name="Outer Rim Independent Specialist" voice="curt" age="24" is_female="true" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_khuzait_7_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Honor" value="-1" />
        <Trait id="Valor" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_khuzait_8']">
    <NPCCharacter id="spc_wanderer_khuzait_8" name="Outer Rim Independent Specialist" voice="curt" age="22" is_female="true" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_khuzait_8_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Honor" value="1" />
        <Trait id="Mercy" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_khuzait_9']">
    <NPCCharacter id="spc_wanderer_khuzait_9" name="Outer Rim Independent Specialist" voice="ironic" age="20" is_female="true" is_hero="false" default_group="Infantry" is_template="true" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_khuzait_9_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Generosity" value="1" />
        <Trait id="Mercy" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_khuzait_10']">
    <NPCCharacter id="spc_wanderer_khuzait_10" name="Outer Rim Independent Specialist" voice="earnest" age="28" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_khuzait_10_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Honor" value="-1" />
        <Trait id="Calculating" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_0']">
    <NPCCharacter id="spc_notable_empire_0" name="Republic Merchant" is_template="true" voice="ironic" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_0" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_0b']">
    <NPCCharacter id="spc_notable_empire_0b" name="Republic Merchant" is_template="true" voice="ironic" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_0b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Commander" value="4" />
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_1']">
    <NPCCharacter id="spc_notable_empire_1" name="Republic Merchant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_1" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Generosity" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_1b']">
    <NPCCharacter id="spc_notable_empire_1b" name="Republic Merchant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_1b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Commander" value="4" />
        <Trait id="Generosity" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_2']">
    <NPCCharacter id="spc_notable_empire_2" name="Republic Merchant" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_2" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_2b']">
    <NPCCharacter id="spc_notable_empire_2b" name="Republic Merchant" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_2b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Commander" value="4" />
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_3']">
    <NPCCharacter id="spc_notable_empire_3" name="Republic Merchant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_3" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_3b']">
    <NPCCharacter id="spc_notable_empire_3b" name="Republic Merchant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_3b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Commander" value="4" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_4']">
    <NPCCharacter id="spc_notable_empire_4" name="Republic Merchant" voice="curt" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_4" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_4b']">
    <NPCCharacter id="spc_notable_empire_4b" name="Republic Merchant" voice="ironic" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_4b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_empire" />
      </face>
      <Traits>
        <Trait id="Commander" value="4" />
        <Trait id="Honor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_5']">
    <NPCCharacter id="spc_notable_empire_5" name="Republic Spiritual Adviser" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_5" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
        <Trait id="Generosity" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_6']">
    <NPCCharacter id="spc_notable_empire_6" name="Republic Spiritual Adviser" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_6" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
        <Trait id="Generosity" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_7']">
    <NPCCharacter id="spc_notable_empire_7" name="Republic Spiritual Adviser" voice="earnest" is_template="true" default_group="Infantry" is_female="true" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_7" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_empire" />
      </face>
      <Traits>
        <Trait id="Mercy" value="1" />
        <Trait id="Generosity" value="0" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_8']">
    <NPCCharacter id="spc_notable_empire_8" name="Republic Artisan" voice="curt" is_template="true" default_group="Infantry" is_female="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_8" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Generosity" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_9']">
    <NPCCharacter id="spc_notable_empire_9" name="Republic Artisan" voice="earnest" is_template="true" default_group="Infantry" is_female="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_9" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Generosity" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_gl1']">
    <NPCCharacter id="spc_notable_empire_gl1" name="Republic Syndicate Lieutenant" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_gl1" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Generosity" value="1" />
        <Trait id="Honor" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_10']">
    <NPCCharacter id="spc_notable_empire_10" name="Republic Syndicate Lieutenant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_10" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Calculating" value="1" />
        <Trait id="Mercy" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_11']">
    <NPCCharacter id="spc_notable_empire_11" name="Republic Syndicate Lieutenant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_11" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Generosity" value="-1" />
        <Trait id="Mercy" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_gl4']">
    <NPCCharacter id="spc_notable_empire_gl4" name="Republic Syndicate Lieutenant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_gl4" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Honor" value="-1" />
        <Trait id="Mercy" value="-1" />
        <Trait id="Calculating" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_12']">
    <NPCCharacter id="spc_notable_empire_12" name="Republic Syndicate Lieutenant" voice="ironic" is_template="true" is_female="true" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_12" occupation="GangLeader" default_group="Infantry" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Honor" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_13']">
    <NPCCharacter id="spc_notable_empire_13" name="Republic Syndicate Lieutenant" voice="softspoken" is_template="true" is_female="true" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_13" occupation="GangLeader" default_group="Infantry" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_empire" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
        <Trait id="Generosity" value="-1" />
        <Trait id="Mercy" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_21']">
    <NPCCharacter id="spc_notable_empire_21" name="Republic Community Representative" voice="curt" is_template="true" default_group="Infantry" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_21" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_empire_22']">
    <NPCCharacter id="spc_notable_empire_22" name="Republic Community Representative" voice="softspoken" is_template="true" default_group="Infantry" culture="Culture.republic" skill_template="SkillSet.spc_notable_empire_22" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_empire" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_empire_headman_1']">
    <NPCCharacter id="spc_empire_headman_1" name="Republic Local Administrator" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_empire_headman_1" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Calculating" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_empire_headman_2']">
    <NPCCharacter id="spc_empire_headman_2" name="Republic Local Administrator" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_empire_headman_2" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Generosity" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_empire_headman_3']">
    <NPCCharacter id="spc_empire_headman_3" name="Republic Local Administrator" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_empire_headman_3" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
        <Trait id="Honor" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_0']">
    <NPCCharacter id="spc_notable_aserai_0" name="Outer Rim Merchant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_0" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_0b']">
    <NPCCharacter id="spc_notable_aserai_0b" name="Outer Rim Merchant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_0b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Commander" value="4" />
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_1']">
    <NPCCharacter id="spc_notable_aserai_1" name="Outer Rim Merchant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_1" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Generosity" value="-1" />
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_1b']">
    <NPCCharacter id="spc_notable_aserai_1b" name="Outer Rim Merchant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_1b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Commander" value="4" />
        <Trait id="Generosity" value="-1" />
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_2']">
    <NPCCharacter id="spc_notable_aserai_2" name="Outer Rim Merchant" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_2" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_2b']">
    <NPCCharacter id="spc_notable_aserai_2b" name="Outer Rim Merchant" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_2b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Commander" value="2" />
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_3']">
    <NPCCharacter id="spc_notable_aserai_3" name="Outer Rim Merchant" voice="ironic" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_3" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_3b']">
    <NPCCharacter id="spc_notable_aserai_3b" name="Outer Rim Merchant" voice="curt" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_3b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits>
        <Trait id="Commander" value="2" />
        <Trait id="Honor" value="1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_4']">
    <NPCCharacter id="spc_notable_aserai_4" name="Outer Rim Spiritual Adviser" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_4" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Generosity" value="1" />
        <Trait id="Honor" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_5']">
    <NPCCharacter id="spc_notable_aserai_5" name="Outer Rim Spiritual Adviser" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_5" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Generosity" value="-1" />
        <Trait id="Honor" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_6']">
    <NPCCharacter id="spc_notable_aserai_6" name="Outer Rim Spiritual Adviser" voice="earnest" is_template="true" default_group="Infantry" is_female="true" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_6" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits>
        <Trait id="Generosity" value="0" />
        <Trait id="Honor" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_7']">
    <NPCCharacter id="spc_notable_aserai_7" name="Outer Rim Syndicate Lieutenant" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_7" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Generosity" value="1" />
        <Trait id="Mercy" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_8']">
    <NPCCharacter id="spc_notable_aserai_8" name="Outer Rim Syndicate Lieutenant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_8" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Mercy" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_9']">
    <NPCCharacter id="spc_notable_aserai_9" name="Outer Rim Syndicate Lieutenant" voice="curt" is_template="true" default_group="Infantry" is_female="true" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_9" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits>
        <Trait id="Generosity" value="-1" />
        <Trait id="Valor" value="1" />
        <Trait id="Mercy" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_10']">
    <NPCCharacter id="spc_notable_aserai_10" name="Outer Rim Artisan" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_10" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Generosity" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_11']">
    <NPCCharacter id="spc_notable_aserai_11" name="Outer Rim Community Representative" voice="earnest" is_template="true" default_group="Infantry" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_11" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_aserai_12']">
    <NPCCharacter id="spc_notable_aserai_12" name="Outer Rim Community Representative" voice="softspoken" is_template="true" default_group="Infantry" culture="Culture.hutt" skill_template="SkillSet.spc_notable_aserai_12" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_aserai_headman_1']">
    <NPCCharacter id="spc_aserai_headman_1" name="Outer Rim Local Administrator" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_aserai_headman_1" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Calculating" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_aserai_headman_2']">
    <NPCCharacter id="spc_aserai_headman_2" name="Outer Rim Local Administrator" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_aserai_headman_2" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Generosity" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_aserai_headman_3']">
    <NPCCharacter id="spc_aserai_headman_3" name="Outer Rim Local Administrator" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_aserai_headman_3" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
        <Trait id="Honor" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_0']">
    <NPCCharacter id="spc_notable_sturgia_0" name="Mandalorian Merchant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_0" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_0b']">
    <NPCCharacter id="spc_notable_sturgia_0b" name="Mandalorian Merchant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_0b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <Traits>
        <Trait id="Commander" value="2" />
        <Trait id="Honor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_1']">
    <NPCCharacter id="spc_notable_sturgia_1" name="Mandalorian Merchant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_1" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Generosity" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_2']">
    <NPCCharacter id="spc_notable_sturgia_2" name="Mandalorian Merchant" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_2" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_2b']">
    <NPCCharacter id="spc_notable_sturgia_2b" name="Mandalorian Merchant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_2b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <Traits>
        <Trait id="Commander" value="6" />
        <Trait id="Honor" value="1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_3b']">
    <NPCCharacter id="spc_notable_sturgia_3b" name="Mandalorian Merchant" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_3b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <Traits>
        <Trait id="Commander" value="2" />
        <Trait id="Generosity" value="1" />
        <Trait id="Calculating" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_3']">
    <NPCCharacter id="spc_notable_sturgia_3" name="Mandalorian Merchant" voice="earnest" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_3" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_sturgia" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_3c']">
    <NPCCharacter id="spc_notable_sturgia_3c" name="Mandalorian Merchant" voice="ironic" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_3c" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_sturgia" />
      </face>
      <Traits>
        <Trait id="Commander" value="2" />
        <Trait id="Honor" value="-1" />
        <Trait id="Calculating" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_4']">
    <NPCCharacter id="spc_notable_sturgia_4" name="Mandalorian Spiritual Adviser" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_4" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_5']">
    <NPCCharacter id="spc_notable_sturgia_5" name="Mandalorian Spiritual Adviser" voice="softspoken" is_template="true" default_group="Infantry" is_female="true" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_5" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_sturgia" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_6']">
    <NPCCharacter id="spc_notable_sturgia_6" name="Mandalorian Syndicate Lieutenant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_6" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Mercy" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_7']">
    <NPCCharacter id="spc_notable_sturgia_7" name="Mandalorian Syndicate Lieutenant" voice="ironic" is_template="true" default_group="Infantry" is_female="true" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_7" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_sturgia" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Mercy" value="-1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_8']">
    <NPCCharacter id="spc_notable_sturgia_8" name="Mandalorian Artisan" voice="curt" is_template="true" default_group="Infantry" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_8" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <Traits>
        <Trait id="Generosity" value="1" />
      </Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_9']">
    <NPCCharacter id="spc_notable_sturgia_9" name="Mandalorian Community Representative" voice="curt" is_template="true" default_group="Infantry" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_9" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <Traits>
        <Trait id="Generosity" value="-1" />
      </Traits>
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