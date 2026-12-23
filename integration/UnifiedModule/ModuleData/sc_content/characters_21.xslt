<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='eleftheroi_tier_1']">
    <NPCCharacter id="eleftheroi_tier_1" default_group="Ranged" level="21" name="Clone Recon Trooper" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='eleftheroi_tier_2']">
    <NPCCharacter id="eleftheroi_tier_2" default_group="Ranged" level="21" name="Clone Recon Trooper" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='eleftheroi_tier_3']">
    <NPCCharacter id="eleftheroi_tier_3" default_group="Ranged" level="21" name="Clone Recon Trooper" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sword_sisters_sister_t3']">
    <NPCCharacter id="sword_sisters_sister_t3" name="Republic Defence Corporal" level="16" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sword_sisters_sister_t4']">
    <NPCCharacter id="sword_sisters_sister_t4" name="Republic Defence Sergeant" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sword_sisters_sister_t5']">
    <NPCCharacter id="sword_sisters_sister_t5" name="Republic Defence Veteran" level="26" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sword_sisters_sister_infantry_t5']">
    <NPCCharacter id="sword_sisters_sister_infantry_t5" name="Republic Defence Veteran" level="26" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='eastern_mercenary']">
    <NPCCharacter id="eastern_mercenary" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='eastern_mercenary_t4']">
    <NPCCharacter id="eastern_mercenary_t4" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='eastern_mercenary_t5']">
    <NPCCharacter id="eastern_mercenary_t5" default_group="Infantry" level="26" name="Clone Riot Police Veteran" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='eastern_mounted_mercenary_t4']">
    <NPCCharacter id="eastern_mounted_mercenary_t4" name="Republic Defence Sergeant" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='eastern_mounted_mercenary_t5']">
    <NPCCharacter id="eastern_mounted_mercenary_t5" name="Republic Defence Veteran" level="26" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='western_mercenary']">
    <NPCCharacter id="western_mercenary" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='western_mercenary_t4']">
    <NPCCharacter id="western_mercenary_t4" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='western_mercenary_t5']">
    <NPCCharacter id="western_mercenary_t5" default_group="Infantry" level="26" name="Clone Riot Police Veteran" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='western_crossbow_t4']">
    <NPCCharacter id="western_crossbow_t4" name="Republic Defence Sergeant" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='western_crossbow_t5']">
    <NPCCharacter id="western_crossbow_t5" name="Republic Defence Veteran" level="26" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='gangster_1']">
    <NPCCharacter id="gangster_1" default_group="Infantry" is_hero="false" level="6" name="Republic Syndicate Enforcer" occupation="Gangster" is_basic_troop="true" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level6_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Smuggler" value="1" />
        <Trait id="Thug" value="1" />
      </Traits>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_local_gangster_2" />
      </upgrade_targets>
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
  <xsl:template match="NPCCharacter[@id='gangster_2']">
    <NPCCharacter id="gangster_2" default_group="Infantry" is_hero="false" level="11" name="Republic Syndicate Enforcer" occupation="Gangster" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level11_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Smuggler" value="2" />
        <Trait id="Thug" value="2" />
      </Traits>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_local_gangster_3" />
      </upgrade_targets>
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
  <xsl:template match="NPCCharacter[@id='gangster_3']">
    <NPCCharacter id="gangster_3" default_group="Infantry" is_hero="false" level="16" name="Republic Syndicate Enforcer" occupation="Gangster" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <Traits>
        <Trait id="Smuggler" value="3" />
        <Trait id="Thug" value="3" />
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
  <xsl:template match="NPCCharacter[@id='prison_guard_empire']">
    <NPCCharacter id="prison_guard_empire" default_group="Infantry" level="21" culture="Culture.republic" occupation="PrisonGuard" name="Republic Detention Guard" skill_template="SkillSet.infantry_heavyinfantry_level21_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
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
  <xsl:template match="NPCCharacter[@id='prison_guard_aserai']">
    <NPCCharacter id="prison_guard_aserai" default_group="Infantry" level="21" culture="Culture.hutt" occupation="PrisonGuard" name="Outer Rim Detention Guard" skill_template="SkillSet.infantry_heavyinfantry_level21_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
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
  <xsl:template match="NPCCharacter[@id='prison_guard_sturgia']">
    <NPCCharacter id="prison_guard_sturgia" default_group="Infantry" level="4" culture="Culture.new_mandalorians" occupation="PrisonGuard" name="Mandalorian Detention Guard" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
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
  <xsl:template match="NPCCharacter[@id='prison_guard_vlandia']">
    <NPCCharacter id="prison_guard_vlandia" default_group="Infantry" level="4" culture="Culture.new_mandalorians" occupation="PrisonGuard" name="Mandalorian Detention Guard" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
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
  <xsl:template match="NPCCharacter[@id='prison_guard_battania']">
    <NPCCharacter id="prison_guard_battania" default_group="Infantry" level="4" culture="Culture.neutral_systems" occupation="PrisonGuard" name="Independent Detention Guard" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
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
  <xsl:template match="NPCCharacter[@id='prison_guard_khuzait']">
    <NPCCharacter id="prison_guard_khuzait" default_group="Infantry" level="4" culture="Culture.hutt" occupation="PrisonGuard" name="Outer Rim Detention Guard" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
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
  <xsl:template match="NPCCharacter[@id='blacksmith_empire']">
    <NPCCharacter id="blacksmith_empire" default_group="Infantry" is_hero="false" occupation="Blacksmith" culture="Culture.republic" name="Republic Fabricator" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='blacksmith_aserai']">
    <NPCCharacter id="blacksmith_aserai" default_group="Infantry" is_hero="false" occupation="Blacksmith" culture="Culture.hutt" name="Outer Rim Fabricator" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='blacksmith_sturgia']">
    <NPCCharacter id="blacksmith_sturgia" default_group="Infantry" is_hero="false" occupation="Blacksmith" culture="Culture.new_mandalorians" name="Mandalorian Fabricator" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='blacksmith_vlandia']">
    <NPCCharacter id="blacksmith_vlandia" default_group="Infantry" is_hero="false" occupation="Blacksmith" culture="Culture.new_mandalorians" name="Mandalorian Fabricator" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='blacksmith_battania']">
    <NPCCharacter id="blacksmith_battania" default_group="Infantry" is_hero="false" occupation="Blacksmith" culture="Culture.neutral_systems" name="Independent Fabricator" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='blacksmith_khuzait']">
    <NPCCharacter id="blacksmith_khuzait" default_group="Infantry" is_hero="false" occupation="Blacksmith" culture="Culture.hutt" name="Outer Rim Fabricator" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weaponsmith_empire']">
    <NPCCharacter id="weaponsmith_empire" default_group="Infantry" is_hero="false" occupation="Weaponsmith" culture="Culture.republic" name="Republic Weapons Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weaponsmith_aserai']">
    <NPCCharacter id="weaponsmith_aserai" default_group="Infantry" is_hero="false" occupation="Weaponsmith" culture="Culture.hutt" name="Outer Rim Weapons Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weaponsmith_sturgia']">
    <NPCCharacter id="weaponsmith_sturgia" default_group="Infantry" is_hero="false" occupation="Weaponsmith" culture="Culture.new_mandalorians" name="Mandalorian Weapons Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weaponsmith_vlandia']">
    <NPCCharacter id="weaponsmith_vlandia" default_group="Infantry" is_hero="false" occupation="Weaponsmith" culture="Culture.new_mandalorians" name="Mandalorian Weapons Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weaponsmith_battania']">
    <NPCCharacter id="weaponsmith_battania" default_group="Infantry" is_hero="false" occupation="Weaponsmith" culture="Culture.neutral_systems" name="Independent Weapons Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='weaponsmith_khuzait']">
    <NPCCharacter id="weaponsmith_khuzait" default_group="Infantry" is_hero="false" occupation="Weaponsmith" culture="Culture.hutt" name="Outer Rim Weapons Technician" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='barber_empire']">
    <NPCCharacter id="barber_empire" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.republic" name="Republic Citizen" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='barber_aserai']">
    <NPCCharacter id="barber_aserai" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.hutt" name="Outer Rim Citizen" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='barber_sturgia']">
    <NPCCharacter id="barber_sturgia" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.new_mandalorians" name="Mandalorian Citizen" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='barber_vlandia']">
    <NPCCharacter id="barber_vlandia" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.new_mandalorians" name="Mandalorian Citizen" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='barber_battania']">
    <NPCCharacter id="barber_battania" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.neutral_systems" name="Independent Citizen" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='barber_khuzait']">
    <NPCCharacter id="barber_khuzait" default_group="Infantry" is_hero="false" occupation="Townsfolk" culture="Culture.hutt" name="Outer Rim Citizen" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='crazy_man']">
    <NPCCharacter id="crazy_man" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level31_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="20.94" weight="0.0231" build="0.0594" key="00000000000000000000000000010000000000000000000000000000000000000F0100F207000000000000000000000000000000000000000000000004000000" />
        <BodyPropertiesMax version="4" age="128" weight="0.9985" build="0.9552" key="003FFC0FDEFC3A5CFFFFFFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF0FFEFEFF0FFFFFFE000000000000000000000000000000000000000077F09105" />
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
  <xsl:template match="NPCCharacter[@id='unarmed_ai']">
    <NPCCharacter id="unarmed_ai" default_group="Infantry" occupation="NotAssigned" level="40" name="Republic Civilian" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="45.4" weight="0.3303" build="0.8187" key="000B980E4000320DE1A7C1662875589C337767A41A5B225895B74599AA32076A000C55450776C1B6000000000000000000000000000000000000000000507000" />
        <BodyPropertiesMax version="4" age="45.4" weight="0.3303" build="0.8187" key="000B980E4000320DE1A7C1662875589C337767A41A5B225895B74599AA32076A000C55450776C1B6000000000000000000000000000000000000000000507000" />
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
        <skill id="Riding" value="60" />
        <skill id="OneHanded" value="50" />
        <skill id="TwoHanded" value="50" />
        <skill id="Polearm" value="50" />
        <skill id="Crossbow" value="50" />
        <skill id="Bow" value="50" />
        <skill id="Throwing" value="50" />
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
  <xsl:template match="NPCCharacter[@id='unarmed_ai_2']">
    <NPCCharacter id="unarmed_ai_2" default_group="Infantry" occupation="NotAssigned" level="40" name="Republic Civilian" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="49.29" weight="0.2904" build="0.8187" key="000C980E0004320DE1A7C1662874589C337767A41A5B225895B74599AA32076A000C45460776C1B6000000000000000000000000000000000000000000787000" />
        <BodyPropertiesMax version="4" age="49.29" weight="0.2904" build="0.8187" key="000C980E0004320DE1A7C1662874589C337767A41A5B225895B74599AA32076A000C45460776C1B6000000000000000000000000000000000000000000787000" />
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
        <skill id="Riding" value="60" />
        <skill id="OneHanded" value="50" />
        <skill id="TwoHanded" value="50" />
        <skill id="Polearm" value="50" />
        <skill id="Crossbow" value="50" />
        <skill id="Bow" value="50" />
        <skill id="Throwing" value="50" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test0']">
    <NPCCharacter id="crazy_man_test0" default_group="Infantry" is_hero="false" is_female="true" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level31_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="24.31" weight="0.1705" build="0.4187" key="0000000000000000000000000003000000000000000000000000000000000000000C300300000000000000000000000000000000000000000000000000280000" />
        <BodyPropertiesMax version="4" age="62.61" weight="0" build="0.8187" key="0039FC045ABC2919FFFFFEFFFFFFFFFFFEFFFFEFFFFEFFFFFFEFEFFFFFFFFFFF000C0EF700FFF0EE000000000000000000000000000000000000000000F00081" />
        <hair_tags>
          <hair_tag name="empire" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test1']">
    <NPCCharacter id="crazy_man_test1" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level21_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="20.98" weight="0.1883" build="0.5187" key="0000000000000000000000000003000000000000000000000000000000000000000C300200000000000000000000000000000000000000000000000000280000" />
        <BodyPropertiesMax version="4" age="81.48" weight="0.3703" build="0.8187" key="0039FC045ABC2919FFFFFEFFFFF6FFFFFEFFFFEFFFFEFFFFFFEFEFFFFFFFFFFF000C6EFA00FFF0EE000000000000000000000000000000000000000000780081" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test2']">
    <NPCCharacter id="crazy_man_test2" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level26_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="29.86" weight="0.2371" build="0.5187" key="0000000000000000000000000004000000000000000000000000000000000000000C400300000000000000000000000000000000000000000000000000500000" />
        <BodyPropertiesMax version="4" age="47.62" weight="0.4857" build="0.8187" key="003FFC0FDABC2919FFFFFEFFFFF7FFFFFFFFFFEFFFFEFFFFFFEFEFFFFFFFFFFF000C7EF60FFFF0EE000000000000000000000000000000000000000000F08142" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test3']">
    <NPCCharacter id="crazy_man_test3" default_group="Ranged" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level31_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="41.52" weight="0.3081" build="0.5187" key="0000000000000000000000000005000000000000000000000000000000000000000C500500000000000000000000000000000000000000000000000000780000" />
        <BodyPropertiesMax version="4" age="64.27" weight="0.4724" build="0.8187" key="003FFC0FDABC2919FFFFFEFFFFF7FFFFFFFFFFEFFFFEFFFFFFEFEFFFFFFFFFFF000C7EF80FFFF0EE000000000000000000000000000000000000000000F08142" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test4']">
    <NPCCharacter id="crazy_man_test4" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_highestlevel_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="31.53" weight="0.2149" build="0.5187" key="0000000000000000000000000003000000000000000000000000000000000000000C300400000000000000000000000000000000000000000000000000500000" />
        <BodyPropertiesMax version="4" age="52.06" weight="0.3925" build="0.8187" key="003FFC0FDABC2919FFFFFEFFFFF6FFFFFFFFFFEFFFFEFFFFFFEFEFFFFFFFFFFF000C6EF60FFFF0EE000000000000000000000000000000000000000000F08142" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test5']">
    <NPCCharacter id="crazy_man_test5" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_highestlevel_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="31.53" weight="0.2149" build="0.5187" key="0000000000000000000000000003000000000000000000000000000000000000000C300400000000000000000000000000000000000000000000000000500000" />
        <BodyPropertiesMax version="4" age="52.06" weight="0.3925" build="0.8187" key="003FFC0FDABC2919FFFFFEFFFFF6FFFFFFFFFFEFFFFEFFFFFFEFEFFFFFFFFFFF000C6EF60FFFF0EE000000000000000000000000000000000000000000F08142" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test6']">
    <NPCCharacter id="crazy_man_test6" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_highestlevel_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="31.53" weight="0.2149" build="0.5187" key="0000000000000000000000000003000000000000000000000000000000000000000C300400000000000000000000000000000000000000000000000000500000" />
        <BodyPropertiesMax version="4" age="52.06" weight="0.3925" build="0.8187" key="003FFC0FDABC2919FFFFFEFFFFF6FFFFFFFFFFEFFFFEFFFFFFEFEFFFFFFFFFFF000C6EF60FFFF0EE000000000000000000000000000000000000000000F08142" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test7']">
    <NPCCharacter id="crazy_man_test7" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_highestlevel_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="31.53" weight="0.2149" build="0.5187" key="0000000000000000000000000003000000000000000000000000000000000000000C300400000000000000000000000000000000000000000000000000500000" />
        <BodyPropertiesMax version="4" age="52.06" weight="0.3925" build="0.8187" key="003FFC0FDABC2919FFFFFEFFFFF6FFFFFFFFFFEFFFFEFFFFFFEFEFFFFFFFFFFF000C6EF60FFFF0EE000000000000000000000000000000000000000000F08142" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test8']">
    <NPCCharacter id="crazy_man_test8" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level31_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="34.3" weight="0.2593" build="0.5187" key="0005000000BC300E5690191F1474FEF6864A724686D30840669F303A6F018546000C404406B0BF90000000000000000000000000000000000000000000A40080" />
        <BodyPropertiesMax version="4" age="47.62" weight="0" build="0.8187" key="0005000000BC300E5690191F1470FEF6864A724686D30840669F303A6F018546000C004606B0BF90000000000000000000000000000000000000000000F40080" />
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
        <skill id="Throwing" value="300" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test9']">
    <NPCCharacter id="crazy_man_test9" default_group="Infantry" is_hero="false" level="25" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level21_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="34.3" weight="0.2593" build="0.5187" key="0005000000BC300E5690191F1474FEF6864A724686D30840669F303A6F018546000C404406B0BF90000000000000000000000000000000000000000000A40080" />
        <BodyPropertiesMax version="4" age="47.62" weight="0" build="0.8187" key="0005000000BC300E5690191F1470FEF6864A724686D30840669F303A6F018546000C004606B0BF90000000000000000000000000000000000000000000F40080" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test10']">
    <NPCCharacter id="crazy_man_test10" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level26_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="34.3" weight="0.2593" build="0.5187" key="0005000000BC300E5690191F1474FEF6864A724686D30840669F303A6F018546000C404406B0BF90000000000000000000000000000000000000000000A40080" />
        <BodyPropertiesMax version="4" age="47.62" weight="0" build="0.8187" key="0005000000BC300E5690191F1470FEF6864A724686D30840669F303A6F018546000C004606B0BF90000000000000000000000000000000000000000000F40080" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test11']">
    <NPCCharacter id="crazy_man_test11" default_group="Infantry" is_hero="false" level="35" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_highestlevel_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="20.43" weight="0.1394" build="0.1187" key="00000808807C1000008000000002000000008000000000000000000070000000000C209208000000000000000000000000000000000000000000000000284000" />
        <BodyPropertiesMax version="4" age="73.71" weight="0.5" build="0.4547" key="003FFC0FDA703919FFEFFFFFFFFFFFFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFFFFF00070F990FFFFFFF000000000000000000000000000000000000000000F09180" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test12']">
    <NPCCharacter id="crazy_man_test12" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level31_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="20.43" weight="0.1394" build="0.1187" key="00000808807C1000008000000002000000008000000000000000000070000000000C209208000000000000000000000000000000000000000000000000284000" />
        <BodyPropertiesMax version="4" age="73.71" weight="0.5" build="0.4547" key="003FFC0FDA703919FFEFFFFFFFFFFFFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFFFFF00070F990FFFFFFF000000000000000000000000000000000000000000F09180" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test13']">
    <NPCCharacter id="crazy_man_test13" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level16_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="20.43" weight="0.1394" build="0.1187" key="00000808807C1000008000000002000000008000000000000000000070000000000C209208000000000000000000000000000000000000000000000000284000" />
        <BodyPropertiesMax version="4" age="73.71" weight="0.5" build="0.4547" key="003FFC0FDA703919FFEFFFFFFFFFFFFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFFFFF00070F990FFFFFFF000000000000000000000000000000000000000000F09180" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test14']">
    <NPCCharacter id="crazy_man_test14" default_group="Infantry" is_hero="false" level="35" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level21_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="20.43" weight="0.1394" build="0.1187" key="00000808807C1000008000000002000000008000000000000000000070000000000C209208000000000000000000000000000000000000000000000000284000" />
        <BodyPropertiesMax version="4" age="73.71" weight="0.5" build="0.4547" key="003FFC0FDA703919FFEFFFFFFFFFFFFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFFFFF00070F990FFFFFFF000000000000000000000000000000000000000000F09180" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test15']">
    <NPCCharacter id="crazy_man_test15" default_group="Infantry" is_hero="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level26_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="23.2" weight="0.1794" build="0.4547" key="003F0000000000000000000000030000000000000000000000000000000000000007300300000000000000000000000000000000000000000000000000F00000" />
        <BodyPropertiesMax version="4" age="56.5" weight="0.5" build="0.6547" key="0039FC045ABC23CDFFFFFEFFFFFFFFFFFEFFFFEFFFFEFFFFFFEFEFFFFFFFFFFF00070EF70FFFF0EE000000000000000000000000000000000000000000F00081" />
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
  <xsl:template match="NPCCharacter[@id='crazy_man_test_without_weapons']">
    <NPCCharacter id="crazy_man_test_without_weapons" default_group="Infantry" is_hero="false" is_female="false" level="40" name="Republic Citizen" occupation="Townsfolk" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level21_template_skills" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="36.52" weight="0.7176" build="1" key="0010880FC0B43000659BB7E763BDB1A9E3243984696658CBFFFE0E11409E941702FFB6240FFFFFE0000000000000000000000000000000000000000001F88101" />
        <BodyPropertiesMax version="4" age="36.52" weight="0.7176" build="1" key="0010880FC0B43000659BB7E763BDB1A9E3243984696658CBFFFE0E11409E941702FFB6240FFFFFE0000000000000000000000000000000000000000001F88101" />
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
        <skill id="Athletics" value="200" />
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
</xsl:stylesheet>