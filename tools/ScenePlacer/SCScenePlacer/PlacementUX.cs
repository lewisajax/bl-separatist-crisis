using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SCScenePlacer;
public sealed partial class ScenePlacer
{
    private GameEntity placementGhost;
    private Target ghostSource;
    private float cursorYaw, cursorHeight;
    private bool ghostTried;
    private bool placementWaitRelease;
    public bool IsPlacing => cursorArmed;
    private bool mouseLookCaptured;
    private MatrixFrame originalCombatFrame;
    private static readonly string[] IdleActions={null,"act_stand_1","act_listen_1","act_gossip_2","act_talk_to_1"};
    private static readonly string[] IdleLabels={"Native","Stand","Listen","Gossip","Talk"};

    public IEnumerable<Target> AssetCatalog
    {
        get
        {
            if(doc==null||overlayOnly)return Enumerable.Empty<Target>();
            return doc.SelectNodes("/scene/entities//game_entity[components/meta_mesh_component and not(children) and not(scripts)]")
                .Cast<XmlElement>().Select(n=>new {Node=n,Mesh=n.SelectSingleNode("components/meta_mesh_component") as XmlElement})
                .Where(x=>x.Mesh!=null&&!string.IsNullOrWhiteSpace(x.Mesh.GetAttribute("name")))
                .GroupBy(x=>x.Mesh.GetAttribute("name")).Take(600).Select(g=>new Target {
                    CatalogEntry=true,AssetEntry=true,AssetTemplate=g.First().Node,MeshName=g.Key,
                    Label=g.Key,Tags="Scene mesh "+g.Key
                }).ToList();
        }
    }

    private GameEntity MakeVisual(Target t,bool translucent)
    {
        if(t==null||t.Spawn||t.TownMarker||(t.CatalogEntry&&!t.AssetEntry))return null;
        GameEntity e=GameEntity.CreateEmpty(Mission.Scene,false,false,false);
        try
        {
            int count=0;
            if(!string.IsNullOrEmpty(t.MeshName)&&t.Entity==null)
            {
                var mm=MetaMesh.GetCopy(t.MeshName,false,true);
                if(mm!=null){e.AddMultiMesh(mm);count++;}
            }
            else if(t.Entity!=null)
            {
                for(int i=0;i<t.Entity.MultiMeshComponentCount;i++)
                {
                    var mm=t.Entity.GetMetaMesh(i);
                    if(mm!=null){e.AddMultiMesh(mm.CreateCopy());count++;}
                }
            }
            else if(t.Node?.SelectSingleNode("components/meta_mesh_component") is XmlElement mesh)
            {
                var mm=MetaMesh.GetCopy(mesh.GetAttribute("name"),false,true);
                if(mm!=null){e.AddMultiMesh(mm);count++;}
            }
            if(count==0){e.Remove(103);return null;}
            if(translucent)e.SetAlpha(.42f);
            return e;
        }
        catch {try{e.Remove(103);}catch{}return null;}
    }

    private void HidePlacementGhost(){ if(placementGhost!=null)placementGhost.SetVisibilityExcludeParents(false); }
    private void RemovePlacementGhost()
    {
        try{if(placementGhost!=null)placementGhost.Remove(103);}catch{}
        placementGhost=null;ghostSource=null;ghostTried=false;
    }
    private void CancelPlacement()
    {
        cursorArmed=false;placementWaitRelease=false;RemovePlacementGhost();panel?.PlacementChanged();
    }
    private void DrawPlacementGhost(MatrixFrame f,bool valid)
    {
        if(ghostSource!=selected){RemovePlacementGhost();ghostSource=selected;}
        if(!ghostTried){ghostTried=true;placementGhost=MakeVisual(selected,true);}
        if(placementGhost!=null){placementGhost.SetVisibilityExcludeParents(true);placementGhost.SetGlobalFrame(in f);}
        uint color=valid?0xFF7FE4C7u:0xFFFF5454u;
        Vec3 c=f.origin+new Vec3(0,0,.08f);
        Vec3 fw=f.rotation.f;fw.z=0;fw.Normalize();
        Vec3 side=f.rotation.s;side.z=0;side.Normalize();
        const float r=.48f;
        for(int i=0;i<24;i++){
            double a=i*Math.PI/12,b=(i+1)*Math.PI/12;
            Vec3 from=c+new Vec3((float)Math.Cos(a)*r,(float)Math.Sin(a)*r,0);
            Vec3 to=c+new Vec3((float)Math.Cos(b)*r,(float)Math.Sin(b)*r,0);
            MBDebug.RenderDebugLine(from,to-from,color,true,0f);
        }
        MBDebug.RenderDebugDirectionArrow(c,fw*1.1f,color,true);
        if(placementGhost==null && !selected.AssetEntry)
        {
            // No live agent is created by hover. A human-size proxy represents the spawn.
            Vec3 hip=c+new Vec3(0,0,.82f),neck=c+new Vec3(0,0,1.42f),head=c+new Vec3(0,0,1.72f);
            MBDebug.RenderDebugLine(hip,neck-hip,color,true,0f);
            MBDebug.RenderDebugLine(neck,head-neck,color,true,0f);
            MBDebug.RenderDebugLine(neck-side*.27f,side*.54f,color,true,0f);
            MBDebug.RenderDebugLine(neck-side*.27f,new Vec3(0,0,-.5f),color,true,0f);
            MBDebug.RenderDebugLine(neck+side*.27f,new Vec3(0,0,-.5f),color,true,0f);
            MBDebug.RenderDebugLine(hip,c-side*.18f-hip,color,true,0f);
            MBDebug.RenderDebugLine(hip,c+side*.18f-hip,color,true,0f);
        }
        MBDebug.RenderDebugText3D(c+new Vec3(0,0,1.9f),selected.Label+(valid?"":" | INVALID"),color);
    }
    private void PlaceAsset(Target choice,MatrixFrame f,float heading)
    {
        if(doc==null||overlayOnly||choice.AssetTemplate==null||string.IsNullOrEmpty(choice.MeshName))return;
        var n=doc.CreateElement("game_entity");
        n.SetAttribute("name","sc_editor_prop_"+Guid.NewGuid().ToString("N").Substring(0,12));
        var tr=doc.CreateElement("transform");
        tr.SetAttribute("position",Format(f.origin));
        tr.SetAttribute("rotation_euler",Format(new Vec3(0,0,heading)));
        n.AppendChild(tr);
        // Copy only a static mesh and its authored collision shape; never scripts or child actors.
        var physics=choice.AssetTemplate.SelectSingleNode("physics");
        if(physics is XmlElement px&&px.HasAttribute("shape"))n.AppendChild(doc.ImportNode(px,true));
        var components=doc.CreateElement("components");
        var mesh=doc.CreateElement("meta_mesh_component");mesh.SetAttribute("name",choice.MeshName);components.AppendChild(mesh);n.AppendChild(components);
        doc.SelectSingleNode("/scene/entities").AppendChild(n);
        var t=new Target{Node=n,Transform=tr,Original=f,Current=f,OriginalEuler=new Vec3(0,0,heading),Label=choice.Label,Tags="Placed mesh",Dirty=true,NewMarker=true,MeshName=choice.MeshName};
        t.Entity=MakeVisual(t,false);
        if(t.Entity!=null)t.Entity.SetGlobalFrame(in f);
        targets.Add(t);selected=t;panel?.ExecuteObjects();panel?.UpdateAfterApply();
        Say("Prop placed as a visual preview. Save Scene and re-enter to load authored collision.");
    }

    internal static bool ValidIdle(string action)=>!string.IsNullOrEmpty(action)&&IdleActions.Contains(action);
    internal static void PlayIdle(Agent agent,string action)
    {
        if(agent==null||!agent.IsActive()||!ValidIdle(action))return;
        try
        {
            var a=ActionIndexCache.Create(action);
            if(a.Index<0||!agent.ActionSet.IsValid||string.IsNullOrEmpty(agent.ActionSet.GetAnimationName(in a)))return;
            agent.SetActionChannel(0,in a);
        }
        catch(Exception){/* An unsupported animation must not invalidate a native NPC spawn. */}
    }
    public string IdleLabel
    {
        get
        {
            int i=Array.IndexOf(IdleActions,selected?.IdleAction);
            return IdleLabels[Math.Max(0,i)];
        }
    }
    public void CycleIdle()
    {
        if(selected==null||!selected.Persistent||!selected.TownMarker||!selected.ExtraNpc)
        {Say("Idle selection is supported for added NPC markers. Select one first.");return;}
        int i=Array.IndexOf(IdleActions,selected.IdleAction);
        selected.IdleAction=IdleActions[(Math.Max(0,i)+1)%IdleActions.Length];
        selected.Dirty=true;
        if(ValidIdle(selected.IdleAction))PlayIdle(selected.Npc,selected.IdleAction);
        panel?.UpdateAfterApply();Say("Idle: "+IdleLabel+". Save and re-enter to apply.");
    }
    private static void WriteIdleTag(XmlElement node,string action)
    {
        var tags=node.SelectSingleNode("tags") as XmlElement;
        if(tags==null){tags=node.OwnerDocument.CreateElement("tags");node.AppendChild(tags);}
        foreach(var old in tags.SelectNodes("tag").Cast<XmlElement>().Where(e=>e.GetAttribute("name").StartsWith("sc_npc_idle_")).ToArray())tags.RemoveChild(old);
        if(ValidIdle(action)){var e=node.OwnerDocument.CreateElement("tag");e.SetAttribute("name","sc_npc_idle_"+action);tags.AppendChild(e);}
    }
}
