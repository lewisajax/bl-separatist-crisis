using System;
namespace SeparatistCrisis.GunshipTest {
 public static class RadioFlight {
  public const float CruiseHeight=12.192f, VerticalSeconds=5f;
  public static int PassengerCount {get{return 6;}}
  public static float Side(int i){return i<3?1f:-1f;}
  public static float Row(int i){return .768f-(i%3)*.768f;}
  static float Ease(float t){t=Math.Max(0f,Math.Min(1f,t));return t*t*(3f-2f*t);}
  public static float Height(float distance,bool outbound,float elapsed){return CruiseHeight*Ease(outbound?elapsed/VerticalSeconds:(distance-2f)/55f);}
  public static float PathHeight(float remaining,float total,float from,bool outbound){float fraction=Math.Max(0f,Math.Min(1f,(remaining-2f)/Math.Max(.01f,total-2f)));return outbound?from+(CruiseHeight-from)*(1f-fraction):CruiseHeight*fraction;}
  public static float Descent(float elapsed){return CruiseHeight*(1f-Ease(elapsed/VerticalSeconds));}
  public static float Climb(float from,float elapsed){return from+(CruiseHeight-from)*Ease(elapsed/VerticalSeconds);}
 }
}


