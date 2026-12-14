using System;
namespace SeparatistCrisis.GunshipTest {
 public static class FlightPolish {
  public const float MaxSpeed=25f,Acceleration=10f,Braking=12f;
  static float Clamp(float v,float min,float max){return Math.Max(min,Math.Min(max,v));}
  public static float Speed(float current,float target,float dt){
   target=Clamp(target,0f,MaxSpeed);dt=Math.Max(0f,dt);
   return current<target?Math.Min(target,current+Acceleration*dt):Math.Max(target,current-Braking*dt);
  }
  public static float Bob(float clock,float speed){
   float height=.90f-.45f*Clamp(speed/MaxSpeed,0f,1f);
   float wave=.5f*(1f-(float)Math.Cos(clock*2*Math.PI/2.8));
   float secondary=.5f*(1f-(float)Math.Cos(clock*2*Math.PI/1.47));
   return height*(.9f*wave+.1f*secondary);
  }
  public static float Smooth(float current,float target,float dt){return current+(target-current)*(1f-(float)Math.Exp(-3f*Math.Max(0f,dt)));}
  public static float Pitch(float clock,float speed,float acceleration){
   float load=Clamp(acceleration/Acceleration,-1f,1f);
   return (float)(Math.PI/180)*(5.2f*load+1.1f*Clamp(speed/MaxSpeed,0f,1f)+.45f*(float)Math.Sin(clock*2*Math.PI/3.7));
  }
  public static float Bank(float clock,float speed,float turnRate){
   float cruise=Clamp(speed/MaxSpeed,0f,1f);
   return (float)(Math.PI/180)*(10.5f*Clamp(turnRate,-1f,1f)*cruise+.30f*(float)Math.Sin(clock*2*Math.PI/4.3));
  }
 }
}


