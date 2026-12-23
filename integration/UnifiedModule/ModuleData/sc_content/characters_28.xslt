<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='caravan_leader_world']">
    <NPCCharacter id="caravan_leader_world" default_group="Infantry" is_hero="false" is_mercenary="true" culture="Culture.republic" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Merchant" name="Republic Merchant" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="58.72" weight="0.4991" build="0.4991" key="0011240E533C00CD79A78E5BA957BB57488D9A4B96889867BB4E8A955AB5A46500077B6707856A7B000000000000000000000000000000000000000000C82000" />
        <BodyPropertiesMax version="4" age="58.72" weight="0.4991" build="0.4991" key="0011240E533C00CD79A78E5BA957BB57488D9A4B96889867BB4E8A955AB5A46500077B6707856A7B000000000000000000000000000000000000000000C82000" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_0']">
    <NPCCharacter id="spc_wanderer_empire_0" name="Republic Independent Specialist" voice="curt" age="25" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_0_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_empire" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_1']">
    <NPCCharacter id="spc_wanderer_empire_1" name="Republic Independent Specialist" voice="earnest" age="24" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_1_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Honor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_2']">
    <NPCCharacter id="spc_wanderer_empire_2" name="Republic Independent Specialist" voice="softspoken" age="22" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_2_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_3']">
    <NPCCharacter id="spc_wanderer_empire_3" name="Republic Independent Specialist" voice="ironic" age="33" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_3_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_empire" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_4']">
    <NPCCharacter id="spc_wanderer_empire_4" name="Republic Independent Specialist" voice="ironic" age="19" default_group="Infantry" is_hero="false" is_template="true" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_4_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_empire" />
      </face>
      <Traits>
        <Trait id="Honor" value="-1" />
        <Trait id="Calculating" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_5']">
    <NPCCharacter id="spc_wanderer_empire_5" name="Republic Independent Specialist" voice="curt" age="28" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_5_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_empire" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_6']">
    <NPCCharacter id="spc_wanderer_empire_6" name="Republic Independent Specialist" voice="curt" age="19" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_6_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_empire" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
        <Trait id="Honor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_7']">
    <NPCCharacter id="spc_wanderer_empire_7" name="Republic Independent Specialist" voice="ironic" age="20" is_template="true" default_group="Infantry" is_female="true" is_hero="false" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_7_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_8']">
    <NPCCharacter id="spc_wanderer_empire_8" name="Republic Independent Specialist" voice="curt" age="20" default_group="Infantry" is_template="true" is_female="true" is_hero="false" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_8_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_empire" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
        <Trait id="Valor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_9']">
    <NPCCharacter id="spc_wanderer_empire_9" name="Republic Independent Specialist" voice="curt" age="18" default_group="Infantry" is_template="true" is_female="true" is_hero="false" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_9_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_empire" />
      </face>
      <Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_10']">
    <NPCCharacter id="spc_wanderer_empire_10" name="Republic Independent Specialist" voice="ironic" is_template="true" age="30" default_group="Infantry" is_hero="false" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_10_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_empire" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
        <Trait id="Calculating" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_empire_11']">
    <NPCCharacter id="spc_wanderer_empire_11" name="Republic Independent Specialist" voice="earnest" age="23" default_group="Infantry" is_template="true" is_female="true" is_hero="false" culture="Culture.republic" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_empire_11_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_sturgia_0']">
    <NPCCharacter id="spc_wanderer_sturgia_0" name="Mandalorian Independent Specialist" voice="softspoken" age="23" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_sturgia_0_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_sturgia" />
      </face>
      <Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_sturgia_1']">
    <NPCCharacter id="spc_wanderer_sturgia_1" name="Mandalorian Independent Specialist" voice="earnest" age="22" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_sturgia_1_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_sturgia" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Calculating" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_sturgia_2']">
    <NPCCharacter id="spc_wanderer_sturgia_2" name="Mandalorian Independent Specialist" voice="earnest" age="18" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_sturgia_2_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_sturgia" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_sturgia_3']">
    <NPCCharacter id="spc_wanderer_sturgia_3" name="Mandalorian Independent Specialist" voice="curt" age="32" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_sturgia_3_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_sturgia_4']">
    <NPCCharacter id="spc_wanderer_sturgia_4" name="Mandalorian Independent Specialist" voice="softspoken" age="20" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_sturgia_4_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
      <Traits>
        <Trait id="Calculating" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_sturgia_5']">
    <NPCCharacter id="spc_wanderer_sturgia_5" name="Mandalorian Independent Specialist" voice="curt" age="28" default_group="Infantry" is_hero="false" is_template="true" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_sturgia_5_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_sturgia_6']">
    <NPCCharacter id="spc_wanderer_sturgia_6" name="Mandalorian Independent Specialist" voice="curt" age="21" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_sturgia_6_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_sturgia_7']">
    <NPCCharacter id="spc_wanderer_sturgia_7" name="Mandalorian Independent Specialist" voice="ironic" age="20" default_group="Infantry" is_template="true" is_female="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_sturgia_7_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_sturgia" />
      </face>
      <Traits>
        <Trait id="Honor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_sturgia_8']">
    <NPCCharacter id="spc_wanderer_sturgia_8" name="Mandalorian Independent Specialist" voice="curt" age="24" default_group="Infantry" is_template="true" is_female="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_sturgia_8_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_sturgia" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_sturgia_9']">
    <NPCCharacter id="spc_wanderer_sturgia_9" name="Mandalorian Independent Specialist" voice="ironic" age="22" default_group="Infantry" is_template="true" is_female="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_sturgia_9_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_sturgia" />
      </face>
      <Traits>
        <Trait id="Honor" value="-1" />
        <Trait id="Calculating" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_battania_0']">
    <NPCCharacter id="spc_wanderer_battania_0" name="Independent Independent Specialist" voice="ironic" age="28" is_female="true" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_battania_0_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
        <Trait id="Honor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_battania_1']">
    <NPCCharacter id="spc_wanderer_battania_1" name="Independent Independent Specialist" voice="earnest" age="24" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.neutral_systems" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_battania_1_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_battania_2']">
    <NPCCharacter id="spc_wanderer_battania_2" name="Independent Independent Specialist" voice="ironic" age="25" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.neutral_systems" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_battania_2_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_battania_3']">
    <NPCCharacter id="spc_wanderer_battania_3" name="Independent Independent Specialist" voice="ironic" age="32" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.neutral_systems" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_battania_3_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_battania_4']">
    <NPCCharacter id="spc_wanderer_battania_4" name="Independent Independent Specialist" voice="ironic" age="22" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.neutral_systems" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_battania_4_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_battania_5']">
    <NPCCharacter id="spc_wanderer_battania_5" name="Independent Independent Specialist" voice="softspoken" age="20" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.neutral_systems" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_battania_5_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
        <Trait id="Mercy" value="1" />
        <Trait id="Valor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_battania_6']">
    <NPCCharacter id="spc_wanderer_battania_6" name="Independent Independent Specialist" voice="ironic" age="18" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.neutral_systems" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_battania_6_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
      <Traits>
        <Trait id="Calculating" value="-1" />
        <Trait id="Honor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_battania_7']">
    <NPCCharacter id="spc_wanderer_battania_7" name="Independent Independent Specialist" voice="ironic" age="18" is_female="true" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.neutral_systems" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_battania_7_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_battania_8']">
    <NPCCharacter id="spc_wanderer_battania_8" name="Independent Independent Specialist" voice="curt" age="21" is_female="true" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.neutral_systems" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_battania_8_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Calculating" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_battania_9']">
    <NPCCharacter id="spc_wanderer_battania_9" name="Independent Independent Specialist" voice="ironic" age="18" is_female="false" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.neutral_systems" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_battania_9_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_0']">
    <NPCCharacter id="spc_wanderer_vlandia_0" name="Mandalorian Independent Specialist" voice="earnest" age="29" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_0_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
      <Traits>
        <Trait id="Mercy" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_1']">
    <NPCCharacter id="spc_wanderer_vlandia_1" name="Mandalorian Independent Specialist" voice="earnest" age="21" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_1_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Generosity" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_2']">
    <NPCCharacter id="spc_wanderer_vlandia_2" name="Mandalorian Independent Specialist" voice="earnest" age="18" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_2_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_3']">
    <NPCCharacter id="spc_wanderer_vlandia_3" name="Mandalorian Independent Specialist" voice="curt" age="27" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_3_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_4']">
    <NPCCharacter id="spc_wanderer_vlandia_4" name="Mandalorian Independent Specialist" voice="ironic" age="24" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_4_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
      <Traits>
        <Trait id="Honor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_5']">
    <NPCCharacter id="spc_wanderer_vlandia_5" name="Mandalorian Independent Specialist" voice="softspoken" age="20" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_5_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_6']">
    <NPCCharacter id="spc_wanderer_vlandia_6" name="Mandalorian Independent Specialist" voice="curt" age="24" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_6_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
        <Trait id="Valor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_7']">
    <NPCCharacter id="spc_wanderer_vlandia_7" name="Mandalorian Independent Specialist" voice="ironic" age="21" is_female="true" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_7_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_8']">
    <NPCCharacter id="spc_wanderer_vlandia_8" name="Mandalorian Independent Specialist" voice="softspoken" age="20" default_group="Infantry" is_template="true" is_female="false" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_8_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townsman_vlandia" />
      </face>
      <Traits>
        <Trait id="Generosity" value="1" />
        <Trait id="Mercy" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_9']">
    <NPCCharacter id="spc_wanderer_vlandia_9" name="Mandalorian Independent Specialist" voice="ironic" age="20" default_group="Infantry" is_template="true" is_female="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_9_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Calculating" value="-1" />
        <Trait id="Honor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_10']">
    <NPCCharacter id="spc_wanderer_vlandia_10" name="Mandalorian Independent Specialist" voice="ironic" age="21" default_group="Infantry" is_template="true" is_female="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_10_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_11']">
    <NPCCharacter id="spc_wanderer_vlandia_11" name="Mandalorian Independent Specialist" voice="earnest" age="21" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_11_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_vlandia_12']">
    <NPCCharacter id="spc_wanderer_vlandia_12" name="Mandalorian Independent Specialist" voice="softspoken" age="23" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.new_mandalorians" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_vlandia_12_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
      <Traits>
        <Trait id="Mercy" value="1" />
        <Trait id="Valor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_aserai_0']">
    <NPCCharacter id="spc_wanderer_aserai_0" name="Outer Rim Independent Specialist" voice="ironic" age="22" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_aserai_0_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <Traits>
        <Trait id="Mercy" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_aserai_1']">
    <NPCCharacter id="spc_wanderer_aserai_1" name="Outer Rim Independent Specialist" voice="earnest" age="20" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_aserai_1_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_aserai_2']">
    <NPCCharacter id="spc_wanderer_aserai_2" name="Outer Rim Independent Specialist" voice="ironic" age="20" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_aserai_2_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_aserai_3']">
    <NPCCharacter id="spc_wanderer_aserai_3" name="Outer Rim Independent Specialist" voice="softspoken" age="32" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_aserai_3_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_aserai_4']">
    <NPCCharacter id="spc_wanderer_aserai_4" name="Outer Rim Independent Specialist" voice="ironic" age="21" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_aserai_4_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
        <Trait id="Mercy" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_aserai_5']">
    <NPCCharacter id="spc_wanderer_aserai_5" name="Outer Rim Independent Specialist" voice="curt" age="22" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_aserai_5_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Honor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_aserai_6']">
    <NPCCharacter id="spc_wanderer_aserai_6" name="Outer Rim Independent Specialist" voice="curt" age="29" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_aserai_6_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
      <Traits>
        <Trait id="Calculating" value="-1" />
        <Trait id="Valor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_aserai_7']">
    <NPCCharacter id="spc_wanderer_aserai_7" name="Outer Rim Independent Specialist" voice="curt" age="20" is_female="true" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_aserai_7_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_aserai_8']">
    <NPCCharacter id="spc_wanderer_aserai_8" name="Outer Rim Independent Specialist" voice="softspoken" age="24" is_female="true" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_aserai_8_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
        <Trait id="Valor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_aserai_9']">
    <NPCCharacter id="spc_wanderer_aserai_9" name="Outer Rim Independent Specialist" voice="ironic" age="19" is_female="true" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_aserai_9_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_aserai" />
      </face>
      <Traits>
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_aserai_10']">
    <NPCCharacter id="spc_wanderer_aserai_10" name="Outer Rim Independent Specialist" voice="ironic" age="21" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_aserai_10_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_khuzait_0']">
    <NPCCharacter id="spc_wanderer_khuzait_0" name="Outer Rim Independent Specialist" voice="softspoken" age="28" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_khuzait_0_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_khuzait_1']">
    <NPCCharacter id="spc_wanderer_khuzait_1" name="Outer Rim Independent Specialist" voice="curt" age="22" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_khuzait_1_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_khuzait_2']">
    <NPCCharacter id="spc_wanderer_khuzait_2" name="Outer Rim Independent Specialist" voice="earnest" age="18" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_khuzait_2_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Mercy" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_khuzait_3']">
    <NPCCharacter id="spc_wanderer_khuzait_3" name="Outer Rim Independent Specialist" voice="curt" age="32" default_group="Infantry" is_hero="false" is_template="true" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_khuzait_3_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_khuzait_4']">
    <NPCCharacter id="spc_wanderer_khuzait_4" name="Outer Rim Independent Specialist" voice="ironic" age="19" default_group="Infantry" is_hero="false" is_template="true" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_khuzait_4_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_khuzait_5']">
    <NPCCharacter id="spc_wanderer_khuzait_5" name="Outer Rim Independent Specialist" voice="softspoken" age="18" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_khuzait_5_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wanderer_khuzait_6']">
    <NPCCharacter id="spc_wanderer_khuzait_6" name="Outer Rim Independent Specialist" voice="curt" age="18" default_group="Infantry" is_template="true" is_hero="false" culture="Culture.hutt" occupation="Wanderer" skill_template="SkillSet.spc_wanderer_khuzait_6_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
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
</xsl:stylesheet>