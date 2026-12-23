<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='spc_notable_sturgia_10']">
    <NPCCharacter id="spc_notable_sturgia_10" name="Mandalorian Community Representative" voice="softspoken" is_template="true" default_group="Infantry" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_sturgia_10" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_sturgia_headman_1']">
    <NPCCharacter id="spc_sturgia_headman_1" name="Mandalorian Local Administrator" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_sturgia_headman_1" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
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
  <xsl:template match="NPCCharacter[@id='spc_sturgia_headman_2']">
    <NPCCharacter id="spc_sturgia_headman_2" name="Mandalorian Local Administrator" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_sturgia_headman_2" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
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
  <xsl:template match="NPCCharacter[@id='spc_sturgia_headman_3']">
    <NPCCharacter id="spc_sturgia_headman_3" name="Mandalorian Local Administrator" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_sturgia_headman_3" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_merch1']">
    <NPCCharacter id="spc_notable_vlandia_merch1" name="Mandalorian Merchant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_merch1" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_merch2']">
    <NPCCharacter id="spc_notable_vlandia_merch2" name="Mandalorian Merchant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_merch2" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
      <Traits>
        <Trait id="Commander" value="2" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_merch3']">
    <NPCCharacter id="spc_notable_vlandia_merch3" name="Mandalorian Merchant" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_merch3" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
      <Traits>
        <Trait id="Commander" value="3" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_merch4']">
    <NPCCharacter id="spc_notable_vlandia_merch4" name="Mandalorian Merchant" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_merch4" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
      <Traits>
        <Trait id="Commander" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_merch5']">
    <NPCCharacter id="spc_notable_vlandia_merch5" name="Mandalorian Merchant" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_merch5" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_1']">
    <NPCCharacter id="spc_notable_vlandia_1" name="Mandalorian Merchant" voice="ironic" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_1" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_1b']">
    <NPCCharacter id="spc_notable_vlandia_1b" name="Mandalorian Merchant" voice="ironic" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_1b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_2']">
    <NPCCharacter id="spc_notable_vlandia_2" name="Mandalorian Spiritual Adviser" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_2" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_3']">
    <NPCCharacter id="spc_notable_vlandia_3" name="Mandalorian Spiritual Adviser" voice="earnest" is_template="true" default_group="Infantry" is_female="true" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_3" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_vlandia_gangleader_1']">
    <NPCCharacter id="spc_vlandia_gangleader_1" name="Mandalorian Syndicate Lieutenant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_vlandia_gangleader_1" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_vlandia_gangleader_2']">
    <NPCCharacter id="spc_vlandia_gangleader_2" name="Mandalorian Syndicate Lieutenant" voice="ironic" is_template="true" default_group="Infantry" is_female="true" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_vlandia_gangleader_2" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_vlandia_gangleader_3']">
    <NPCCharacter id="spc_vlandia_gangleader_3" name="Mandalorian Syndicate Lieutenant" voice="ironic" is_template="true" default_group="Infantry" is_female="true" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_vlandia_gangleader_3" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_vlandia" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Calculating" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_artisan_1']">
    <NPCCharacter id="spc_notable_vlandia_artisan_1" name="Mandalorian Artisan" voice="earnest" is_template="true" default_group="Infantry" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_artisan_1" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_artisan_2']">
    <NPCCharacter id="spc_notable_vlandia_artisan_2" name="Mandalorian Artisan" voice="curt" is_template="true" default_group="Infantry" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_artisan_2" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_rural_1']">
    <NPCCharacter id="spc_notable_vlandia_rural_1" name="Mandalorian Community Representative" voice="curt" is_template="true" default_group="Infantry" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_rural_1" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_vlandia_rural_2']">
    <NPCCharacter id="spc_notable_vlandia_rural_2" name="Mandalorian Community Representative" voice="softspoken" is_template="true" default_group="Infantry" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_notable_vlandia_rural_2" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_vlandia_headman_1']">
    <NPCCharacter id="spc_vlandia_headman_1" name="Mandalorian Local Administrator" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_vlandia_headman_1" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_vlandia_headman_2']">
    <NPCCharacter id="spc_vlandia_headman_2" name="Mandalorian Local Administrator" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_vlandia_headman_2" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_vlandia_headman_3']">
    <NPCCharacter id="spc_vlandia_headman_3" name="Mandalorian Local Administrator" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_vlandia_headman_3" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_battania_merchant_1']">
    <NPCCharacter id="spc_notable_battania_merchant_1" name="Independent Merchant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_battania_merchant_1" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_battania_0b']">
    <NPCCharacter id="spc_notable_battania_0b" name="Independent Merchant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_battania_0b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_battania_0c']">
    <NPCCharacter id="spc_notable_battania_0c" name="Independent Merchant" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_battania_0c" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_battania_0d']">
    <NPCCharacter id="spc_notable_battania_0d" name="Independent Merchant" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_battania_0d" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
      <Traits>
        <Trait id="Commander" value="2" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_battania_0e']">
    <NPCCharacter id="spc_notable_battania_0e" name="Independent Merchant" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_battania_0e" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
      <Traits>
        <Trait id="Commander" value="2" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_battania_1']">
    <NPCCharacter id="spc_notable_battania_1" name="Independent Merchant" voice="ironic" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_battania_1" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_battania_1b']">
    <NPCCharacter id="spc_notable_battania_1b" name="Independent Merchant" voice="softspoken" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_battania_1b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
      </face>
      <Traits>
        <Trait id="Commander" value="3" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_battania_2']">
    <NPCCharacter id="spc_notable_battania_2" name="Independent Spiritual Adviser" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_battania_2" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_battania_3']">
    <NPCCharacter id="spc_notable_battania_3" name="Independent Spiritual Adviser" voice="curt" is_template="true" default_group="Infantry" is_female="true" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_battania_3" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_battania_4']">
    <NPCCharacter id="spc_notable_battania_4" name="Independent Syndicate Lieutenant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_battania_4" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_battania_5']">
    <NPCCharacter id="spc_notable_battania_5" name="Independent Syndicate Lieutenant" voice="ironic" is_template="true" default_group="Infantry" is_female="true" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_battania_5" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_rural_notable_1']">
    <NPCCharacter id="spc_notable_rural_notable_1" name="Independent Community Representative" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_notable_rural_notable_1" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_battania_rural_notable_2']">
    <NPCCharacter id="spc_battania_rural_notable_2" name="Independent Community Representative" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_battania_rural_notable_2" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_battania_artisan_1']">
    <NPCCharacter id="spc_battania_artisan_1" name="Independent Artisan" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_battania_artisan_1" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_battania_artisan_2']">
    <NPCCharacter id="spc_battania_artisan_2" name="Independent Artisan" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_battania_artisan_2" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_battania_artisan_3']">
    <NPCCharacter id="spc_battania_artisan_3" name="Independent Artisan" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_battania_artisan_3" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_battania_headman_1']">
    <NPCCharacter id="spc_battania_headman_1" name="Independent Local Administrator" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_battania_headman_1" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_battania_headman_2']">
    <NPCCharacter id="spc_battania_headman_2" name="Independent Local Administrator" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_battania_headman_2" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_battania_headman_3']">
    <NPCCharacter id="spc_battania_headman_3" name="Independent Local Administrator" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_battania_headman_3" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_khuzait_merchant_1']">
    <NPCCharacter id="spc_notable_khuzait_merchant_1" name="Outer Rim Merchant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_khuzait_merchant_1" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_khuzait_0b']">
    <NPCCharacter id="spc_notable_khuzait_0b" name="Outer Rim Merchant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" occupation="Merchant" skill_template="SkillSet.spc_notable_khuzait_0b" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_khuzait_1']">
    <NPCCharacter id="spc_notable_khuzait_1" name="Outer Rim Merchant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_khuzait_1" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_khuzait_1b']">
    <NPCCharacter id="spc_notable_khuzait_1b" name="Outer Rim Merchant" is_template="true" voice="ironic" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_khuzait_1b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
      <Traits>
        <Trait id="Commander" value="4" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_khuzait_1c']">
    <NPCCharacter id="spc_notable_khuzait_1c" name="Outer Rim Merchant" is_template="true" voice="ironic" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_khuzait_1c" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
      <Traits>
        <Trait id="Commander" value="4" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_khuzait_2']">
    <NPCCharacter id="spc_notable_khuzait_2" name="Outer Rim Merchant" is_template="true" voice="ironic" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_khuzait_2" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_khuzait_2b']">
    <NPCCharacter id="spc_notable_khuzait_2b" name="Outer Rim Merchant" voice="ironic" is_template="true" is_female="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_khuzait_2b" occupation="Merchant" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_khuzait_3']">
    <NPCCharacter id="spc_notable_khuzait_3" name="Outer Rim Spiritual Adviser" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_notable_khuzait_3" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_notable_khuzait_4']">
    <NPCCharacter id="spc_notable_khuzait_4" name="Outer Rim Spiritual Adviser" voice="softspoken" is_template="true" default_group="Infantry" is_female="true" culture="Culture.hutt" skill_template="SkillSet.spc_notable_khuzait_4" occupation="Preacher" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_khuzait_gangleader_1']">
    <NPCCharacter id="spc_khuzait_gangleader_1" name="Outer Rim Syndicate Lieutenant" voice="curt" is_template="true" default_group="Infantry" is_female="true" culture="Culture.hutt" skill_template="SkillSet.spc_khuzait_gangleader_1" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.townswoman_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_khuzait_gangleader_2']">
    <NPCCharacter id="spc_khuzait_gangleader_2" name="Outer Rim Syndicate Lieutenant" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_khuzait_gangleader_2" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_khuzait_gangleader_3']">
    <NPCCharacter id="spc_khuzait_gangleader_3" name="Outer Rim Syndicate Lieutenant" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_khuzait_gangleader_3" occupation="GangLeader" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Calculating" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_khuzait_rural_notable_1']">
    <NPCCharacter id="spc_khuzait_rural_notable_1" name="Outer Rim Community Representative" is_template="true" voice="ironic" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_khuzait_rural_notable_1" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_khuzait_rural_notable_2']">
    <NPCCharacter id="spc_khuzait_rural_notable_2" name="Outer Rim Community Representative" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_khuzait_rural_notable_2" occupation="RuralNotable" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_khuzait_artisan_1']">
    <NPCCharacter id="spc_khuzait_artisan_1" name="Outer Rim Artisan" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_khuzait_artisan_1" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_khuzait_artisan_2']">
    <NPCCharacter id="spc_khuzait_artisan_2" name="Outer Rim Artisan" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_khuzait_artisan_2" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_khuzait_artisan_3']">
    <NPCCharacter id="spc_khuzait_artisan_3" name="Outer Rim Artisan" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_khuzait_artisan_3" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_khuzait_headman_1']">
    <NPCCharacter id="spc_khuzait_headman_1" name="Outer Rim Local Administrator" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_khuzait_headman_1" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_khuzait_headman_2']">
    <NPCCharacter id="spc_khuzait_headman_2" name="Outer Rim Local Administrator" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_khuzait_headman_2" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_khuzait_headman_3']">
    <NPCCharacter id="spc_khuzait_headman_3" name="Outer Rim Local Administrator" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_khuzait_headman_3" occupation="Headman" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='spc_skolderbrotva_leader_0']">
    <NPCCharacter id="spc_skolderbrotva_leader_0" name="Mandalorian Regional Officer" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_skolderbrotva_leader_0_skills" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
        <Trait id="Valor" value="1" />
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="-1" />
        <Trait id="Calculating" value="-1" />
        <Trait id="Commander" value="12" />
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
  <xsl:template match="NPCCharacter[@id='spc_skolderbrotva_leader_1']">
    <NPCCharacter id="spc_skolderbrotva_leader_1" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_skolderbrotva_leader_1_skills" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
      <Traits>
        <Trait id="Calculating" value="1" />
        <Trait id="Commander" value="12" />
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
</xsl:stylesheet>