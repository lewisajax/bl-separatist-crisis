<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khu_noncom_template_flamboyant']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_khu_noncom_template_flamboyant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_aserai_four_participant_set_v4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_aserai_four_participant_set_v4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_one_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_one_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_two_participant_set_v4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_two_participant_set_v4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_two_participant_set_v5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_two_participant_set_v5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_battania_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_battania_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_empire_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_empire_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_one_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_one_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_one_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_one_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_khuzait_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_khuzait_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_one_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_one_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_one_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_one_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_two_participant_set_v4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_two_participant_set_v4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_vlandia_four_participant_set_v4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_vlandia_four_participant_set_v4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_one_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_one_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_one_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_one_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_two_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_two_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_two_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_two_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_two_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_two_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_four_participant_set_v1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_four_participant_set_v1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_four_participant_set_v2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_four_participant_set_v2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.tournament_template_sturgia_four_participant_set_v3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_tournament_template_sturgia_four_participant_set_v3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.aserai_recruit' or .='NPCCharacter.aserai_tribesman' or .='NPCCharacter.aserai_footman' or .='NPCCharacter.aserai_skirmisher' or .='NPCCharacter.aserai_archer' or .='NPCCharacter.aserai_master_archer' or .='NPCCharacter.aserai_infantry' or .='NPCCharacter.aserai_veteran_infantry' or .='NPCCharacter.aserai_mameluke_soldier' or .='NPCCharacter.aserai_mameluke_regular' or .='NPCCharacter.aserai_mameluke_cavalry' or .='NPCCharacter.aserai_mameluke_heavy_cavalry' or .='NPCCharacter.aserai_mameluke_axeman' or .='NPCCharacter.aserai_mameluke_guard' or .='NPCCharacter.mamluke_palace_guard' or .='NPCCharacter.aserai_youth' or .='NPCCharacter.aserai_tribal_horseman' or .='NPCCharacter.aserai_faris' or .='NPCCharacter.aserai_veteran_faris' or .='NPCCharacter.aserai_vanguard_faris' or .='NPCCharacter.khuzait_nomad' or .='NPCCharacter.khuzait_footman' or .='NPCCharacter.khuzait_tribal_warrior' or .='NPCCharacter.khuzait_noble_son' or .='NPCCharacter.khuzait_hunter' or .='NPCCharacter.khuzait_spearman' or .='NPCCharacter.khuzait_raider' or .='NPCCharacter.khuzait_horseman' or .='NPCCharacter.khuzait_qanqli' or .='NPCCharacter.khuzait_archer' or .='NPCCharacter.khuzait_spear_infantry' or .='NPCCharacter.khuzait_horse_archer']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_hutt</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khuzait_lancer' or .='NPCCharacter.khuzait_torguud' or .='NPCCharacter.khuzait_marksman' or .='NPCCharacter.khuzait_darkhan' or .='NPCCharacter.khuzait_heavy_horse_archer' or .='NPCCharacter.khuzait_heavy_lancer' or .='NPCCharacter.khuzait_kheshig' or .='NPCCharacter.khuzait_khans_guard' or .='NPCCharacter.ghilman_tier_1' or .='NPCCharacter.ghilman_tier_2' or .='NPCCharacter.ghilman_tier_3' or .='NPCCharacter.beni_zilal_tier_1' or .='NPCCharacter.beni_zilal_tier_2' or .='NPCCharacter.beni_zilal_tier_3' or .='NPCCharacter.jawwal_tier_1' or .='NPCCharacter.jawwal_tier_2' or .='NPCCharacter.jawwal_tier_3' or .='NPCCharacter.karakhuzaits_tier_1' or .='NPCCharacter.karakhuzaits_tier_2' or .='NPCCharacter.karakhuzaits_tier_3' or .='NPCCharacter.caravan_master_aserai' or .='NPCCharacter.caravan_master_khuzait' or .='NPCCharacter.armed_trader_aserai' or .='NPCCharacter.armed_trader_khuzait' or .='NPCCharacter.caravan_guard_aserai' or .='NPCCharacter.caravan_guard_khuzait' or .='NPCCharacter.veteran_caravan_guard_aserai' or .='NPCCharacter.veteran_caravan_guard_khuzait' or .='NPCCharacter.aserai_militia_archer' or .='NPCCharacter.aserai_militia_veteran_archer' or .='NPCCharacter.aserai_militia_spearman' or .='NPCCharacter.aserai_militia_veteran_spearman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_hutt</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.khuzait_militia_archer' or .='NPCCharacter.khuzait_militia_veteran_archer' or .='NPCCharacter.khuzait_militia_spearman' or .='NPCCharacter.khuzait_militia_veteran_spearman' or .='NPCCharacter.confident_contender_easy' or .='NPCCharacter.confident_contender_normal' or .='NPCCharacter.confident_contender_hard' or .='NPCCharacter.confident_contender_very_hard' or .='NPCCharacter.confident_contender' or .='NPCCharacter.guard_aserai' or .='NPCCharacter.guard_khuzait' or .='NPCCharacter.conspiracy_guardsman' or .='NPCCharacter.conspiracy_guardian' or .='NPCCharacter.conspiracy_trained_bowman' or .='NPCCharacter.conspiracy_horse_archer' or .='NPCCharacter.conspiracy_mounted_master_archer']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_hutt</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_volunteer' or .='NPCCharacter.battanian_clanwarrior' or .='NPCCharacter.battanian_trained_warrior' or .='NPCCharacter.battanian_woodrunner' or .='NPCCharacter.battanian_raider' or .='NPCCharacter.battanian_skirmisher' or .='NPCCharacter.imperial_recruit' or .='NPCCharacter.imperial_infantryman' or .='NPCCharacter.imperial_vigla_recruit' or .='NPCCharacter.imperial_trained_infantryman' or .='NPCCharacter.legion_of_the_betrayed_tier_1' or .='NPCCharacter.legion_of_the_betrayed_tier_2' or .='NPCCharacter.hidden_hand_tier_1' or .='NPCCharacter.hidden_hand_tier_2' or .='NPCCharacter.embers_of_flame_tier_1' or .='NPCCharacter.embers_of_flame_tier_2' or .='NPCCharacter.eastern_mercenary' or .='NPCCharacter.western_mercenary' or .='NPCCharacter.battanian_militia_spearman' or .='NPCCharacter.battanian_militia_veteran_spearman' or .='NPCCharacter.imperial_militia_spearman' or .='NPCCharacter.imperial_militia_veteran_spearman' or .='NPCCharacter.regular_fighter' or .='NPCCharacter.veteran_fighter' or .='NPCCharacter.galloglass_tier_1' or .='NPCCharacter.galloglass_tier_2' or .='NPCCharacter.mercenary_1' or .='NPCCharacter.mercenary_2' or .='NPCCharacter.company_of_trouble_character' or .='NPCCharacter.hardy_contender_easy' or .='NPCCharacter.hardy_contender_normal' or .='NPCCharacter.hardy_contender_hard']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_riot_police</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.hardy_contender_very_hard' or .='NPCCharacter.hardy_contender' or .='NPCCharacter.borrowed_troop' or .='NPCCharacter.veteran_borrowed_troop' or .='NPCCharacter.guard_battania' or .='NPCCharacter.tutorial_npc_basic_melee' or .='NPCCharacter.tutorial_npc_advanced_melee_normal' or .='NPCCharacter.tutorial_npc_advanced_melee_easy' or .='NPCCharacter.tutorial_npc_mounted_ai' or .='NPCCharacter.conspiracy_kern' or .='NPCCharacter.conspiracy_fighter']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_riot_police</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_picked_warrior' or .='NPCCharacter.battanian_falxman' or .='NPCCharacter.battanian_veteran_skirmisher' or .='NPCCharacter.imperial_veteran_infantryman' or .='NPCCharacter.imperial_menavliaton' or .='NPCCharacter.legion_of_the_betrayed_tier_3' or .='NPCCharacter.hidden_hand_tier_3' or .='NPCCharacter.embers_of_flame_tier_3' or .='NPCCharacter.eastern_mercenary_t4' or .='NPCCharacter.western_mercenary_t4' or .='NPCCharacter.champion_fighter' or .='NPCCharacter.sword_sister' or .='NPCCharacter.galloglass_tier_3' or .='NPCCharacter.mercenary_4' or .='NPCCharacter.guard_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_riot_police_sergeant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_oathsworn' or .='NPCCharacter.battanian_wildling' or .='NPCCharacter.battanian_veteran_falxman' or .='NPCCharacter.imperial_legionary' or .='NPCCharacter.imperial_elite_menavliaton' or .='NPCCharacter.eastern_mercenary_t5' or .='NPCCharacter.western_mercenary_t5' or .='NPCCharacter.caravan_master_battania' or .='NPCCharacter.caravan_master_empire' or .='NPCCharacter.mercenary_7' or .='NPCCharacter.conspiracy_warmonger' or .='NPCCharacter.conspiracy_veteran_fighter']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_riot_police_veteran</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_scout' or .='NPCCharacter.imperial_equite' or .='NPCCharacter.imperial_heavy_horseman' or .='NPCCharacter.eleftheroi_tier_1' or .='NPCCharacter.eleftheroi_tier_2' or .='NPCCharacter.eleftheroi_tier_3' or .='NPCCharacter.caravan_guard_battania' or .='NPCCharacter.mercenary_3' or .='NPCCharacter.mercenary_6' or .='NPCCharacter.tutorial_placeholder_volunteer' or .='NPCCharacter.conspiracy_raider' or .='NPCCharacter.conspiracy_noble_horseman']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_speeder</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_mounted_skirmisher' or .='NPCCharacter.battanian_horseman' or .='NPCCharacter.imperial_cataphract' or .='NPCCharacter.imperial_elite_cataphract' or .='NPCCharacter.veteran_caravan_guard_battania' or .='NPCCharacter.veteran_caravan_guard_empire' or .='NPCCharacter.mercenary_9' or .='NPCCharacter.conspiracy_mounted_fighter']">
    <xsl:attribute name="{name()}">NPCCharacter.republic_clone_speeder_sergeant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_highborn_youth' or .='NPCCharacter.imperial_archer' or .='NPCCharacter.wolfskins_tier_1' or .='NPCCharacter.forest_people_tier_1' or .='NPCCharacter.battanian_militia_archer' or .='NPCCharacter.imperial_militia_archer' or .='NPCCharacter.guardians_tier_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_republic_defence_trooper</xsl:attribute>
  </xsl:template>
</xsl:stylesheet>