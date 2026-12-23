<?xml version='1.0' encoding='utf-8'?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform" version="1.0">
  <xsl:output method="xml" omit-xml-declaration="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()" />
    </xsl:copy>
  </xsl:template>
  <xsl:template match="Item[@id='tug_of_the_roaming_horse_t1']|CraftedItem[@id='tug_of_the_roaming_horse_t1']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="IncreasedMountMovementSpeed" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='tug_of_the_boundless_horde_t2']|CraftedItem[@id='tug_of_the_boundless_horde_t2']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="2" weapon_class="Banner" effect="IncreasedMountMovementSpeed" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='tug_of_the_endless_steppe_t3']|CraftedItem[@id='tug_of_the_endless_steppe_t3']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="3" weapon_class="Banner" effect="IncreasedMountMovementSpeed" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='campaign_banner_small']|CraftedItem[@id='campaign_banner_small']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" weight="0.2" Type="Banner" using_tableau="false" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" weapon_class="Banner" effect="DecreasedMoraleShock" weapon_balance="100" thrust_speed="78" speed_rating="82" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="wood_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='dragon_banner']|CraftedItem[@id='dragon_banner']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" using_tableau="false" value="4" weight="0.2" Type="Banner" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" effect="IncreasedMeleeDamageAgainstMountedTroops" weapon_class="Banner" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='dragon_banner_center']|CraftedItem[@id='dragon_banner_center']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" using_tableau="false" value="4" weight="0.2" Type="Banner" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" effect="dragon_banner_effect" weapon_class="Banner" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='dragon_banner_dragonhead']|CraftedItem[@id='dragon_banner_dragonhead']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" using_tableau="false" value="4" weight="0.2" Type="Banner" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" effect="dragon_banner_effect" weapon_class="Banner" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  <xsl:template match="Item[@id='dragon_banner_handle']|CraftedItem[@id='dragon_banner_handle']">
    <Item name="Tactical Command Beacon" is_merchandise="false" body_name="bo_mace_a" recalculate_body="true" mesh="beskar_ingot" using_tableau="false" value="4" weight="0.2" Type="Banner" item_holsters="abdomen_left">
      <xsl:attribute name="id">
        <xsl:value-of select="@id" />
      </xsl:attribute>
      <ItemComponent>
        <Banner banner_level="1" effect="dragon_banner_effect" weapon_class="Banner" weapon_balance="100" thrust_speed="78" speed_rating="97" missile_speed="0" weapon_length="30" swing_damage="6" swing_damage_type="Blunt" item_usage="banner" physics_material="metal_weapon" position="0.0, 0.0, 0.0" />
      </ItemComponent>
      <Flags DropOnWeaponChange="true" ForceAttachOffHandPrimaryItemBone="true" HeldInOffHand="true" HasToBeHeldUp="true" CanBePickedUpFromCorpse="false" />
    </Item>
  </xsl:template>
  </xsl:stylesheet>
