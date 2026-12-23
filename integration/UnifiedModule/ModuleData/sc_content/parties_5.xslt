<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_highborn_warrior' or .='NPCCharacter.imperial_trained_archer' or .='NPCCharacter.wolfskins_tier_2' or .='NPCCharacter.forest_people_tier_2' or .='NPCCharacter.sword_sisters_sister_t3' or .='NPCCharacter.armed_trader_battania' or .='NPCCharacter.armed_trader_empire' or .='NPCCharacter.battanian_militia_veteran_archer' or .='NPCCharacter.imperial_militia_veteran_archer' or .='NPCCharacter.guardians_tier_2' or .='NPCCharacter.conspiracy_trained_huntsman' or .='NPCCharacter.conspiracy_mounted_huntsman' or .='NPCCharacter.conspiracy_packmaster']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_republic_defence_corporal</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_hero' or .='NPCCharacter.imperial_veteran_archer' or .='NPCCharacter.imperial_crossbowman' or .='NPCCharacter.wolfskins_tier_3' or .='NPCCharacter.forest_people_tier_3' or .='NPCCharacter.sword_sisters_sister_t4' or .='NPCCharacter.eastern_mounted_mercenary_t4' or .='NPCCharacter.western_crossbow_t4' or .='NPCCharacter.caravan_guard_empire' or .='NPCCharacter.guardians_tier_3' or .='NPCCharacter.mercenary_5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_republic_defence_sergeant</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_fian' or .='NPCCharacter.bucellarii' or .='NPCCharacter.imperial_palatine_guard' or .='NPCCharacter.imperial_sergeant_crossbowman' or .='NPCCharacter.sword_sisters_sister_t5' or .='NPCCharacter.sword_sisters_sister_infantry_t5' or .='NPCCharacter.eastern_mounted_mercenary_t5' or .='NPCCharacter.western_crossbow_t5' or .='NPCCharacter.mercenary_8' or .='NPCCharacter.conspiracy_longbowman' or .='NPCCharacter.conspiracy_hunt_leader']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_republic_defence_veteran</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.battanian_fian_champion']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_republic_defence_officer</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.sturgian_recruit' or .='NPCCharacter.sturgian_warrior' or .='NPCCharacter.sturgian_soldier' or .='NPCCharacter.sturgian_shock_troop' or .='NPCCharacter.sturgian_veteran_warrior' or .='NPCCharacter.sturgian_warrior_son' or .='NPCCharacter.varyag' or .='NPCCharacter.varyag_veteran' or .='NPCCharacter.druzhinnik' or .='NPCCharacter.druzhinnik_champion' or .='NPCCharacter.sturgian_woodsman' or .='NPCCharacter.sturgian_hunter' or .='NPCCharacter.sturgian_archer' or .='NPCCharacter.sturgian_veteran_bowman' or .='NPCCharacter.sturgian_brigand' or .='NPCCharacter.sturgian_hardened_brigand' or .='NPCCharacter.sturgian_horse_raider' or .='NPCCharacter.sturgian_berzerker' or .='NPCCharacter.sturgian_spearman' or .='NPCCharacter.sturgian_ulfhednar' or .='NPCCharacter.vlandian_recruit' or .='NPCCharacter.vlandian_footman' or .='NPCCharacter.vlandian_spearman' or .='NPCCharacter.vlandian_billman' or .='NPCCharacter.vlandian_voulgier' or .='NPCCharacter.vlandian_pikeman' or .='NPCCharacter.vlandian_infantry' or .='NPCCharacter.vlandian_swordsman' or .='NPCCharacter.vlandian_sergeant' or .='NPCCharacter.vlandian_light_cavalry' or .='NPCCharacter.vlandian_cavalry' or .='NPCCharacter.vlandian_vanguard']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_mandalorian</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vlandian_levy_crossbowman' or .='NPCCharacter.vlandian_crossbowman' or .='NPCCharacter.vlandian_hardened_crossbowman' or .='NPCCharacter.vlandian_sharpshooter' or .='NPCCharacter.vlandian_squire' or .='NPCCharacter.vlandian_gallant' or .='NPCCharacter.vlandian_knight' or .='NPCCharacter.vlandian_champion' or .='NPCCharacter.vlandian_banner_knight' or .='NPCCharacter.skolderbrotva_tier_1' or .='NPCCharacter.skolderbrotva_tier_2' or .='NPCCharacter.skolderbrotva_tier_3' or .='NPCCharacter.company_of_the_boar_tier_1' or .='NPCCharacter.company_of_the_boar_tier_2' or .='NPCCharacter.company_of_the_boar_tier_3' or .='NPCCharacter.lakepike_tier_1' or .='NPCCharacter.lakepike_tier_2' or .='NPCCharacter.lakepike_tier_3' or .='NPCCharacter.brotherhood_of_woods_tier_1' or .='NPCCharacter.brotherhood_of_woods_tier_2' or .='NPCCharacter.brotherhood_of_woods_tier_3' or .='NPCCharacter.caravan_master_sturgia' or .='NPCCharacter.caravan_master_vlandia' or .='NPCCharacter.armed_trader_sturgia' or .='NPCCharacter.armed_trader_vlandia' or .='NPCCharacter.caravan_guard_sturgia' or .='NPCCharacter.caravan_guard_vlandia' or .='NPCCharacter.veteran_caravan_guard_sturgia' or .='NPCCharacter.veteran_caravan_guard_vlandia' or .='NPCCharacter.vlandian_militia_archer' or .='NPCCharacter.vlandian_militia_veteran_archer' or .='NPCCharacter.vlandian_militia_spearman']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_mandalorian</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.vlandian_militia_veteran_spearman' or .='NPCCharacter.sturgian_militia_archer' or .='NPCCharacter.sturgian_militia_veteran_archer' or .='NPCCharacter.sturgian_militia_spearman' or .='NPCCharacter.sturgian_militia_veteran_spearman' or .='NPCCharacter.huskarl_swordsman' or .='NPCCharacter.dignified_contender_easy' or .='NPCCharacter.dignified_contender_normal' or .='NPCCharacter.dignified_contender_hard' or .='NPCCharacter.dignified_contender_very_hard' or .='NPCCharacter.bold_contender_easy' or .='NPCCharacter.bold_contender_normal' or .='NPCCharacter.bold_contender_hard' or .='NPCCharacter.bold_contender_very_hard' or .='NPCCharacter.dignified_contender' or .='NPCCharacter.bold_contender' or .='NPCCharacter.guard_sturgia' or .='NPCCharacter.guard_vlandia' or .='NPCCharacter.conspiracy_wilder' or .='NPCCharacter.conspiracy_berserker' or .='NPCCharacter.conspiracy_hellion' or .='NPCCharacter.conspiracy_battlerider' or .='NPCCharacter.conspiracy_trained_spearman' or .='NPCCharacter.conspiracy_spearmaster' or .='NPCCharacter.conspiracy_knight_trainee' or .='NPCCharacter.conspiracy_knight' or .='NPCCharacter.conspiracy_trained_crossbowman' or .='NPCCharacter.conspiracy_warworn_crossbowman' or .='NPCCharacter.anti_imperial_conspiracy_boss' or .='NPCCharacter.imperial_conspiracy_boss']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_guard_mandalorian</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangster_1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangster_1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangster_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangster_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.gangster_3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_gangster_3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.prison_guard_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_prison_guard_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.blacksmith_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_blacksmith_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.weaponsmith_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_weaponsmith_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_vlandia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_vlandia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_battania']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_battania</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.barber_khuzait']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_barber_khuzait</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.unarmed_ai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_unarmed_ai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.unarmed_ai_2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_unarmed_ai_2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test0']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test0</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test1']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test1</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test2']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test2</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test3']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test3</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test4']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test4</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test5']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test5</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test6']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test6</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test7']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test7</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test8']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test8</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test9']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test9</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test10']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test10</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test11']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test11</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test12']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test12</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test13']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test13</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test14']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test14</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test15']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test15</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test_without_weapons']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test_without_weapons</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.crazy_man_test_naked']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_crazy_man_test_naked</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_empire']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_empire</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_aserai']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_aserai</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_infant_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_infant_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_child_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_child_sturgia</xsl:attribute>
  </xsl:template>
  <xsl:template match="@*[.='NPCCharacter.townswoman_teenager_sturgia']">
    <xsl:attribute name="{name()}">NPCCharacter.sc_local_townswoman_teenager_sturgia</xsl:attribute>
  </xsl:template>
</xsl:stylesheet>