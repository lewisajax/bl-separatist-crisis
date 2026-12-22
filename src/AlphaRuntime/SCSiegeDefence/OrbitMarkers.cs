using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Reflection;
using SandBox.View.Map.Managers;
using SandBox.ViewModelCollection.MapSiege;
using SeparatistCrisis.Map;
using SeparatistCrisis.Map.ViewModels;
using SeparatistCrisis.PartyVisuals;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Siege;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace SCSiegeDefence
{
    // Only changes the screen-space positions bound to the existing native POI widgets.
    // All world frames, indices, selection callbacks, models and bombardment logic are untouched.
    internal static class OrbitMarkers
    {
        private sealed class Context
        {
            public SiegeEvent? Siege;
            public Vec3 Center;
            public float Radius;
            public bool Valid;
            public bool Failed; public int WaitTicks;
        }
        private static readonly ConditionalWeakTable<SCMapSiegeVM,Context> Cache = new ConditionalWeakTable<SCMapSiegeVM,Context>();

        private static bool Finite(float x) => !float.IsNaN(x) && !float.IsInfinity(x);
        private static float Clamp(float x,float min,float max) => Math.Max(min,Math.Min(max,x));
        private static bool Project(Camera camera,Vec3 position,out Vec2 point)
        {
            float x=0,y=0,w=0;
            MBWindowManager.WorldToScreenInsideUsableArea(camera,position,ref x,ref y,ref w);
            point=new Vec2(x,y);
            return Finite(x)&&Finite(y)&&Finite(w)&&w>0f;
        }
        private static bool TryPlanet(SiegeEvent siege,Context ctx)
        {
            ctx.Siege=siege;
            ctx.Valid=false;
            var visual=SettlementVisualManager.Current.GetSettlementVisual(siege.BesiegedSettlement) as SCSettlementVisual;
            if(visual==null||visual.SCStrategicEntity==null) return false;
            // All 260 fortifications in the current map have this named planet mesh; don't include settlement banners/markers in bounds.
            var planet=visual.SCStrategicEntity.GetChildren().FirstOrDefault(x=>x.Name=="planet_sphere_wclouds_watmo");
            if(planet==null) return false;
            var box=planet.GetGlobalBoundingBox();
            var span=box.max-box.min;
            ctx.Center=(box.max+box.min)*0.5f;
            ctx.Radius=Math.Max(span.x,Math.Max(span.y,span.z))*0.5f;
            ctx.Valid=Finite(ctx.Radius)&&ctx.Radius>0.01f&&ctx.Radius<100f;
            if(ctx.Valid) Hooks.Log("Orbital markers bound to "+siege.BesiegedSettlement.StringId+" radius "+ctx.Radius);
            return ctx.Valid;
        }
        private static Vec2 FleetPoint(SiegeEvent siege,Camera camera,Context ctx,Vec2 center,Vec2 fallback)
        {
            try
            {
                var party=PlayerSiege.PlayerSide==BattleSideEnum.Attacker ? MobileParty.MainParty : siege.BesiegerCamp.LeaderParty;
                if(party==null) return fallback;
                var visual=SCMobilePartyVisualManager.Current.GetVisualOfEntity(party.Party) as SCMobilePartyVisual;
                Vec3 pos;
                if(visual!=null&&visual.StrategicEntity!=null) pos=visual.StrategicEntity.GlobalPosition;
                else {var xy=party.Position.ToVec2();pos=new Vec3(xy.x,xy.y,ctx.Center.z);}
                if(Project(camera,pos,out var actual)&&(actual-center).LengthSquared>9f) return actual;
            }catch{ }
            return fallback;
        }

        // Deterministic layout in native screen coordinates. Keep health bars clear of the next marker.
        // Screen clamp is deliberately applied only when the planet is visible.
        internal static Vec2[] Layout(Vec2 center,float rx,float ry,Vec2 fleet,float width,float height,int walls,int defenders,int attackers)
        {
            var result=new Vec2[walls+defenders+attackers];int index=0;
            float scale=Math.Min(width/1920f,height/1080f);
            float margin=Math.Max(25f,36f*scale), bar=Math.Max(60f,112f*scale);
            float gap=Math.Max(72f,126f*scale);
            float top=Math.Max(margin,70f*scale), bottom=Math.Max(top+1,height-115f*scale);
            float maxX=Math.Max(margin,width-margin-bar);
            // Leave the gate icons on opposite sides of the sphere; for maps with more walls stagger the same sides.
            for(int i=0;i<walls;i++)
            {
                float side=i%2==0?-1f:1f;
                float cy=center.y+((i/2)-(walls-1)/4f)*Math.Min(0.20f*ry,30f*scale);
                result[index++]=new Vec2(Clamp(center.x+side*rx*0.91f-bar*0.35f,margin,maxX),Clamp(cy,top,bottom));
            }
            // Defensive batteries along the upper arc below the settlement nameplate.
            float defenseGap=Math.Min(gap,Math.Max(40f,(width-2*margin-bar)/Math.Max(1,defenders)));
            float defenseStart=Clamp(center.x-(defenders-1)*defenseGap*0.5f-bar*0.35f,margin,Math.Max(margin,maxX-(defenders-1)*defenseGap));
            for(int i=0;i<defenders;i++)
            {
                float t=defenders<2?0f:(2f*i/(defenders-1)-1f);
                float y=center.y-ry*(0.73f-0.14f*t*t);
                result[index++]=new Vec2(defenseStart+i*defenseGap,Clamp(y,top,bottom));
            }
            // The attackers sit on the fleet-facing half of the planet, or in the gap when the fleet is outside its rim.
            var delta=fleet-center;
            if(delta.LengthSquared<16f) delta=new Vec2(0,ry);
            float len=delta.Length;delta.Normalize();
            float radial=(float)(1.0/Math.Sqrt(delta.x*delta.x/(rx*rx)+delta.y*delta.y/(ry*ry)));
            float distance=len>radial+30f*scale?(radial+len)*0.5f:Math.Max(radial*0.42f,len*0.53f);
            distance=Math.Min(distance,radial*1.35f);
            Vec2 mid=center+delta*distance;
            // A horizontal formation is easier to read than angled, overlapping right-facing health bars.
            // Keep the upper defenders and attacking row separate if the fleet approaches from above.
            if(mid.y<center.y-ry*0.30f) mid.y=center.y-ry*0.18f;
            float attackGap=Math.Min(gap,Math.Max(40f,(width-2*margin-bar)/Math.Max(1,attackers)));
            float attackStart=Clamp(mid.x-(attackers-1)*attackGap*0.5f-bar*0.35f,margin,Math.Max(margin,maxX-(attackers-1)*attackGap));
            for(int i=0;i<attackers;i++)
            {
                float y=mid.y+(i%2==0?0f:18f*scale);
                result[index++]=new Vec2(attackStart+i*attackGap,Clamp(y,top,bottom));
            }
            return result;
        }
        public static void Update(SCMapSiegeVM source,Camera? camera)
        {
            if(camera==null||PlayerSiege.PlayerSiegeEvent==null) return;
            var siege=PlayerSiege.PlayerSiegeEvent;
            var ctx=Cache.GetValue(source, _ => new Context());
            if(ctx.Siege!=siege) {ctx.Valid=false;ctx.Failed=false;ctx.Siege=null;ctx.WaitTicks=0;}
            if(ctx.Failed) return;
            try
            {
                if(!ctx.Valid) { if(ctx.Siege==null) ctx.Siege=siege; if(++ctx.WaitTicks%60!=1 || !TryPlanet(siege,ctx)) return; }
                // Use the same native camera projection as MapSiegePOIVM, not an arbitrary fixed resolution.
                var right=camera.Frame.rotation.s;right.Normalize();
                var up=camera.Frame.rotation.u;up.Normalize();
                if(!Project(camera,ctx.Center,out var center)||!Project(camera,ctx.Center+right*ctx.Radius,out var edgeX)||!Project(camera,ctx.Center+up*ctx.Radius,out var edgeY)) return;
                float width=Screen.RealScreenResolutionWidth*ScreenManager.UsableArea.X;
                float height=Screen.RealScreenResolutionHeight*ScreenManager.UsableArea.Y;
                if(width<200f||height<200f) return;
                float rx=(edgeX-center).Length,ry=(edgeY-center).Length;
                if(!Finite(rx)||!Finite(ry)) return; if(rx<8f && ry<8f) return; if(rx<8f) rx=ry; if(ry<8f) ry=rx;
                if(center.x+rx<0||center.x-rx>width||center.y+ry<0||center.y-ry>height) return;
                rx=Clamp(rx,32f,width*0.46f);ry=Clamp(ry,32f,height*0.44f);
                var walls=source.PointsOfInterest.Where(p=>p.Type==MapSiegePOIVM.POIType.WallSection).OrderBy(p=>p.MachineIndex).ToArray();
                var defenders=source.PointsOfInterest.Where(p=>p.Type==MapSiegePOIVM.POIType.DefenderSiegeMachine).OrderBy(p=>p.MachineIndex).ToArray();
                var attackers=source.PointsOfInterest.Where(p=>p.Type==MapSiegePOIVM.POIType.AttackerRangedSiegeMachine||p.Type==MapSiegePOIVM.POIType.AttackerRamSiegeMachine||p.Type==MapSiegePOIVM.POIType.AttackerTowerSiegeMachine).OrderBy(p=>p.Type).ThenBy(p=>p.MachineIndex).ToArray();
                Vec2 fallback=attackers.Length==0?new Vec2(center.x,center.y+ry):new Vec2(attackers.Average(p=>p.Position.x),attackers.Average(p=>p.Position.y));
                var fleet=FleetPoint(siege,camera,ctx,center,fallback);
                var positions=Layout(center,rx,ry,fleet,width,height,walls.Length,defenders.Length,attackers.Length);
                int i=0;foreach(var poi in walls.Concat(defenders).Concat(attackers)) poi.Position=positions[i++];
            }
            catch(Exception e)
            {
                ctx.Failed=true;
                Hooks.Log("Orbital markers reverted to standard positions: "+e);
            }
        }
    }
}
