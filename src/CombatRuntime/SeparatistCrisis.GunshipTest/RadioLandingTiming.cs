using System;
namespace SeparatistCrisis.GunshipTest {
 public sealed class RadioLandingTiming {
  public const float HoverSeconds=2f;
  float stableSince=-1f, departAt=-1f;
  public static float ApproachSpeed(float distance,float total){
   float left=Math.Max(0f,distance-2f), final=Math.Max(.01f,(total-2f)*.15f);
   if(left<=final)return Math.Min(5f,(float)Math.Sqrt(6f*left));
   return Math.Min(25f,(float)Math.Sqrt(25f+24f*(left-final)));
  }
  public bool Observe(bool safe,float now){
   if(!safe){stableSince=-1f;return false;}
   if(stableSince<0f)stableSince=now;
   return now-stableSince>=HoverSeconds;
  }
  public void Deploy(float now){departAt=now+HoverSeconds;}
  public bool HoldDeparture(float now){return departAt>=0f&&now<departAt;}
  public void Reset(){stableSince=-1f;departAt=-1f;}
 }
}
