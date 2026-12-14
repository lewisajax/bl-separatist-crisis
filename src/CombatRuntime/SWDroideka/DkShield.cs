using System;
namespace SWDroideka {
 internal static class DkShield {
  public static bool Eligible(bool excluded,bool named,string type,string weaponClass,bool native) {return !excluded && (named || (native && (type == "Arrows" || type == "Bolts" || type == "SlingStones" || weaponClass == "Arrow" || weaponClass == "Bolt" || weaponClass == "Javelin" || weaponClass == "ThrowingAxe" || weaponClass == "ThrowingKnife" || weaponClass == "Stone" || weaponClass == "SlingStone")));}
  public static float Entry(float x,float y,float z,float dx,float dy,float dz,float radius,float reach) {
   float c=x*x+y*y+z*z-radius*radius;
   if(c<=0)return -1;
   float b=x*dx+y*dy+z*dz;
   if(b>=0)return -1;
   float disc=b*b-c;
   if(disc<0)return -1;
   float t=-b-(float)Math.Sqrt(disc);
   return t<=reach?t:-1;
  }
 }
}
