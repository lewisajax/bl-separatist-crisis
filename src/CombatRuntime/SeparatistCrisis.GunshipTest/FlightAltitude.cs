using System;
namespace SeparatistCrisis.GunshipTest {
 public static class FlightAltitude {
  public static float Extra(float elapsed,bool transport){
   if(transport)return 0f;
   float t=Math.Max(0f,Math.Min(1f,elapsed/4f));
   return (12.192f-VehicleSkirmish.Lift)*t*t*(3f-2f*t);
  }
 }
}
