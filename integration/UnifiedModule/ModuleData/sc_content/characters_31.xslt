<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='spc_skolderbrotva_leader_2']">
    <NPCCharacter id="spc_skolderbrotva_leader_2" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_skolderbrotva_leader_2_skills" occupation="Lord" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='spc_skolderbrotva_leader_3']">
    <NPCCharacter id="spc_skolderbrotva_leader_3" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_skolderbrotva_leader_3_skills" occupation="Lord" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='spc_ghilman_leader_0']">
    <NPCCharacter id="spc_ghilman_leader_0" name="Outer Rim Regional Officer" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_ghilman_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_ghilman" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Generosity" value="1" />
        <Trait id="Commander" value="14" />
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
  <xsl:template match="NPCCharacter[@id='spc_ghilman_leader_1']">
    <NPCCharacter id="spc_ghilman_leader_1" name="Outer Rim Regional Officer" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_ghilman_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_ghilman" />
      </face>
      <Traits>
        <Trait id="Honor" value="-1" />
        <Trait id="Calculating" value="1" />
        <Trait id="Commander" value="14" />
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
  <xsl:template match="NPCCharacter[@id='spc_ghilman_leader_2']">
    <NPCCharacter id="spc_ghilman_leader_2" name="Outer Rim Regional Officer" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_ghilman_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_ghilman" />
      </face>
      <Traits>
        <Trait id="Honor" value="-1" />
        <Trait id="Calculating" value="1" />
        <Trait id="Commander" value="14" />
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
  <xsl:template match="NPCCharacter[@id='spc_ghilman_leader_3']">
    <NPCCharacter id="spc_ghilman_leader_3" name="Outer Rim Regional Officer" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_ghilman_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_ghilman" />
      </face>
      <Traits>
        <Trait id="Honor" value="-1" />
        <Trait id="Calculating" value="1" />
        <Trait id="Commander" value="14" />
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
  <xsl:template match="NPCCharacter[@id='spc_legion_of_the_betrayed_leader_0']">
    <NPCCharacter id="spc_legion_of_the_betrayed_leader_0" name="Republic Regional Officer" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_legion_of_the_betrayed_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="+1" />
        <Trait id="Mercy" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_legion_of_the_betrayed_leader_1']">
    <NPCCharacter id="spc_legion_of_the_betrayed_leader_1" name="Republic Regional Officer" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_legion_of_the_betrayed_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="+1" />
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="+1" />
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
  <xsl:template match="NPCCharacter[@id='spc_legion_of_the_betrayed_leader_2']">
    <NPCCharacter id="spc_legion_of_the_betrayed_leader_2" name="Republic Regional Officer" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_legion_of_the_betrayed_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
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
  <xsl:template match="NPCCharacter[@id='spc_legion_of_the_betrayed_leader_3']">
    <NPCCharacter id="spc_legion_of_the_betrayed_leader_3" name="Republic Regional Officer" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_legion_of_the_betrayed_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Valor" value="-1" />
        <Trait id="Honor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_company_of_the_boar_leader_0']">
    <NPCCharacter id="spc_company_of_the_boar_leader_0" name="Mandalorian Regional Officer" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_company_of_the_boar_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_company_of_boar" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_company_of_the_boar_leader_1']">
    <NPCCharacter id="spc_company_of_the_boar_leader_1" name="Mandalorian Regional Officer" voice="earnest" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_company_of_the_boar_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_company_of_boar" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_company_of_the_boar_leader_2']">
    <NPCCharacter id="spc_company_of_the_boar_leader_2" name="Mandalorian Regional Officer" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_company_of_the_boar_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_company_of_boar" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Honor" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_company_of_the_boar_leader_3']">
    <NPCCharacter id="spc_company_of_the_boar_leader_3" name="Mandalorian Regional Officer" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_company_of_the_boar_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_company_of_boar" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Honor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wolfskins_leader_0']">
    <NPCCharacter id="spc_wolfskins_leader_0" name="Independent Regional Officer" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_wolfskins_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_wolfskin" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Mercy" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_wolfskins_leader_1']">
    <NPCCharacter id="spc_wolfskins_leader_1" name="Independent Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_wolfskins_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_wolfskin" />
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
  <xsl:template match="NPCCharacter[@id='spc_wolfskins_leader_2']">
    <NPCCharacter id="spc_wolfskins_leader_2" name="Independent Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_wolfskins_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_wolfskin" />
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
  <xsl:template match="NPCCharacter[@id='spc_wolfskins_leader_3']">
    <NPCCharacter id="spc_wolfskins_leader_3" name="Independent Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_wolfskins_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_wolfskin" />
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
  <xsl:template match="NPCCharacter[@id='spc_beni_zilal_leader_0']">
    <NPCCharacter id="spc_beni_zilal_leader_0" name="Outer Rim Regional Officer" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_beni_zilal_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_beni_zilal" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Mercy" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_beni_zilal_leader_1']">
    <NPCCharacter id="spc_beni_zilal_leader_1" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_beni_zilal_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_beni_zilal" />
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
  <xsl:template match="NPCCharacter[@id='spc_beni_zilal_leader_2']">
    <NPCCharacter id="spc_beni_zilal_leader_2" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_beni_zilal_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_beni_zilal" />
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
  <xsl:template match="NPCCharacter[@id='spc_beni_zilal_leader_3']">
    <NPCCharacter id="spc_beni_zilal_leader_3" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_beni_zilal_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_beni_zilal" />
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
  <xsl:template match="NPCCharacter[@id='spc_brotherhood_of_woods_leader_0']">
    <NPCCharacter id="spc_brotherhood_of_woods_leader_0" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_brotherhood_of_woods_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_brotherhood_of_woods" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_brotherhood_of_woods_leader_1']">
    <NPCCharacter id="spc_brotherhood_of_woods_leader_1" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_brotherhood_of_woods_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_brotherhood_of_woods" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_brotherhood_of_woods_leader_2']">
    <NPCCharacter id="spc_brotherhood_of_woods_leader_2" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_brotherhood_of_woods_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_brotherhood_of_woods" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_brotherhood_of_woods_leader_3']">
    <NPCCharacter id="spc_brotherhood_of_woods_leader_3" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_brotherhood_of_woods_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_brotherhood_of_woods" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_chosen_of_the_sky_leader_0']">
    <NPCCharacter id="spc_chosen_of_the_sky_leader_0" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_chosen_of_the_sky_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_chosen_of_the_sky_leader_1']">
    <NPCCharacter id="spc_chosen_of_the_sky_leader_1" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_chosen_of_the_sky_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_chosen_of_the_sky_leader_2']">
    <NPCCharacter id="spc_chosen_of_the_sky_leader_2" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_chosen_of_the_sky_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_chosen_of_the_sky_leader_3']">
    <NPCCharacter id="spc_chosen_of_the_sky_leader_3" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_chosen_of_the_sky_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_lakepike_leader_0']">
    <NPCCharacter id="spc_lakepike_leader_0" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_lakepike_leader_0_skills" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_lakepike" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_lakepike_leader_1']">
    <NPCCharacter id="spc_lakepike_leader_1" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_lakepike_leader_1_skills" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_lakepike" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_lakepike_leader_2']">
    <NPCCharacter id="spc_lakepike_leader_2" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_lakepike_leader_2_skills" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_lakepike" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_lakepike_leader_3']">
    <NPCCharacter id="spc_lakepike_leader_3" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_lakepike_leader_3_skills" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_lakepike" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_hidden_hand_leader_0']">
    <NPCCharacter id="spc_hidden_hand_leader_0" name="Republic Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_hidden_hand_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_hidden_hand" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
        <Trait id="Calculating" value="1" />
        <Trait id="Commander" value="13" />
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
  <xsl:template match="NPCCharacter[@id='spc_hidden_hand_leader_1']">
    <NPCCharacter id="spc_hidden_hand_leader_1" name="Republic Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_hidden_hand_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_hidden_hand" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_hidden_hand_leader_2']">
    <NPCCharacter id="spc_hidden_hand_leader_2" name="Republic Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_hidden_hand_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_hidden_hand" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_hidden_hand_leader_3']">
    <NPCCharacter id="spc_hidden_hand_leader_3" name="Republic Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_hidden_hand_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_hidden_hand" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_embers_of_flame_leader_0']">
    <NPCCharacter id="spc_embers_of_flame_leader_0" name="Republic Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_embers_of_flame_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_embers_of_flame" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_embers_of_flame_leader_1']">
    <NPCCharacter id="spc_embers_of_flame_leader_1" name="Republic Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_embers_of_flame_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_embers_of_flame" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_embers_of_flame_leader_2']">
    <NPCCharacter id="spc_embers_of_flame_leader_2" name="Republic Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_embers_of_flame_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_embers_of_flame" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_embers_of_flame_leader_3']">
    <NPCCharacter id="spc_embers_of_flame_leader_3" name="Republic Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_embers_of_flame_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_embers_of_flame" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_jawwal_leader_0']">
    <NPCCharacter id="spc_jawwal_leader_0" name="Outer Rim Regional Officer" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_jawwal_leader_0_skills" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_jawwal" />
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
  <xsl:template match="NPCCharacter[@id='spc_jawwal_leader_1']">
    <NPCCharacter id="spc_jawwal_leader_1" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_jawwal_leader_1_skills" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_jawwal" />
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
  <xsl:template match="NPCCharacter[@id='spc_jawwal_leader_2']">
    <NPCCharacter id="spc_jawwal_leader_2" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_jawwal_leader_2_skills" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_jawwal" />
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
  <xsl:template match="NPCCharacter[@id='spc_jawwal_leader_3']">
    <NPCCharacter id="spc_jawwal_leader_3" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_jawwal_leader_3_skills" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_jawwal" />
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
  <xsl:template match="NPCCharacter[@id='spc_karakhuzaits_leader_0']">
    <NPCCharacter id="spc_karakhuzaits_leader_0" name="Outer Rim Regional Officer" voice="curt" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_karakhuzaits_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Honor" value="1" />
        <Trait id="Valor" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_karakhuzaits_leader_1']">
    <NPCCharacter id="spc_karakhuzaits_leader_1" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_karakhuzaits_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_karakhuzaits_leader_2']">
    <NPCCharacter id="spc_karakhuzaits_leader_2" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_karakhuzaits_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_karakhuzaits_leader_3']">
    <NPCCharacter id="spc_karakhuzaits_leader_3" name="Outer Rim Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_karakhuzaits_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
      <Traits>
        <Trait id="Mercy" value="-1" />
        <Trait id="Generosity" value="1" />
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
  <xsl:template match="NPCCharacter[@id='spc_forest_people_leader_0']">
    <NPCCharacter id="spc_forest_people_leader_0" name="Mandalorian Regional Officer" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_forest_people_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Mercy" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_forest_people_leader_1']">
    <NPCCharacter id="spc_forest_people_leader_1" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_forest_people_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='spc_forest_people_leader_2']">
    <NPCCharacter id="spc_forest_people_leader_2" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_forest_people_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='spc_forest_people_leader_3']">
    <NPCCharacter id="spc_forest_people_leader_3" name="Mandalorian Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_forest_people_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='spc_eleftheroi_leader_0']">
    <NPCCharacter id="spc_eleftheroi_leader_0" name="Republic Regional Officer" voice="ironic" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_eleftheroi_leader_0" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_eleftheroi" />
      </face>
      <Traits>
        <Trait id="Valor" value="1" />
        <Trait id="Mercy" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='spc_eleftheroi_leader_1']">
    <NPCCharacter id="spc_eleftheroi_leader_1" name="Republic Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_eleftheroi_leader_1" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_eleftheroi" />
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
  <xsl:template match="NPCCharacter[@id='spc_eleftheroi_leader_2']">
    <NPCCharacter id="spc_eleftheroi_leader_2" name="Republic Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_eleftheroi_leader_2" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_eleftheroi" />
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
  <xsl:template match="NPCCharacter[@id='spc_eleftheroi_leader_3']">
    <NPCCharacter id="spc_eleftheroi_leader_3" name="Republic Regional Officer" voice="softspoken" is_template="true" default_group="Infantry" is_hero="false" culture="Culture.republic" skill_template="SkillSet.spc_eleftheroi_leader_3" occupation="Lord" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_eleftheroi" />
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
  <xsl:template match="NPCCharacter[@id='spc_e3_character_1']">
    <NPCCharacter id="spc_e3_character_1" name="Outer Rim Artisan" voice="curt" default_group="Infantry" is_hero="false" culture="Culture.hutt" occupation="Artisan" skill_template="SkillSet.spc_caravan_leader_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
      <skills>
        <skill id="Riding" value="60" />
        <skill id="OneHanded" value="230" />
        <skill id="TwoHanded" value="45" />
        <skill id="Polearm" value="45" />
        <skill id="Crossbow" value="30" />
        <skill id="Bow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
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
  <xsl:template match="NPCCharacter[@id='spc_e3_character_2']">
    <NPCCharacter id="spc_e3_character_2" name="Independent Artisan" voice="softspoken" default_group="Infantry" is_hero="false" is_female="true" culture="Culture.neutral_systems" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="53.17" weight="0.4236" build="0.5168" key="00007805807C0001C7A827AC58665A9B8372893A79A79CC87A2C45760F86787E00086F76081CA07D000000000000000000000000000000000000000000A08140" />
        <BodyPropertiesMax version="4" age="53.17" weight="0.4236" build="0.5168" key="00007805807C0001C7A827AC58665A9B8372893A79A79CC87A2C45760F86787E00086F76081CA07D000000000000000000000000000000000000000000A08140" />
        <hair_tags>
          <hair_tag name="battania" />
        </hair_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
      </face>
      <skills>
        <skill id="Riding" value="60" />
        <skill id="OneHanded" value="150" />
        <skill id="TwoHanded" value="45" />
        <skill id="Polearm" value="240" />
        <skill id="Crossbow" value="30" />
        <skill id="Bow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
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
  <xsl:template match="NPCCharacter[@id='spc_e3_character_3']">
    <NPCCharacter id="spc_e3_character_3" name="Outer Rim Artisan" voice="softspoken" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="39.85" weight="0.2771" build="0.3747" key="001C900FC0BC20815255F8A86574095877758D62A597911744A45EA8D7D8A8790006464506B356AC000000000000000000000000000000000000000000A00180" />
        <BodyPropertiesMax version="4" age="39.85" weight="0.2771" build="0.3747" key="001C900FC0BC20815255F8A86574095877758D62A597911744A45EA8D7D8A8790006464506B356AC000000000000000000000000000000000000000000A00180" />
        <hair_tags>
          <hair_tag name="khuzait" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="khuzait" />
        </beard_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
      </face>
      <skills>
        <skill id="Riding" value="60" />
        <skill id="OneHanded" value="210" />
        <skill id="TwoHanded" value="45" />
        <skill id="Polearm" value="45" />
        <skill id="Crossbow" value="30" />
        <skill id="Bow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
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
  <xsl:template match="NPCCharacter[@id='spc_e3_character_4']">
    <NPCCharacter id="spc_e3_character_4" name="Outer Rim Artisan" voice="softspoken" default_group="Infantry" is_hero="false" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="44.85" weight="0.3925" build="0.4147" key="00165C0FC07C204C97E9B83A8FB6D74A7BA58EA8DFEF46B86BAA076B75583B77000668B506E8A5AF000000000000000000000000000000000000000000A060C1" />
        <BodyPropertiesMax version="4" age="44.85" weight="0.3925" build="0.4147" key="00165C0FC07C204C97E9B83A8FB6D74A7BA58EA8DFEF46B86BAA076B75583B77000668B506E8A5AF000000000000000000000000000000000000000000A060C1" />
        <hair_tags>
          <hair_tag name="khuzait" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="khuzait" />
        </beard_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
      </face>
      <skills>
        <skill id="Riding" value="60" />
        <skill id="OneHanded" value="205" />
        <skill id="TwoHanded" value="45" />
        <skill id="Polearm" value="45" />
        <skill id="Crossbow" value="30" />
        <skill id="Bow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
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
  <xsl:template match="NPCCharacter[@id='spc_e3_character_5']">
    <NPCCharacter id="spc_e3_character_5" name="Republic Artisan" voice="softspoken" default_group="Infantry" is_hero="false" is_female="true" culture="Culture.republic" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="39.3" weight="0.357" build="0.4103" key="0022C40E509C00056B11988100457558FE80181F00B0C1939B56FFB0171FDE3F00065F4506FB105A000000000000000000000000000000000000000000A02143" />
        <BodyPropertiesMax version="4" age="39.3" weight="0.357" build="0.4103" key="0022C40E509C00056B11988100457558FE80181F00B0C1939B56FFB0171FDE3F00065F4506FB105A000000000000000000000000000000000000000000A02143" />
        <hair_tags>
          <hair_tag name="empire" />
        </hair_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
      </face>
      <skills>
        <skill id="Riding" value="60" />
        <skill id="OneHanded" value="235" />
        <skill id="TwoHanded" value="45" />
        <skill id="Polearm" value="45" />
        <skill id="Crossbow" value="30" />
        <skill id="Bow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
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
  <xsl:template match="NPCCharacter[@id='spc_e3_character_6']">
    <NPCCharacter id="spc_e3_character_6" name="Independent Artisan" voice="softspoken" default_group="Infantry" is_hero="false" culture="Culture.neutral_systems" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Artisan" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="42.63" weight="0.428" build="0.4325" key="0000040CD47C07824E71308742A672DAF340883090C6B40F7F0D0E790F8070EE00066F7506FCA8D2000000000000000000000000000000000000000000A04000" />
        <BodyPropertiesMax version="4" age="42.63" weight="0.428" build="0.4325" key="0000040CD47C07824E71308742A672DAF340883090C6B40F7F0D0E790F8070EE00066F7506FCA8D2000000000000000000000000000000000000000000A04000" />
        <hair_tags>
          <hair_tag name="battania" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="battania" />
        </beard_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
      </face>
      <skills>
        <skill id="Riding" value="60" />
        <skill id="OneHanded" value="215" />
        <skill id="TwoHanded" value="45" />
        <skill id="Polearm" value="45" />
        <skill id="Crossbow" value="30" />
        <skill id="Bow" value="30" />
        <skill id="Throwing" value="30" />
      </skills>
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
</xsl:stylesheet>