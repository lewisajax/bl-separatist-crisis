<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='sea_raiders_raider']">
    <NPCCharacter id="sea_raiders_raider" default_group="Infantry" name="{{=ZKdiaaFo}}Brigand" level="16" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="60" />
        <skill id="Bow" value="40" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Riding" value="20" />
        <skill id="Throwing" value="70" />
        <skill id="TwoHanded" value="60" />
      <skill id="Crossbow" value="48" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
        <upgrade_target id="NPCCharacter.weequay_pirates_chief" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.rally_master_lance" />
          <equipment slot="Item1" id="Item.mandalorian_energy_shield" />
          <equipment slot="Item2" id="Item.bd1_cutter_vibroax" />
          <equipment slot="Item3" id="Item.ancient_vibrosword" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='sea_raiders_chief']">
    <NPCCharacter id="sea_raiders_chief" default_group="Infantry" name="{{=ZKdiaaFo}}Brigand" level="16" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="60" />
        <skill id="Bow" value="40" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Riding" value="20" />
        <skill id="Throwing" value="70" />
        <skill id="TwoHanded" value="60" />
      <skill id="Crossbow" value="48" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
        <upgrade_target id="NPCCharacter.weequay_pirates_chief" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.rally_master_lance" />
          <equipment slot="Item1" id="Item.mandalorian_energy_shield" />
          <equipment slot="Item2" id="Item.bd1_cutter_vibroax" />
          <equipment slot="Item3" id="Item.ancient_vibrosword" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='mountain_bandits_bandit']">
    <NPCCharacter id="mountain_bandits_bandit" default_group="Infantry" name="{{=C8DE6L73}}Deserter" level="11" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='mountain_bandits_raider']">
    <NPCCharacter id="mountain_bandits_raider" default_group="Infantry" name="{{=ZKdiaaFo}}Brigand" level="16" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="60" />
        <skill id="Bow" value="40" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Riding" value="20" />
        <skill id="Throwing" value="70" />
        <skill id="TwoHanded" value="60" />
      <skill id="Crossbow" value="48" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
        <upgrade_target id="NPCCharacter.weequay_pirates_chief" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.rally_master_lance" />
          <equipment slot="Item1" id="Item.mandalorian_energy_shield" />
          <equipment slot="Item2" id="Item.bd1_cutter_vibroax" />
          <equipment slot="Item3" id="Item.ancient_vibrosword" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='mountain_bandits_chief']">
    <NPCCharacter id="mountain_bandits_chief" default_group="Infantry" name="{{=P6Md9DpR}}Highwayman" level="21" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Bow" value="80" />
        <skill id="OneHanded" value="100" />
        <skill id="Polearm" value="110" />
        <skill id="Riding" value="120" />
        <skill id="Throwing" value="120" />
        <skill id="TwoHanded" value="100" />
      <skill id="Crossbow" value="63" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='forest_bandits_bandit']">
    <NPCCharacter id="forest_bandits_bandit" default_group="Infantry" name="{{=C8DE6L73}}Deserter" level="11" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='forest_bandits_raider']">
    <NPCCharacter id="forest_bandits_raider" default_group="Infantry" name="{{=ZKdiaaFo}}Brigand" level="16" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="60" />
        <skill id="Bow" value="40" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Riding" value="20" />
        <skill id="Throwing" value="70" />
        <skill id="TwoHanded" value="60" />
      <skill id="Crossbow" value="48" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
        <upgrade_target id="NPCCharacter.weequay_pirates_chief" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.rally_master_lance" />
          <equipment slot="Item1" id="Item.mandalorian_energy_shield" />
          <equipment slot="Item2" id="Item.bd1_cutter_vibroax" />
          <equipment slot="Item3" id="Item.ancient_vibrosword" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='forest_bandits_chief']">
    <NPCCharacter id="forest_bandits_chief" default_group="Infantry" name="{{=P6Md9DpR}}Highwayman" level="21" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Bow" value="80" />
        <skill id="OneHanded" value="100" />
        <skill id="Polearm" value="110" />
        <skill id="Riding" value="120" />
        <skill id="Throwing" value="120" />
        <skill id="TwoHanded" value="100" />
      <skill id="Crossbow" value="63" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='desert_bandits_bandit']">
    <NPCCharacter id="desert_bandits_bandit" default_group="Infantry" name="{{=C8DE6L73}}Deserter" level="11" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='desert_bandits_raider']">
    <NPCCharacter id="desert_bandits_raider" default_group="Infantry" name="{{=P6Md9DpR}}Highwayman" level="21" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Bow" value="80" />
        <skill id="OneHanded" value="100" />
        <skill id="Polearm" value="110" />
        <skill id="Riding" value="120" />
        <skill id="Throwing" value="120" />
        <skill id="TwoHanded" value="100" />
      <skill id="Crossbow" value="63" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='desert_bandits_chief']">
    <NPCCharacter id="desert_bandits_chief" default_group="Infantry" name="{{=P6Md9DpR}}Highwayman" level="21" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Bow" value="80" />
        <skill id="OneHanded" value="100" />
        <skill id="Polearm" value="110" />
        <skill id="Riding" value="120" />
        <skill id="Throwing" value="120" />
        <skill id="TwoHanded" value="100" />
      <skill id="Crossbow" value="63" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='steppe_bandits_bandit']">
    <NPCCharacter id="steppe_bandits_bandit" default_group="Infantry" name="{{=P6Md9DpR}}Highwayman" level="21" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Bow" value="80" />
        <skill id="OneHanded" value="100" />
        <skill id="Polearm" value="110" />
        <skill id="Riding" value="120" />
        <skill id="Throwing" value="120" />
        <skill id="TwoHanded" value="100" />
      <skill id="Crossbow" value="63" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='steppe_bandits_raider']">
    <NPCCharacter id="steppe_bandits_raider" default_group="Infantry" name="{{=ZKdiaaFo}}Brigand" level="16" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="60" />
        <skill id="Bow" value="40" />
        <skill id="OneHanded" value="40" />
        <skill id="Polearm" value="70" />
        <skill id="Riding" value="20" />
        <skill id="Throwing" value="70" />
        <skill id="TwoHanded" value="60" />
      <skill id="Crossbow" value="48" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
        <upgrade_target id="NPCCharacter.weequay_pirates_chief" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.rally_master_lance" />
          <equipment slot="Item1" id="Item.mandalorian_energy_shield" />
          <equipment slot="Item2" id="Item.bd1_cutter_vibroax" />
          <equipment slot="Item3" id="Item.ancient_vibrosword" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.bd1_cutter_vibroax" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='steppe_bandits_chief']">
    <NPCCharacter id="steppe_bandits_chief" default_group="Infantry" name="{{=P6Md9DpR}}Highwayman" level="21" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Bow" value="80" />
        <skill id="OneHanded" value="100" />
        <skill id="Polearm" value="110" />
        <skill id="Riding" value="120" />
        <skill id="Throwing" value="120" />
        <skill id="TwoHanded" value="100" />
      <skill id="Crossbow" value="63" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='sea_raiders_boss']">
    <NPCCharacter id="sea_raiders_boss" default_group="Infantry" name="{{=ziOBJSzR}}Weequay Pirates Boss" level="26" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="150" />
        <skill id="Riding" value="80" />
        <skill id="OneHanded" value="120" />
        <skill id="TwoHanded" value="50" />
        <skill id="Polearm" value="50" />
        <skill id="Bow" value="60" />
        <skill id="Crossbow" value="78" />
        <skill id="Throwing" value="150" />
      </skills>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.ancient_vibrosword" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='mountain_bandits_boss']">
    <NPCCharacter id="mountain_bandits_boss" default_group="Infantry" name="{{=ziOBJSzR}}Weequay Pirates Boss" level="26" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="150" />
        <skill id="Riding" value="80" />
        <skill id="OneHanded" value="120" />
        <skill id="TwoHanded" value="50" />
        <skill id="Polearm" value="50" />
        <skill id="Bow" value="60" />
        <skill id="Crossbow" value="78" />
        <skill id="Throwing" value="150" />
      </skills>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.ancient_vibrosword" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='forest_bandits_boss']">
    <NPCCharacter id="forest_bandits_boss" default_group="Infantry" name="{{=ziOBJSzR}}Weequay Pirates Boss" level="26" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="150" />
        <skill id="Riding" value="80" />
        <skill id="OneHanded" value="120" />
        <skill id="TwoHanded" value="50" />
        <skill id="Polearm" value="50" />
        <skill id="Bow" value="60" />
        <skill id="Crossbow" value="78" />
        <skill id="Throwing" value="150" />
      </skills>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.ancient_vibrosword" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='desert_bandits_boss']">
    <NPCCharacter id="desert_bandits_boss" default_group="Infantry" name="{{=P6Md9DpR}}Highwayman" level="21" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Bow" value="80" />
        <skill id="OneHanded" value="100" />
        <skill id="Polearm" value="110" />
        <skill id="Riding" value="120" />
        <skill id="Throwing" value="120" />
        <skill id="TwoHanded" value="100" />
      <skill id="Crossbow" value="63" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='steppe_bandits_boss']">
    <NPCCharacter id="steppe_bandits_boss" default_group="Infantry" name="{{=ziOBJSzR}}Weequay Pirates Boss" level="26" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="150" />
        <skill id="Riding" value="80" />
        <skill id="OneHanded" value="120" />
        <skill id="TwoHanded" value="50" />
        <skill id="Polearm" value="50" />
        <skill id="Bow" value="60" />
        <skill id="Crossbow" value="78" />
        <skill id="Throwing" value="150" />
      </skills>
      <upgrade_targets />
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.ancient_vibrosword" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.ancient_vibrosword" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='mounted_pillager']">
    <NPCCharacter id="mounted_pillager" default_group="Infantry" name="{{=C8DE6L73}}Deserter" level="11" occupation="Bandit" culture="Culture.looters" is_hidden_encyclopedia="true">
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
  <xsl:template match="NPCCharacter[@id='mounted_ransacker']">
    <NPCCharacter id="mounted_ransacker" default_group="Infantry" name="{{=P6Md9DpR}}Highwayman" level="21" occupation="Bandit" culture="Culture.sea_raiders" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_weequay_pirates" />
      </face>
      <skills>
        <skill id="Athletics" value="100" />
        <skill id="Bow" value="80" />
        <skill id="OneHanded" value="100" />
        <skill id="Polearm" value="110" />
        <skill id="Riding" value="120" />
        <skill id="Throwing" value="120" />
        <skill id="TwoHanded" value="100" />
      <skill id="Crossbow" value="63" /></skills>
      <upgrade_targets>
        <upgrade_target id="NPCCharacter.sc_guard_mandalorian" />
      </upgrade_targets>
      <Equipments>
        <EquipmentRoster civilian="true">
          <equipment slot="Item0" id="Item.clone_riot_baton" />
          <equipment slot="Item1" id="Item.thermal_detonator" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
        <EquipmentRoster>
          
          
          
          
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
          <equipment slot="Head" id="Item.sc_civilian_cap" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Cape" id="Item.dw_pauldrons_t3" />
        <equipment slot="Item0" id="Item.swsc_q2_blaster_pistol_sc_v16_worn" /><equipment slot="Item1" id="Item.blaster_bolt_medium_red" /><equipment slot="Item2" id="Item.rally_master_lance" /><equipment slot="Item3" id="Item.mandalorian_energy_shield" /></EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_0_aserai']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_0_aserai" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_0_battania']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_0_battania" name="Independent Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_0_empire']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_0_empire" name="Republic Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_0_khuzait']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_0_khuzait" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_0_sturgia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_0_sturgia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_0_vlandia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_0_vlandia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_1_aserai']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_1_aserai" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_1_battania']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_1_battania" name="Independent Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_1_empire']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_1_empire" name="Republic Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_1_khuzait']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_1_khuzait" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_1_sturgia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_1_sturgia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_1_vlandia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_1_vlandia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_2_aserai']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_2_aserai" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_2_battania']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_2_battania" name="Independent Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_2_empire']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_2_empire" name="Republic Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_2_khuzait']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_2_khuzait" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_2_sturgia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_2_sturgia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_2_vlandia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_2_vlandia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_3_khuzait']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_3_khuzait" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_3_battania']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_3_battania" name="Independent Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_3_aserai']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_3_aserai" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_3_empire']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_3_empire" name="Republic Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_3_sturgia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_3_sturgia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_3_vlandia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_3_vlandia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_4_aserai']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_4_aserai" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_4_battania']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_4_battania" name="Independent Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_4_empire']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_4_empire" name="Republic Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_4_khuzait']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_4_khuzait" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_4_sturgia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_4_sturgia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_4_vlandia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_4_vlandia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_5_aserai']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_5_aserai" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_aserai" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_5_battania']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_5_battania" name="Independent Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.neutral_systems" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_battania" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_5_empire']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_5_empire" name="Republic Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.republic" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_empire" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_5_khuzait']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_5_khuzait" name="Outer Rim Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.hutt" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_khuzait" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_5_sturgia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_5_sturgia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_sturgia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='child_education_templates_stage_2_page_0_branch_5_vlandia']">
    <NPCCharacter id="child_education_templates_stage_2_page_0_branch_5_vlandia" name="Mandalorian Regional Officer" age="45" default_group="Infantry" is_hero="false" occupation="Lord" culture="Culture.new_mandalorians" skill_template="SkillSet.infantry_heavyinfantry_level1_template_skills" is_template="true" is_hidden_encyclopedia="true">
      <face>
        <face_key_template value="BodyProperty.fighter_vlandia" />
      </face>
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
  <xsl:template match="NPCCharacter[@id='caravan_leader_player_faction']">
    <NPCCharacter id="caravan_leader_player_faction" default_group="Infantry" is_hero="false" is_mercenary="true" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Merchant" name="Outer Rim Merchant" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="57.06" weight="0.3881" build="0.3792" key="001C5C0E563C2084A565863785B665D76571A84835E946568296A768A5A44BA500066887069593A6000000000000000000000000000000000000000000502000" />
        <BodyPropertiesMax version="4" age="57.06" weight="0.3881" build="0.3792" key="001C5C0E563C2084A565863785B665D76571A84835E946568296A768A5A44BA500066887069593A6000000000000000000000000000000000000000000502000" />
        <hair_tags>
          <hair_tag name="aserai" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="aserai" />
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
  <xsl:template match="NPCCharacter[@id='caravan_leader_empire']">
    <NPCCharacter id="caravan_leader_empire" default_group="Infantry" is_hero="false" is_mercenary="true" culture="Culture.republic" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Merchant" name="Republic Merchant" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="45.96" weight="0.4991" build="0.4813" key="00169005807C0042D997495B98572C359578CC9A48C3B5735DB5AC617AACDD7E0007796507489EB5000000000000000000000000000000000000000000A09000" />
        <BodyPropertiesMax version="4" age="45.96" weight="0.4991" build="0.4813" key="00169005807C0042D997495B98572C359578CC9A48C3B5735DB5AC617AACDD7E0007796507489EB5000000000000000000000000000000000000000000A09000" />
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
  <xsl:template match="NPCCharacter[@id='caravan_leader_sturgia']">
    <NPCCharacter id="caravan_leader_sturgia" default_group="Infantry" is_hero="false" is_mercenary="true" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Merchant" name="Mandalorian Merchant" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="43.18" weight="0.4591" build="0.4635" key="00064C0CD03C128D3378764A99772952967A8467A7A87BD7D7496CB5B3775CA50007733507B39736000000000000000000000000000000000000000000C86000" />
        <BodyPropertiesMax version="4" age="43.18" weight="0.4591" build="0.4635" key="00064C0CD03C128D3378764A99772952967A8467A7A87BD7D7496CB5B3775CA50007733507B39736000000000000000000000000000000000000000000C86000" />
        <hair_tags>
          <hair_tag name="sturgia" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="sturgia" />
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
  <xsl:template match="NPCCharacter[@id='caravan_leader_aserai']">
    <NPCCharacter id="caravan_leader_aserai" default_group="Infantry" is_hero="false" is_mercenary="true" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Merchant" name="Outer Rim Merchant" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="57.06" weight="0.4325" build="0.3614" key="0006B402D300008E3D8874E9B6768298A6438A88791BA5B76335663B66524664000562B70575C8B4000000000000000000000000000000000000000000A00000" />
        <BodyPropertiesMax version="4" age="57.06" weight="0.4325" build="0.3614" key="0006B402D300008E3D8874E9B6768298A6438A88791BA5B76335663B66524664000562B70575C8B4000000000000000000000000000000000000000000A00000" />
        <hair_tags>
          <hair_tag name="aserai" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="aserai" />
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
  <xsl:template match="NPCCharacter[@id='caravan_leader_vlandia']">
    <NPCCharacter id="caravan_leader_vlandia" default_group="Infantry" is_hero="false" is_mercenary="true" culture="Culture.new_mandalorians" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Merchant" name="Mandalorian Merchant" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="55.39" weight="0.3881" build="0.3792" key="0005000140005388FFDFF0104FC686977770FFF8DFC070F568A678490000000F00066006065E8955000000000000000000000000000000000000000000780183" />
        <BodyPropertiesMax version="4" age="55.39" weight="0.3881" build="0.3792" key="0005000140005388FFDFF0104FC686977770FFF8DFC070F568A678490000000F00066006065E8955000000000000000000000000000000000000000000780183" />
        <hair_tags>
          <hair_tag name="vlandia" />
        </hair_tags>
        <beard_tags>
          <beard_tag name="vlandia" />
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
  <xsl:template match="NPCCharacter[@id='caravan_leader_battania']">
    <NPCCharacter id="caravan_leader_battania" default_group="Infantry" is_hero="false" is_mercenary="true" culture="Culture.neutral_systems" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Merchant" name="Independent Merchant" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="64.27" weight="0.5079" build="0.5035" key="001C580FD1BC210977967AAAA2D86699B387355CC7685573786C9C99823D37D300088E6808673AB5000000000000000000000000000000000000000000A04000" />
        <BodyPropertiesMax version="4" age="64.27" weight="0.5079" build="0.5035" key="001C580FD1BC210977967AAAA2D86699B387355CC7685573786C9C99823D37D300088E6808673AB5000000000000000000000000000000000000000000A04000" />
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
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
        <EquipmentRoster civilian="true">
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
        </EquipmentRoster>
      </Equipments>
    </NPCCharacter>
  </xsl:template>
  <xsl:template match="NPCCharacter[@id='caravan_leader_khuzait']">
    <NPCCharacter id="caravan_leader_khuzait" default_group="Infantry" is_hero="false" is_mercenary="true" culture="Culture.hutt" skill_template="SkillSet.spc_caravan_leader_skills" occupation="Merchant" name="Outer Rim Merchant" is_hidden_encyclopedia="true">
      <face>
        <BodyProperties version="4" age="63.72" weight="0.4502" build="0.3614" key="0005540FC00031081EC8DAC86A67B8799486388B8575BC635B788694C6445BA2000575D705C76C25000000000000000000000000000000000000000000A04000" />
        <BodyPropertiesMax version="4" age="63.72" weight="0.4502" build="0.3614" key="0005540FC00031081EC8DAC86A67B8799486388B8575BC635B788694C6445BA2000575D705C76C25000000000000000000000000000000000000000000A04000" />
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
      <Equipments>
        <EquipmentRoster>
          <equipment slot="Body" id="Item.sc_civilian_suit" />
          <equipment slot="Gloves" id="Item.sc_civilian_gloves" />
          <equipment slot="Leg" id="Item.sc_civilian_boots" />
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