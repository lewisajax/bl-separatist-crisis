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
  <xsl:template match="Culture[@id='empire']">
    <Culture id="empire" name="Galactic Republic" is_main_culture="false" color="FF244E94" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_arc_recruit" basic_troop="NPCCharacter.republic_clone_recruit" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9030.9030.4345.4345.764.764.1.0.0.9101.9005.9005.512.512.764.764.1.0.0" text="The Galactic Republic unites thousands of worlds through its Senate, institutions, and planetary defense forces. Your origin opens doors in diplomacy, service, and trade." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_republic" guard="NPCCharacter.sc_guard_republic" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="871.692" start_point_position_y="1158.672">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='aserai']">
    <Culture id="aserai" name="Hutt Cartel" is_main_culture="false" color="FFE6A52A" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9004.9004.4345.4345.764.764.1.0.0.9104.9005.9005.512.512.764.764.1.0.0" text="Hutt-controlled space is defined by powerful kajidics, trade routes, mercenary dealings, and the reach of the underworld." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_hutt" guard="NPCCharacter.sc_guard_hutt" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1555.033" start_point_position_y="927.332">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='sturgia']">
    <Culture id="sturgia" name="Mandalorian" is_main_culture="false" color="FF854DB8" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9003.9003.4345.4345.764.764.1.0.0.9103.9005.9005.512.512.764.764.1.0.0" text="The Mandalorian people are shaped by clans, hard-won traditions, and the competing visions of pacifism and the warrior creed." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_mandalorian" guard="NPCCharacter.sc_guard_mandalorian" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1223.613" start_point_position_y="1392.002">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='vlandia']">
    <Culture id="vlandia" name="Mandalorian" is_main_culture="false" color="FF854DB8" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9003.9003.4345.4345.764.764.1.0.0.9103.9005.9005.512.512.764.764.1.0.0" text="The Mandalorian people are shaped by clans, hard-won traditions, and the competing visions of pacifism and the warrior creed." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_mandalorian" guard="NPCCharacter.sc_guard_mandalorian" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1223.613" start_point_position_y="1392.002">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='battania']">
    <Culture id="battania" name="Neutral Systems" is_main_culture="false" color="FF854DB8" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9003.9003.4345.4345.764.764.1.0.0.9103.9005.9005.512.512.764.764.1.0.0" text="Disavowing the warrior culture of the Mandalorians, the New Mandalorians choose diplomacy over blasters and Beskar'gam. This new way of thinking has been spearheaded by Duchess Satine Kryze who seeks to replace the lust for battle that Mandalorians are notorious for and instead opt for a more diplomatic approach with other governments. This new ideology has spread to much of the culture, leading to new pursuits such as the arts and higher education, creating a society of scholars rather than soldiers." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_local_prison_guard_empire" guard="NPCCharacter.republic_clone_riot_police_sergeant" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="657.95" start_point_position_y="279.08">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='khuzait']">
    <Culture id="khuzait" name="Hutt Cartel" is_main_culture="false" color="FFE6A52A" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9004.9004.4345.4345.764.764.1.0.0.9104.9005.9005.512.512.764.764.1.0.0" text="Hutt-controlled space is defined by powerful kajidics, trade routes, mercenary dealings, and the reach of the underworld." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_hutt" guard="NPCCharacter.sc_guard_hutt" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1555.033" start_point_position_y="927.332">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='nord']">
    <Culture id="nord" name="Mandalorian" is_main_culture="false" color="FF854DB8" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9003.9003.4345.4345.764.764.1.0.0.9103.9005.9005.512.512.764.764.1.0.0" text="The Mandalorian people are shaped by clans, hard-won traditions, and the competing visions of pacifism and the warrior creed." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_mandalorian" guard="NPCCharacter.sc_guard_mandalorian" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1223.613" start_point_position_y="1392.002">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='vakken']">
    <Culture id="vakken" name="Galactic Republic" is_main_culture="false" color="FF244E94" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_arc_recruit" basic_troop="NPCCharacter.republic_clone_recruit" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9030.9030.4345.4345.764.764.1.0.0.9101.9005.9005.512.512.764.764.1.0.0" text="The Galactic Republic unites thousands of worlds through its Senate, institutions, and planetary defense forces. Your origin opens doors in diplomacy, service, and trade." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_republic" guard="NPCCharacter.sc_guard_republic" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="871.692" start_point_position_y="1158.672">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='darshi']">
    <Culture id="darshi" name="Hutt Cartel" is_main_culture="false" color="FFE6A52A" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9004.9004.4345.4345.764.764.1.0.0.9104.9005.9005.512.512.764.764.1.0.0" text="Hutt-controlled space is defined by powerful kajidics, trade routes, mercenary dealings, and the reach of the underworld." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_hutt" guard="NPCCharacter.sc_guard_hutt" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1555.033" start_point_position_y="927.332">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='sea_raiders']">
    <Culture id="sea_raiders" name="Quarren Raiders" bandit_chief="NPCCharacter.quarren_raiders_chief" bandit_raider="NPCCharacter.quarren_raiders_raider" bandit_bandit="NPCCharacter.quarren_raiders_bandit" bandit_boss="NPCCharacter.quarren_raiders_boss" elite_basic_troop="NPCCharacter.quarren_raiders_raider" basic_troop="NPCCharacter.quarren_raiders_bandit" is_bandit="true" can_have_settlement="true" encounter_background_mesh="encounter_mountain_bandit" bandit_boss_party_template="PartyTemplate.quarren_raiders_boss_party_template" is_main_culture="false">
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <male_names>
        <name name="{{=VP9hqkxO}}Aedid" />
        <name name="{{=5oRDaemv}}Aeric" />
        <name name="{{=LpLL0m3O}}Arlech" />
        <name name="{{=Z7GxyIaC}}Borun" />
        <name name="{{=MpZCQ0z1}}Breadan" />
        <name name="{{=RfxXnZ8Z}}Cadugan" />
        <name name="{{=StJ9aR91}}Cadfin" />
        <name name="{{=IkTCwsB8}}Col" />
        <name name="{{=0CQgia2a}}Culharn" />
        <name name="{{=T9bXZA0W}}Cynac" />
        <name name="{{=vDGYMAmm}}Dermot" />
        <name name="{{=9vBp5E0Q}}Derngil" />
        <name name="{{=FNHFzVCU}}Edwain" />
        <name name="{{=TLZKQSb1}}Egan" />
        <name name="{{=cL1lO5iP}}Ergeon" />
        <name name="{{=fydMDGtL}}Fercread" />
        <name name="{{=6bBj5HgU}}Garain" />
        <name name="{{=68JEMvYl}}Griff" />
        <name name="{{=lMrP68Ba}}Grynad" />
        <name name="{{=rTGmgm4b}}Ioren" />
        <name name="{{=074bIPbm}}Llum" />
        <name name="{{=bDMmX9YI}}Luichan" />
        <name name="{{=K4UdL65N}}Lyd" />
        <name name="{{=MNFMqV3n}}Lyfris" />
        <name name="{{=d8D98oFG}}Melidir" />
        <name name="{{=SFybYZNK}}Mengus" />
        <name name="{{=tCTzsaIu}}Muinser" />
        <name name="{{=6AwXDgIK}}Mych" />
        <name name="{{=qhanbPZ9}}Nal" />
        <name name="{{=bbJLOMhl}}Pelisor" />
        <name name="{{=tHtt3HCn}}Pryndor" />
        <name name="{{=rgskh3ve}}Rhagyd" />
        <name name="{{=iTRV8m4Y}}Rhylan" />
        <name name="{{=fG19XSVm}}Rugan" />
        <name name="{{=Xnngcfg9}}Sein" />
        <name name="{{=e52LPp57}}Udris" />
        <name name="{{=TxKnmzwT}}Urien" />
        <name name="{{=uAS832LM}}Ydwin" />
      </male_names>
      <female_names>
        <name name="{{=6pAsFGvw}}Abeil" />
        <name name="{{=WuMGWUJ7}}Addien" />
        <name name="{{=4Vd1TXpN}}Anwyn" />
        <name name="{{=86L9ayRV}}Athlian" />
        <name name="{{=ZgGnqkki}}Beniseth" />
        <name name="{{=Wuiog2eu}}Brigis" />
        <name name="{{=9WMeUGTy}}Caelis" />
        <name name="{{=AYdwWae6}}Ceatra" />
        <name name="{{=xqC8yfah}}Cidre" />
        <name name="{{=gqJUdECJ}}Daellian" />
        <name name="{{=Gwfb6O5O}}Eira" />
        <name name="{{=jwcpnm8K}}Eidenor" />
        <name name="{{=7uj8QoPA}}Fetheir" />
        <name name="{{=w1a9E7a9}}Fiasyn" />
        <name name="{{=2s7Tb4NC}}Fionara" />
        <name name="{{=TWykLiFB}}Gweth" />
        <name name="{{=VWSA8EVV}}Gwennein" />
        <name name="{{=p4BMhcsQ}}Iara" />
        <name name="{{=tTmqewol}}Ifrain" />
        <name name="{{=6LRFHHqT}}Imulir" />
        <name name="{{=Ma855h44}}Iona" />
        <name name="{{=pVGKlS3W}}Istiona" />
        <name name="{{=ODSf45wh}}Leadh" />
        <name name="{{=RZ5bYYmX}}Lisaradh" />
        <name name="{{=WNu6dKHe}}Lliari" />
        <name name="{{=jMPWSzAi}}Loen" />
        <name name="{{=rtljufhM}}Mariwyn" />
        <name name="{{=eCCuztOS}}Moera" />
        <name name="{{=iNFahwv3}}Nia" />
        <name name="{{=gU5cMdTT}}Norena" />
        <name name="{{=YEqDIbir}}Oana" />
        <name name="{{=jCrbe08Y}}Olawyn" />
        <name name="{{=h6dabKXz}}Reissen" />
        <name name="{{=aYr6ovxb}}Rhagin" />
        <name name="{{=ncEWiljT}}Rhia" />
        <name name="{{=SVruYnYb}}Selag" />
        <name name="{{=Y49TwXg4}}Sionna" />
        <name name="{{=Fe90zVYF}}Soeras" />
        <name name="{{=W4VYqLYc}}Veraghid" />
        <name name="{{=UtfVuNN0}}Vivein" />
        <name name="{{=vb2rv3OK}}Una" />
        <name name="{{=PlGiSfwr}}Ylen" />
      </female_names>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='mountain_bandits']">
    <Culture id="mountain_bandits" name="Weequay Pirates" bandit_chief="NPCCharacter.weequay_pirates_chief" bandit_raider="NPCCharacter.weequay_pirates_raider" bandit_bandit="NPCCharacter.weequay_pirates_bandit" bandit_boss="NPCCharacter.weequay_pirates_boss" elite_basic_troop="NPCCharacter.weequay_pirates_raider" basic_troop="NPCCharacter.weequay_pirates_bandit" is_bandit="true" can_have_settlement="true" encounter_background_mesh="encounter_mountain_bandit" bandit_boss_party_template="PartyTemplate.weequay_pirates_boss_party_template" is_main_culture="false">
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <male_names>
        <name name="{{=VP9hqkxO}}Aedid" />
        <name name="{{=5oRDaemv}}Aeric" />
        <name name="{{=LpLL0m3O}}Arlech" />
        <name name="{{=Z7GxyIaC}}Borun" />
        <name name="{{=MpZCQ0z1}}Breadan" />
        <name name="{{=RfxXnZ8Z}}Cadugan" />
        <name name="{{=StJ9aR91}}Cadfin" />
        <name name="{{=IkTCwsB8}}Col" />
        <name name="{{=0CQgia2a}}Culharn" />
        <name name="{{=T9bXZA0W}}Cynac" />
        <name name="{{=vDGYMAmm}}Dermot" />
        <name name="{{=9vBp5E0Q}}Derngil" />
        <name name="{{=FNHFzVCU}}Edwain" />
        <name name="{{=TLZKQSb1}}Egan" />
        <name name="{{=cL1lO5iP}}Ergeon" />
        <name name="{{=fydMDGtL}}Fercread" />
        <name name="{{=6bBj5HgU}}Garain" />
        <name name="{{=68JEMvYl}}Griff" />
        <name name="{{=lMrP68Ba}}Grynad" />
        <name name="{{=rTGmgm4b}}Ioren" />
        <name name="{{=074bIPbm}}Llum" />
        <name name="{{=bDMmX9YI}}Luichan" />
        <name name="{{=K4UdL65N}}Lyd" />
        <name name="{{=MNFMqV3n}}Lyfris" />
        <name name="{{=d8D98oFG}}Melidir" />
        <name name="{{=SFybYZNK}}Mengus" />
        <name name="{{=tCTzsaIu}}Muinser" />
        <name name="{{=6AwXDgIK}}Mych" />
        <name name="{{=qhanbPZ9}}Nal" />
        <name name="{{=bbJLOMhl}}Pelisor" />
        <name name="{{=tHtt3HCn}}Pryndor" />
        <name name="{{=rgskh3ve}}Rhagyd" />
        <name name="{{=iTRV8m4Y}}Rhylan" />
        <name name="{{=fG19XSVm}}Rugan" />
        <name name="{{=Xnngcfg9}}Sein" />
        <name name="{{=e52LPp57}}Udris" />
        <name name="{{=TxKnmzwT}}Urien" />
        <name name="{{=uAS832LM}}Ydwin" />
      </male_names>
      <female_names>
        <name name="{{=6pAsFGvw}}Abeil" />
        <name name="{{=WuMGWUJ7}}Addien" />
        <name name="{{=4Vd1TXpN}}Anwyn" />
        <name name="{{=86L9ayRV}}Athlian" />
        <name name="{{=ZgGnqkki}}Beniseth" />
        <name name="{{=Wuiog2eu}}Brigis" />
        <name name="{{=9WMeUGTy}}Caelis" />
        <name name="{{=AYdwWae6}}Ceatra" />
        <name name="{{=xqC8yfah}}Cidre" />
        <name name="{{=gqJUdECJ}}Daellian" />
        <name name="{{=Gwfb6O5O}}Eira" />
        <name name="{{=jwcpnm8K}}Eidenor" />
        <name name="{{=7uj8QoPA}}Fetheir" />
        <name name="{{=w1a9E7a9}}Fiasyn" />
        <name name="{{=2s7Tb4NC}}Fionara" />
        <name name="{{=TWykLiFB}}Gweth" />
        <name name="{{=VWSA8EVV}}Gwennein" />
        <name name="{{=p4BMhcsQ}}Iara" />
        <name name="{{=tTmqewol}}Ifrain" />
        <name name="{{=6LRFHHqT}}Imulir" />
        <name name="{{=Ma855h44}}Iona" />
        <name name="{{=pVGKlS3W}}Istiona" />
        <name name="{{=ODSf45wh}}Leadh" />
        <name name="{{=RZ5bYYmX}}Lisaradh" />
        <name name="{{=WNu6dKHe}}Lliari" />
        <name name="{{=jMPWSzAi}}Loen" />
        <name name="{{=rtljufhM}}Mariwyn" />
        <name name="{{=eCCuztOS}}Moera" />
        <name name="{{=iNFahwv3}}Nia" />
        <name name="{{=gU5cMdTT}}Norena" />
        <name name="{{=YEqDIbir}}Oana" />
        <name name="{{=jCrbe08Y}}Olawyn" />
        <name name="{{=h6dabKXz}}Reissen" />
        <name name="{{=aYr6ovxb}}Rhagin" />
        <name name="{{=ncEWiljT}}Rhia" />
        <name name="{{=SVruYnYb}}Selag" />
        <name name="{{=Y49TwXg4}}Sionna" />
        <name name="{{=Fe90zVYF}}Soeras" />
        <name name="{{=W4VYqLYc}}Veraghid" />
        <name name="{{=UtfVuNN0}}Vivein" />
        <name name="{{=vb2rv3OK}}Una" />
        <name name="{{=PlGiSfwr}}Ylen" />
      </female_names>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='forest_bandits']">
    <Culture id="forest_bandits" name="Weequay Pirates" bandit_chief="NPCCharacter.weequay_pirates_chief" bandit_raider="NPCCharacter.weequay_pirates_raider" bandit_bandit="NPCCharacter.weequay_pirates_bandit" bandit_boss="NPCCharacter.weequay_pirates_boss" elite_basic_troop="NPCCharacter.weequay_pirates_raider" basic_troop="NPCCharacter.weequay_pirates_bandit" is_bandit="true" can_have_settlement="true" encounter_background_mesh="encounter_mountain_bandit" bandit_boss_party_template="PartyTemplate.weequay_pirates_boss_party_template" is_main_culture="false">
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <male_names>
        <name name="{{=VP9hqkxO}}Aedid" />
        <name name="{{=5oRDaemv}}Aeric" />
        <name name="{{=LpLL0m3O}}Arlech" />
        <name name="{{=Z7GxyIaC}}Borun" />
        <name name="{{=MpZCQ0z1}}Breadan" />
        <name name="{{=RfxXnZ8Z}}Cadugan" />
        <name name="{{=StJ9aR91}}Cadfin" />
        <name name="{{=IkTCwsB8}}Col" />
        <name name="{{=0CQgia2a}}Culharn" />
        <name name="{{=T9bXZA0W}}Cynac" />
        <name name="{{=vDGYMAmm}}Dermot" />
        <name name="{{=9vBp5E0Q}}Derngil" />
        <name name="{{=FNHFzVCU}}Edwain" />
        <name name="{{=TLZKQSb1}}Egan" />
        <name name="{{=cL1lO5iP}}Ergeon" />
        <name name="{{=fydMDGtL}}Fercread" />
        <name name="{{=6bBj5HgU}}Garain" />
        <name name="{{=68JEMvYl}}Griff" />
        <name name="{{=lMrP68Ba}}Grynad" />
        <name name="{{=rTGmgm4b}}Ioren" />
        <name name="{{=074bIPbm}}Llum" />
        <name name="{{=bDMmX9YI}}Luichan" />
        <name name="{{=K4UdL65N}}Lyd" />
        <name name="{{=MNFMqV3n}}Lyfris" />
        <name name="{{=d8D98oFG}}Melidir" />
        <name name="{{=SFybYZNK}}Mengus" />
        <name name="{{=tCTzsaIu}}Muinser" />
        <name name="{{=6AwXDgIK}}Mych" />
        <name name="{{=qhanbPZ9}}Nal" />
        <name name="{{=bbJLOMhl}}Pelisor" />
        <name name="{{=tHtt3HCn}}Pryndor" />
        <name name="{{=rgskh3ve}}Rhagyd" />
        <name name="{{=iTRV8m4Y}}Rhylan" />
        <name name="{{=fG19XSVm}}Rugan" />
        <name name="{{=Xnngcfg9}}Sein" />
        <name name="{{=e52LPp57}}Udris" />
        <name name="{{=TxKnmzwT}}Urien" />
        <name name="{{=uAS832LM}}Ydwin" />
      </male_names>
      <female_names>
        <name name="{{=6pAsFGvw}}Abeil" />
        <name name="{{=WuMGWUJ7}}Addien" />
        <name name="{{=4Vd1TXpN}}Anwyn" />
        <name name="{{=86L9ayRV}}Athlian" />
        <name name="{{=ZgGnqkki}}Beniseth" />
        <name name="{{=Wuiog2eu}}Brigis" />
        <name name="{{=9WMeUGTy}}Caelis" />
        <name name="{{=AYdwWae6}}Ceatra" />
        <name name="{{=xqC8yfah}}Cidre" />
        <name name="{{=gqJUdECJ}}Daellian" />
        <name name="{{=Gwfb6O5O}}Eira" />
        <name name="{{=jwcpnm8K}}Eidenor" />
        <name name="{{=7uj8QoPA}}Fetheir" />
        <name name="{{=w1a9E7a9}}Fiasyn" />
        <name name="{{=2s7Tb4NC}}Fionara" />
        <name name="{{=TWykLiFB}}Gweth" />
        <name name="{{=VWSA8EVV}}Gwennein" />
        <name name="{{=p4BMhcsQ}}Iara" />
        <name name="{{=tTmqewol}}Ifrain" />
        <name name="{{=6LRFHHqT}}Imulir" />
        <name name="{{=Ma855h44}}Iona" />
        <name name="{{=pVGKlS3W}}Istiona" />
        <name name="{{=ODSf45wh}}Leadh" />
        <name name="{{=RZ5bYYmX}}Lisaradh" />
        <name name="{{=WNu6dKHe}}Lliari" />
        <name name="{{=jMPWSzAi}}Loen" />
        <name name="{{=rtljufhM}}Mariwyn" />
        <name name="{{=eCCuztOS}}Moera" />
        <name name="{{=iNFahwv3}}Nia" />
        <name name="{{=gU5cMdTT}}Norena" />
        <name name="{{=YEqDIbir}}Oana" />
        <name name="{{=jCrbe08Y}}Olawyn" />
        <name name="{{=h6dabKXz}}Reissen" />
        <name name="{{=aYr6ovxb}}Rhagin" />
        <name name="{{=ncEWiljT}}Rhia" />
        <name name="{{=SVruYnYb}}Selag" />
        <name name="{{=Y49TwXg4}}Sionna" />
        <name name="{{=Fe90zVYF}}Soeras" />
        <name name="{{=W4VYqLYc}}Veraghid" />
        <name name="{{=UtfVuNN0}}Vivein" />
        <name name="{{=vb2rv3OK}}Una" />
        <name name="{{=PlGiSfwr}}Ylen" />
      </female_names>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='desert_bandits']">
    <Culture id="desert_bandits" name="Zygerrian Slavers" bandit_chief="NPCCharacter.zygerrian_slavers_chief" bandit_raider="NPCCharacter.zygerrian_slavers_raider" bandit_bandit="NPCCharacter.zygerrian_slavers_bandit" bandit_boss="NPCCharacter.zygerrian_slavers_boss" elite_basic_troop="NPCCharacter.zygerrian_slavers_raider" basic_troop="NPCCharacter.zygerrian_slavers_bandit" is_bandit="true" can_have_settlement="true" encounter_background_mesh="encounter_mountain_bandit" bandit_boss_party_template="PartyTemplate.zygerrian_slavers_boss_party_template" is_main_culture="false">
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <male_names>
        <name name="{{=VP9hqkxO}}Aedid" />
        <name name="{{=5oRDaemv}}Aeric" />
        <name name="{{=LpLL0m3O}}Arlech" />
        <name name="{{=Z7GxyIaC}}Borun" />
        <name name="{{=MpZCQ0z1}}Breadan" />
        <name name="{{=RfxXnZ8Z}}Cadugan" />
        <name name="{{=StJ9aR91}}Cadfin" />
        <name name="{{=IkTCwsB8}}Col" />
        <name name="{{=0CQgia2a}}Culharn" />
        <name name="{{=T9bXZA0W}}Cynac" />
        <name name="{{=vDGYMAmm}}Dermot" />
        <name name="{{=9vBp5E0Q}}Derngil" />
        <name name="{{=FNHFzVCU}}Edwain" />
        <name name="{{=TLZKQSb1}}Egan" />
        <name name="{{=cL1lO5iP}}Ergeon" />
        <name name="{{=fydMDGtL}}Fercread" />
        <name name="{{=6bBj5HgU}}Garain" />
        <name name="{{=68JEMvYl}}Griff" />
        <name name="{{=lMrP68Ba}}Grynad" />
        <name name="{{=rTGmgm4b}}Ioren" />
        <name name="{{=074bIPbm}}Llum" />
        <name name="{{=bDMmX9YI}}Luichan" />
        <name name="{{=K4UdL65N}}Lyd" />
        <name name="{{=MNFMqV3n}}Lyfris" />
        <name name="{{=d8D98oFG}}Melidir" />
        <name name="{{=SFybYZNK}}Mengus" />
        <name name="{{=tCTzsaIu}}Muinser" />
        <name name="{{=6AwXDgIK}}Mych" />
        <name name="{{=qhanbPZ9}}Nal" />
        <name name="{{=bbJLOMhl}}Pelisor" />
        <name name="{{=tHtt3HCn}}Pryndor" />
        <name name="{{=rgskh3ve}}Rhagyd" />
        <name name="{{=iTRV8m4Y}}Rhylan" />
        <name name="{{=fG19XSVm}}Rugan" />
        <name name="{{=Xnngcfg9}}Sein" />
        <name name="{{=e52LPp57}}Udris" />
        <name name="{{=TxKnmzwT}}Urien" />
        <name name="{{=uAS832LM}}Ydwin" />
      </male_names>
      <female_names>
        <name name="{{=6pAsFGvw}}Abeil" />
        <name name="{{=WuMGWUJ7}}Addien" />
        <name name="{{=4Vd1TXpN}}Anwyn" />
        <name name="{{=86L9ayRV}}Athlian" />
        <name name="{{=ZgGnqkki}}Beniseth" />
        <name name="{{=Wuiog2eu}}Brigis" />
        <name name="{{=9WMeUGTy}}Caelis" />
        <name name="{{=AYdwWae6}}Ceatra" />
        <name name="{{=xqC8yfah}}Cidre" />
        <name name="{{=gqJUdECJ}}Daellian" />
        <name name="{{=Gwfb6O5O}}Eira" />
        <name name="{{=jwcpnm8K}}Eidenor" />
        <name name="{{=7uj8QoPA}}Fetheir" />
        <name name="{{=w1a9E7a9}}Fiasyn" />
        <name name="{{=2s7Tb4NC}}Fionara" />
        <name name="{{=TWykLiFB}}Gweth" />
        <name name="{{=VWSA8EVV}}Gwennein" />
        <name name="{{=p4BMhcsQ}}Iara" />
        <name name="{{=tTmqewol}}Ifrain" />
        <name name="{{=6LRFHHqT}}Imulir" />
        <name name="{{=Ma855h44}}Iona" />
        <name name="{{=pVGKlS3W}}Istiona" />
        <name name="{{=ODSf45wh}}Leadh" />
        <name name="{{=RZ5bYYmX}}Lisaradh" />
        <name name="{{=WNu6dKHe}}Lliari" />
        <name name="{{=jMPWSzAi}}Loen" />
        <name name="{{=rtljufhM}}Mariwyn" />
        <name name="{{=eCCuztOS}}Moera" />
        <name name="{{=iNFahwv3}}Nia" />
        <name name="{{=gU5cMdTT}}Norena" />
        <name name="{{=YEqDIbir}}Oana" />
        <name name="{{=jCrbe08Y}}Olawyn" />
        <name name="{{=h6dabKXz}}Reissen" />
        <name name="{{=aYr6ovxb}}Rhagin" />
        <name name="{{=ncEWiljT}}Rhia" />
        <name name="{{=SVruYnYb}}Selag" />
        <name name="{{=Y49TwXg4}}Sionna" />
        <name name="{{=Fe90zVYF}}Soeras" />
        <name name="{{=W4VYqLYc}}Veraghid" />
        <name name="{{=UtfVuNN0}}Vivein" />
        <name name="{{=vb2rv3OK}}Una" />
        <name name="{{=PlGiSfwr}}Ylen" />
      </female_names>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='steppe_bandits']">
    <Culture id="steppe_bandits" name="Trandoshan Slavers" bandit_chief="NPCCharacter.trandoshan_slavers_chief" bandit_raider="NPCCharacter.trandoshan_slavers_raider" bandit_bandit="NPCCharacter.trandoshan_slavers_bandit" bandit_boss="NPCCharacter.trandoshan_slavers_boss" elite_basic_troop="NPCCharacter.trandoshan_slavers_raider" basic_troop="NPCCharacter.trandoshan_slavers_bandit" is_bandit="true" can_have_settlement="true" encounter_background_mesh="encounter_mountain_bandit" bandit_boss_party_template="PartyTemplate.trandoshan_slavers_boss_party_template" is_main_culture="false">
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <male_names>
        <name name="{{=VP9hqkxO}}Aedid" />
        <name name="{{=5oRDaemv}}Aeric" />
        <name name="{{=LpLL0m3O}}Arlech" />
        <name name="{{=Z7GxyIaC}}Borun" />
        <name name="{{=MpZCQ0z1}}Breadan" />
        <name name="{{=RfxXnZ8Z}}Cadugan" />
        <name name="{{=StJ9aR91}}Cadfin" />
        <name name="{{=IkTCwsB8}}Col" />
        <name name="{{=0CQgia2a}}Culharn" />
        <name name="{{=T9bXZA0W}}Cynac" />
        <name name="{{=vDGYMAmm}}Dermot" />
        <name name="{{=9vBp5E0Q}}Derngil" />
        <name name="{{=FNHFzVCU}}Edwain" />
        <name name="{{=TLZKQSb1}}Egan" />
        <name name="{{=cL1lO5iP}}Ergeon" />
        <name name="{{=fydMDGtL}}Fercread" />
        <name name="{{=6bBj5HgU}}Garain" />
        <name name="{{=68JEMvYl}}Griff" />
        <name name="{{=lMrP68Ba}}Grynad" />
        <name name="{{=rTGmgm4b}}Ioren" />
        <name name="{{=074bIPbm}}Llum" />
        <name name="{{=bDMmX9YI}}Luichan" />
        <name name="{{=K4UdL65N}}Lyd" />
        <name name="{{=MNFMqV3n}}Lyfris" />
        <name name="{{=d8D98oFG}}Melidir" />
        <name name="{{=SFybYZNK}}Mengus" />
        <name name="{{=tCTzsaIu}}Muinser" />
        <name name="{{=6AwXDgIK}}Mych" />
        <name name="{{=qhanbPZ9}}Nal" />
        <name name="{{=bbJLOMhl}}Pelisor" />
        <name name="{{=tHtt3HCn}}Pryndor" />
        <name name="{{=rgskh3ve}}Rhagyd" />
        <name name="{{=iTRV8m4Y}}Rhylan" />
        <name name="{{=fG19XSVm}}Rugan" />
        <name name="{{=Xnngcfg9}}Sein" />
        <name name="{{=e52LPp57}}Udris" />
        <name name="{{=TxKnmzwT}}Urien" />
        <name name="{{=uAS832LM}}Ydwin" />
      </male_names>
      <female_names>
        <name name="{{=6pAsFGvw}}Abeil" />
        <name name="{{=WuMGWUJ7}}Addien" />
        <name name="{{=4Vd1TXpN}}Anwyn" />
        <name name="{{=86L9ayRV}}Athlian" />
        <name name="{{=ZgGnqkki}}Beniseth" />
        <name name="{{=Wuiog2eu}}Brigis" />
        <name name="{{=9WMeUGTy}}Caelis" />
        <name name="{{=AYdwWae6}}Ceatra" />
        <name name="{{=xqC8yfah}}Cidre" />
        <name name="{{=gqJUdECJ}}Daellian" />
        <name name="{{=Gwfb6O5O}}Eira" />
        <name name="{{=jwcpnm8K}}Eidenor" />
        <name name="{{=7uj8QoPA}}Fetheir" />
        <name name="{{=w1a9E7a9}}Fiasyn" />
        <name name="{{=2s7Tb4NC}}Fionara" />
        <name name="{{=TWykLiFB}}Gweth" />
        <name name="{{=VWSA8EVV}}Gwennein" />
        <name name="{{=p4BMhcsQ}}Iara" />
        <name name="{{=tTmqewol}}Ifrain" />
        <name name="{{=6LRFHHqT}}Imulir" />
        <name name="{{=Ma855h44}}Iona" />
        <name name="{{=pVGKlS3W}}Istiona" />
        <name name="{{=ODSf45wh}}Leadh" />
        <name name="{{=RZ5bYYmX}}Lisaradh" />
        <name name="{{=WNu6dKHe}}Lliari" />
        <name name="{{=jMPWSzAi}}Loen" />
        <name name="{{=rtljufhM}}Mariwyn" />
        <name name="{{=eCCuztOS}}Moera" />
        <name name="{{=iNFahwv3}}Nia" />
        <name name="{{=gU5cMdTT}}Norena" />
        <name name="{{=YEqDIbir}}Oana" />
        <name name="{{=jCrbe08Y}}Olawyn" />
        <name name="{{=h6dabKXz}}Reissen" />
        <name name="{{=aYr6ovxb}}Rhagin" />
        <name name="{{=ncEWiljT}}Rhia" />
        <name name="{{=SVruYnYb}}Selag" />
        <name name="{{=Y49TwXg4}}Sionna" />
        <name name="{{=Fe90zVYF}}Soeras" />
        <name name="{{=W4VYqLYc}}Veraghid" />
        <name name="{{=UtfVuNN0}}Vivein" />
        <name name="{{=vb2rv3OK}}Una" />
        <name name="{{=PlGiSfwr}}Ylen" />
      </female_names>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='neutral_culture']">
    <Culture id="neutral_culture" name="Galactic Republic" is_main_culture="false" color="FF244E94" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_arc_recruit" basic_troop="NPCCharacter.republic_clone_recruit" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9030.9030.4345.4345.764.764.1.0.0.9101.9005.9005.512.512.764.764.1.0.0" text="The Galactic Republic unites thousands of worlds through its Senate, institutions, and planetary defense forces. Your origin opens doors in diplomacy, service, and trade." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_republic" guard="NPCCharacter.sc_guard_republic" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="871.692" start_point_position_y="1158.672">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='separatistalliance']">
    <Culture id="separatistalliance" name="Separatists" is_main_culture="false" color="FF782D42" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.separatist_b1_battle_droid_enforcer" basic_troop="NPCCharacter.separatist_b1_battle_droid" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9033.9033.4345.4345.764.764.1.0.0.9102.9005.9005.512.512.764.764.1.0.0" text="The Confederacy of Independent Systems champions independent systems and a vast industrial alliance. Its citizens navigate the tensions of autonomy, commerce, and the Clone Wars." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_guard_separatist" guard="NPCCharacter.sc_guard_separatist" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="1619.352" start_point_position_y="1527.002">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
  <xsl:template match="Culture[@id='neutral_faction']">
    <Culture id="neutral_faction" name="Neutral Systems" is_main_culture="false" color="FF854DB8" color2="FFF4F4F4" elite_basic_troop="NPCCharacter.republic_clone_riot_police" basic_troop="NPCCharacter.republic_clone_riot_police" melee_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_militia_troop="NPCCharacter.sc_republic_defence_trooper" melee_elite_militia_troop="NPCCharacter.republic_clone_riot_police" ranged_elite_militia_troop="NPCCharacter.sc_republic_defence_corporal" can_have_settlement="true" villager_party_template="PartyTemplate.villager_empire_template" default_party_template="PartyTemplate.kingdom_hero_party_empire_template" militia_party_template="PartyTemplate.militia_empire_template" rebels_party_template="PartyTemplate.rebels_empire_template" vassal_reward_party_template="PartyTemplate.vassal_reward_troops_empire" prosperity_bonus="1" settlement_patrol_template_level_1="PartyTemplate.patrol_party_empire_template_level_1" settlement_patrol_template_level_2="PartyTemplate.patrol_party_empire_template_level_2" settlement_patrol_template_level_3="PartyTemplate.patrol_party_empire_template_level_3" encounter_background_mesh="encounter_empire" faction_banner_key="11.9003.9003.4345.4345.764.764.1.0.0.9103.9005.9005.512.512.764.764.1.0.0" text="Disavowing the warrior culture of the Mandalorians, the New Mandalorians choose diplomacy over blasters and Beskar'gam. This new way of thinking has been spearheaded by Duchess Satine Kryze who seeks to replace the lust for battle that Mandalorians are notorious for and instead opt for a more diplomatic approach with other governments. This new ideology has spread to much of the culture, leading to new pursuits such as the arts and higher education, creating a society of scholars rather than soldiers." tournament_master="NPCCharacter.sc_local_tournament_master_empire" villager="NPCCharacter.sc_local_villager_empire" caravan_master="NPCCharacter.republic_clone_riot_police_veteran" armed_trader="NPCCharacter.sc_republic_defence_corporal" caravan_guard="NPCCharacter.sc_republic_defence_sergeant" veteran_caravan_guard="NPCCharacter.republic_clone_speeder_sergeant" prison_guard="NPCCharacter.sc_local_prison_guard_empire" guard="NPCCharacter.republic_clone_riot_police_sergeant" blacksmith="NPCCharacter.sc_local_blacksmith_empire" weaponsmith="NPCCharacter.sc_local_weaponsmith_empire" townswoman="NPCCharacter.sc_local_townswoman_empire" townswoman_infant="NPCCharacter.sc_local_townswoman_infant_empire" townswoman_child="NPCCharacter.sc_local_townswoman_child_empire" townswoman_teenager="NPCCharacter.sc_local_townswoman_teenager_empire" townsman="NPCCharacter.sc_local_townsman_empire" townsman_infant="NPCCharacter.sc_local_townsman_infant_empire" townsman_child="NPCCharacter.sc_local_townsman_child_empire" village_woman="NPCCharacter.sc_local_village_woman_empire" villager_male_child="NPCCharacter.sc_local_villager_child_empire" villager_male_teenager="NPCCharacter.sc_local_villager_teenager_empire" villager_female_child="NPCCharacter.sc_local_village_woman_child_empire" villager_female_teenager="NPCCharacter.sc_local_village_woman_teenager_empire" townsman_teenager="NPCCharacter.sc_local_townsman_teenager_empire" ransom_broker="NPCCharacter.sc_local_ransom_broker_empire" gangleader_bodyguard="NPCCharacter.sc_local_gangleader_bodyguard_empire" merchant_notary="NPCCharacter.sc_local_merchant_notary_empire" artisan_notary="NPCCharacter.sc_local_artisan_notary_empire" preacher_notary="NPCCharacter.sc_local_preacher_notary_empire" rural_notable_notary="NPCCharacter.sc_local_rural_notable_notary_empire" shop_worker="NPCCharacter.sc_local_shop_worker_empire" tavernkeeper="NPCCharacter.sc_local_tavernkeeper_empire" taverngamehost="NPCCharacter.sc_local_taverngamehost_empire" musician="NPCCharacter.sc_local_musician_empire" tavern_wench="NPCCharacter.sc_local_tavern_wench_empire" armorer="NPCCharacter.sc_local_armorer_empire" horseMerchant="NPCCharacter.sc_local_horseMerchant_empire" barber="NPCCharacter.sc_local_barber_empire" merchant="NPCCharacter.sc_local_merchant_empire" beggar="NPCCharacter.sc_local_beggar_empire" female_beggar="NPCCharacter.sc_local_female_beggar_empire" female_dancer="NPCCharacter.sc_local_female_dancer_empire" weapon_practice_stage_1="NPCCharacter.sc_local_weapon_practice_stage_1_empire" weapon_practice_stage_2="NPCCharacter.sc_local_weapon_practice_stage_2_empire" weapon_practice_stage_3="NPCCharacter.sc_local_weapon_practice_stage_3_empire" gear_dummy="NPCCharacter.sc_local_gear_dummy_empire" default_battle_equipment_roster="EquipmentRoster.emp_civ_template_default" default_civilian_equipment_roster="EquipmentRoster.emp_civ_template_default" default_stealth_equipment_roster="EquipmentRoster.sc_default_stealth_equipment_roster" duel_preset_equipment_roster="EquipmentRoster.emp_duel_preset_template" marriage_bride_equipment_roster="EquipmentRoster.marriage_female_emp_cutscene_template" board_game_type="Tablut" default_character_creation_body_property="BodyProperty.default_character_creation_body_property_empire" start_point_position_x="657.95" start_point_position_y="279.08">
      <caravan_party_templates>
        <caravan_party_template id="PartyTemplate.caravan_template_empire" />
      </caravan_party_templates>
      <elite_caravan_party_templates>
        <caravan_party_template id="PartyTemplate.elite_caravan_template_empire" />
      </elite_caravan_party_templates>
      <available_ship_hulls />
      <vassal_reward_items>
        <item id="Item.ancient_vibrosword" />
      </vassal_reward_items>
      <banner_bearer_replacement_weapons>
        <item id="Item.ancient_vibrosword" />
      </banner_bearer_replacement_weapons>
      <default_policies>
        <policy id="policy_senate" />
      </default_policies>
      <male_names>
        <name name="{{=v9B50R0Q}}Acarion" />
        <name name="{{=aeLgc0cU}}Acthon" />
        <name name="{{=tWDyWroN}}Amnon" />
        <name name="{{=uTFjknE2}}Andros" />
        <name name="{{=fXgftgNv}}Aphanys" />
        <name name="{{=QjJAbaoT}}Apys" />
        <name name="{{=zInIqBD0}}Arenicos" />
        <name name="{{=W1uwgvAQ}}Arion" />
        <name name="{{=5VzWRMTn}}Artimendros" />
      </male_names>
      <female_names>
        <name name="{{=h8DsXm7X}}Achena" />
        <name name="{{=BNnLbOkN}}Adinea" />
        <name name="{{=EGatdCLg}}Alena" />
        <name name="{{=UPaP0B2L}}Alchyla" />
        <name name="{{=QyXwJXIV}}Andrasa" />
        <name name="{{=NM5f1Q6I}}Ariada" />
        <name name="{{=3RbayfTG}}Ascytala" />
      </female_names>
      <clan_names>
        <name name="{{=pRA9EzNv}}Acapanos" />
        <name name="{{=vdOWVAoz}}Altesios" />
        <name name="{{=ogq9oxDn}}Angarys" />
        <name name="{{=TNI6qRbQ}}Astrethides" />
        <name name="{{=NTRPMben}}Atragorys" />
        <name name="{{=MgDUudOx}}Balastisos" />
        <name name="{{=t36SVqzP}}Bustamys" />
        <name name="{{=xyKumbJI}}Calastides" />
      </clan_names>
      <cultural_feats>
        <feat id="empire_decreased_garrison_wage" />
        <feat id="empire_army_influence" />
        <feat id="empire_slower_hearth_production" />
      </cultural_feats>
      <possible_clan_banner_icon_ids>
        <icon id="100" />
        <icon id="101" />
        <icon id="102" />
        <icon id="103" />
      </possible_clan_banner_icon_ids>
      <notable_templates>
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_0" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_1" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_2" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_3" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_4" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_5" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_6" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_7" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_8" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_9" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_10" />
        <template name="NPCCharacter.sc_local_spc_wanderer_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_0b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_1b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_2b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_3b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_4b" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_5" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_6" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_7" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_8" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_9" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_10" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_11" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_12" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_13" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_21" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_22" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl1" />
        <template name="NPCCharacter.sc_local_spc_notable_empire_gl4" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_1" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_2" />
        <template name="NPCCharacter.sc_local_spc_empire_headman_3" />
      </notable_templates>
      <lord_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </lord_templates>
      <rebellion_hero_templates>
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_0" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_1" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_2" />
        <template name="NPCCharacter.sc_local_spc_legion_of_the_betrayed_leader_3" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_0" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_1" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_2" />
        <template name="NPCCharacter.sc_local_spc_hidden_hand_leader_3" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_0" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_1" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_2" />
        <template name="NPCCharacter.sc_local_spc_embers_of_flame_leader_3" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_0" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_1" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_2" />
        <template name="NPCCharacter.sc_local_spc_eleftheroi_leader_3" />
      </rebellion_hero_templates>
      <tournament_team_templates_one_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1" />
      </tournament_team_templates_one_participant>
      <tournament_team_templates_two_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3" />
      </tournament_team_templates_two_participant>
      <tournament_team_templates_four_participant>
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2" />
        <template name="NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3" />
      </tournament_team_templates_four_participant>
      <basic_mercenary_troops>
        <template name="NPCCharacter.republic_clone_riot_police" />
        <template name="NPCCharacter.sc_republic_defence_corporal" />
      </basic_mercenary_troops>
    </Culture>
  </xsl:template>
</xsl:stylesheet>