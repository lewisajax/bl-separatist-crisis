using System;
namespace SeparatistCrisis.GunshipTest {
 public static class FlightSteering {
  const float Accel=.85f, Brake=1.2f;
  public static float Step(ref float rate,float error,float speed,float dt,bool active){
   if(dt<=0)return 0;
   float cap=.65f-.17f*Math.Max(0f,Math.Min(1f,speed/25f));
   float desired=active?Math.Sign(error)*Math.Min(cap,(float)Math.Sqrt(2f*Brake*Math.Abs(error))):0f;
   float limit=(Math.Sign(rate)==Math.Sign(desired)&&Math.Abs(desired)>Math.Abs(rate)?Accel:Brake)*dt;
   if(rate==0)limit=Accel*dt;
   rate+=Math.Max(-limit,Math.Min(limit,desired-rate));
   float step=rate*dt;
   if(active&&Math.Sign(step)==Math.Sign(error)&&Math.Abs(step)>=Math.Abs(error)){rate=0;return error;}
   return step;
  }
 }
}

