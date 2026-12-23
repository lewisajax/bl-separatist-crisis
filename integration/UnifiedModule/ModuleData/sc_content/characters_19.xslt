<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='battanian_wildling']">
    <NPCCharacter id="battanian_wildling" default_group="Infantry" level="26" name="Clone Riot Police Veteran" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_falxman']">
    <NPCCharacter id="battanian_falxman" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_veteran_skirmisher']">
    <NPCCharacter id="battanian_veteran_skirmisher" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_veteran_falxman']">
    <NPCCharacter id="battanian_veteran_falxman" default_group="Infantry" level="26" name="Clone Riot Police Veteran" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_highborn_youth']">
    <NPCCharacter id="battanian_highborn_youth" name="Republic Defence Trooper" level="11" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_highborn_warrior']">
    <NPCCharacter id="battanian_highborn_warrior" name="Republic Defence Corporal" level="16" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_hero']">
    <NPCCharacter id="battanian_hero" name="Republic Defence Sergeant" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_fian']">
    <NPCCharacter id="battanian_fian" name="Republic Defence Veteran" level="26" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='battanian_fian_champion']">
    <NPCCharacter id="battanian_fian_champion" name="Republic Defence Officer" level="31" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
      <skills>
        <skill id="Crossbow" value="155" />
        <skill id="Athletics" value="130" />
        <skill id="OneHanded" value="130" />
        <skill id="Riding" value="35" />
      </skills>
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.p1_clone_armor_major" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_major" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_major" />
          <equipment slot="Leg" id="Item.p1_clone_boots_major" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.p1_clone_armor_major" />
          <equipment slot="Cape" id="Item.p1_clone_pauldrons_major" />
          <equipment slot="Gloves" id="Item.p1_clone_gauntlets_major" />
          <equipment slot="Leg" id="Item.p1_clone_boots_major" />
          <equipment slot="Item0" id="Item.swsc_gingy_dc_15a_rifle_commando" />
          <equipment slot="Item1" id="Item.blaster_bolt_medium_blue" />
          <equipment slot="Item2" id="Item.swept_vibrodagger" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='imperial_recruit']">
    <NPCCharacter id="imperial_recruit" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_infantryman']">
    <NPCCharacter id="imperial_infantryman" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_vigla_recruit']">
    <NPCCharacter id="imperial_vigla_recruit" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_equite']">
    <NPCCharacter id="imperial_equite" default_group="Ranged" level="21" name="Clone Recon Trooper" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_heavy_horseman']">
    <NPCCharacter id="imperial_heavy_horseman" default_group="Ranged" level="21" name="Clone Recon Trooper" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_cataphract']">
    <NPCCharacter id="imperial_cataphract" default_group="Ranged" level="26" name="Clone Speeder Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_elite_cataphract']">
    <NPCCharacter id="imperial_elite_cataphract" default_group="Ranged" level="26" name="Clone Speeder Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_trained_infantryman']">
    <NPCCharacter id="imperial_trained_infantryman" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_veteran_infantryman']">
    <NPCCharacter id="imperial_veteran_infantryman" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_legionary']">
    <NPCCharacter id="imperial_legionary" default_group="Infantry" level="26" name="Clone Riot Police Veteran" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_archer']">
    <NPCCharacter id="imperial_archer" name="Republic Defence Trooper" level="11" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='bucellarii']">
    <NPCCharacter id="bucellarii" name="Republic Defence Veteran" level="26" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_trained_archer']">
    <NPCCharacter id="imperial_trained_archer" name="Republic Defence Corporal" level="16" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_veteran_archer']">
    <NPCCharacter id="imperial_veteran_archer" name="Republic Defence Sergeant" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_palatine_guard']">
    <NPCCharacter id="imperial_palatine_guard" name="Republic Defence Veteran" level="26" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_menavliaton']">
    <NPCCharacter id="imperial_menavliaton" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_elite_menavliaton']">
    <NPCCharacter id="imperial_elite_menavliaton" default_group="Infantry" level="26" name="Clone Riot Police Veteran" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_crossbowman']">
    <NPCCharacter id="imperial_crossbowman" name="Republic Defence Sergeant" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='imperial_sergeant_crossbowman']">
    <NPCCharacter id="imperial_sergeant_crossbowman" name="Republic Defence Veteran" level="26" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_nomad']">
    <NPCCharacter id="khuzait_nomad" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_footman']">
    <NPCCharacter id="khuzait_footman" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_tribal_warrior']">
    <NPCCharacter id="khuzait_tribal_warrior" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_noble_son']">
    <NPCCharacter id="khuzait_noble_son" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_hunter']">
    <NPCCharacter id="khuzait_hunter" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_spearman']">
    <NPCCharacter id="khuzait_spearman" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_raider']">
    <NPCCharacter id="khuzait_raider" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_horseman']">
    <NPCCharacter id="khuzait_horseman" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_qanqli']">
    <NPCCharacter id="khuzait_qanqli" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_archer']">
    <NPCCharacter id="khuzait_archer" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_spear_infantry']">
    <NPCCharacter id="khuzait_spear_infantry" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_horse_archer']">
    <NPCCharacter id="khuzait_horse_archer" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_lancer']">
    <NPCCharacter id="khuzait_lancer" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_torguud']">
    <NPCCharacter id="khuzait_torguud" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_marksman']">
    <NPCCharacter id="khuzait_marksman" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_darkhan']">
    <NPCCharacter id="khuzait_darkhan" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_heavy_horse_archer']">
    <NPCCharacter id="khuzait_heavy_horse_archer" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_heavy_lancer']">
    <NPCCharacter id="khuzait_heavy_lancer" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_kheshig']">
    <NPCCharacter id="khuzait_kheshig" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='khuzait_khans_guard']">
    <NPCCharacter id="khuzait_khans_guard" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_recruit']">
    <NPCCharacter id="sturgian_recruit" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_warrior']">
    <NPCCharacter id="sturgian_warrior" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_soldier']">
    <NPCCharacter id="sturgian_soldier" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_shock_troop']">
    <NPCCharacter id="sturgian_shock_troop" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_veteran_warrior']">
    <NPCCharacter id="sturgian_veteran_warrior" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_warrior_son']">
    <NPCCharacter id="sturgian_warrior_son" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='varyag']">
    <NPCCharacter id="varyag" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='varyag_veteran']">
    <NPCCharacter id="varyag_veteran" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='druzhinnik']">
    <NPCCharacter id="druzhinnik" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='druzhinnik_champion']">
    <NPCCharacter id="druzhinnik_champion" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_woodsman']">
    <NPCCharacter id="sturgian_woodsman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_hunter']">
    <NPCCharacter id="sturgian_hunter" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_archer']">
    <NPCCharacter id="sturgian_archer" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_veteran_bowman']">
    <NPCCharacter id="sturgian_veteran_bowman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_brigand']">
    <NPCCharacter id="sturgian_brigand" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_hardened_brigand']">
    <NPCCharacter id="sturgian_hardened_brigand" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
</xsl:stylesheet>