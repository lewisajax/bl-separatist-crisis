using System;
namespace SeparatistCrisis.GunshipTest{
 public static class RadioEntry{
  public static float Score(float target,float player){return Math.Min(target,player)+.1f*Math.Max(target,player);}
  public static float Height(float target,float player){return Math.Min(target,player)<120f?30.48f:RadioFlight.CruiseHeight;}
  public static float PathHeight(float remaining,float total,float from,bool outbound,float cruise){
   float fraction=Math.Max(0f,Math.Min(1f,(remaining-2f)/Math.Max(.01f,total-2f)));
   return outbound?from+(cruise-from)*(1f-fraction):cruise*fraction;
  }
 }
}
