using System;
public static class CrewLayout {
 public struct Point { public float X,Y,Z; public Point(float x,float y,float z){X=x;Y=y;Z=z;} }
 public static readonly Point[] Slots={new Point(.976f,1.14f,1.704f),new Point(.976f,-.38f,1.704f),new Point(-.976f,1.14f,1.704f),new Point(-.976f,-.38f,1.704f),new Point(.976f,.38f,1.704f),new Point(.976f,-1.14f,1.704f),new Point(-.976f,.38f,1.704f),new Point(-.976f,-1.14f,1.704f)};
 public static Point World(Point s,float x,float y,float z,float fx,float fy){
  float n=(float)Math.Sqrt(fx*fx+fy*fy);if(n<.00001f){fx=0;fy=1;}else{fx/=n;fy/=n;}
  return new Point(x+fy*s.X+fx*s.Y,y-fx*s.X+fy*s.Y,z+s.Z);
 }
}
