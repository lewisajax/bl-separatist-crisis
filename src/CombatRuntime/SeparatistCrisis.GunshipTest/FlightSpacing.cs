using System;
namespace SeparatistCrisis.GunshipTest {
 public static class FlightSpacing{
  public const float Separation=22f;
  public static float Lane(int index){return index==0?0f:((index+1)/2)*Separation*(index%2==1?1f:-1f);}
  public static float TurnSpeed(float alignment){return Math.Max(0f,Math.Min(1f,(alignment-.2f)/.8f));}
  public static bool SafeStep(float currentSquared,float nextSquared){return nextSquared>=Separation*Separation||nextSquared>=currentSquared;}
 }
}
