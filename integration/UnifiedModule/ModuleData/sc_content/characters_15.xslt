<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.nervous_caravanmaster_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_nervous_caravanmaster_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.nervous_caravanmaster_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_nervous_caravanmaster_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.nervous_caravanmaster_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_nervous_caravanmaster_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.stealth_character']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_stealth_character</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.disguise_default_character']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_disguise_default_character</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.disguise_contractor_character']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_disguise_contractor_character</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.disguise_officer_character']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_disguise_officer_character</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.disguise_shadow_target']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_disguise_shadow_target</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tutorial_npc_tacitus']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tutorial_npc_tacitus</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tutorial_npc_radagos']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tutorial_npc_radagos</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.storymode_quest_refugee_male']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_storymode_quest_refugee_male</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.storymode_quest_refugee_female']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_storymode_quest_refugee_female</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.storymode_imperial_mentor_istiana']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_storymode_imperial_mentor_istiana</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.storymode_imperial_mentor_arzagos']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_storymode_imperial_mentor_arzagos</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.radagos_henchman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_radagos_henchman</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.conspiracy_caravan_master_antiempire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_conspiracy_caravan_master_antiempire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.conspiracy_caravan_master_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_conspiracy_caravan_master_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.conspiracy_commander_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_conspiracy_commander_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.conspiracy_commander_antiempire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_conspiracy_commander_antiempire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tutorial_npc_captive_headman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tutorial_npc_captive_headman</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tutorial_npc_questgiver_villager']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tutorial_npc_questgiver_villager</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.commander_6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_commander_6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.empire' or .='Culture.vakken' or .='Culture.neutral_culture']">
    <xsl:attribute name="{name()}">Culture.republic</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.aserai' or .='Culture.khuzait' or .='Culture.darshi']">
    <xsl:attribute name="{name()}">Culture.hutt</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.sturgia' or .='Culture.vlandia' or .='Culture.nord']">
    <xsl:attribute name="{name()}">Culture.new_mandalorians</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.battania' or .='Culture.neutral_faction']">
    <xsl:attribute name="{name()}">Culture.neutral_systems</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.sea_raiders']">
    <xsl:attribute name="{name()}">Culture.forest_bandits</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.mountain_bandits' or .='Culture.forest_bandits']">
    <xsl:attribute name="{name()}">Culture.sea_raiders</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.desert_bandits']">
    <xsl:attribute name="{name()}">Culture.desert_bandits</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.steppe_bandits']">
    <xsl:attribute name="{name()}">Culture.mountain_bandits</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='Culture.separatistalliance']">
    <xsl:attribute name="{name()}">Culture.separatist</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='EquipmentRoster.default_stealth_equipment_roster']">
    <xsl:attribute name="{name()}">EquipmentRoster.sc_default_stealth_equipment_roster</xsl:attribute>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='facgen_template_test_char_0']">
    <NPCCharacter id="facgen_template_test_char_0" is_template="true" default_group="Infantry" formation_position_preference="Front" level="11" culture="Culture.republic" occupation="Townsfolk" name="Republic Citizen" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='facgen_template_test_char_1']">
    <NPCCharacter id="facgen_template_test_char_1" is_template="true" default_group="Infantry" formation_position_preference="Front" level="11" culture="Culture.republic" occupation="Townsfolk" name="Republic Citizen" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='facgen_template_test_char_2']">
    <NPCCharacter id="facgen_template_test_char_2" is_template="true" default_group="Infantry" formation_position_preference="Front" level="11" culture="Culture.republic" occupation="Townsfolk" name="Republic Citizen" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='facgen_template_test_char_3']">
    <NPCCharacter id="facgen_template_test_char_3" is_template="true" default_group="Infantry" formation_position_preference="Front" level="11" culture="Culture.republic" occupation="Townsfolk" name="Republic Citizen" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='facgen_template_test_char_4']">
    <NPCCharacter id="facgen_template_test_char_4" is_template="true" default_group="Infantry" formation_position_preference="Front" level="11" culture="Culture.republic" occupation="Townsfolk" name="Republic Citizen" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='facgen_template_test_char_5']">
    <NPCCharacter id="facgen_template_test_char_5" is_template="true" default_group="Infantry" formation_position_preference="Front" level="11" culture="Culture.republic" occupation="Townsfolk" name="Republic Citizen" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='facgen_template_test_char_6']">
    <NPCCharacter id="facgen_template_test_char_6" is_template="true" default_group="Infantry" formation_position_preference="Front" level="11" culture="Culture.republic" occupation="Townsfolk" name="Republic Citizen" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='facgen_template_test_char_7']">
    <NPCCharacter id="facgen_template_test_char_7" is_template="true" default_group="Infantry" formation_position_preference="Front" level="11" culture="Culture.republic" occupation="Townsfolk" name="Republic Citizen" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='facgen_template_test_char_8']">
    <NPCCharacter id="facgen_template_test_char_8" is_template="true" default_group="Infantry" formation_position_preference="Front" level="11" culture="Culture.republic" occupation="Townsfolk" name="Republic Citizen" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='facgen_template_test_char_9']">
    <NPCCharacter id="facgen_template_test_char_9" is_template="true" default_group="Infantry" formation_position_preference="Front" level="11" culture="Culture.republic" occupation="Townsfolk" name="Republic Citizen" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_wanderer_equipment_template_battania']">
    <NPCCharacter id="npc_wanderer_equipment_template_battania" default_group="Infantry" is_hero="false" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_armed_wanderer_equipment_template_battania']">
    <NPCCharacter id="npc_armed_wanderer_equipment_template_battania" default_group="Infantry" is_hero="false" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_wanderer_equipment_template_empire']">
    <NPCCharacter id="npc_wanderer_equipment_template_empire" default_group="Infantry" is_hero="false" level="16" name="Republic Civilian" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_armed_wanderer_equipment_template_empire']">
    <NPCCharacter id="npc_armed_wanderer_equipment_template_empire" default_group="Infantry" is_hero="false" level="16" name="Republic Civilian" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_wanderer_equipment_template_aserai']">
    <NPCCharacter id="npc_wanderer_equipment_template_aserai" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_armed_wanderer_equipment_template_aserai']">
    <NPCCharacter id="npc_armed_wanderer_equipment_template_aserai" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_armed_wanderer_equipment_template_khuzait']">
    <NPCCharacter id="npc_armed_wanderer_equipment_template_khuzait" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_companion_equipment_template_khuzait']">
    <NPCCharacter id="npc_companion_equipment_template_khuzait" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_wanderer_equipment_template_vlandia']">
    <NPCCharacter id="npc_wanderer_equipment_template_vlandia" default_group="Infantry" is_hero="false" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_armed_wanderer_equipment_template_vlandia']">
    <NPCCharacter id="npc_armed_wanderer_equipment_template_vlandia" default_group="Infantry" is_hero="false" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_companion_equipment_template_vlandia']">
    <NPCCharacter id="npc_companion_equipment_template_vlandia" default_group="Infantry" is_hero="false" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_companion_equipment_template_battania']">
    <NPCCharacter id="npc_companion_equipment_template_battania" default_group="Infantry" is_hero="false" level="16" name="Independent Civilian" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_wanderer_equipment_template_sturgia']">
    <NPCCharacter id="npc_wanderer_equipment_template_sturgia" default_group="Infantry" is_hero="false" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_armed_wanderer_equipment_template_sturgia']">
    <NPCCharacter id="npc_armed_wanderer_equipment_template_sturgia" default_group="Infantry" is_hero="false" level="16" name="Mandalorian Civilian" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='npc_wanderer_equipment_template_khuzait']">
    <NPCCharacter id="npc_wanderer_equipment_template_khuzait" default_group="Infantry" is_hero="false" level="16" name="Outer Rim Civilian" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_template="true" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='guard']">
    <NPCCharacter id="guard" default_group="Infantry" formation_position_preference="Front" level="11" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <skills>
        <skill id="OneHanded" value="50" />
        <skill id="TwoHanded" value="50" />
        <skill id="Polearm" value="50" />
        <skill id="Crossbow" value="50" />
        <skill id="Bow" value="50" />
        <skill id="Throwing" value="50" />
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
  <xsl:template match="NPCCharacter[@id='villager_khuzait']">
    <NPCCharacter id="villager_khuzait" default_group="Infantry" level="1" name="Outer Rim Homesteader" occupation="Villager" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_khuzait" />
      </face>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_hutt" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='villager_empire']">
    <NPCCharacter id="villager_empire" default_group="Infantry" level="1" name="Republic Homesteader" occupation="Villager" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_empire" />
      </face>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='villager_aserai']">
    <NPCCharacter id="villager_aserai" default_group="Infantry" level="1" age="30" name="Outer Rim Homesteader" occupation="Villager" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_aserai" />
      </face>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_hutt" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='villager_sturgia']">
    <NPCCharacter id="villager_sturgia" default_group="Infantry" level="1" name="Mandalorian Homesteader" occupation="Villager" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_sturgia" />
      </face>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='villager_vlandia']">
    <NPCCharacter id="villager_vlandia" default_group="Infantry" level="1" name="Mandalorian Homesteader" occupation="Villager" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_vlandia" />
      </face>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='villager_battania']">
    <NPCCharacter id="villager_battania" default_group="Infantry" level="1" name="Independent Homesteader" occupation="Villager" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.villager_battania" />
      </face>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.republic_clone_riot_police" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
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