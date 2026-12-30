<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_2_sturgia']">
    <NPCCharacter id="weapon_practice_stage_2_sturgia" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.new_mandalorians" name="Mandalorian Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_3_sturgia']">
    <NPCCharacter id="weapon_practice_stage_3_sturgia" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.new_mandalorians" name="Mandalorian Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='gear_practice_dummy_battania']">
    <NPCCharacter id="gear_practice_dummy_battania" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.neutral_systems" name="Independent Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_1_battania']">
    <NPCCharacter id="weapon_practice_stage_1_battania" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.neutral_systems" name="Independent Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_2_battania']">
    <NPCCharacter id="weapon_practice_stage_2_battania" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.neutral_systems" name="Independent Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_3_battania']">
    <NPCCharacter id="weapon_practice_stage_3_battania" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.neutral_systems" name="Independent Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='gear_practice_dummy_khuzait']">
    <NPCCharacter id="gear_practice_dummy_khuzait" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_1_khuzait']">
    <NPCCharacter id="weapon_practice_stage_1_khuzait" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_2_khuzait']">
    <NPCCharacter id="weapon_practice_stage_2_khuzait" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_3_khuzait']">
    <NPCCharacter id="weapon_practice_stage_3_khuzait" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='player_char_creation_empire']">
    <NPCCharacter id="player_char_creation_empire" name="Republic Homesteader" default_group="Infantry" is_hero="false" occupation="Villager" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <skills>
        <skill id="OneHanded" value="10" />
        <skill id="TwoHanded" value="5" />
        <skill id="Polearm" value="20" />
        <skill id="Bow" value="20" />
        <skill id="Crossbow" value="0" />
        <skill id="Throwing" value="20" />
        <skill id="Riding" value="5" />
        <skill id="Athletics" value="10" />
        <skill id="Trade" value="5" />
        <skill id="Scouting" value="5" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='player_char_creation_aserai']">
    <NPCCharacter id="player_char_creation_aserai" name="Republic Civilian" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <skills>
        <skill id="OneHanded" value="20" />
        <skill id="TwoHanded" value="5" />
        <skill id="Polearm" value="10" />
        <skill id="Bow" value="15" />
        <skill id="Crossbow" value="0" />
        <skill id="Throwing" value="10" />
        <skill id="Riding" value="10" />
        <skill id="Athletics" value="20" />
        <skill id="Trade" value="5" />
        <skill id="Scouting" value="5" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='player_char_creation_vlandia']">
    <NPCCharacter id="player_char_creation_vlandia" name="Republic Civilian" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
      <skills>
        <skill id="OneHanded" value="10" />
        <skill id="TwoHanded" value="20" />
        <skill id="Polearm" value="20" />
        <skill id="Bow" value="0" />
        <skill id="Crossbow" value="10" />
        <skill id="Throwing" value="5" />
        <skill id="Riding" value="15" />
        <skill id="Athletics" value="10" />
        <skill id="Trade" value="5" />
        <skill id="Scouting" value="5" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='player_char_creation_sturgia']">
    <NPCCharacter id="player_char_creation_sturgia" name="Republic Civilian" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <skills>
        <skill id="OneHanded" value="20" />
        <skill id="TwoHanded" value="5" />
        <skill id="Polearm" value="20" />
        <skill id="Bow" value="10" />
        <skill id="Crossbow" value="0" />
        <skill id="Throwing" value="20" />
        <skill id="Riding" value="0" />
        <skill id="Athletics" value="15" />
        <skill id="Trade" value="5" />
        <skill id="Scouting" value="5" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='player_char_creation_battania']">
    <NPCCharacter id="player_char_creation_battania" name="Republic Civilian" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
      <skills>
        <skill id="OneHanded" value="5" />
        <skill id="TwoHanded" value="20" />
        <skill id="Polearm" value="10" />
        <skill id="Bow" value="25" />
        <skill id="Crossbow" value="0" />
        <skill id="Throwing" value="10" />
        <skill id="Riding" value="0" />
        <skill id="Athletics" value="20" />
        <skill id="Trade" value="5" />
        <skill id="Scouting" value="5" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='player_char_creation_khuzait']">
    <NPCCharacter id="player_char_creation_khuzait" name="Republic Civilian" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
      <skills>
        <skill id="OneHanded" value="10" />
        <skill id="TwoHanded" value="5" />
        <skill id="Polearm" value="15" />
        <skill id="Bow" value="15" />
        <skill id="Crossbow" value="0" />
        <skill id="Throwing" value="10" />
        <skill id="Riding" value="25" />
        <skill id="Athletics" value="10" />
        <skill id="Trade" value="5" />
        <skill id="Scouting" value="5" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='huskarl_swordsman']">
    <NPCCharacter id="huskarl_swordsman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='xerina']">
    <NPCCharacter id="xerina" default_group="Infantry" is_female="true" is_hero="false" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level26_template_skills" is_hidden_encyclopedia="true" is_obsolete="true">
      <face>
        <BodyProperties version="4" age="32.64" weight="0" build="0.4547" key="000B7408803C10046F90BC00B2977887957995866795A3633A86FFFF29AB7B4A00070274070F1018000000000000000000000000000000000000000000F04040" />
        <BodyPropertiesMax version="4" age="32.64" weight="0" build="0.4547" key="000B7408803C10046F90BC00B2977887957995866795A3633A86FFFF29AB7B4A00070274070F1018000000000000000000000000000000000000000000F04040" />
        <hair_tags>
          <hair_tag name="sturgia" />
        </hair_tags>
        <tattoo_tags>
          <tattoo_tag name="Cleanface" />
        </tattoo_tags>
      </face>
      <skills>
        <skill id="Riding" value="40" />
      </skills>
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
  <xsl:template match="NPCCharacter[@id='kradus']">
    <NPCCharacter id="kradus" default_group="Infantry" is_hero="false" level="26" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level26_template_skills" is_hidden_encyclopedia="true" is_obsolete="true">
      <face>
        <BodyProperties version="4" age="39.85" weight="0.2904" build="0.2993" key="00009801400015C10E70663A8574F4576138AEEB3588CA07A6CB1F8ED1B8B86F00044A750477759B000000000000000000000000000000000000000000F02140" />
        <BodyPropertiesMax version="4" age="39.85" weight="0.2904" build="0.2993" key="00009801400015C10E70663A8574F4576138AEEB3588CA07A6CB1F8ED1B8B86F00044A750477759B000000000000000000000000000000000000000000F02140" />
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
        <skill id="Riding" value="40" />
      </skills>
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
  <xsl:template match="NPCCharacter[@id='dranton']">
    <NPCCharacter id="dranton" default_group="Infantry" is_hero="false" level="26" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level26_template_skills" is_hidden_encyclopedia="true" is_obsolete="true">
      <face>
        <BodyProperties version="4" age="26.53" weight="0.2149" build="0.2993" key="0000FC0E40003004EEE7891D3D939C8635F7F10EDF0689FD00EE70F0CCB839BA000430030FF800F0000000000000000000000000000000000000000000F00000" />
        <BodyPropertiesMax version="4" age="26.53" weight="0.2149" build="0.2993" key="0000FC0E40003004EEE7891D3D939C8635F7F10EDF0689FD00EE70F0CCB839BA000430030FF800F0000000000000000000000000000000000000000000F00000" />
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
        <skill id="Riding" value="40" />
      </skills>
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
  <xsl:template match="NPCCharacter[@id='regular_fighter']">
    <NPCCharacter id="regular_fighter" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='veteran_fighter']">
    <NPCCharacter id="veteran_fighter" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='champion_fighter']">
    <NPCCharacter id="champion_fighter" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Riding" value="45" />
        <skill id="OneHanded" value="100" />
        <skill id="TwoHanded" value="60" />
        <skill id="Polearm" value="100" />
        <skill id="Bow" value="15" />
        <skill id="Crossbow" value="45" />
        <skill id="Throwing" value="60" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_veteran" />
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
  <xsl:template match="NPCCharacter[@id='sword_sister']">
    <NPCCharacter id="sword_sister" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Riding" value="45" />
        <skill id="OneHanded" value="100" />
        <skill id="TwoHanded" value="60" />
        <skill id="Polearm" value="100" />
        <skill id="Bow" value="15" />
        <skill id="Crossbow" value="45" />
        <skill id="Throwing" value="60" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_veteran" />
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
  <xsl:template match="NPCCharacter[@id='weapon_dummy_one_handed']">
    <NPCCharacter id="weapon_dummy_one_handed" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_dummy_two_handed']">
    <NPCCharacter id="weapon_dummy_two_handed" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_dummy_archer']">
    <NPCCharacter id="weapon_dummy_archer" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_dummy_crossbowman']">
    <NPCCharacter id="weapon_dummy_crossbowman" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_dummy_horseman']">
    <NPCCharacter id="weapon_dummy_horseman" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_dummy_lancer']">
    <NPCCharacter id="weapon_dummy_lancer" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='weapon_dummy_horse_archer']">
    <NPCCharacter id="weapon_dummy_horse_archer" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='gear_dummy_empire']">
    <NPCCharacter id="gear_dummy_empire" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='gear_dummy_vlandia']">
    <NPCCharacter id="gear_dummy_vlandia" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='gear_dummy_aserai']">
    <NPCCharacter id="gear_dummy_aserai" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='gear_dummy_sturgia']">
    <NPCCharacter id="gear_dummy_sturgia" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='gear_dummy_battania']">
    <NPCCharacter id="gear_dummy_battania" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='gear_dummy_khuzait']">
    <NPCCharacter id="gear_dummy_khuzait" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.guard" />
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
  <xsl:template match="NPCCharacter[@id='duel_style_empire']">
    <NPCCharacter id="duel_style_empire" name="Republic Civilian" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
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
  <xsl:template match="NPCCharacter[@id='duel_style_sturgian_0']">
    <NPCCharacter id="duel_style_sturgian_0" name="Republic Civilian" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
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
  <xsl:template match="NPCCharacter[@id='duel_style_sturgian_1']">
    <NPCCharacter id="duel_style_sturgian_1" name="Republic Civilian" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_obsolete="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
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
  <xsl:template match="NPCCharacter[@id='guardians_tier_1']">
    <NPCCharacter id="guardians_tier_1" name="Republic Defence Trooper" level="11" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="55" />
        <skill id="Athletics" value="50" />
        <skill id="OneHanded" value="50" />
        <skill id="Riding" value="15" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_republic_defence_corporal" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.p1_clone_armor_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_trooper" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.p1_clone_armor_trooper" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_trooper" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_trooper" />
          <equipment slot="Leg" id="Item.p1_clone_boots_trooper" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='guardians_tier_2']">
    <NPCCharacter id="guardians_tier_2" name="Republic Defence Corporal" level="16" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="80" />
        <skill id="Athletics" value="70" />
        <skill id="OneHanded" value="70" />
        <skill id="Riding" value="20" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_republic_defence_sergeant" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.p1_clone_armor_corporal" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_corporal" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_corporal" />
          <equipment slot="Leg" id="Item.p1_clone_boots_corporal" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.p1_clone_armor_corporal" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_corporal" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_corporal" />
          <equipment slot="Leg" id="Item.p1_clone_boots_corporal" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='guardians_tier_3']">
    <NPCCharacter id="guardians_tier_3" name="Republic Defence Sergeant" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="105" />
        <skill id="Athletics" value="90" />
        <skill id="OneHanded" value="90" />
        <skill id="Riding" value="25" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_republic_defence_veteran" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.p1_clone_armor_sergeant" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_sergeant" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_sergeant" />
          <equipment slot="Leg" id="Item.p1_clone_boots_sergeant" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.p1_clone_armor_sergeant" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_sergeant" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_sergeant" />
          <equipment slot="Leg" id="Item.p1_clone_boots_sergeant" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='galloglass_tier_1']">
    <NPCCharacter id="galloglass_tier_1" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='galloglass_tier_2']">
    <NPCCharacter id="galloglass_tier_2" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='galloglass_tier_3']">
    <NPCCharacter id="galloglass_tier_3" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Riding" value="45" />
        <skill id="OneHanded" value="100" />
        <skill id="TwoHanded" value="60" />
        <skill id="Polearm" value="100" />
        <skill id="Bow" value="15" />
        <skill id="Crossbow" value="45" />
        <skill id="Throwing" value="60" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_veteran" />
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
  <xsl:template match="NPCCharacter[@id='mercenary_1']">
    <NPCCharacter id="mercenary_1" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='mercenary_2']">
    <NPCCharacter id="mercenary_2" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='mercenary_3']">
    <NPCCharacter id="mercenary_3" default_group="Ranged" level="21" name="Clone Recon Trooper" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="90" />
        <skill id="Riding" value="100" />
        <skill id="OneHanded" value="100" />
        <skill id="TwoHanded" value="60" />
        <skill id="Polearm" value="110" />
        <skill id="Bow" value="45" />
        <skill id="Crossbow" value="80" />
        <skill id="Throwing" value="15" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_speeder_sergeant" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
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
  <xsl:template match="NPCCharacter[@id='mercenary_4']">
    <NPCCharacter id="mercenary_4" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Riding" value="45" />
        <skill id="OneHanded" value="100" />
        <skill id="TwoHanded" value="60" />
        <skill id="Polearm" value="100" />
        <skill id="Bow" value="15" />
        <skill id="Crossbow" value="45" />
        <skill id="Throwing" value="60" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police_veteran" />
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
  <xsl:template match="NPCCharacter[@id='mercenary_5']">
    <NPCCharacter id="mercenary_5" name="Republic Defence Sergeant" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="105" />
        <skill id="Athletics" value="90" />
        <skill id="OneHanded" value="90" />
        <skill id="Riding" value="25" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_republic_defence_veteran" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.p1_clone_armor_sergeant" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_sergeant" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_sergeant" />
          <equipment slot="Leg" id="Item.p1_clone_boots_sergeant" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.p1_clone_armor_sergeant" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_sergeant" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_sergeant" />
          <equipment slot="Leg" id="Item.p1_clone_boots_sergeant" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='mercenary_6']">
    <NPCCharacter id="mercenary_6" default_group="Ranged" level="21" name="Clone Recon Trooper" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="90" />
        <skill id="Riding" value="100" />
        <skill id="OneHanded" value="100" />
        <skill id="TwoHanded" value="60" />
        <skill id="Polearm" value="110" />
        <skill id="Bow" value="45" />
        <skill id="Crossbow" value="80" />
        <skill id="Throwing" value="15" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_speeder_sergeant" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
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
  <xsl:template match="NPCCharacter[@id='mercenary_7']">
    <NPCCharacter id="mercenary_7" default_group="Infantry" level="26" name="Clone Riot Police Veteran" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="130" />
        <skill id="Riding" value="80" />
        <skill id="OneHanded" value="130" />
        <skill id="TwoHanded" value="60" />
        <skill id="Polearm" value="130" />
        <skill id="Bow" value="20" />
        <skill id="Crossbow" value="60" />
        <skill id="Throwing" value="80" />
      </skills>
      <upgrade_targets>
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
  <xsl:template match="NPCCharacter[@id='mercenary_8']">
    <NPCCharacter id="mercenary_8" name="Republic Defence Veteran" level="26" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="130" />
        <skill id="Athletics" value="110" />
        <skill id="OneHanded" value="110" />
        <skill id="Riding" value="30" />
      </skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_republic_defence_officer" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.p1_clone_armor_veteran_marksman" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_veteran_marksman" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_veteran_marksman" />
          <equipment slot="Leg" id="Item.p1_clone_boots_veteran_marksman" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.p1_clone_armor_veteran_marksman" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_veteran_marksman" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_veteran_marksman" />
          <equipment slot="Leg" id="Item.p1_clone_boots_veteran_marksman" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='mercenary_9']">
    <NPCCharacter id="mercenary_9" default_group="Ranged" level="26" name="Clone Speeder Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.clone_base" />
      </face>
      <skills>
        <skill id="Athletics" value="80" />
        <skill id="Riding" value="130" />
        <skill id="OneHanded" value="130" />
        <skill id="TwoHanded" value="60" />
        <skill id="Polearm" value="160" />
        <skill id="Bow" value="20" />
        <skill id="Crossbow" value="100" />
        <skill id="Throwing" value="80" />
      </skills>
      <upgrade_targets>
		</upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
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
  <xsl:template match="NPCCharacter[@id='neutral_lord_1']">
    <NPCCharacter id="neutral_lord_1" name="Outer Rim Regional Officer" age="51" voice="curt" default_group="Ranged" is_template="true" is_hero="true" culture="Culture.hutt" occupation="Lord" is_hidden_encyclopedia="true" face_mesh_cache="true" skill_template="SkillSet.neutral_lord_1" is_obsolete="true">
      <face>
        <BodyProperties version="4" key="00065C06407C300D44E41771225899957C67A8684A494AB868898A7575D9673300088A38089B6A780000037F0000000F00000037049140010000000001183001" />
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
      <Traits>
        <Trait id="Commander" value="8" />
        <Trait id="Valor" value="1" />
        <Trait id="Honor" value="1" />
        <Trait id="Generosity" value="-1" />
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
  <xsl:template match="NPCCharacter[@id='lord_looters_1']">
    <NPCCharacter id="lord_looters_1" default_group="Infantry" name="{{=urUwa4bf}}Scavenger" level="6" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.looter" />
      </face>
      <skills>
        <skill id="Athletics" value="30" />
        <skill id="Bow" value="20" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="30" />
        <skill id="Riding" value="0" />
        <skill id="Throwing" value="40" />
        <skill id="TwoHanded" value="20" />
      <skill id="Crossbow" value="20" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.bd1_cutter_vibroax" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Item2" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.swept_vibrodagger" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='lord_sea_raiders_1']">
    <NPCCharacter id="lord_sea_raiders_1" default_group="Infantry" name="{{=urUwa4bf}}Scavenger" level="6" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.looter" />
      </face>
      <skills>
        <skill id="Athletics" value="30" />
        <skill id="Bow" value="20" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="30" />
        <skill id="Riding" value="0" />
        <skill id="Throwing" value="40" />
        <skill id="TwoHanded" value="20" />
      <skill id="Crossbow" value="20" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.bd1_cutter_vibroax" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Item2" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.swept_vibrodagger" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='lord_mountain_bandits_1']">
    <NPCCharacter id="lord_mountain_bandits_1" default_group="Infantry" name="{{=urUwa4bf}}Scavenger" level="6" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.looter" />
      </face>
      <skills>
        <skill id="Athletics" value="30" />
        <skill id="Bow" value="20" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="30" />
        <skill id="Riding" value="0" />
        <skill id="Throwing" value="40" />
        <skill id="TwoHanded" value="20" />
      <skill id="Crossbow" value="20" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.bd1_cutter_vibroax" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Item2" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.swept_vibrodagger" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='lord_forest_bandits_1']">
    <NPCCharacter id="lord_forest_bandits_1" default_group="Infantry" name="{{=urUwa4bf}}Scavenger" level="6" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.looter" />
      </face>
      <skills>
        <skill id="Athletics" value="30" />
        <skill id="Bow" value="20" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="30" />
        <skill id="Riding" value="0" />
        <skill id="Throwing" value="40" />
        <skill id="TwoHanded" value="20" />
      <skill id="Crossbow" value="20" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.bd1_cutter_vibroax" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Item2" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.swept_vibrodagger" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='lord_desert_bandits_1']">
    <NPCCharacter id="lord_desert_bandits_1" default_group="Infantry" name="{{=urUwa4bf}}Scavenger" level="6" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.looter" />
      </face>
      <skills>
        <skill id="Athletics" value="30" />
        <skill id="Bow" value="20" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="30" />
        <skill id="Riding" value="0" />
        <skill id="Throwing" value="40" />
        <skill id="TwoHanded" value="20" />
      <skill id="Crossbow" value="20" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.bd1_cutter_vibroax" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Item2" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.swept_vibrodagger" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='lord_steppe_bandits_1']">
    <NPCCharacter id="lord_steppe_bandits_1" default_group="Infantry" name="{{=urUwa4bf}}Scavenger" level="6" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.looter" />
      </face>
      <skills>
        <skill id="Athletics" value="30" />
        <skill id="Bow" value="20" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="30" />
        <skill id="Riding" value="0" />
        <skill id="Throwing" value="40" />
        <skill id="TwoHanded" value="20" />
      <skill id="Crossbow" value="20" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.bd1_cutter_vibroax" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Item2" id="Item.blaster_bolt_medium_red" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.swept_vibrodagger" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        <equipment slot="Item0" id="Item.swsc_gingy_model_73_pistol_sc_v16_recruit" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='main_hero']">
    <NPCCharacter id="main_hero" default_group="Ranged" is_hero="true" voice="earnest" age="22" is_female="false" culture="Culture.neutral_systems" name="Independent Regional Officer" banner_symbol_mesh_name="test_symbol_a" occupation="Lord" banner_symbol_color="FF000000" face_mesh_cache="true" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="3" age="22.55" weight="0.5355" build="0.5015" key="00109C0D8000134D59A4894CAAA8A4A6BC7262A86699976479AD7D8A99877A3A007886030768E986000000000000000000000000000000000000000000FC1142" />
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
        <skill id="OneHanded" value="0" />
        <skill id="TwoHanded" value="0" />
        <skill id="Polearm" value="0" />
        <skill id="Bow" value="0" />
        <skill id="Crossbow" value="0" />
        <skill id="Throwing" value="0" />
        <skill id="Riding" value="0" />
        <skill id="Athletics" value="0" />
        <skill id="Crafting" value="0" />
        <skill id="Tactics" value="0" />
        <skill id="Scouting" value="0" />
        <skill id="Roguery" value="0" />
        <skill id="Leadership" value="0" />
        <skill id="Charm" value="0" />
        <skill id="Trade" value="0" />
        <skill id="Steward" value="0" />
        <skill id="Medicine" value="0" />
        <skill id="Engineering" value="0" />
      </skills>
      <Traits>
        <Trait id="Commander" value="0" />
      </Traits>
      <feats>
			
			
			
			
		</feats>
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
  <xsl:template match="NPCCharacter[@id='sea_raiders_bandit']">
    <NPCCharacter id="sea_raiders_bandit" default_group="Infantry" name="{{=C8DE6L73}}Deserter" level="11" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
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
</xsl:stylesheet>