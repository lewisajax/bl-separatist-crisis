<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='sturgian_horse_raider']">
    <NPCCharacter id="sturgian_horse_raider" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_berzerker']">
    <NPCCharacter id="sturgian_berzerker" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_spearman']">
    <NPCCharacter id="sturgian_spearman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='sturgian_ulfhednar']">
    <NPCCharacter id="sturgian_ulfhednar" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_recruit']">
    <NPCCharacter id="vlandian_recruit" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_footman']">
    <NPCCharacter id="vlandian_footman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_spearman']">
    <NPCCharacter id="vlandian_spearman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_billman']">
    <NPCCharacter id="vlandian_billman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_voulgier']">
    <NPCCharacter id="vlandian_voulgier" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_pikeman']">
    <NPCCharacter id="vlandian_pikeman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_infantry']">
    <NPCCharacter id="vlandian_infantry" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_swordsman']">
    <NPCCharacter id="vlandian_swordsman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_sergeant']">
    <NPCCharacter id="vlandian_sergeant" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_light_cavalry']">
    <NPCCharacter id="vlandian_light_cavalry" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_cavalry']">
    <NPCCharacter id="vlandian_cavalry" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_vanguard']">
    <NPCCharacter id="vlandian_vanguard" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_levy_crossbowman']">
    <NPCCharacter id="vlandian_levy_crossbowman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_crossbowman']">
    <NPCCharacter id="vlandian_crossbowman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_hardened_crossbowman']">
    <NPCCharacter id="vlandian_hardened_crossbowman" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_sharpshooter']">
    <NPCCharacter id="vlandian_sharpshooter" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_squire']">
    <NPCCharacter id="vlandian_squire" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_gallant']">
    <NPCCharacter id="vlandian_gallant" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_knight']">
    <NPCCharacter id="vlandian_knight" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_champion']">
    <NPCCharacter id="vlandian_champion" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='vlandian_banner_knight']">
    <NPCCharacter id="vlandian_banner_knight" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='ghilman_tier_1']">
    <NPCCharacter id="ghilman_tier_1" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='ghilman_tier_2']">
    <NPCCharacter id="ghilman_tier_2" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='ghilman_tier_3']">
    <NPCCharacter id="ghilman_tier_3" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='legion_of_the_betrayed_tier_1']">
    <NPCCharacter id="legion_of_the_betrayed_tier_1" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='legion_of_the_betrayed_tier_2']">
    <NPCCharacter id="legion_of_the_betrayed_tier_2" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='legion_of_the_betrayed_tier_3']">
    <NPCCharacter id="legion_of_the_betrayed_tier_3" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='skolderbrotva_tier_1']">
    <NPCCharacter id="skolderbrotva_tier_1" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='skolderbrotva_tier_2']">
    <NPCCharacter id="skolderbrotva_tier_2" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='skolderbrotva_tier_3']">
    <NPCCharacter id="skolderbrotva_tier_3" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='company_of_the_boar_tier_1']">
    <NPCCharacter id="company_of_the_boar_tier_1" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='company_of_the_boar_tier_2']">
    <NPCCharacter id="company_of_the_boar_tier_2" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='company_of_the_boar_tier_3']">
    <NPCCharacter id="company_of_the_boar_tier_3" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='beni_zilal_tier_1']">
    <NPCCharacter id="beni_zilal_tier_1" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='beni_zilal_tier_2']">
    <NPCCharacter id="beni_zilal_tier_2" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='beni_zilal_tier_3']">
    <NPCCharacter id="beni_zilal_tier_3" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='wolfskins_tier_1']">
    <NPCCharacter id="wolfskins_tier_1" name="Republic Defence Trooper" level="11" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='wolfskins_tier_2']">
    <NPCCharacter id="wolfskins_tier_2" name="Republic Defence Corporal" level="16" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='wolfskins_tier_3']">
    <NPCCharacter id="wolfskins_tier_3" name="Republic Defence Sergeant" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='hidden_hand_tier_1']">
    <NPCCharacter id="hidden_hand_tier_1" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='hidden_hand_tier_2']">
    <NPCCharacter id="hidden_hand_tier_2" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='hidden_hand_tier_3']">
    <NPCCharacter id="hidden_hand_tier_3" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='lakepike_tier_1']">
    <NPCCharacter id="lakepike_tier_1" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='lakepike_tier_2']">
    <NPCCharacter id="lakepike_tier_2" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='lakepike_tier_3']">
    <NPCCharacter id="lakepike_tier_3" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='brotherhood_of_woods_tier_1']">
    <NPCCharacter id="brotherhood_of_woods_tier_1" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='brotherhood_of_woods_tier_2']">
    <NPCCharacter id="brotherhood_of_woods_tier_2" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='brotherhood_of_woods_tier_3']">
    <NPCCharacter id="brotherhood_of_woods_tier_3" name="Mandalorian Guard" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.new_mandalorians" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='embers_of_flame_tier_1']">
    <NPCCharacter id="embers_of_flame_tier_1" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='embers_of_flame_tier_2']">
    <NPCCharacter id="embers_of_flame_tier_2" default_group="Infantry" level="16" name="Clone Riot Police" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='embers_of_flame_tier_3']">
    <NPCCharacter id="embers_of_flame_tier_3" default_group="Infantry" level="21" name="Clone Riot Police Sergeant" occupation="Soldier" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='jawwal_tier_1']">
    <NPCCharacter id="jawwal_tier_1" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='jawwal_tier_2']">
    <NPCCharacter id="jawwal_tier_2" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='jawwal_tier_3']">
    <NPCCharacter id="jawwal_tier_3" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='karakhuzaits_tier_1']">
    <NPCCharacter id="karakhuzaits_tier_1" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='karakhuzaits_tier_2']">
    <NPCCharacter id="karakhuzaits_tier_2" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='karakhuzaits_tier_3']">
    <NPCCharacter id="karakhuzaits_tier_3" name="Hutt Security Enforcer" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.hutt" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='forest_people_tier_1']">
    <NPCCharacter id="forest_people_tier_1" name="Republic Defence Trooper" level="11" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='forest_people_tier_2']">
    <NPCCharacter id="forest_people_tier_2" name="Republic Defence Corporal" level="16" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='forest_people_tier_3']">
    <NPCCharacter id="forest_people_tier_3" name="Republic Defence Sergeant" level="21" occupation="Soldier" default_group="Ranged" culture="Culture.republic" is_hidden_encyclopedia="true">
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
</xsl:stylesheet>