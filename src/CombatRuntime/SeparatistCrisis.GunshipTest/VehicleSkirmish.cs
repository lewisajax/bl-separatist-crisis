using System;
namespace SeparatistCrisis.GunshipTest {
 public static class VehicleSkirmish{
  public const float Lift=.76f;
  public static float Radius(int lane){return 45f+24f*Math.Max(0,lane);}
  public static void Heading(float x,float y,float radius,int side,out float dx,out float dy){
   float r=(float)Math.Sqrt(x*x+y*y);
   if(r<.001f){dx=1;dy=0;return;}
   x/=r;y/=r;
   float correction=Math.Max(-1.8f,Math.Min(1.8f,(radius-r)/18f));
   dx=-y*side+x*correction;dy=x*side+y*correction;
   float l=(float)Math.Sqrt(dx*dx+dy*dy);dx/=l;dy/=l;
  }
 }
}
