namespace SeparatistCrisis.GunshipTest {
 public static class VehicleProfile {
  public const string SithPilot="swsc_sith_gunship_pilot",SithGunner="swsc_sith_gunship_gunner";
  static readonly CrewLayout.Point[] SithSlots={new CrewLayout.Point(2.4f,.92f,1.704f),new CrewLayout.Point(2.4f,-.92f,1.704f),new CrewLayout.Point(-2.4f,.92f,1.704f),new CrewLayout.Point(-2.4f,-.92f,1.704f)};
  public static bool IsSith(string id){return id==SithPilot;}
  public static bool IsPilot(string id){return id=="swsc_clone_gunship_pilot"||IsSith(id);}
  public static bool IsGunner(string id){return id=="swsc_clone_gunship_gunner"||id==SithGunner;}
  public static string Visual(string id){return IsSith(id)?"swsc_sith_vehicle_visual":"swsc_laat_vehicle_visual";}
  public static CrewLayout.Point[] Slots(string id){return IsSith(id)?SithSlots:CrewLayout.Slots;}
  public static string Deck(string id){return IsSith(id)?"bo_swsc_sith_deck":"bo_swsc_laat_deck";}
  public static string Hull(string id){return IsSith(id)?"bo_swsc_sith_hull_body":"bo_swsc_laat_hull_body";}
  public static string Platform(string id){return IsSith(id)?"swsc_sith_crew_platform":"swsc_laat_crew_platform";}
  public static string Gunner(string id){return IsSith(id)?SithGunner:"swsc_clone_gunship_gunner";}
  public static string Cockpit(string id){return IsSith(id)?"swsc_sith_gunship_cockpit":"swsc_clone_laat_cockpit";}
  public static CrewLayout.Point CockpitSeat(string id){return IsSith(id)?new CrewLayout.Point(1.2f,-5.0f,2.65f):new CrewLayout.Point(0f,-4.65f,3.55f);}
 }
}
