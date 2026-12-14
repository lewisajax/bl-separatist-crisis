using System;
namespace SWDroideka {
 internal static class DkTurn {
  public const float Rad = (float)(Math.PI/180.0);
  public static int Choose(float delta) {
   float deg=Math.Abs(delta)/Rad;
   if(deg<7.5f)return 0;
   int n=Math.Min(90,Math.Max(5,(int)Math.Round(deg/5f,MidpointRounding.AwayFromZero)*5));
   return delta<0?-n:n;
  }
  public static string Name(int degrees) { return "turn_"+(degrees>0?"left_":"right_")+Math.Abs(degrees).ToString(System.Globalization.CultureInfo.InvariantCulture); }
  public static float Ease(float t) { t=Math.Max(0f,Math.Min(1f,t));return t*t*(3f-2f*t); }
  public static float Heading(float start,int degrees,float elapsed,float duration) {
   return start+degrees*Rad*Ease(elapsed/Math.Max(.001f,duration));
  }
 }
}
