using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using SWBarc;

public static class TestBarc
{
    private static void Assert(bool value, string name)
    {
        if (!value) throw new Exception("FAIL: " + name);
    }

    public static string Run()
    {
        int count = 0;
        foreach (int stock in new int[]{0,2,6})
        foreach (float d0 in new float[]{.8f,1f,1.4f})
        {
            float d = Math.Max(1f,d0);
            int s = BarcMath.TargetSpacing(stock,d0);
            float x = d+Formation.GetDefaultUnitInterval(true,s);
            float y = d+Formation.GetDefaultUnitDistance(true,s);
            float rx = x/(d+Formation.GetDefaultUnitInterval(true,stock));
            float ry = y/(d+Formation.GetDefaultUnitDistance(true,stock));
            Assert(s>stock && y>=4.749f && rx>=1.7f && ry>=1.5f,"formation geometry");
            Assert(s==BarcMath.TargetSpacing(stock,d0),"idempotence");
            count+=2;
        }
        MatrixFrame seat=MatrixFrame.Identity;
        seat.origin=new Vec3(10f,20f,2f,-1f);
        MatrixFrame hand=MatrixFrame.Identity;
        hand.origin=new Vec3(10.3f,20.4f,3f,-1f);
        MatrixFrame local=BarcMath.Capture(seat,hand);
        MatrixFrame restored=BarcMath.Target(seat,local);
        Assert((restored.origin-hand.origin).Length<.00002f,"neutral contact roundtrip"); count++;
        MatrixFrame moved=MatrixFrame.Identity;
        moved.origin=new Vec3(50f,60f,5f,-1f);
        moved.rotation.s=new Vec3(0f,1f,0f,-1f);
        moved.rotation.f=new Vec3(-1f,0f,0f,-1f);
        moved.rotation.u=new Vec3(0f,0f,1f,-1f);
        MatrixFrame target=BarcMath.Target(moved,local);
        Vec3 want=new Vec3(49.6f,60.3f,6f,-1f);
        Assert((target.origin-want).Length<.00002f,"grip follows mount translation and rotation"); count++;
        MatrixFrame recovered=BarcMath.Capture(moved,target);
        Assert((recovered.origin-local.origin).Length<.00002f,"seat-local target invariant"); count++;
        Assert((target.rotation.s-moved.rotation.s).Length<.00002f,"wrist rotation follows bike"); count++;
        return "PASS " + count + " offline checks; no live mission test performed";
    }
}
