<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='village_woman_teenager_khuzait']">
    <NPCCharacter id="village_woman_teenager_khuzait" name="Outer Rim Homesteader" age="14" is_female="true" default_group="Infantry" is_hero="false" occupation="Villager" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='village_woman_khuzait']">
    <NPCCharacter id="village_woman_khuzait" default_group="Infantry" is_female="true" level="1" name="Outer Rim Homesteader" occupation="Villager" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_master_aserai']">
    <NPCCharacter id="caravan_master_aserai" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_master_battania']">
    <NPCCharacter id="caravan_master_battania" default_group="Infantry" level="26" name="Clone Riot Police Veteran" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_master_empire']">
    <NPCCharacter id="caravan_master_empire" default_group="Infantry" level="26" name="Clone Riot Police Veteran" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_master_khuzait']">
    <NPCCharacter id="caravan_master_khuzait" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_master_sturgia']">
    <NPCCharacter id="caravan_master_sturgia" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_master_vlandia']">
    <NPCCharacter id="caravan_master_vlandia" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='armed_trader_aserai']">
    <NPCCharacter id="armed_trader_aserai" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='armed_trader_battania']">
    <NPCCharacter id="armed_trader_battania" name="Republic Defence Corporal" level="16" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='armed_trader_empire']">
    <NPCCharacter id="armed_trader_empire" name="Republic Defence Corporal" level="16" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='armed_trader_khuzait']">
    <NPCCharacter id="armed_trader_khuzait" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='armed_trader_sturgia']">
    <NPCCharacter id="armed_trader_sturgia" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='armed_trader_vlandia']">
    <NPCCharacter id="armed_trader_vlandia" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_guard_aserai']">
    <NPCCharacter id="caravan_guard_aserai" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_guard_battania']">
    <NPCCharacter id="caravan_guard_battania" default_group="Ranged" level="21" name="Clone Recon Trooper" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_guard_empire']">
    <NPCCharacter id="caravan_guard_empire" name="Republic Defence Sergeant" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_guard_khuzait']">
    <NPCCharacter id="caravan_guard_khuzait" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_guard_sturgia']">
    <NPCCharacter id="caravan_guard_sturgia" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='caravan_guard_vlandia']">
    <NPCCharacter id="caravan_guard_vlandia" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='veteran_caravan_guard_aserai']">
    <NPCCharacter id="veteran_caravan_guard_aserai" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='veteran_caravan_guard_battania']">
    <NPCCharacter id="veteran_caravan_guard_battania" default_group="Ranged" level="26" name="Clone Speeder Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='veteran_caravan_guard_empire']">
    <NPCCharacter id="veteran_caravan_guard_empire" default_group="Ranged" level="26" name="Clone Speeder Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='veteran_caravan_guard_khuzait']">
    <NPCCharacter id="veteran_caravan_guard_khuzait" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='veteran_caravan_guard_sturgia']">
    <NPCCharacter id="veteran_caravan_guard_sturgia" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='veteran_caravan_guard_vlandia']">
    <NPCCharacter id="veteran_caravan_guard_vlandia" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='aserai_militia_archer']">
    <NPCCharacter id="aserai_militia_archer" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='aserai_militia_veteran_archer']">
    <NPCCharacter id="aserai_militia_veteran_archer" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='aserai_militia_spearman']">
    <NPCCharacter id="aserai_militia_spearman" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='aserai_militia_veteran_spearman']">
    <NPCCharacter id="aserai_militia_veteran_spearman" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_militia_archer']">
    <NPCCharacter id="vlandian_militia_archer" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_militia_veteran_archer']">
    <NPCCharacter id="vlandian_militia_veteran_archer" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_militia_spearman']">
    <NPCCharacter id="vlandian_militia_spearman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_militia_veteran_spearman']">
    <NPCCharacter id="vlandian_militia_veteran_spearman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_militia_archer']">
    <NPCCharacter id="battanian_militia_archer" name="Republic Defence Trooper" level="11" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_militia_veteran_archer']">
    <NPCCharacter id="battanian_militia_veteran_archer" name="Republic Defence Corporal" level="16" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_militia_spearman']">
    <NPCCharacter id="battanian_militia_spearman" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_militia_veteran_spearman']">
    <NPCCharacter id="battanian_militia_veteran_spearman" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_militia_archer']">
    <NPCCharacter id="imperial_militia_archer" name="Republic Defence Trooper" level="11" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_militia_veteran_archer']">
    <NPCCharacter id="imperial_militia_veteran_archer" name="Republic Defence Corporal" level="16" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_militia_spearman']">
    <NPCCharacter id="imperial_militia_spearman" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_militia_veteran_spearman']">
    <NPCCharacter id="imperial_militia_veteran_spearman" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_militia_archer']">
    <NPCCharacter id="sturgian_militia_archer" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_militia_veteran_archer']">
    <NPCCharacter id="sturgian_militia_veteran_archer" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_militia_spearman']">
    <NPCCharacter id="sturgian_militia_spearman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_militia_veteran_spearman']">
    <NPCCharacter id="sturgian_militia_veteran_spearman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_militia_archer']">
    <NPCCharacter id="khuzait_militia_archer" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_militia_veteran_archer']">
    <NPCCharacter id="khuzait_militia_veteran_archer" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_militia_spearman']">
    <NPCCharacter id="khuzait_militia_spearman" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_militia_veteran_spearman']">
    <NPCCharacter id="khuzait_militia_veteran_spearman" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='gear_practice_dummy_empire']">
    <NPCCharacter id="gear_practice_dummy_empire" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" name="Republic Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_1_empire']">
    <NPCCharacter id="weapon_practice_stage_1_empire" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" name="Republic Civilian" skill_template="SkillSet.weapon_practice_stage_1_empire" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_2_empire']">
    <NPCCharacter id="weapon_practice_stage_2_empire" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" name="Republic Civilian" skill_template="SkillSet.weapon_practice_stage_2_empire" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_3_empire']">
    <NPCCharacter id="weapon_practice_stage_3_empire" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.republic" name="Republic Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='gear_practice_dummy_vlandia']">
    <NPCCharacter id="gear_practice_dummy_vlandia" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.new_mandalorians" name="Mandalorian Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_1_vlandia']">
    <NPCCharacter id="weapon_practice_stage_1_vlandia" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.new_mandalorians" name="Mandalorian Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_2_vlandia']">
    <NPCCharacter id="weapon_practice_stage_2_vlandia" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.new_mandalorians" name="Mandalorian Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_3_vlandia']">
    <NPCCharacter id="weapon_practice_stage_3_vlandia" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.new_mandalorians" name="Mandalorian Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='gear_practice_dummy_aserai']">
    <NPCCharacter id="gear_practice_dummy_aserai" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_1_aserai']">
    <NPCCharacter id="weapon_practice_stage_1_aserai" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_2_aserai']">
    <NPCCharacter id="weapon_practice_stage_2_aserai" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_3_aserai']">
    <NPCCharacter id="weapon_practice_stage_3_aserai" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.hutt" name="Outer Rim Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='gear_practice_dummy_sturgia']">
    <NPCCharacter id="gear_practice_dummy_sturgia" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.new_mandalorians" name="Mandalorian Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weapon_practice_stage_1_sturgia']">
    <NPCCharacter id="weapon_practice_stage_1_sturgia" default_group="Infantry" is_hero="false" occupation="Special" culture="Culture.new_mandalorians" name="Mandalorian Civilian" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
</xsl:stylesheet>